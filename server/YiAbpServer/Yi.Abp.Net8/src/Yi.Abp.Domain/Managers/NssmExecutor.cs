using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Models;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Domain.Managers
{
    public sealed record NssmPathResolution(string? ResolvedPath, string Source);

    /// <summary>
    /// NSSM 命令行执行器实现
    /// 严格使用 ProcessStartInfo.ArgumentList（UseShellExecute = false），禁止命令字符串拼接防注入。
    /// </summary>
    public class NssmExecutor : INssmExecutor, ITransientDependency
    {
        public const int MaxRepoFallbackDepth = 8;
        public const int DefaultDetectTimeoutSeconds = 5;
        public const int DefaultControlTimeoutSeconds = 30;
        public const string DefaultRotateBytes = "10485760";
        public const int MaxEnvironmentVariableCount = 100;
        public const int MaxEnvironmentVariableValueLength = 4096;
        public const int MinRestartDelayMs = 0;
        public const int MaxRestartDelayMs = 300000;
        public const int MinThrottleSeconds = 0;
        public const int MaxThrottleSeconds = 3600;
        public const string DefaultExitAction = "Restart";

        public static readonly Regex ServiceNameRegex = new(
            "^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static readonly Regex EnvVarKeyRegex = new(
            "^[A-Za-z_][A-Za-z0-9_.-]{0,127}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly string[] AllowedExitActions =
        [
            "Restart",
            "Ignore",
            "Exit",
            "Suicide"
        ];

        private static readonly JsonSerializerOptions EnvJsonReadOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly JsonSerializerOptions EnvJsonWriteOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static readonly Regex ErrorCode5Regex = new(
            @"(?:(?:error|code|err|错误|错误码)\s*[:：=]?\s*5\b|\(5\)|\[5\])",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex ErrorCode1060Regex = new(
            @"(?<![0-9])1060(?![0-9])",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly ServiceKeeperOptions _options;
        private readonly ILogger<NssmExecutor> _logger;

        public NssmExecutor(
            IOptions<ServiceKeeperOptions> options,
            ILogger<NssmExecutor> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public static void ValidateServiceName(string? serviceName)
        {
            if (string.IsNullOrWhiteSpace(serviceName) ||
                !ServiceNameRegex.IsMatch(serviceName) ||
                serviceName.Contains("..", StringComparison.Ordinal))
            {
                throw new UserFriendlyException(
                    "服务名格式不合法：须以字母或数字开头，仅允许字母、数字、下划线(_)、点(.)与连字符(-)，长度 2~64 位，且不能包含连续点号(..)。");
            }
        }

        public static void ValidateNoControlChars(string? value, string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            if (value.Any(char.IsControl))
            {
                throw new UserFriendlyException($"{fieldName} 不能包含控制字符。");
            }
        }

        public static string ValidateWorkDirectory(string? workDirectory)
        {
            if (string.IsNullOrWhiteSpace(workDirectory))
            {
                throw new UserFriendlyException("工作目录不能为空。");
            }

            var trimmed = workDirectory.Trim();
            ValidatePathCharacters(trimmed, "工作目录");

            if (!Path.IsPathFullyQualified(trimmed))
            {
                throw new UserFriendlyException(
                    "工作目录必须为完整绝对路径（例如 D:\\Services\\MyApp），不允许使用相对路径。");
            }

            try
            {
                return Path.GetFullPath(trimmed);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw new UserFriendlyException($"工作目录路径格式不合法：{ex.Message}");
            }
        }

        public static string? ValidatePathField(
            string? pathValue,
            string fieldName,
            bool required,
            string? baseWorkDirectory = null)
        {
            if (string.IsNullOrWhiteSpace(pathValue))
            {
                if (required)
                {
                    throw new UserFriendlyException($"{fieldName}不能为空。");
                }

                return null;
            }

            var trimmed = pathValue.Trim();
            ValidatePathCharacters(trimmed, fieldName);

            var isDriveRelative = trimmed.Length >= 2 && trimmed[1] == ':' && !Path.IsPathFullyQualified(trimmed);
            var isRootedWithoutDrive = Path.IsPathRooted(trimmed) && !Path.IsPathFullyQualified(trimmed);
            if (isDriveRelative || isRootedWithoutDrive)
            {
                throw new UserFriendlyException($"{fieldName}不能使用驱动器相对路径或无盘符根路径，请提供完整绝对路径或相对工作目录的路径。");
            }

            try
            {
                if (Path.IsPathFullyQualified(trimmed))
                {
                    _ = Path.GetFullPath(trimmed);
                }
                else if (!string.IsNullOrWhiteSpace(baseWorkDirectory))
                {
                    _ = Path.GetFullPath(Path.Combine(baseWorkDirectory, trimmed));
                }
                else
                {
                    _ = Path.GetFullPath(trimmed);
                }
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw new UserFriendlyException($"{fieldName}路径格式不合法：{ex.Message}");
            }

            return trimmed;
        }

        private static void ValidatePathCharacters(string value, string fieldName)
        {
            ValidateNoControlChars(value, fieldName);

            if (value.Contains('"'))
            {
                throw new UserFriendlyException($"{fieldName} 不能包含双引号(\")。");
            }

            if (value.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                throw new UserFriendlyException($"{fieldName} 包含非法路径字符。");
            }
        }

        public static string MapStartModeToNssmValue(ServiceStartModeEnum startMode)
        {
            return startMode switch
            {
                ServiceStartModeEnum.Auto => "SERVICE_AUTO_START",
                ServiceStartModeEnum.DelayedAuto => "SERVICE_DELAYED_AUTO_START",
                ServiceStartModeEnum.Demand => "SERVICE_DEMAND_START",
                ServiceStartModeEnum.Disabled => "SERVICE_DISABLED",
                _ => throw new UserFriendlyException($"不支持的 Windows 服务启动类型：{startMode}。")
            };
        }

        public static string ValidateRestartPolicy(
            ServiceStartModeEnum startMode,
            int restartDelayMs,
            int throttleSeconds,
            string? exitAction)
        {
            _ = MapStartModeToNssmValue(startMode);

            if (restartDelayMs < MinRestartDelayMs || restartDelayMs > MaxRestartDelayMs)
            {
                throw new UserFriendlyException(
                    $"崩溃重启退避延迟 RestartDelayMs 必须在 {MinRestartDelayMs}~{MaxRestartDelayMs} 毫秒之间。");
            }

            if (throttleSeconds < MinThrottleSeconds || throttleSeconds > MaxThrottleSeconds)
            {
                throw new UserFriendlyException(
                    $"异常节流时间 ThrottleSeconds 必须在 {MinThrottleSeconds}~{MaxThrottleSeconds} 秒之间。");
            }

            if (string.IsNullOrWhiteSpace(exitAction))
            {
                return DefaultExitAction;
            }

            var trimmedAction = exitAction.Trim();
            var matched = AllowedExitActions.FirstOrDefault(a =>
                string.Equals(a, trimmedAction, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                throw new UserFriendlyException(
                    $"不支持的崩溃退出动作 \"{trimmedAction}\"，仅允许：{string.Join(" / ", AllowedExitActions)}。");
            }

            return matched;
        }

        public static List<ServiceEnvVarItem> ValidateEnvironmentVariables(IReadOnlyList<ServiceEnvVarItem>? items)
        {
            if (items == null || items.Count == 0)
            {
                return new List<ServiceEnvVarItem>();
            }

            if (items.Count > MaxEnvironmentVariableCount)
            {
                throw new UserFriendlyException($"单服务环境变量数量不能超过 {MaxEnvironmentVariableCount} 条。");
            }

            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var normalized = new List<ServiceEnvVarItem>(items.Count);

            foreach (var item in items)
            {
                if (item == null)
                {
                    throw new UserFriendlyException("环境变量条目不能为空。");
                }

                var key = item.Key ?? string.Empty;
                if (string.IsNullOrEmpty(key) || !EnvVarKeyRegex.IsMatch(key))
                {
                    throw new UserFriendlyException(
                        $"环境变量名 \"{key}\" 格式不合法：须以字母或下划线开头，仅允许字母、数字、下划线(_)、点(.)与连字符(-)，长度 1~128 位，且不能包含等号、空白或控制字符。");
                }

                if (!seenKeys.Add(key))
                {
                    throw new UserFriendlyException($"环境变量名 \"{key}\" 重复（Windows 环境变量名不区分大小写）。");
                }

                var value = item.Value ?? string.Empty;
                if (value.Length > MaxEnvironmentVariableValueLength)
                {
                    throw new UserFriendlyException(
                        $"环境变量 \"{key}\" 的值长度超过上限（{MaxEnvironmentVariableValueLength} 字符）。");
                }

                if (value.IndexOfAny(['\0', '\r', '\n']) >= 0 || value.Any(char.IsControl))
                {
                    throw new UserFriendlyException(
                        $"环境变量 \"{key}\" 的值不能包含回车、换行、空字符或其他控制字符。");
                }

                normalized.Add(new ServiceEnvVarItem
                {
                    Key = key,
                    Value = value
                });
            }

            return normalized;
        }

        public static List<ServiceEnvVarItem> ParseAndValidateEnvironmentVariablesJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<ServiceEnvVarItem>();
            }

            List<ServiceEnvVarItem>? parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<List<ServiceEnvVarItem>>(json, EnvJsonReadOptions);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"环境变量 JSON 格式不合法：{ex.Message}");
            }

            return ValidateEnvironmentVariables(parsed);
        }

        public static string? SerializeEnvironmentVariables(IReadOnlyList<ServiceEnvVarItem>? items)
        {
            var normalized = ValidateEnvironmentVariables(items);
            return normalized.Count == 0
                ? null
                : JsonSerializer.Serialize(normalized, EnvJsonWriteOptions);
        }

        /// <summary>
        /// 按约定优先级探测 nssm.exe 路径：
        /// 1. ServiceKeeperOptions.NssmPath（支持绝对或相对 baseDirectory）
        /// 2. &lt;baseDirectory&gt;\tools\nssm.exe
        /// 3. &lt;baseDirectory&gt;\nssm\nssm.exe
        /// 4. 开发期回退：从 baseDirectory 向上查找最多 8 层目录中的 nssm\nssm.exe
        /// 5. 系统 PATH 环境变量中的 nssm.exe
        /// </summary>
        public static NssmPathResolution ResolveNssmPath(
            string? configuredNssmPath,
            string? baseDirectory = null,
            string? pathEnv = null,
            Func<string, bool>? fileExists = null)
        {
            var exists = fileExists ?? File.Exists;
            var effectiveBase = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppContext.BaseDirectory
                : baseDirectory;

            // 1. 显式配置路径
            if (!string.IsNullOrWhiteSpace(configuredNssmPath))
            {
                var trimmed = configuredNssmPath.Trim();
                var candidate = Path.IsPathRooted(trimmed)
                    ? Path.GetFullPath(trimmed)
                    : Path.GetFullPath(Path.Combine(effectiveBase, trimmed));

                if (exists(candidate))
                {
                    return new NssmPathResolution(candidate, "Configured");
                }
            }

            // 2. <BaseDir>\tools\nssm.exe
            var appToolsCandidate = Path.GetFullPath(Path.Combine(effectiveBase, "tools", "nssm.exe"));
            if (exists(appToolsCandidate))
            {
                return new NssmPathResolution(appToolsCandidate, "AppTools");
            }

            // 3. <BaseDir>\nssm\nssm.exe
            var appNssmCandidate = Path.GetFullPath(Path.Combine(effectiveBase, "nssm", "nssm.exe"));
            if (exists(appNssmCandidate))
            {
                return new NssmPathResolution(appNssmCandidate, "AppNssm");
            }

            // 4. 向上回退最多 8 层查找 nssm\nssm.exe（开发期仓库根目录）
            var currentDir = Directory.GetParent(
                Path.GetFullPath(effectiveBase).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

            for (var depth = 1; depth <= MaxRepoFallbackDepth && currentDir != null; depth++)
            {
                var repoCandidate = Path.GetFullPath(Path.Combine(currentDir.FullName, "nssm", "nssm.exe"));
                if (exists(repoCandidate))
                {
                    return new NssmPathResolution(repoCandidate, "RepoFallback");
                }

                currentDir = currentDir.Parent;
            }

            // 5. 系统 PATH 环境变量
            var effectivePathEnv = pathEnv ?? Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrWhiteSpace(effectivePathEnv))
            {
                var entries = effectivePathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
                foreach (var rawEntry in entries)
                {
                    var dir = rawEntry.Trim().Trim('"');
                    if (string.IsNullOrWhiteSpace(dir))
                    {
                        continue;
                    }

                    try
                    {
                        var pathCandidate = Path.GetFullPath(Path.Combine(dir, "nssm.exe"));
                        if (exists(pathCandidate))
                        {
                            return new NssmPathResolution(pathCandidate, "SystemPath");
                        }
                    }
                    catch
                    {
                        // 忽略非法 PATH 条目
                    }
                }
            }

            return new NssmPathResolution(null, "NotFound");
        }

        public static string ResolveExecutablePath(ManagedServiceEntity service)
        {
            ArgumentNullException.ThrowIfNull(service);

            var fullWorkDir = ValidateWorkDirectory(service.WorkDirectory);
            var validatedExePath = ValidatePathField(service.ExecutablePath, "主程序路径", required: true, fullWorkDir)!;

            return Path.IsPathFullyQualified(validatedExePath)
                ? Path.GetFullPath(validatedExePath)
                : Path.GetFullPath(Path.Combine(fullWorkDir, validatedExePath));
        }

        public static string ResolveLogPath(string? configuredLogPath, string workDirectory, string defaultFileName)
        {
            var fullWorkDir = ValidateWorkDirectory(workDirectory);
            var validatedLogPath = ValidatePathField(configuredLogPath, "日志路径", required: false, fullWorkDir);
            if (string.IsNullOrWhiteSpace(validatedLogPath))
            {
                return Path.GetFullPath(Path.Combine(fullWorkDir, "logs", defaultFileName));
            }

            return Path.IsPathFullyQualified(validatedLogPath)
                ? Path.GetFullPath(validatedLogPath)
                : Path.GetFullPath(Path.Combine(fullWorkDir, validatedLogPath));
        }

        /// <summary>
        /// 构造安装服务所需的全部 NSSM 参数列表序列（全部通过 ArgumentList 传递，禁止拼接命令行）。
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<string>> BuildInstallCommandArgLists(ManagedServiceEntity service)
        {
            ArgumentNullException.ThrowIfNull(service);

            ValidateServiceName(service.ServiceName);
            var serviceName = service.ServiceName.Trim();
            var workDir = ValidateWorkDirectory(service.WorkDirectory);
            var executablePath = ResolveExecutablePath(service);
            var displayName = string.IsNullOrWhiteSpace(service.DisplayName)
                ? serviceName
                : service.DisplayName.Trim();
            var description = string.IsNullOrWhiteSpace(service.Description)
                ? null
                : service.Description.Trim();
            var arguments = string.IsNullOrWhiteSpace(service.Arguments)
                ? null
                : service.Arguments.Trim();

            ValidateNoControlChars(displayName, "展示名称");
            ValidateNoControlChars(description, "服务描述");
            ValidateNoControlChars(arguments, "启动参数");

            var stdoutPath = ResolveLogPath(service.StdoutLogPath, workDir, "stdout.log");
            var stderrPath = ResolveLogPath(service.StderrLogPath, workDir, "stderr.log");
            var startModeValue = MapStartModeToNssmValue(service.StartMode);
            var exitAction = ValidateRestartPolicy(
                service.StartMode,
                service.RestartDelayMs,
                service.ThrottleSeconds,
                service.ExitAction);
            var envVars = ParseAndValidateEnvironmentVariablesJson(service.EnvironmentVariablesJson);
            var throttleMs = (service.ThrottleSeconds * 1000L).ToString(CultureInfo.InvariantCulture);

            var commands = new List<IReadOnlyList<string>>
            {
                new[] { "install", serviceName, executablePath }
            };

            if (!string.IsNullOrWhiteSpace(arguments))
            {
                commands.Add(new[] { "set", serviceName, "AppParameters", arguments });
            }

            commands.Add(new[] { "set", serviceName, "DisplayName", displayName });

            if (!string.IsNullOrWhiteSpace(description))
            {
                commands.Add(new[] { "set", serviceName, "Description", description });
            }

            commands.Add(new[] { "set", serviceName, "AppDirectory", workDir });
            commands.Add(new[] { "set", serviceName, "AppStdout", stdoutPath });
            commands.Add(new[] { "set", serviceName, "AppStderr", stderrPath });
            commands.Add(new[] { "set", serviceName, "AppStdoutCreationDisposition", "4" });
            commands.Add(new[] { "set", serviceName, "AppStderrCreationDisposition", "4" });
            commands.Add(new[] { "set", serviceName, "AppRotateFiles", "1" });
            commands.Add(new[] { "set", serviceName, "AppRotateOnline", "1" });
            commands.Add(new[] { "set", serviceName, "AppRotateBytes", DefaultRotateBytes });
            commands.Add(new[] { "set", serviceName, "Start", startModeValue });
            commands.Add(new[] { "set", serviceName, "AppExit", "Default", exitAction });
            commands.Add(new[] { "set", serviceName, "AppRestartDelay", service.RestartDelayMs.ToString(CultureInfo.InvariantCulture) });
            commands.Add(new[] { "set", serviceName, "AppThrottle", throttleMs });

            if (envVars.Count > 0)
            {
                var envArgs = new List<string>(3 + envVars.Count)
                {
                    "set",
                    serviceName,
                    "AppEnvironmentExtra"
                };
                foreach (var kv in envVars)
                {
                    envArgs.Add($"{kv.Key}={kv.Value}");
                }

                commands.Add(envArgs);
            }

            return commands;
        }

        /// <summary>
        /// 构造已安装服务运行期配置同步所需的全部 NSSM 参数列表序列（支持清空 AppParameters 与 AppEnvironmentExtra）。
        /// </summary>
        public static IReadOnlyList<IReadOnlyList<string>> BuildRuntimeConfigCommandArgLists(ManagedServiceEntity service)
        {
            ArgumentNullException.ThrowIfNull(service);

            ValidateServiceName(service.ServiceName);
            var serviceName = service.ServiceName.Trim();
            var workDir = ValidateWorkDirectory(service.WorkDirectory);
            var executablePath = ResolveExecutablePath(service);
            var displayName = string.IsNullOrWhiteSpace(service.DisplayName)
                ? serviceName
                : service.DisplayName.Trim();
            var description = string.IsNullOrWhiteSpace(service.Description)
                ? null
                : service.Description.Trim();
            var arguments = string.IsNullOrWhiteSpace(service.Arguments)
                ? null
                : service.Arguments.Trim();

            ValidateNoControlChars(displayName, "展示名称");
            ValidateNoControlChars(description, "服务描述");
            ValidateNoControlChars(arguments, "启动参数");

            var stdoutPath = ResolveLogPath(service.StdoutLogPath, workDir, "stdout.log");
            var stderrPath = ResolveLogPath(service.StderrLogPath, workDir, "stderr.log");
            var startModeValue = MapStartModeToNssmValue(service.StartMode);
            var exitAction = ValidateRestartPolicy(
                service.StartMode,
                service.RestartDelayMs,
                service.ThrottleSeconds,
                service.ExitAction);
            var envVars = ParseAndValidateEnvironmentVariablesJson(service.EnvironmentVariablesJson);
            var throttleMs = (service.ThrottleSeconds * 1000L).ToString(CultureInfo.InvariantCulture);

            var commands = new List<IReadOnlyList<string>>
            {
                new[] { "set", serviceName, "DisplayName", displayName },
                string.IsNullOrWhiteSpace(description)
                    ? new[] { "reset", serviceName, "Description" }
                    : new[] { "set", serviceName, "Description", description },
                new[] { "set", serviceName, "AppDirectory", workDir },
                new[] { "set", serviceName, "Application", executablePath },
                string.IsNullOrWhiteSpace(arguments)
                    ? new[] { "reset", serviceName, "AppParameters" }
                    : new[] { "set", serviceName, "AppParameters", arguments },
                new[] { "set", serviceName, "AppStdout", stdoutPath },
                new[] { "set", serviceName, "AppStderr", stderrPath },
                new[] { "set", serviceName, "Start", startModeValue },
                new[] { "set", serviceName, "AppExit", "Default", exitAction },
                new[] { "set", serviceName, "AppRestartDelay", service.RestartDelayMs.ToString(CultureInfo.InvariantCulture) },
                new[] { "set", serviceName, "AppThrottle", throttleMs }
            };

            if (envVars.Count > 0)
            {
                var envArgs = new List<string>(3 + envVars.Count)
                {
                    "set",
                    serviceName,
                    "AppEnvironmentExtra"
                };
                foreach (var kv in envVars)
                {
                    envArgs.Add($"{kv.Key}={kv.Value}");
                }

                commands.Add(envArgs);
            }
            else
            {
                commands.Add(new[] { "reset", serviceName, "AppEnvironmentExtra" });
            }

            return commands;
        }

        public static IReadOnlyList<string> BuildStartArgs(string serviceName)
        {
            ValidateServiceName(serviceName);
            return new[] { "start", serviceName.Trim() };
        }

        public static IReadOnlyList<string> BuildStopArgs(string serviceName)
        {
            ValidateServiceName(serviceName);
            return new[] { "stop", serviceName.Trim() };
        }

        public static IReadOnlyList<string> BuildRestartArgs(string serviceName)
        {
            ValidateServiceName(serviceName);
            return new[] { "restart", serviceName.Trim() };
        }

        public static IReadOnlyList<string> BuildRemoveArgs(string serviceName)
        {
            ValidateServiceName(serviceName);
            return new[] { "remove", serviceName.Trim(), "confirm" };
        }

        public static IReadOnlyList<string> BuildStatusArgs(string serviceName)
        {
            ValidateServiceName(serviceName);
            return new[] { "status", serviceName.Trim() };
        }

        /// <summary>
        /// 清洗 NSSM 输出中的 UTF-16 空字符 (\0)、BOM 与多余空白
        /// </summary>
        public static string SanitizeNssmOutput(string? raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            return raw
                .Replace("\uFEFF", string.Empty)
                .Replace("\0", string.Empty)
                .Trim();
        }

        /// <summary>
        /// 解析 nssm status 输出为标准 ServiceStatusEnum
        /// </summary>
        public static NssmStatusResult ParseStatusOutput(int exitCode, string? stdout, string? stderr)
        {
            var cleanOut = SanitizeNssmOutput(stdout);
            var cleanErr = SanitizeNssmOutput(stderr);
            var combined = string.Join(
                Environment.NewLine,
                new[] { cleanOut, cleanErr }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var status = ResolveStatusFromText(exitCode, combined);
            var message = string.IsNullOrWhiteSpace(combined)
                ? $"exitCode={exitCode}, status={status}"
                : combined;

            return new NssmStatusResult
            {
                Status = status,
                ExitCode = exitCode,
                RawOutput = cleanOut,
                RawError = cleanErr,
                Message = message
            };
        }

        private static ServiceStatusEnum ResolveStatusFromText(int exitCode, string combined)
        {
            if (!string.IsNullOrWhiteSpace(combined))
            {
                if (combined.Contains("SERVICE_RUNNING", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Running;
                }

                if (combined.Contains("SERVICE_STOPPED", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Stopped;
                }

                if (combined.Contains("SERVICE_START_PENDING", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Starting;
                }

                if (combined.Contains("SERVICE_STOP_PENDING", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Stopping;
                }

                if (combined.Contains("SERVICE_PAUSED", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("SERVICE_PAUSE_PENDING", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("SERVICE_CONTINUE_PENDING", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Paused;
                }

                // 优先识别权限不足 / 拒绝访问（含错误码 5），避免被 OpenService 通用前缀误判为未安装
                if (exitCode == 5 ||
                    combined.Contains("Access is denied", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("拒绝访问", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("ERROR_ACCESS_DENIED", StringComparison.OrdinalIgnoreCase) ||
                    ErrorCode5Regex.IsMatch(combined))
                {
                    return ServiceStatusEnum.Error;
                }

                // 仅在明确匹配未安装错误（含错误码 1060）时才判定为 NotInstalled
                if (exitCode == 1060 ||
                    combined.Contains("指定的服务未安装", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("does not exist", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("ERROR_SERVICE_DOES_NOT_EXIST", StringComparison.OrdinalIgnoreCase) ||
                    ErrorCode1060Regex.IsMatch(combined))
                {
                    return ServiceStatusEnum.NotInstalled;
                }

                // 其他 OpenService / Can't open service 失败一律视为 Error
                if (combined.Contains("Can't open service", StringComparison.OrdinalIgnoreCase) ||
                    combined.Contains("OpenService", StringComparison.OrdinalIgnoreCase))
                {
                    return ServiceStatusEnum.Error;
                }
            }

            if (exitCode == 5)
            {
                return ServiceStatusEnum.Error;
            }

            if (exitCode == 1060)
            {
                return ServiceStatusEnum.NotInstalled;
            }

            if (exitCode != 0)
            {
                return ServiceStatusEnum.Error;
            }

            return ServiceStatusEnum.Unknown;
        }

        public async Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
        {
            var resolution = ResolveNssmPath(_options.NssmPath, AppContext.BaseDirectory);
            if (string.IsNullOrWhiteSpace(resolution.ResolvedPath))
            {
                return new NssmDetectResult
                {
                    IsAvailable = false,
                    ResolvedPath = null,
                    Version = null,
                    Source = "NotFound",
                    Message = "未找到 nssm.exe，请配置 ServiceKeeper:NssmPath 或将 nssm.exe 放置于程序目录 tools/ 或 nssm/ 下。"
                };
            }

            var resolvedPath = resolution.ResolvedPath;
            string? version = null;

            // 优先直接读取 PE 文件版本信息（零进程开销，且避免 NSSM 2.24 正式版无 version 子命令时弹窗阻塞）
            try
            {
                var fileVersionInfo = FileVersionInfo.GetVersionInfo(resolvedPath);
                var candidateVer = !string.IsNullOrWhiteSpace(fileVersionInfo.ProductVersion)
                    ? fileVersionInfo.ProductVersion.Trim()
                    : fileVersionInfo.FileVersion?.Trim();

                if (!string.IsNullOrWhiteSpace(candidateVer))
                {
                    version = candidateVer;
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "读取 NSSM FileVersionInfo 失败：{Path}", resolvedPath);
            }

            // 仅在无法读取 PE 版本信息时，才回退执行 `nssm version`（超时 <=5s）
            if (string.IsNullOrWhiteSpace(version))
            {
                try
                {
                    var cmdResult = await ExecuteProcessAsync(
                        resolvedPath,
                        new[] { "version" },
                        TimeSpan.FromSeconds(DefaultDetectTimeoutSeconds),
                        cancellationToken);

                    if (cmdResult.ExitCode == -1)
                    {
                        _logger.LogWarning(
                            "检测到 NSSM 文件但无法启动执行（ExitCode=-1）：{Path}，错误：{Error}",
                            resolvedPath,
                            cmdResult.ErrorMessage);

                        return new NssmDetectResult
                        {
                            IsAvailable = false,
                            ResolvedPath = resolvedPath,
                            Version = null,
                            Source = resolution.Source,
                            Message = string.IsNullOrWhiteSpace(cmdResult.ErrorMessage)
                                ? $"已找到文件 {resolvedPath}，但无法启动执行。"
                                : $"已找到文件 {resolvedPath}，但无法启动执行：{cmdResult.ErrorMessage}"
                        };
                    }

                    var cliVersion = ExtractVersionLine(cmdResult.StandardOutput, cmdResult.StandardError);
                    if (!string.IsNullOrWhiteSpace(cliVersion))
                    {
                        version = cliVersion;
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "执行 nssm version 探测失败：{Path}", resolvedPath);
                    return new NssmDetectResult
                    {
                        IsAvailable = false,
                        ResolvedPath = resolvedPath,
                        Version = null,
                        Source = resolution.Source,
                        Message = $"已找到文件 {resolvedPath}，但执行探测失败：{ex.Message}"
                    };
                }
            }

            return new NssmDetectResult
            {
                IsAvailable = true,
                ResolvedPath = resolvedPath,
                Version = version ?? "unknown",
                Source = resolution.Source,
                Message = $"已探测到 NSSM（来源：{resolution.Source}，版本：{version ?? "unknown"}）"
            };
        }

        public async Task<NssmCommandResult> InstallAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default)
        {
            var commands = BuildInstallCommandArgLists(service);
            var nssmPath = RequireNssmPath();

            // 执行前确保 stdout / stderr 父目录存在
            var workDir = ValidateWorkDirectory(service.WorkDirectory);
            EnsureParentDirectory(ResolveLogPath(service.StdoutLogPath, workDir, "stdout.log"));
            EnsureParentDirectory(ResolveLogPath(service.StderrLogPath, workDir, "stderr.log"));

            var combinedOut = new StringBuilder();
            var combinedErr = new StringBuilder();
            var timeout = TimeSpan.FromSeconds(Math.Max(DefaultControlTimeoutSeconds, _options.DefaultStopTimeoutSeconds));

            NssmCommandResult? lastResult = null;
            for (var stepIndex = 0; stepIndex < commands.Count; stepIndex++)
            {
                var argList = commands[stepIndex];
                lastResult = await ExecuteProcessAsync(nssmPath, argList, timeout, cancellationToken);
                if (!string.IsNullOrWhiteSpace(lastResult.StandardOutput))
                {
                    combinedOut.AppendLine(lastResult.StandardOutput);
                }

                if (!string.IsNullOrWhiteSpace(lastResult.StandardError))
                {
                    combinedErr.AppendLine(lastResult.StandardError);
                }

                if (!lastResult.IsSuccess)
                {
                    if (stepIndex > 0)
                    {
                        await TryRollbackInstalledServiceAsync(nssmPath, service.ServiceName, stepIndex, lastResult.CommandDisplay);
                    }

                    return new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = lastResult.ExitCode,
                        CommandDisplay = lastResult.CommandDisplay,
                        StandardOutput = combinedOut.ToString().Trim(),
                        StandardError = combinedErr.ToString().Trim(),
                        ErrorMessage = string.IsNullOrWhiteSpace(lastResult.ErrorMessage)
                            ? $"执行 NSSM 安装步骤失败：{lastResult.CommandDisplay}"
                            : lastResult.ErrorMessage
                    };
                }
            }

            return new NssmCommandResult
            {
                IsSuccess = true,
                ExitCode = 0,
                CommandDisplay = lastResult?.CommandDisplay ?? $"nssm install {service.ServiceName}",
                StandardOutput = combinedOut.ToString().Trim(),
                StandardError = combinedErr.ToString().Trim(),
                ErrorMessage = string.Empty
            };
        }

        public async Task<NssmCommandResult> ApplyRuntimeConfigAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default)
        {
            var commands = BuildRuntimeConfigCommandArgLists(service);
            var nssmPath = RequireNssmPath();

            // 执行前确保 stdout / stderr 父目录存在
            var workDir = ValidateWorkDirectory(service.WorkDirectory);
            EnsureParentDirectory(ResolveLogPath(service.StdoutLogPath, workDir, "stdout.log"));
            EnsureParentDirectory(ResolveLogPath(service.StderrLogPath, workDir, "stderr.log"));

            var combinedOut = new StringBuilder();
            var combinedErr = new StringBuilder();
            var timeout = TimeSpan.FromSeconds(Math.Max(DefaultControlTimeoutSeconds, _options.DefaultStopTimeoutSeconds));

            NssmCommandResult? lastResult = null;
            foreach (var argList in commands)
            {
                lastResult = await ExecuteProcessAsync(nssmPath, argList, timeout, cancellationToken);
                if (!string.IsNullOrWhiteSpace(lastResult.StandardOutput))
                {
                    combinedOut.AppendLine(lastResult.StandardOutput);
                }

                if (!string.IsNullOrWhiteSpace(lastResult.StandardError))
                {
                    combinedErr.AppendLine(lastResult.StandardError);
                }

                if (!lastResult.IsSuccess)
                {
                    return new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = lastResult.ExitCode,
                        CommandDisplay = lastResult.CommandDisplay,
                        StandardOutput = combinedOut.ToString().Trim(),
                        StandardError = combinedErr.ToString().Trim(),
                        ErrorMessage = string.IsNullOrWhiteSpace(lastResult.ErrorMessage)
                            ? $"同步 NSSM 运行配置失败：{lastResult.CommandDisplay}"
                            : lastResult.ErrorMessage
                    };
                }
            }

            return new NssmCommandResult
            {
                IsSuccess = true,
                ExitCode = 0,
                CommandDisplay = lastResult?.CommandDisplay ?? $"nssm set {service.ServiceName}",
                StandardOutput = combinedOut.ToString().Trim(),
                StandardError = combinedErr.ToString().Trim(),
                ErrorMessage = string.Empty
            };
        }

        private async Task TryRollbackInstalledServiceAsync(
            string nssmPath,
            string serviceName,
            int failedStepIndex,
            string failedCommandDisplay)
        {
            var rollbackArgs = BuildRemoveArgs(serviceName);
            try
            {
                _logger.LogWarning(
                    "NSSM 安装第 {StepIndex} 步失败（{Command}），尝试执行 best-effort 回滚卸载服务 {ServiceName}",
                    failedStepIndex,
                    failedCommandDisplay,
                    serviceName);

                var rollbackResult = await ExecuteProcessAsync(
                    nssmPath,
                    rollbackArgs,
                    TimeSpan.FromSeconds(DefaultControlTimeoutSeconds),
                    CancellationToken.None);

                if (rollbackResult.IsSuccess)
                {
                    _logger.LogInformation("NSSM 安装失败回滚卸载服务 {ServiceName} 成功。", serviceName);
                }
                else
                {
                    _logger.LogWarning(
                        "NSSM 安装失败回滚卸载服务 {ServiceName} 失败（ExitCode={ExitCode}）：{Error}",
                        serviceName,
                        rollbackResult.ExitCode,
                        rollbackResult.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "NSSM 安装失败回滚卸载服务 {ServiceName} 时发生异常。", serviceName);
            }
        }

        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
            => ExecuteNssmCommandAsync(
                BuildStartArgs(serviceName),
                TimeSpan.FromSeconds(Math.Max(DefaultControlTimeoutSeconds, _options.DefaultStopTimeoutSeconds)),
                cancellationToken);

        public Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
            => ExecuteNssmCommandAsync(
                BuildStopArgs(serviceName),
                TimeSpan.FromSeconds(Math.Max(DefaultControlTimeoutSeconds, _options.DefaultStopTimeoutSeconds + 15)),
                cancellationToken);

        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
            => ExecuteNssmCommandAsync(
                BuildRestartArgs(serviceName),
                TimeSpan.FromSeconds(Math.Max(DefaultControlTimeoutSeconds, _options.DefaultStopTimeoutSeconds + 20)),
                cancellationToken);

        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
            => ExecuteNssmCommandAsync(
                BuildRemoveArgs(serviceName),
                TimeSpan.FromSeconds(DefaultControlTimeoutSeconds),
                cancellationToken);

        public async Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            var args = BuildStatusArgs(serviceName);
            var resolution = ResolveNssmPath(_options.NssmPath, AppContext.BaseDirectory);
            if (string.IsNullOrWhiteSpace(resolution.ResolvedPath))
            {
                return new NssmStatusResult
                {
                    Status = ServiceStatusEnum.Error,
                    ExitCode = -1,
                    Message = "未找到 nssm.exe，无法查询服务状态。"
                };
            }

            var result = await ExecuteProcessAsync(
                resolution.ResolvedPath,
                args,
                TimeSpan.FromSeconds(10),
                cancellationToken);

            return ParseStatusOutput(result.ExitCode, result.StandardOutput, result.StandardError);
        }

        private string RequireNssmPath()
        {
            var resolution = ResolveNssmPath(_options.NssmPath, AppContext.BaseDirectory);
            if (string.IsNullOrWhiteSpace(resolution.ResolvedPath))
            {
                throw new UserFriendlyException(
                    "未找到 nssm.exe，请检查 ServiceKeeper:NssmPath 配置或将 nssm.exe 放置于程序目录 tools/ 或 nssm/ 下。");
            }

            return resolution.ResolvedPath;
        }

        private Task<NssmCommandResult> ExecuteNssmCommandAsync(
            IReadOnlyList<string> args,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            var nssmPath = RequireNssmPath();
            return ExecuteProcessAsync(nssmPath, args, timeout, cancellationToken);
        }

        protected virtual async Task<NssmCommandResult> ExecuteProcessAsync(
            string executablePath,
            IReadOnlyList<string> args,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            var commandDisplay = BuildDisplayCommand(executablePath, args);
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (var arg in args)
            {
                startInfo.ArgumentList.Add(arg);
            }

            using var process = new Process { StartInfo = startInfo };
            Task<byte[]>? stdoutTask = null;
            Task<byte[]>? stderrTask = null;
            try
            {
                if (!process.Start())
                {
                    return new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = -1,
                        CommandDisplay = commandDisplay,
                        ErrorMessage = "无法启动 nssm.exe 进程。"
                    };
                }

                try
                {
                    process.StandardInput.Close();
                }
                catch
                {
                    // 忽略进程已提前退出导致的管道关闭竞态异常
                }

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutCts.CancelAfter(timeout);

                stdoutTask = ReadAllBytesAsync(process.StandardOutput.BaseStream, timeoutCts.Token);
                stderrTask = ReadAllBytesAsync(process.StandardError.BaseStream, timeoutCts.Token);

                try
                {
                    await process.WaitForExitAsync(timeoutCts.Token);
                }
                catch (OperationCanceledException)
                {
                    TryKillProcess(process);
                    await DrainStreamTasksAsync(stdoutTask, stderrTask);

                    if (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }

                    return new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = -1,
                        CommandDisplay = commandDisplay,
                        ErrorMessage = $"执行 NSSM 命令超时（>{timeout.TotalSeconds:0}s）。"
                    };
                }

                byte[] stdoutBytes;
                byte[] stderrBytes;
                try
                {
                    stdoutBytes = await stdoutTask;
                    stderrBytes = await stderrTask;
                }
                catch (OperationCanceledException)
                {
                    TryKillProcess(process);
                    await DrainStreamTasksAsync(stdoutTask, stderrTask);

                    if (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }

                    return new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = -1,
                        CommandDisplay = commandDisplay,
                        ErrorMessage = $"执行 NSSM 命令超时（>{timeout.TotalSeconds:0}s）。"
                    };
                }

                var stdout = SanitizeNssmOutput(DecodeProcessBytes(stdoutBytes));
                var stderr = SanitizeNssmOutput(DecodeProcessBytes(stderrBytes));
                var isSuccess = process.ExitCode == 0;

                return new NssmCommandResult
                {
                    IsSuccess = isSuccess,
                    ExitCode = process.ExitCode,
                    CommandDisplay = commandDisplay,
                    StandardOutput = stdout,
                    StandardError = stderr,
                    ErrorMessage = isSuccess
                        ? string.Empty
                        : (!string.IsNullOrWhiteSpace(stderr)
                            ? stderr
                            : (!string.IsNullOrWhiteSpace(stdout)
                                ? stdout
                                : $"NSSM 命令退出码非 0（ExitCode={process.ExitCode}）。"))
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                TryKillProcess(process);
                await DrainStreamTasksAsync(stdoutTask, stderrTask);
                _logger.LogError(ex, "执行 NSSM 命令异常：{Command}", commandDisplay);
                return new NssmCommandResult
                {
                    IsSuccess = false,
                    ExitCode = -1,
                    CommandDisplay = commandDisplay,
                    ErrorMessage = ex.Message
                };
            }
        }

        private static async Task DrainStreamTasksAsync(Task<byte[]>? stdoutTask, Task<byte[]>? stderrTask)
        {
            var tasks = new List<Task>(2);
            if (stdoutTask != null)
            {
                tasks.Add(stdoutTask);
            }

            if (stderrTask != null)
            {
                tasks.Add(stderrTask);
            }

            if (tasks.Count == 0)
            {
                return;
            }

            try
            {
                await Task.WhenAll(tasks);
            }
            catch
            {
                // 吞掉取消或管道中断引发的异常，杜绝未观察任务异常
            }
        }

        private static async Task<byte[]> ReadAllBytesAsync(Stream stream, CancellationToken cancellationToken)
        {
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms, cancellationToken);
            return ms.ToArray();
        }

        /// <summary>
        /// 智能解码 NSSM 原始输出字节：兼容 UTF-16LE（NSSM status 常见输出）、UTF-8 及中文 GBK (936)
        /// </summary>
        public static string DecodeProcessBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            // 检测 UTF-16LE BOM 或典型 ASCII 的 UTF-16LE 特征（奇数位大量 0x00）
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            }

            if (LooksLikeUtf16Le(bytes))
            {
                return Encoding.Unicode.GetString(bytes);
            }

            try
            {
                var strictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
                return strictUtf8.GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                try
                {
                    return Encoding.GetEncoding(936).GetString(bytes);
                }
                catch
                {
                    return Encoding.Default.GetString(bytes);
                }
            }
        }

        private static bool LooksLikeUtf16Le(byte[] bytes)
        {
            if (bytes.Length < 4 || bytes.Length % 2 != 0)
            {
                return false;
            }

            var pairs = bytes.Length / 2;
            var zeroHighBytes = 0;
            for (var i = 1; i < bytes.Length; i += 2)
            {
                if (bytes[i] == 0x00)
                {
                    zeroHighBytes++;
                }
            }

            return zeroHighBytes * 10 >= pairs * 3;
        }

        private static string? ExtractVersionLine(string stdout, string stderr)
        {
            var text = !string.IsNullOrWhiteSpace(stdout) ? stdout : stderr;
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var firstLine = text
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()
                ?.Trim();

            return string.IsNullOrWhiteSpace(firstLine) ? null : firstLine;
        }

        private static string BuildDisplayCommand(string executablePath, IReadOnlyList<string> args)
        {
            var formattedArgs = args.Select(a => a.Contains(' ') ? $"\"{a}\"" : a);
            return $"\"{executablePath}\" {string.Join(' ', formattedArgs)}";
        }

        private static void EnsureParentDirectory(string filePath)
        {
            var parent = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(parent))
            {
                Directory.CreateDirectory(parent);
            }
        }

        private static void TryKillProcess(Process process)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch
            {
                // 忽略清理异常
            }
        }
    }
}
