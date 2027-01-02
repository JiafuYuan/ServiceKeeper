using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    public class StartupProgramCandidate
    {
        public string Kind { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string RelativePath { get; set; } = string.Empty;

        public string ExecutablePath { get; set; } = string.Empty;

        public string Arguments { get; set; } = string.Empty;

        public bool IsRecommended { get; set; }

        public string Reason { get; set; } = string.Empty;
    }

    public class StartupProgramDetectionResult
    {
        public string WorkDirectory { get; set; } = string.Empty;

        public bool DirectoryExists { get; set; }

        public bool IsTruncated { get; set; }

        public int ScannedFileCount { get; set; }

        public List<StartupProgramCandidate> Candidates { get; set; } = new();
    }

    /// <summary>
    /// 启动程序自动识别领域服务：
    /// 识别工作目录或 ZIP 条目列表中的 .NET AppHost (.exe)、.NET Framework-Dependent (.dll) 及普通可执行程序 (.exe)。
    /// </summary>
    public interface IStartupProgramDetector
    {
        StartupProgramDetectionResult DetectInDirectory(string workDirectory);

        List<StartupProgramCandidate> DetectInEntries(IEnumerable<string> normalizedRelativePaths);
    }

    public class StartupProgramDetector : IStartupProgramDetector, ITransientDependency
    {
        public const string KindDotNetAppHost = "DotNetAppHost";
        public const string KindDotNetDll = "DotNetDll";
        public const string KindNativeExe = "NativeExe";

        public const int MaxScanDepth = 2;
        public const int MaxScannedFiles = 2000;

        private const string RuntimeConfigSuffix = ".runtimeconfig.json";

        private static readonly HashSet<string> ExcludedExactExeNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "createdump.exe",
            "nssm.exe"
        };

        public StartupProgramDetector()
        {
        }

        public StartupProgramDetectionResult DetectInDirectory(string workDirectory)
        {
            var trimmed = (workDirectory ?? string.Empty).Trim();
            RejectDeviceNamespacePrefix(trimmed, "工作目录");

            var fullWorkDir = NssmExecutor.ValidateWorkDirectory(trimmed);

            if (!Directory.Exists(fullWorkDir))
            {
                return new StartupProgramDetectionResult
                {
                    WorkDirectory = fullWorkDir,
                    DirectoryExists = false,
                    IsTruncated = false,
                    ScannedFileCount = 0,
                    Candidates = new List<StartupProgramCandidate>()
                };
            }

            if (FileSystemCleanupHelper.IsReparsePoint(fullWorkDir))
            {
                throw new UserFriendlyException("安全拦截：目标工作目录为符号链接或目录联接，已拒绝扫描。");
            }

            var collectedPaths = new List<string>();
            var isTruncated = false;

            // 显式广度优先迭代遍历（深度 0..2，最多扫描 2,000 个文件，严格跳过 NTFS ReparsePoint/Junction）
            var queue = new Queue<(string FullDir, string RelPrefix, int Depth)>();
            queue.Enqueue((fullWorkDir, string.Empty, 0));

            while (queue.Count > 0 && !isTruncated)
            {
                var (currentDir, relPrefix, depth) = queue.Dequeue();

                IEnumerable<FileSystemInfo> entries;
                try
                {
                    entries = new DirectoryInfo(currentDir).EnumerateFileSystemInfos();
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException or DirectoryNotFoundException or IOException)
                {
                    continue;
                }

                foreach (var entry in entries)
                {
                    FileAttributes attrs;
                    try
                    {
                        attrs = entry.Attributes;
                    }
                    catch
                    {
                        continue;
                    }

                    // 严格跳过 NTFS ReparsePoint / Junction / 符号链接
                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    var relPath = string.IsNullOrEmpty(relPrefix)
                        ? entry.Name
                        : $"{relPrefix}/{entry.Name}";

                    if (entry is DirectoryInfo subDir)
                    {
                        if (depth < MaxScanDepth)
                        {
                            queue.Enqueue((subDir.FullName, relPath, depth + 1));
                        }
                    }
                    else if (entry is FileInfo)
                    {
                        if (collectedPaths.Count >= MaxScannedFiles)
                        {
                            isTruncated = true;
                            break;
                        }

                        collectedPaths.Add(relPath);
                    }
                }
            }

            var candidates = DetectInEntries(collectedPaths);

            return new StartupProgramDetectionResult
            {
                WorkDirectory = fullWorkDir,
                DirectoryExists = true,
                IsTruncated = isTruncated,
                ScannedFileCount = collectedPaths.Count,
                Candidates = candidates
            };
        }

        public List<StartupProgramCandidate> DetectInEntries(IEnumerable<string> normalizedRelativePaths)
        {
            if (normalizedRelativePaths == null)
            {
                return new List<StartupProgramCandidate>();
            }

            // 按父目录分组（大小写不敏感），每个目录内记录 fileName -> normalizedRelPath
            var dirs = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var rawPath in normalizedRelativePaths)
            {
                if (string.IsNullOrWhiteSpace(rawPath))
                {
                    continue;
                }

                var normalized = rawPath.Trim().Replace('\\', '/').Trim('/');
                if (string.IsNullOrEmpty(normalized))
                {
                    continue;
                }

                var lastSlash = normalized.LastIndexOf('/');
                var parentDir = lastSlash >= 0 ? normalized[..lastSlash] : string.Empty;
                var fileName = lastSlash >= 0 ? normalized[(lastSlash + 1)..] : normalized;
                if (string.IsNullOrEmpty(fileName))
                {
                    continue;
                }

                if (!dirs.TryGetValue(parentDir, out var filesInDir))
                {
                    filesInDir = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    dirs[parentDir] = filesInDir;
                }

                filesInDir.TryAdd(fileName, normalized);
            }

            var scored = new List<ScoredCandidate>();

            foreach (var (_, filesInDir) in dirs)
            {
                var appHostStems = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // 规则 1：.NET AppHost (.exe) —— 同目录同时存在 <Name>.exe + <Name>.dll + <Name>.runtimeconfig.json
                foreach (var (fileName, relPath) in filesInDir)
                {
                    if (!fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || fileName.Length <= 4)
                    {
                        continue;
                    }

                    var stem = fileName[..^4];
                    if (filesInDir.ContainsKey($"{stem}.dll") &&
                        filesInDir.ContainsKey($"{stem}{RuntimeConfigSuffix}"))
                    {
                        appHostStems.Add(stem);
                        scored.Add(new ScoredCandidate(
                            Priority: 1,
                            Depth: CountPathDepth(relPath),
                            Candidate: new StartupProgramCandidate
                            {
                                Kind = KindDotNetAppHost,
                                DisplayName = $"{fileName} (.NET AppHost)",
                                RelativePath = relPath,
                                ExecutablePath = relPath,
                                Arguments = string.Empty,
                                Reason = "检测到同目录 .exe + .dll + .runtimeconfig.json（.NET AppHost 主程序）"
                            }));
                    }
                }

                // 规则 2：.NET Framework-Dependent (.dll) —— 同目录存在 <Name>.runtimeconfig.json + <Name>.dll 但无同名 .exe
                foreach (var (fileName, _) in filesInDir)
                {
                    if (!fileName.EndsWith(RuntimeConfigSuffix, StringComparison.OrdinalIgnoreCase) ||
                        fileName.Length <= RuntimeConfigSuffix.Length)
                    {
                        continue;
                    }

                    var stem = fileName[..^RuntimeConfigSuffix.Length];
                    if (appHostStems.Contains(stem) || filesInDir.ContainsKey($"{stem}.exe"))
                    {
                        continue;
                    }

                    if (filesInDir.TryGetValue($"{stem}.dll", out var dllRelPath))
                    {
                        var dllFileName = Path.GetFileName(dllRelPath);
                        scored.Add(new ScoredCandidate(
                            Priority: 2,
                            Depth: CountPathDepth(dllRelPath),
                            Candidate: new StartupProgramCandidate
                            {
                                Kind = KindDotNetDll,
                                DisplayName = $"{dllFileName} (.NET 依赖框架运行)",
                                RelativePath = dllRelPath,
                                ExecutablePath = "dotnet.exe",
                                Arguments = FormatDllArgument(dllRelPath),
                                Reason = "检测到 .dll + .runtimeconfig.json 且无同名 .exe，推荐使用 dotnet.exe 启动"
                            }));
                    }
                }

                // 规则 3：普通 .exe（排除非主程序干扰项）
                foreach (var (fileName, relPath) in filesInDir)
                {
                    if (!fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || fileName.Length <= 4)
                    {
                        continue;
                    }

                    var stem = fileName[..^4];
                    if (appHostStems.Contains(stem))
                    {
                        continue;
                    }

                    if (IsExcludedNoiseExe(fileName))
                    {
                        continue;
                    }

                    scored.Add(new ScoredCandidate(
                        Priority: 3,
                        Depth: CountPathDepth(relPath),
                        Candidate: new StartupProgramCandidate
                        {
                            Kind = KindNativeExe,
                            DisplayName = $"{fileName} (可执行程序)",
                            RelativePath = relPath,
                            ExecutablePath = relPath,
                            Arguments = string.Empty,
                            Reason = "检测到可执行程序 (.exe)"
                        }));
                }
            }

            var ordered = scored
                .OrderBy(x => x.Priority)
                .ThenBy(x => x.Depth)
                .ThenBy(x => x.Candidate.RelativePath, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Candidate.RelativePath, StringComparer.Ordinal)
                .Select(x => x.Candidate)
                .ToList();

            if (ordered.Count > 0)
            {
                ordered[0].IsRecommended = true;
            }

            return ordered;
        }

        public static void RejectDeviceNamespacePrefix(string rawPath, string fieldName)
        {
            if (rawPath.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                rawPath.StartsWith(@"\\.\", StringComparison.Ordinal) ||
                rawPath.StartsWith(@"//?/", StringComparison.Ordinal) ||
                rawPath.StartsWith(@"//./", StringComparison.Ordinal))
            {
                throw new UserFriendlyException($"安全拦截：{fieldName}不允许使用设备命名空间前缀。");
            }
        }

        private static bool IsExcludedNoiseExe(string fileName)
        {
            if (ExcludedExactExeNames.Contains(fileName))
            {
                return true;
            }

            if (fileName.StartsWith("uninstall", StringComparison.OrdinalIgnoreCase) ||
                fileName.StartsWith("unins", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        private static int CountPathDepth(string normalizedRelPath)
        {
            var depth = 0;
            foreach (var ch in normalizedRelPath)
            {
                if (ch == '/')
                {
                    depth++;
                }
            }

            return depth;
        }

        private static string FormatDllArgument(string dllRelPath)
        {
            return dllRelPath.Any(char.IsWhiteSpace)
                ? $"\"{dllRelPath}\""
                : dllRelPath;
        }

        private sealed record ScoredCandidate(int Priority, int Depth, StartupProgramCandidate Candidate);
    }
}
