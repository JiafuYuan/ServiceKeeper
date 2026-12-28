using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    public sealed record PathGuardResult(
        string FullPath,
        string ResolvedRoot,
        string RelativePath);

    /// <summary>
    /// 路径沙箱防穿越护栏：将配置浏览、读取、编辑、备份操作严格锁定在目标服务 WorkDirectory 内，
    /// 并防范符号链接 / NTFS Junction (ReparsePoint) 逃逸。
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
        /// 判断目标路径是否严格位于根目录之内（带尾随分隔符防前缀绕过，Windows 大小写不敏感）
        /// </summary>
        bool IsPathWithinRoot(string candidatePath, string rootDirectory, bool allowEqual = true);

        /// <summary>
        /// 校验日志文件路径（防范非法路径字符、路径穿越与符号链接逃逸）
        /// </summary>
        string ResolveAndGuardLogPath(string workDirectory, string? configuredLogPath, string defaultFileName);
    }

    public class PathGuard : IPathGuard, ITransientDependency
    {
        private static readonly char[] InvalidSegmentChars =
            Path.GetInvalidFileNameChars()
                .Where(c => c != '/' && c != '\\')
                .Concat(['"'])
                .Distinct()
                .ToArray();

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

        public string ResolveAndGuardLogPath(string workDirectory, string? configuredLogPath, string defaultFileName)
        {
            var normalizedWorkDir = NormalizeDirectoryPath(NssmExecutor.ValidateWorkDirectory(workDirectory));
            var validatedConfigured = NssmExecutor.ValidatePathField(
                configuredLogPath,
                "日志路径",
                required: false,
                normalizedWorkDir);

            // 未显式配置或配置为相对路径：严格锁定在 WorkDirectory 内
            if (string.IsNullOrWhiteSpace(validatedConfigured) || !Path.IsPathFullyQualified(validatedConfigured))
            {
                var relPath = string.IsNullOrWhiteSpace(validatedConfigured)
                    ? $"logs/{defaultFileName}"
                    : validatedConfigured;

                // 即使工作目录尚不存在，也先校验相对路径不含穿越与非法字符
                var segments = ParseAndValidateRelativeSegments(relPath);
                var combined = Path.GetFullPath(Path.Combine(normalizedWorkDir, Path.Combine(segments)));
                if (!IsPathWithinRoot(combined, normalizedWorkDir, allowEqual: false))
                {
                    throw new UserFriendlyException("日志路径不允许越出服务工作目录。");
                }

                if (Directory.Exists(normalizedWorkDir))
                {
                    var guarded = ResolveInternal(normalizedWorkDir, string.Join('/', segments), allowEmpty: false);
                    return guarded.FullPath;
                }

                return combined;
            }

            // 显式配置的绝对日志路径：拒绝 .. 穿越段，并防范符号链接/联接逃逸
            RejectTraversalSegmentsInAbsolutePath(validatedConfigured, "日志路径");
            var fullLogPath = Path.GetFullPath(validatedConfigured);

            // 若日志路径位于工作目录内，走严格 WorkDirectory 符号链接护栏
            if (Directory.Exists(normalizedWorkDir) && IsPathWithinRoot(fullLogPath, normalizedWorkDir, allowEqual: false))
            {
                var relToWorkDir = Path.GetRelativePath(normalizedWorkDir, fullLogPath);
                var guarded = ResolveInternal(normalizedWorkDir, relToWorkDir, allowEmpty: false);
                return guarded.FullPath;
            }

            // 若日志路径位于独立日志目录：校验其父目录与目标文件本身不通过符号链接/联接逃逸出父目录
            var parentDir = Path.GetDirectoryName(fullLogPath);
            if (!string.IsNullOrWhiteSpace(parentDir) && Directory.Exists(parentDir))
            {
                var resolvedParent = ResolveCanonicalDirectory(parentDir);
                EnsurePathChainWithinBoundary(fullLogPath, parentDir, resolvedParent);
            }

            return fullLogPath;
        }

        private PathGuardResult ResolveInternal(string workDirectory, string? relativePath, bool allowEmpty)
        {
            var normalizedRoot = ValidateRootDirectory(workDirectory);
            var resolvedRoot = ResolveCanonicalDirectory(normalizedRoot);

            if (string.IsNullOrEmpty(relativePath) || string.IsNullOrWhiteSpace(relativePath))
            {
                if (!allowEmpty)
                {
                    throw new UserFriendlyException("目标相对路径不能为空。");
                }

                return new PathGuardResult(normalizedRoot, resolvedRoot, string.Empty);
            }

            var segments = ParseAndValidateRelativeSegments(relativePath);
            if (segments.Length == 0)
            {
                if (!allowEmpty)
                {
                    throw new UserFriendlyException("目标相对路径不能为空。");
                }

                return new PathGuardResult(normalizedRoot, resolvedRoot, string.Empty);
            }

            var combinedRelative = Path.Combine(segments);
            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(Path.Combine(normalizedRoot, combinedRelative));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                throw new UserFriendlyException($"目标路径格式不合法：{ex.Message}");
            }

            if (!IsPathWithinRoot(fullPath, normalizedRoot, allowEqual: allowEmpty))
            {
                throw new UserFriendlyException("非法路径：不允许访问工作目录之外的文件或目录。");
            }

            // 逐级校验 WorkDirectory 内所有祖先目录及目标文件/目录，防止符号链接或 Junction 逃逸
            EnsureSegmentsDoNotEscapeViaReparsePoints(normalizedRoot, resolvedRoot, segments);

            var normalizedRel = string.Join('/', segments);
            return new PathGuardResult(fullPath, resolvedRoot, normalizedRel);
        }

        private string[] ParseAndValidateRelativeSegments(string rawRelativePath)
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

            var trimmed = rawRelativePath.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return Array.Empty<string>();
            }

            // 拒绝绝对路径、UNC 路径、驱动器相对路径（如 C:appsettings.json）及 NTFS ADS 流（:）
            if (Path.IsPathRooted(trimmed) || trimmed.StartsWith('/') || trimmed.StartsWith('\\'))
            {
                throw new UserFriendlyException("仅允许传入相对于工作目录的相对路径，禁止绝对路径或根路径。");
            }

            if (trimmed.Contains(':'))
            {
                throw new UserFriendlyException("路径不允许包含盘符或冒号(:)。");
            }

            var rawSegments = trimmed.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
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

                if (rawSeg.IndexOfAny(InvalidSegmentChars) >= 0)
                {
                    throw new UserFriendlyException($"路径段 \"{rawSeg}\" 包含非法文件名字符。");
                }

                cleanSegments.Add(rawSeg);
            }

            return cleanSegments.ToArray();
        }

        private void EnsureSegmentsDoNotEscapeViaReparsePoints(
            string normalizedRoot,
            string resolvedRoot,
            string[] segments)
        {
            // 先检查 WorkDirectory 本身是否为指向其他位置的重解析点，并以其解析结果为最终边界
            var currentLogical = normalizedRoot;
            var currentReal = resolvedRoot;

            foreach (var segment in segments)
            {
                currentLogical = Path.GetFullPath(Path.Combine(currentLogical, segment));
                if (!IsPathWithinRoot(currentLogical, normalizedRoot, allowEqual: false))
                {
                    throw new UserFriendlyException("非法路径：目标路径越出服务工作目录边界。");
                }

                var nextRealCandidate = Path.GetFullPath(Path.Combine(currentReal, segment));
                if (!IsPathWithinRoot(nextRealCandidate, resolvedRoot, allowEqual: false))
                {
                    throw new UserFriendlyException("非法路径：目标真实路径越出服务工作目录边界。");
                }

                if (TryGetFileAttributes(nextRealCandidate, out var attrs))
                {
                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        var resolvedTarget = ResolveReparsePointTarget(nextRealCandidate, attrs);
                        if (!IsPathWithinRoot(resolvedTarget, resolvedRoot, allowEqual: true))
                        {
                            throw new UserFriendlyException(
                                "安全拦截：检测到符号链接或目录联接指向工作目录之外，已拒绝访问。");
                        }

                        currentReal = resolvedTarget;
                        continue;
                    }
                }

                currentReal = nextRealCandidate;
            }
        }

        private void EnsurePathChainWithinBoundary(string fullPath, string boundaryRoot, string resolvedBoundary)
        {
            if (TryGetFileAttributes(fullPath, out var attrs) && (attrs & FileAttributes.ReparsePoint) != 0)
            {
                var resolvedTarget = ResolveReparsePointTarget(fullPath, attrs);
                if (!IsPathWithinRoot(resolvedTarget, resolvedBoundary, allowEqual: true))
                {
                    throw new UserFriendlyException(
                        "安全拦截：日志文件为指向外部位置的符号链接，已拒绝访问。");
                }
            }

            if (!IsPathWithinRoot(fullPath, boundaryRoot, allowEqual: false))
            {
                throw new UserFriendlyException("日志路径非法越界。");
            }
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

        private static void RejectTraversalSegmentsInAbsolutePath(string path, string fieldName)
        {
            var segments = path.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
            if (segments.Any(seg => seg == ".."))
            {
                throw new UserFriendlyException($"{fieldName} 不允许包含路径穿越段(..)。");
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
