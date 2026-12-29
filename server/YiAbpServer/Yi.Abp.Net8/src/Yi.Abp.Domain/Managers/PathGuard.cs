using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Domain.Managers
{
    public sealed record PathGuardResult(
        string FullPath,
        string ResolvedRoot,
        string RelativePath);

    /// <summary>
    /// 路径沙箱防穿越护栏：将配置浏览、读取、编辑、备份与日志读取操作严格锁定在受信任根目录内，
    /// 并防范符号链接 / NTFS Junction (ReparsePoint)、Windows 保留设备名、段尾点空格与 NTFS ADS 逃逸。
    /// </summary>
    public interface IPathGuard
    {
        /// <summary>
        /// 校验并返回规范化后的工作目录（验证为合法绝对路径且存在）
        /// </summary>
        string ValidateRootDirectory(string workDirectory);

        /// <summary>
        /// 解析并校验工作目录下的目录路径（允许 relativePath 为空表示根目录）
        /// </summary>
        PathGuardResult ResolveDirectoryPath(string workDirectory, string? relativePath = null);

        /// <summary>
        /// 解析并校验工作目录下的文件路径（relativePath 必须非空）
        /// </summary>
        PathGuardResult ResolveFilePath(string workDirectory, string relativePath);

        /// <summary>
        /// 归一化相对路径为统一的 '/' 分隔符格式（不含前导/尾随斜杠）
        /// </summary>
        string NormalizeRelativePath(string? relativePath);

        /// <summary>
        /// 校验并拆分相对路径为安全路径段（拒绝绝对路径、盘符、冒号/ADS、..、控制字符、双引号、段尾点/空格及 Windows 保留设备名）
        /// </summary>
        string[] ValidateRelativeSegments(string rawRelativePath);

        /// <summary>
        /// 判断目标路径是否严格位于根目录之内（带尾随分隔符防前缀绕过，Windows 大小写不敏感）
        /// </summary>
        bool IsPathWithinRoot(string candidatePath, string rootDirectory, bool allowEqual = true);

        /// <summary>
        /// 校验日志文件路径（默认严格锁定在 WorkDirectory 内，仅放行显式配置的 AllowedLogRoots 白名单内路径，
        /// 并逐级校验 ReparsePoint / Junction / 保留设备名 / 段尾点空格 / NTFS ADS）
        /// </summary>
        string ResolveAndGuardLogPath(
            string workDirectory,
            string? configuredLogPath,
            string defaultFileName,
            IEnumerable<string>? allowedLogRoots = null);
    }

    public class PathGuard : IPathGuard, ITransientDependency
    {
        private static readonly char[] InvalidSegmentChars =
            Path.GetInvalidFileNameChars()
                .Where(c => c != '/' && c != '\\')
                .Concat(['"'])
                .Distinct()
                .ToArray();

        private static readonly HashSet<string> WindowsReservedDeviceNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        private readonly IReadOnlyList<string> _configuredAllowedLogRoots;

        internal PathGuard()
            : this((IEnumerable<string>?)null)
        {
        }

        [ActivatorUtilitiesConstructor]
        public PathGuard(IOptions<ServiceKeeperOptions> options)
            : this(options?.Value?.GetAllowedLogRootPaths())
        {
        }

        internal PathGuard(IEnumerable<string>? allowedLogRoots)
        {
            _configuredAllowedLogRoots = NormalizeAllowedRoots(allowedLogRoots);
        }

        public string ValidateRootDirectory(string workDirectory)
        {
            var normalizedRoot = NssmExecutor.ValidateWorkDirectory(workDirectory);
            if (!Directory.Exists(normalizedRoot))
            {
                throw new UserFriendlyException($"服务工作目录不存在：{normalizedRoot}");
            }

            return NormalizeDirectoryPath(normalizedRoot);
        }

        public PathGuardResult ResolveDirectoryPath(string workDirectory, string? relativePath = null)
        {
            return ResolveInternal(workDirectory, relativePath, allowEmpty: true);
        }

        public PathGuardResult ResolveFilePath(string workDirectory, string relativePath)
        {
            return ResolveInternal(workDirectory, relativePath, allowEmpty: false);
        }

        public string NormalizeRelativePath(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            var segments = ParseAndValidateRelativeSegments(relativePath);
            return string.Join('/', segments);
        }

        public string[] ValidateRelativeSegments(string rawRelativePath)
        {
            return ParseAndValidateRelativeSegments(rawRelativePath);
        }

        public bool IsPathWithinRoot(string candidatePath, string rootDirectory, bool allowEqual = true)
        {
            if (string.IsNullOrWhiteSpace(candidatePath) || string.IsNullOrWhiteSpace(rootDirectory))
            {
                return false;
            }

            var normalizedCandidate = NormalizeDirectoryPath(Path.GetFullPath(candidatePath));
            var normalizedRoot = NormalizeDirectoryPath(Path.GetFullPath(rootDirectory));
            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (string.Equals(normalizedCandidate, normalizedRoot, comparison))
            {
                return allowEqual;
            }

            var rootWithSeparator = EnsureTrailingSeparator(normalizedRoot);
            return normalizedCandidate.StartsWith(rootWithSeparator, comparison);
        }

        public string ResolveAndGuardLogPath(
            string workDirectory,
            string? configuredLogPath,
            string defaultFileName,
            IEnumerable<string>? allowedLogRoots = null)
        {
            var normalizedWorkDir = NormalizeDirectoryPath(NssmExecutor.ValidateWorkDirectory(workDirectory));

            if (!string.IsNullOrEmpty(configuredLogPath))
            {
                if (configuredLogPath.Any(char.IsControl))
                {
                    throw new UserFriendlyException("日志路径不能包含控制字符。");
                }
            }

            var validatedConfigured = NssmExecutor.ValidatePathField(
                configuredLogPath,
                "日志路径",
                required: false,
                normalizedWorkDir);

            // 未显式配置或配置为相对路径：严格锁定在 WorkDirectory 内
            if (string.IsNullOrWhiteSpace(validatedConfigured) || !Path.IsPathFullyQualified(validatedConfigured))
            {
                // 若传入了非空白相对路径，使用原始未去尾随空格的值进行段校验，避免尾随空格被 Trim 吞掉
                var relPath = string.IsNullOrWhiteSpace(validatedConfigured)
                    ? $"logs/{defaultFileName}"
                    : configuredLogPath!.TrimStart();

                var segments = ParseAndValidateRelativeSegments(relPath);
                if (segments.Length == 0)
                {
                    throw new UserFriendlyException("日志路径不能为空。");
                }

                var combined = Path.GetFullPath(Path.Combine(normalizedWorkDir, Path.Combine(segments)));
                if (!IsPathWithinRoot(combined, normalizedWorkDir, allowEqual: false))
                {
                    throw new UserFriendlyException("日志路径不允许越出服务工作目录。");
                }

                if (Directory.Exists(normalizedWorkDir))
                {
                    var guarded = ResolveWithinTrustedRoot(normalizedWorkDir, segments, allowEmpty: false);
                    return guarded.FullPath;
                }

                return combined;
            }

            // 显式配置的绝对日志路径：先校验原始路径（拒绝设备命名空间前缀、盘符后 ADS 冒号、.. 穿越段、保留设备名及段尾点/空格）
            var rawAbsolute = configuredLogPath!.TrimStart();
            ValidateAbsoluteLogPathRaw(rawAbsolute);

            var fullLogPath = Path.GetFullPath(validatedConfigured);

            // 1. 优先检查是否落在 WorkDirectory 内
            if (IsPathWithinRoot(fullLogPath, normalizedWorkDir, allowEqual: false))
            {
                var relToWorkDir = Path.GetRelativePath(normalizedWorkDir, fullLogPath);
                var segments = ParseAndValidateRelativeSegments(relToWorkDir);

                if (Directory.Exists(normalizedWorkDir))
                {
                    var guarded = ResolveWithinTrustedRoot(normalizedWorkDir, segments, allowEmpty: false);
                    return guarded.FullPath;
                }

                return fullLogPath;
            }

            // 2. WorkDirectory 之外的绝对路径：仅允许落入显式配置的 AllowedLogRoots 白名单根目录
            var effectiveAllowedRoots = allowedLogRoots != null
                ? NormalizeAllowedRoots(allowedLogRoots)
                : _configuredAllowedLogRoots;

            var matchedAllowedRoot = FindMostSpecificMatchingRoot(fullLogPath, effectiveAllowedRoots);
            if (string.IsNullOrWhiteSpace(matchedAllowedRoot))
            {
                throw new UserFriendlyException(
                    "安全拦截：日志路径位于服务工作目录之外，且未命中 ServiceKeeper:AllowedLogRoots 白名单，已拒绝访问。");
            }

            var relToAllowedRoot = Path.GetRelativePath(matchedAllowedRoot, fullLogPath);
            var allowedSegments = ParseAndValidateRelativeSegments(relToAllowedRoot);
            if (allowedSegments.Length == 0)
            {
                throw new UserFriendlyException("日志路径不能指向允许根目录本身。");
            }

            if (Directory.Exists(matchedAllowedRoot))
            {
                var guarded = ResolveWithinTrustedRoot(matchedAllowedRoot, allowedSegments, allowEmpty: false);
                return guarded.FullPath;
            }

            return fullLogPath;
        }

        private PathGuardResult ResolveInternal(string workDirectory, string? relativePath, bool allowEmpty)
        {
            var normalizedRoot = ValidateRootDirectory(workDirectory);

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                if (!allowEmpty)
                {
                    throw new UserFriendlyException("目标相对路径不能为空。");
                }

                var resolvedRoot = ResolveCanonicalDirectory(normalizedRoot);
                return new PathGuardResult(normalizedRoot, resolvedRoot, string.Empty);
            }

            var segments = ParseAndValidateRelativeSegments(relativePath);
            if (segments.Length == 0)
            {
                if (!allowEmpty)
                {
                    throw new UserFriendlyException("目标相对路径不能为空。");
                }

                var resolvedRoot = ResolveCanonicalDirectory(normalizedRoot);
                return new PathGuardResult(normalizedRoot, resolvedRoot, string.Empty);
            }

            return ResolveWithinTrustedRoot(normalizedRoot, segments, allowEmpty);
        }

        private PathGuardResult ResolveWithinTrustedRoot(string normalizedTrustedRoot, string[] segments, bool allowEmpty)
        {
            var resolvedRoot = ResolveCanonicalDirectory(normalizedTrustedRoot);

            if (segments.Length == 0)
            {
                if (!allowEmpty)
                {
                    throw new UserFriendlyException("目标相对路径不能为空。");
                }

                return new PathGuardResult(normalizedTrustedRoot, resolvedRoot, string.Empty);
            }

            var combinedRelative = Path.Combine(segments);
            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(Path.Combine(normalizedTrustedRoot, combinedRelative));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw new UserFriendlyException($"目标路径格式不合法：{ex.Message}");
            }

            if (!IsPathWithinRoot(fullPath, normalizedTrustedRoot, allowEqual: allowEmpty))
            {
                throw new UserFriendlyException("非法路径：不允许访问受信任根目录之外的文件或目录。");
            }

            // 逐级校验受信任根目录内所有祖先目录及目标文件/目录，防止符号链接或 Junction 逃逸
            EnsureSegmentsDoNotEscapeViaReparsePoints(normalizedTrustedRoot, resolvedRoot, segments);

            var normalizedRel = string.Join('/', segments);
            return new PathGuardResult(fullPath, resolvedRoot, normalizedRel);
        }

        private static string[] ParseAndValidateRelativeSegments(string rawRelativePath)
        {
            if (rawRelativePath.Any(char.IsControl))
            {
                throw new UserFriendlyException("路径不能包含控制字符。");
            }

            if (rawRelativePath.Contains('"'))
            {
                throw new UserFriendlyException("路径不能包含双引号(\")。");
            }

            if (rawRelativePath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                throw new UserFriendlyException("路径包含非法字符。");
            }

            if (string.IsNullOrWhiteSpace(rawRelativePath))
            {
                return Array.Empty<string>();
            }

            var trimStart = rawRelativePath.TrimStart();

            // 拒绝绝对路径、UNC 路径、驱动器相对路径（如 C:appsettings.json）及 NTFS ADS 流（:）
            if (Path.IsPathRooted(trimStart) || trimStart.StartsWith('/') || trimStart.StartsWith('\\'))
            {
                throw new UserFriendlyException("仅允许传入相对于工作目录的相对路径，禁止绝对路径或根路径。");
            }

            if (rawRelativePath.Contains(':'))
            {
                throw new UserFriendlyException("路径不允许包含盘符或冒号(:)。");
            }

            var rawSegments = rawRelativePath.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
            var cleanSegments = new List<string>(rawSegments.Length);

            foreach (var rawSeg in rawSegments)
            {
                if (rawSeg == "..")
                {
                    throw new UserFriendlyException("检测到非法路径穿越段(..)，已拒绝访问。");
                }

                if (rawSeg == ".")
                {
                    continue;
                }

                ValidatePathSegment(rawSeg);
                cleanSegments.Add(rawSeg);
            }

            return cleanSegments.ToArray();
        }

        private static void ValidateAbsoluteLogPathRaw(string rawAbsolutePath)
        {
            if (rawAbsolutePath.Any(char.IsControl))
            {
                throw new UserFriendlyException("日志路径不能包含控制字符。");
            }

            if (rawAbsolutePath.Contains('"'))
            {
                throw new UserFriendlyException("日志路径不能包含双引号(\")。");
            }

            // 拒绝设备命名空间前缀（如 \\?\ 或 \\.\）
            if (rawAbsolutePath.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                rawAbsolutePath.StartsWith(@"\\.\", StringComparison.Ordinal) ||
                rawAbsolutePath.StartsWith(@"//?/", StringComparison.Ordinal) ||
                rawAbsolutePath.StartsWith(@"//./", StringComparison.Ordinal))
            {
                throw new UserFriendlyException("安全拦截：日志路径不允许使用设备命名空间前缀。");
            }

            var root = Path.GetPathRoot(rawAbsolutePath);
            if (string.IsNullOrEmpty(root))
            {
                throw new UserFriendlyException("日志路径格式不合法。");
            }

            // 严禁盘符后（或非盘符路径任意位置）出现 ':'，拦截 NTFS ADS 备用数据流
            var isDrivePrefix = rawAbsolutePath.Length >= 2 &&
                                char.IsLetter(rawAbsolutePath[0]) &&
                                rawAbsolutePath[1] == ':';
            var colonCheckStart = isDrivePrefix ? 2 : 0;
            if (rawAbsolutePath.IndexOf(':', colonCheckStart) >= 0)
            {
                throw new UserFriendlyException("安全拦截：日志路径在盘符后包含冒号(:)，疑似 NTFS 备用数据流(ADS)，已拒绝访问。");
            }

            var remainder = rawAbsolutePath[root.Length..];
            var rawSegments = remainder.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
            foreach (var rawSeg in rawSegments)
            {
                if (rawSeg == "..")
                {
                    throw new UserFriendlyException("日志路径不允许包含路径穿越段(..)。");
                }

                if (rawSeg == ".")
                {
                    continue;
                }

                ValidatePathSegment(rawSeg);
            }
        }

        private static void ValidatePathSegment(string rawSegment)
        {
            if (rawSegment.Any(char.IsControl))
            {
                throw new UserFriendlyException($"路径段 \"{rawSegment}\" 不能包含控制字符。");
            }

            if (rawSegment.Contains(':'))
            {
                throw new UserFriendlyException($"路径段 \"{rawSegment}\" 不允许包含冒号(:)。");
            }

            if (rawSegment.EndsWith('.') || rawSegment.EndsWith(' '))
            {
                throw new UserFriendlyException($"路径段 \"{rawSegment}\" 不能以点(.)或空格结尾。");
            }

            if (rawSegment.IndexOfAny(InvalidSegmentChars) >= 0)
            {
                throw new UserFriendlyException($"路径段 \"{rawSegment}\" 包含非法文件名字符。");
            }

            // 校验 Windows 保留设备名（去掉首个 '.' 之前的主名，忽略尾随空格，大小写不敏感）
            var dotIndex = rawSegment.IndexOf('.');
            var baseName = (dotIndex >= 0 ? rawSegment[..dotIndex] : rawSegment).TrimEnd(' ');
            if (WindowsReservedDeviceNames.Contains(baseName))
            {
                throw new UserFriendlyException($"路径段 \"{rawSegment}\" 为 Windows 保留设备名，已拒绝访问。");
            }
        }

        private void EnsureSegmentsDoNotEscapeViaReparsePoints(
            string normalizedRoot,
            string resolvedRoot,
            string[] segments)
        {
            var currentLogical = normalizedRoot;
            var currentReal = resolvedRoot;

            foreach (var segment in segments)
            {
                currentLogical = Path.GetFullPath(Path.Combine(currentLogical, segment));
                if (!IsPathWithinRoot(currentLogical, normalizedRoot, allowEqual: false))
                {
                    throw new UserFriendlyException("非法路径：目标路径越出受信任根目录边界。");
                }

                var nextRealCandidate = Path.GetFullPath(Path.Combine(currentReal, segment));
                if (!IsPathWithinRoot(nextRealCandidate, resolvedRoot, allowEqual: false))
                {
                    throw new UserFriendlyException("非法路径：目标真实路径越出受信任根目录边界。");
                }

                if (TryGetFileAttributes(nextRealCandidate, out var attrs))
                {
                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        var resolvedTarget = ResolveReparsePointTarget(nextRealCandidate, attrs);
                        if (!IsPathWithinRoot(resolvedTarget, resolvedRoot, allowEqual: true))
                        {
                            throw new UserFriendlyException(
                                "安全拦截：检测到符号链接或目录联接指向受信任根目录之外，已拒绝访问。");
                        }

                        currentReal = resolvedTarget;
                        continue;
                    }
                }

                currentReal = nextRealCandidate;
            }
        }

        private string? FindMostSpecificMatchingRoot(string candidatePath, IReadOnlyList<string> allowedRoots)
        {
            string? bestMatch = null;
            foreach (var root in allowedRoots)
            {
                if (IsPathWithinRoot(candidatePath, root, allowEqual: false))
                {
                    if (bestMatch == null || root.Length > bestMatch.Length)
                    {
                        bestMatch = root;
                    }
                }
            }

            return bestMatch;
        }

        private static IReadOnlyList<string> NormalizeAllowedRoots(IEnumerable<string>? allowedLogRoots)
        {
            if (allowedLogRoots == null)
            {
                return Array.Empty<string>();
            }

            var comparer = OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal;

            var normalized = new List<string>();
            foreach (var raw in allowedLogRoots)
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                var trimmed = raw.Trim();
                if (Path.IsPathRooted(trimmed) && !Path.IsPathFullyQualified(trimmed))
                {
                    continue;
                }

                try
                {
                    var full = Path.IsPathFullyQualified(trimmed)
                        ? Path.GetFullPath(trimmed)
                        : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, trimmed));
                    normalized.Add(NormalizeDirectoryPath(full));
                }
                catch
                {
                    // 忽略非法白名单配置项
                }
            }

            return normalized.Distinct(comparer).ToList();
        }

        private static string ResolveCanonicalDirectory(string directoryPath)
        {
            var fullDir = NormalizeDirectoryPath(Path.GetFullPath(directoryPath));
            if (TryGetFileAttributes(fullDir, out var attrs) && (attrs & FileAttributes.ReparsePoint) != 0)
            {
                return NormalizeDirectoryPath(ResolveReparsePointTarget(fullDir, attrs));
            }

            // 沿祖先链向上解析（防止 Temp 等父目录自身是 symlink/junction 导致与 ResolveLinkTarget 结果不一致）
            var root = Path.GetPathRoot(fullDir);
            if (string.IsNullOrEmpty(root))
            {
                return fullDir;
            }

            var relativeFromDrive = Path.GetRelativePath(root, fullDir);
            if (relativeFromDrive == ".")
            {
                return fullDir;
            }

            var current = root;
            foreach (var seg in relativeFromDrive.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries))
            {
                var next = Path.Combine(current, seg);
                if (TryGetFileAttributes(next, out var segAttrs) && (segAttrs & FileAttributes.ReparsePoint) != 0)
                {
                    current = ResolveReparsePointTarget(next, segAttrs);
                }
                else
                {
                    current = next;
                }
            }

            return NormalizeDirectoryPath(Path.GetFullPath(current));
        }

        private static string ResolveReparsePointTarget(string path, FileAttributes attrs)
        {
            try
            {
                FileSystemInfo info = (attrs & FileAttributes.Directory) != 0
                    ? new DirectoryInfo(path)
                    : new FileInfo(path);

                var target = info.ResolveLinkTarget(returnFinalTarget: true);
                if (target == null || string.IsNullOrWhiteSpace(target.FullName))
                {
                    throw new UserFriendlyException("安全拦截：无法解析符号链接或目录联接的真实目标，已拒绝访问。");
                }

                return Path.GetFullPath(target.FullName);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"安全拦截：解析符号链接或目录联接失败，已拒绝访问（{ex.Message}）。");
            }
        }

        private static bool TryGetFileAttributes(string path, out FileAttributes attributes)
        {
            try
            {
                attributes = File.GetAttributes(path);
                return true;
            }
            catch (FileNotFoundException)
            {
                attributes = default;
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                attributes = default;
                return false;
            }
            catch (IOException)
            {
                attributes = default;
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                throw new UserFriendlyException($"无权访问目标路径：{path}");
            }
        }

        private static string NormalizeDirectoryPath(string path)
        {
            return Path.TrimEndingDirectorySeparator(path);
        }

        private static string EnsureTrailingSeparator(string normalizedDirectory)
        {
            if (normalizedDirectory.EndsWith(Path.DirectorySeparatorChar) ||
                normalizedDirectory.EndsWith(Path.AltDirectorySeparatorChar))
            {
                return normalizedDirectory;
            }

            return normalizedDirectory + Path.DirectorySeparatorChar;
        }
    }
}
