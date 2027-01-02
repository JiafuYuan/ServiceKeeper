using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 升级包预检结果
    /// </summary>
    public class PackageValidationResult
    {
        public string FileName { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public int EntryCount { get; set; }

        public int FileEntryCount { get; set; }

        public long DeclaredExtractedBytes { get; set; }

        public long ActualExtractedBytes { get; set; }

        public List<string> TopLevelEntries { get; set; } = new();

        public bool SuggestedStripTopLevel { get; set; }

        public bool StripTopLevelApplied { get; set; }

        public List<string> FileRelativePaths { get; set; } = new();
    }

    /// <summary>
    /// 升级包校验与受控解压结果
    /// </summary>
    public class PackageExtractResult : PackageValidationResult
    {
        public string StagingDirectory { get; set; } = string.Empty;

        public List<string> ExtractedFileRelativePaths { get; set; } = new();
    }

    /// <summary>
    /// 升级包安全校验与受控解压器抽象
    /// </summary>
    public interface IPackageValidator
    {
        Task<PackageValidationResult> ValidateAsync(
            string zipFilePath,
            bool stripTopLevelDirectory = false,
            CancellationToken cancellationToken = default);

        Task<PackageExtractResult> ValidateAndExtractAsync(
            string zipFilePath,
            string stagingDirectory,
            bool stripTopLevelDirectory = false,
            CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// ZIP 升级包安全校验与解压器：
    /// 1. 严格校验 .zip 后缀、包体大小上限、SHA256 与合法 ZIP 结构；
    /// 2. 防止 ZipSlip、盘符/绝对路径、NTFS ADS、段尾点/空格、Windows 设备保留名、Unix 符号链接条目；
    /// 3. 防止 Windows 大小写冲突重复条目及文件/目录同名冲突；
    /// 4. 防 ZipBomb：同时校验总条目数、声明解压大小及解压流实时实际读取字节数，超限立即中止并清理 staging；
    /// 5. 支持可选单层顶层目录剥离并二次执行完整路径段安全校验。
    /// </summary>
    public class ZipPackageValidator : IPackageValidator, ITransientDependency
    {
        private const int StreamCopyBufferSize = 81920;
        private const int UnixFileTypeMask = 0xF000;
        private const int UnixSymlinkType = 0xA000;
        private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private readonly IPathGuard _pathGuard;
        private readonly ServiceKeeperOptions _options;

        [ActivatorUtilitiesConstructor]
        public ZipPackageValidator(
            IPathGuard pathGuard,
            IOptions<ServiceKeeperOptions> options)
            : this(pathGuard, options.Value)
        {
        }

        internal ZipPackageValidator(
            IPathGuard pathGuard,
            ServiceKeeperOptions options)
        {
            _pathGuard = pathGuard;
            _options = options;
        }

        public async Task<PackageValidationResult> ValidateAsync(
            string zipFilePath,
            bool stripTopLevelDirectory = false,
            CancellationToken cancellationToken = default)
        {
            var (result, _) = await ProcessArchiveAsync(
                zipFilePath,
                stagingDirectory: null,
                stripTopLevelDirectory: stripTopLevelDirectory,
                cancellationToken: cancellationToken);
            return result;
        }

        public async Task<PackageExtractResult> ValidateAndExtractAsync(
            string zipFilePath,
            string stagingDirectory,
            bool stripTopLevelDirectory = false,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(stagingDirectory))
            {
                throw new UserFriendlyException("解压暂存目录不能为空。");
            }

            var normalizedStaging = Path.TrimEndingDirectorySeparator(Path.GetFullPath(stagingDirectory.Trim()));
            Directory.CreateDirectory(normalizedStaging);

            try
            {
                var (validation, extractedFiles) = await ProcessArchiveAsync(
                    zipFilePath,
                    stagingDirectory: normalizedStaging,
                    stripTopLevelDirectory: stripTopLevelDirectory,
                    cancellationToken: cancellationToken);

                return new PackageExtractResult
                {
                    FileName = validation.FileName,
                    SizeBytes = validation.SizeBytes,
                    Sha256 = validation.Sha256,
                    EntryCount = validation.EntryCount,
                    FileEntryCount = validation.FileEntryCount,
                    DeclaredExtractedBytes = validation.DeclaredExtractedBytes,
                    ActualExtractedBytes = validation.ActualExtractedBytes,
                    TopLevelEntries = validation.TopLevelEntries,
                    SuggestedStripTopLevel = validation.SuggestedStripTopLevel,
                    StripTopLevelApplied = validation.StripTopLevelApplied,
                    FileRelativePaths = validation.FileRelativePaths,
                    StagingDirectory = normalizedStaging,
                    ExtractedFileRelativePaths = extractedFiles
                };
            }
            catch
            {
                SafeDeleteDirectory(normalizedStaging);
                throw;
            }
        }

        private async Task<(PackageValidationResult Validation, List<string> ExtractedFiles)> ProcessArchiveAsync(
            string zipFilePath,
            string? stagingDirectory,
            bool stripTopLevelDirectory,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(zipFilePath))
            {
                throw new UserFriendlyException("升级包路径不能为空。");
            }

            var fullZipPath = Path.GetFullPath(zipFilePath.Trim());
            if (!fullZipPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException("仅支持 .zip 格式的升级包文件。");
            }

            if (!File.Exists(fullZipPath))
            {
                throw new UserFriendlyException($"升级包文件不存在：{Path.GetFileName(fullZipPath)}");
            }

            var fileInfo = new FileInfo(fullZipPath);
            var maxPackageBytes = _options.GetMaxPackageSizeBytes();
            if (fileInfo.Length <= 0)
            {
                throw new UserFriendlyException("升级包文件为空，无法执行升级。");
            }

            if (fileInfo.Length > maxPackageBytes)
            {
                throw new UserFriendlyException(
                    $"升级包大小（{FormatMb(fileInfo.Length)} MB）超过配置上限（{_options.MaxPackageSizeMb} MB）。");
            }

            var sha256 = await ComputeFileSha256Async(fullZipPath, cancellationToken);
            var maxEntryCount = _options.GetMaxZipEntryCount();
            var maxExtractedBytes = _options.GetMaxExtractedSizeBytes();

            ZipArchive archive;
            try
            {
                archive = OpenZipArchiveWithEncodingFallback(fullZipPath);
            }
            catch (InvalidDataException)
            {
                throw new UserFriendlyException("升级包不是有效的 ZIP 压缩包或文件已损坏。");
            }
            catch (IOException ex)
            {
                throw new UserFriendlyException($"读取升级包失败：{ex.Message}");
            }

            using (archive)
            {
                var totalEntryCount = archive.Entries.Count;
                if (totalEntryCount == 0)
                {
                    throw new UserFriendlyException("升级包为空，不包含任何条目。");
                }

                if (totalEntryCount > maxEntryCount)
                {
                    throw new UserFriendlyException(
                        $"安全拦截：升级包内条目数（{totalEntryCount}）超过最大安全上限（{maxEntryCount}），疑似 ZipBomb。");
                }

                // 第一遍：校验所有条目的路径安全、符号链接、声明大小、顶层目录结构
                long declaredBytes = 0;
                var parsedEntries = new List<ParsedZipEntry>(totalEntryCount);
                var topLevelEntries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var rootLevelFiles = new List<string>();
                var hasNestedUnderTopDir = false;

                foreach (var entry in archive.Entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (IsUnixSymlink(entry))
                    {
                        throw new UserFriendlyException(
                            $"安全拦截：升级包包含 Unix 符号链接条目 \"{entry.FullName}\"，已拒绝。");
                    }

                    if (IsWindowsReparsePoint(entry))
                    {
                        throw new UserFriendlyException(
                            $"安全拦截：升级包包含 Windows 符号链接/重解析点条目 \"{entry.FullName}\"，已拒绝。");
                    }

                    if (entry.Length < 0)
                    {
                        throw new UserFriendlyException(
                            $"安全拦截：升级包条目 \"{entry.FullName}\" 声明长度异常，已拒绝。");
                    }

                    if (WouldExceedExtractedLimit(declaredBytes, entry.Length, maxExtractedBytes))
                    {
                        throw new UserFriendlyException(
                            $"安全拦截：升级包声明解压总大小超过上限（{_options.MaxExtractedSizeMb} MB），疑似 ZipBomb，已拒绝。");
                    }

                    declaredBytes += entry.Length;

                    var rawName = entry.FullName;
                    var isDirectory = IsDirectoryEntry(rawName);
                    var segments = ValidateRawZipEntryPath(rawName, isDirectory);
                    if (segments.Length == 0)
                    {
                        if (isDirectory)
                        {
                            continue;
                        }

                        throw new UserFriendlyException("安全拦截：升级包包含空路径条目，已拒绝。");
                    }

                    topLevelEntries.Add(segments[0]);
                    if (segments.Length == 1 && !isDirectory)
                    {
                        rootLevelFiles.Add(segments[0]);
                    }
                    else if (segments.Length >= 2)
                    {
                        hasNestedUnderTopDir = true;
                    }

                    parsedEntries.Add(new ParsedZipEntry(entry, segments, isDirectory));
                }

                var sortedTopLevel = topLevelEntries.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
                var suggestedStrip = sortedTopLevel.Count == 1 && rootLevelFiles.Count == 0 && hasNestedUnderTopDir;
                var shouldStrip = stripTopLevelDirectory && suggestedStrip;

                // 第二遍：确定最终相对路径（含可选顶层剥离与二次安全校验）及 Windows 大小写冲突校验
                var fileSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var dirSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var finalEntries = new List<FinalZipEntry>(parsedEntries.Count);

                foreach (var parsed in parsedEntries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string[] effectiveSegments;
                    if (shouldStrip)
                    {
                        if (parsed.Segments.Length <= 1)
                        {
                            // 顶层单一目录条目本身跳过
                            continue;
                        }

                        var strippedRaw = string.Join('/', parsed.Segments.Skip(1));
                        effectiveSegments = _pathGuard.ValidateRelativeSegments(strippedRaw);
                        if (effectiveSegments.Length == 0)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        effectiveSegments = parsed.Segments;
                    }

                    var normalizedRel = string.Join('/', effectiveSegments);
                    if (parsed.IsDirectory)
                    {
                        if (fileSet.Contains(normalizedRel))
                        {
                            throw new UserFriendlyException(
                                $"安全拦截：升级包存在文件与目录同名冲突（大小写不敏感）：\"{normalizedRel}\"。");
                        }

                        AddAncestorDirectories(effectiveSegments, effectiveSegments.Length, dirSet, fileSet);
                        finalEntries.Add(new FinalZipEntry(parsed.Entry, effectiveSegments, normalizedRel, true));
                    }
                    else
                    {
                        if (fileSet.Contains(normalizedRel))
                        {
                            throw new UserFriendlyException(
                                $"安全拦截：升级包存在大小写冲突的重复文件条目：\"{normalizedRel}\"。");
                        }

                        if (dirSet.Contains(normalizedRel))
                        {
                            throw new UserFriendlyException(
                                $"安全拦截：升级包存在文件与目录同名冲突（大小写不敏感）：\"{normalizedRel}\"。");
                        }

                        // 所有父目录也不能与已有文件冲突
                        AddAncestorDirectories(effectiveSegments, effectiveSegments.Length - 1, dirSet, fileSet);
                        fileSet.Add(normalizedRel);
                        finalEntries.Add(new FinalZipEntry(parsed.Entry, effectiveSegments, normalizedRel, false));
                    }
                }

                if (fileSet.Count == 0)
                {
                    throw new UserFriendlyException("升级包中不包含任何可部署文件。");
                }

                // 第三遍：流式读取并实时累计真实解压字节数（防伪造 header Length 的 ZipBomb），按需落盘 staging
                long actualExtractedBytes = 0;
                var extractedFiles = new List<string>(fileSet.Count);
                var buffer = new byte[StreamCopyBufferSize];

                foreach (var item in finalEntries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string? destFullPath = null;
                    if (stagingDirectory != null)
                    {
                        var combined = Path.Combine(stagingDirectory, Path.Combine(item.Segments));
                        destFullPath = Path.GetFullPath(combined);

                        if (!_pathGuard.IsPathWithinRoot(destFullPath, stagingDirectory, allowEqual: false))
                        {
                            throw new UserFriendlyException(
                                $"安全拦截：条目 \"{item.NormalizedRelativePath}\" 解压路径越出 staging 沙箱根目录。");
                        }

                        if (item.IsDirectory)
                        {
                            Directory.CreateDirectory(destFullPath);
                            continue;
                        }

                        var parentDir = Path.GetDirectoryName(destFullPath);
                        if (!string.IsNullOrWhiteSpace(parentDir))
                        {
                            Directory.CreateDirectory(parentDir);
                        }
                    }
                    else if (item.IsDirectory)
                    {
                        continue;
                    }

                    try
                    {
                        await using var entryStream = item.Entry.Open();
                        FileStream? outStream = null;
                        try
                        {
                            if (destFullPath != null)
                            {
                                outStream = new FileStream(
                                    destFullPath,
                                    FileMode.Create,
                                    FileAccess.Write,
                                    FileShare.None,
                                    StreamCopyBufferSize,
                                    useAsync: true);
                            }

                            int bytesRead;
                            while ((bytesRead = await entryStream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken)) > 0)
                            {
                                if (WouldExceedExtractedLimit(actualExtractedBytes, bytesRead, maxExtractedBytes))
                                {
                                    throw new UserFriendlyException(
                                        $"安全拦截：升级包实际解压字节数超过安全上限（{_options.MaxExtractedSizeMb} MB），疑似 ZipBomb，已立即中止解压。");
                                }

                                actualExtractedBytes += bytesRead;

                                if (outStream != null)
                                {
                                    await outStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                                }
                            }
                        }
                        finally
                        {
                            if (outStream != null)
                            {
                                await outStream.DisposeAsync();
                            }
                        }
                    }
                    catch (InvalidDataException)
                    {
                        throw new UserFriendlyException(
                            $"升级包条目 \"{item.NormalizedRelativePath}\" 压缩流已损坏，无法解压。");
                    }

                    extractedFiles.Add(item.NormalizedRelativePath);
                }

                var validationResult = new PackageValidationResult
                {
                    FileName = Path.GetFileName(fullZipPath),
                    SizeBytes = fileInfo.Length,
                    Sha256 = sha256,
                    EntryCount = totalEntryCount,
                    FileEntryCount = fileSet.Count,
                    DeclaredExtractedBytes = declaredBytes,
                    ActualExtractedBytes = actualExtractedBytes,
                    TopLevelEntries = sortedTopLevel,
                    SuggestedStripTopLevel = suggestedStrip,
                    StripTopLevelApplied = shouldStrip,
                    FileRelativePaths = extractedFiles
                };

                return (validationResult, extractedFiles);
            }
        }

        private string[] ValidateRawZipEntryPath(string rawEntryFullName, bool isDirectory)
        {
            if (string.IsNullOrWhiteSpace(rawEntryFullName))
            {
                throw new UserFriendlyException("安全拦截：升级包包含空白路径条目，已拒绝。");
            }

            if (rawEntryFullName.Any(char.IsControl))
            {
                throw new UserFriendlyException($"安全拦截：升级包条目包含控制字符，已拒绝。");
            }

            if (rawEntryFullName.StartsWith('/') || rawEntryFullName.StartsWith('\\'))
            {
                throw new UserFriendlyException(
                    $"安全拦截：升级包条目 \"{rawEntryFullName}\" 不允许以根目录斜杠开头，已拒绝。");
            }

            var pathToValidate = isDirectory
                ? rawEntryFullName.TrimEnd('/', '\\')
                : rawEntryFullName;

            if (string.IsNullOrEmpty(pathToValidate))
            {
                return Array.Empty<string>();
            }

            // 复用 PathGuard 完整路径段校验（拒绝绝对路径、盘符、ADS ':'、..、双引号、段尾点/空格、Windows 保留设备名）
            return _pathGuard.ValidateRelativeSegments(pathToValidate);
        }

        private static bool IsDirectoryEntry(string rawEntryFullName)
        {
            return rawEntryFullName.EndsWith('/') || rawEntryFullName.EndsWith('\\');
        }

        private static bool IsUnixSymlink(ZipArchiveEntry entry)
        {
            var unixMode = (entry.ExternalAttributes >> 16) & UnixFileTypeMask;
            return unixMode == UnixSymlinkType;
        }

        private static bool IsWindowsReparsePoint(ZipArchiveEntry entry)
        {
            return (entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0;
        }

        internal static bool WouldExceedExtractedLimit(long currentBytes, long entryLength, long maxExtractedBytes)
        {
            return entryLength < 0
                   || entryLength > maxExtractedBytes
                   || currentBytes > maxExtractedBytes - entryLength;
        }

        private static void AddAncestorDirectories(
            string[] segments,
            int count,
            HashSet<string> dirSet,
            HashSet<string> fileSet)
        {
            var current = string.Empty;
            for (var i = 0; i < count; i++)
            {
                current = i == 0 ? segments[0] : $"{current}/{segments[i]}";
                if (fileSet.Contains(current))
                {
                    throw new UserFriendlyException(
                        $"安全拦截：升级包存在文件与目录同名冲突（大小写不敏感）：\"{current}\"。");
                }

                dirSet.Add(current);
            }
        }

        internal static ZipArchive OpenZipArchiveWithEncodingFallback(string fullZipPath)
        {
            ZipArchive? utf8Archive = null;
            try
            {
                utf8Archive = ZipFile.Open(fullZipPath, ZipArchiveMode.Read, StrictUtf8);
                // 触发 Central Directory 读取与全部条目名解码，确保非 UTF-8 字节在此处触发回退
                _ = utf8Archive.Entries.Count;
                return utf8Archive;
            }
            catch (DecoderFallbackException)
            {
                utf8Archive?.Dispose();

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                Encoding fallbackEncoding;
                try
                {
                    fallbackEncoding = Encoding.GetEncoding(936);
                }
                catch
                {
                    fallbackEncoding = Encoding.Default;
                }

                return ZipFile.Open(fullZipPath, ZipArchiveMode.Read, fallbackEncoding);
            }
            catch
            {
                utf8Archive?.Dispose();
                throw;
            }
        }

        internal static async Task<string> ComputeFileSha256Async(string filePath, CancellationToken cancellationToken)
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete,
                StreamCopyBufferSize,
                useAsync: true);
            var hash = await SHA256.HashDataAsync(stream, cancellationToken);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private static string FormatMb(long bytes)
            => (bytes / (1024.0 * 1024.0)).ToString("F2");

        private static void SafeDeleteDirectory(string path)
            => FileSystemCleanupHelper.SafeDeleteDirectory(path);

        private sealed record ParsedZipEntry(ZipArchiveEntry Entry, string[] Segments, bool IsDirectory);

        private sealed record FinalZipEntry(ZipArchiveEntry Entry, string[] Segments, string NormalizedRelativePath, bool IsDirectory);
    }
}
