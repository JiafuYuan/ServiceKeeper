using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    public class ConfigEntryItem
    {
        public string RelativePath { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsDirectory { get; set; }

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }

        public bool IsPreserved { get; set; }

        public bool IsBackupFile { get; set; }

        public bool IsEditable { get; set; }
    }

    public class ConfigDirectoryListResult
    {
        public string WorkDirectory { get; set; } = string.Empty;

        public string CurrentSubPath { get; set; } = string.Empty;

        public bool IsTruncated { get; set; }

        public int MaxEntries { get; set; }

        public List<ConfigEntryItem> Items { get; set; } = new();
    }

    public class ConfigBackupInfo
    {
        public string RelativePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }
    }

    public class ConfigFileContentResult
    {
        public string RelativePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Encoding { get; set; } = "UTF-8";

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public bool IsPreserved { get; set; }

        public bool IsBackupFile { get; set; }

        public bool IsReadOnly { get; set; }

        public bool IsJson { get; set; }

        public List<ConfigBackupInfo> Backups { get; set; } = new();
    }

    public class ConfigFileSaveResult
    {
        public string RelativePath { get; set; } = string.Empty;

        public string? BackupRelativePath { get; set; }

        public DateTime SavedAt { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public string Encoding { get; set; } = "UTF-8";

        public long SizeBytes { get; set; }
    }

    public class JsonValidationResult
    {
        public bool IsValid { get; set; }

        public long? LineNumber { get; set; }

        public long? BytePositionInLine { get; set; }

        public string? ErrorMessage { get; set; }
    }

    public class ConfigDiffLine
    {
        public const string TypeUnchanged = "Unchanged";
        public const string TypeAdded = "Added";
        public const string TypeRemoved = "Removed";

        public string Type { get; set; } = TypeUnchanged;

        public int? LeftLineNumber { get; set; }

        public int? RightLineNumber { get; set; }

        public string Text { get; set; } = string.Empty;
    }

    public class ConfigDiffResult
    {
        public string LeftRelativePath { get; set; } = string.Empty;

        public string RightRelativePath { get; set; } = string.Empty;

        public string LeftContent { get; set; } = string.Empty;

        public string RightContent { get; set; } = string.Empty;

        public string LeftEncoding { get; set; } = "UTF-8";

        public string RightEncoding { get; set; } = "UTF-8";

        public int AddedLineCount { get; set; }

        public int RemovedLineCount { get; set; }

        public bool IsFallbackDiff { get; set; }

        public List<ConfigDiffLine> Lines { get; set; } = new();
    }

    public class ConfigRestoreBackupResult
    {
        public string TargetRelativePath { get; set; } = string.Empty;

        public string RestoredFromBackup { get; set; } = string.Empty;

        public string? NewBackupRelativePath { get; set; }

        public DateTime SavedAt { get; set; }
    }

    /// <summary>
    /// 在线配置浏览、安全读取、JSON 校验、自动 .bak 备份、可视化 Diff 与一键还原管理器
    /// </summary>
    public interface IServiceConfigManager
    {
        Task<ConfigDirectoryListResult> ListEntriesAsync(
            string workDirectory,
            string? preservePatternsJson,
            string? subPath = null,
            CancellationToken cancellationToken = default);

        Task<ConfigFileContentResult> ReadFileAsync(
            string workDirectory,
            string? preservePatternsJson,
            string relativePath,
            CancellationToken cancellationToken = default);

        Task<ConfigFileSaveResult> SaveFileAsync(
            string workDirectory,
            string relativePath,
            string content,
            CancellationToken cancellationToken = default);

        JsonValidationResult ValidateJson(string content);

        Task<ConfigDiffResult> DiffFilesAsync(
            string workDirectory,
            string leftRelativePath,
            string rightRelativePath,
            CancellationToken cancellationToken = default);

        Task<ConfigRestoreBackupResult> RestoreBackupAsync(
            string workDirectory,
            string targetRelativePath,
            string backupRelativePath,
            CancellationToken cancellationToken = default);
    }

    public class ServiceConfigManager : IServiceConfigManager, ITransientDependency
    {
        public const int MaxFileSizeBytes = 2 * 1024 * 1024;
        public const int MaxDirectoryEntries = 500;
        public const int BinaryProbeBytes = 8192;
        public const long MaxLcsCellProduct = 2_000_000L;

        private static readonly Regex BackupTimestampSuffixRegex = new(
            @"^\d{8}_\d{6}(?:_\d{3})?(?:_(?:\d+|[0-9a-fA-F]{32}))?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly HashSet<string> EditableTextExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".json", ".xml", ".yaml", ".yml", ".ini", ".conf", ".config", ".cfg",
            ".env", ".txt", ".properties", ".toml", ".csv", ".log", ".bat", ".cmd",
            ".ps1", ".sh", ".md", ".html", ".htm", ".css", ".js", ".ts", ".sql",
            ".csproj", ".targets", ".props", ".gitignore", ".editorconfig"
        };

        private static readonly HashSet<string> KnownBinaryExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".exe", ".dll", ".pdb", ".zip", ".7z", ".rar", ".gz", ".tar",
            ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".ico", ".webp",
            ".pdf", ".db", ".sqlite", ".sqlite3", ".wal", ".shm", ".nupkg",
            ".woff", ".woff2", ".ttf", ".eot", ".mp3", ".mp4", ".avi",
            ".bin", ".dat", ".so", ".dylib", ".lib", ".obj", ".class", ".jar"
        };

        private static readonly UTF8Encoding StrictUtf8NoBom = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

        static ServiceConfigManager()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private readonly IPathGuard _pathGuard;
        private readonly IPreservePatternMatcher _preserveMatcher;

        public ServiceConfigManager(
            IPathGuard pathGuard,
            IPreservePatternMatcher preserveMatcher)
        {
            _pathGuard = pathGuard;
            _preserveMatcher = preserveMatcher;
        }

        public Task<ConfigDirectoryListResult> ListEntriesAsync(
            string workDirectory,
            string? preservePatternsJson,
            string? subPath = null,
            CancellationToken cancellationToken = default)
        {
            var resolved = _pathGuard.ResolveDirectoryPath(workDirectory, subPath);
            if (!Directory.Exists(resolved.FullPath))
            {
                throw new UserFriendlyException($"目录不存在：{resolved.RelativePath}");
            }

            var patterns = _preserveMatcher.ParsePatterns(preservePatternsJson);
            var dirInfo = new DirectoryInfo(resolved.FullPath);

            var directories = new List<DirectoryInfo>();
            var files = new List<FileInfo>();

            try
            {
                foreach (var entry in dirInfo.EnumerateFileSystemInfos())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (entry is DirectoryInfo subDir)
                    {
                        directories.Add(subDir);
                    }
                    else if (entry is FileInfo file)
                    {
                        files.Add(file);
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UserFriendlyException($"无权读取目录内容：{ex.Message}");
            }

            directories.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
            files.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));

            var totalFound = directories.Count + files.Count;
            var isTruncated = totalFound > MaxDirectoryEntries;
            var items = new List<ConfigEntryItem>(Math.Min(totalFound, MaxDirectoryEntries));

            foreach (var subDir in directories)
            {
                if (items.Count >= MaxDirectoryEntries)
                {
                    break;
                }

                var relPath = CombineRelativePath(resolved.RelativePath, subDir.Name);
                items.Add(new ConfigEntryItem
                {
                    RelativePath = relPath,
                    Name = subDir.Name,
                    IsDirectory = true,
                    SizeBytes = 0,
                    LastModifiedTime = subDir.LastWriteTime,
                    IsPreserved = _preserveMatcher.IsMatch(relPath, patterns, isDirectory: true),
                    IsBackupFile = false,
                    IsEditable = false
                });
            }

            foreach (var file in files)
            {
                if (items.Count >= MaxDirectoryEntries)
                {
                    break;
                }

                var relPath = CombineRelativePath(resolved.RelativePath, file.Name);
                var isBackup = IsBackupFileName(file.Name);
                long sizeBytes = 0;
                DateTime lastWrite = DateTime.MinValue;
                try
                {
                    sizeBytes = file.Length;
                    lastWrite = file.LastWriteTime;
                }
                catch
                {
                    // 忽略瞬时元数据读取异常
                }

                var isEditable = DetermineIsEditable(file, sizeBytes, isBackup);
                items.Add(new ConfigEntryItem
                {
                    RelativePath = relPath,
                    Name = file.Name,
                    IsDirectory = false,
                    SizeBytes = sizeBytes,
                    LastModifiedTime = lastWrite,
                    IsPreserved = _preserveMatcher.IsMatch(relPath, patterns, isDirectory: false),
                    IsBackupFile = isBackup,
                    IsEditable = isEditable
                });
            }

            return Task.FromResult(new ConfigDirectoryListResult
            {
                WorkDirectory = workDirectory.Trim(),
                CurrentSubPath = resolved.RelativePath,
                IsTruncated = isTruncated,
                MaxEntries = MaxDirectoryEntries,
                Items = items
            });
        }

        public async Task<ConfigFileContentResult> ReadFileAsync(
            string workDirectory,
            string? preservePatternsJson,
            string relativePath,
            CancellationToken cancellationToken = default)
        {
            var resolved = _pathGuard.ResolveFilePath(workDirectory, relativePath);
            if (!File.Exists(resolved.FullPath))
            {
                throw new UserFriendlyException($"配置文件不存在：{resolved.RelativePath}");
            }

            var fileInfo = new FileInfo(resolved.FullPath);
            if (fileInfo.Length > MaxFileSizeBytes)
            {
                throw new UserFriendlyException(
                    $"文件大小（{FormatSize(fileInfo.Length)}）超过在线读取上限（2 MB），请直接前往服务器本地查看。");
            }

            byte[] rawBytes;
            try
            {
                await using var stream = new FileStream(
                    resolved.FullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);

                if (stream.Length > MaxFileSizeBytes)
                {
                    throw new UserFriendlyException("文件大小超过在线读取上限（2 MB）。");
                }

                rawBytes = new byte[stream.Length];
                var totalRead = 0;
                while (totalRead < rawBytes.Length)
                {
                    var read = await stream.ReadAsync(
                        rawBytes.AsMemory(totalRead, rawBytes.Length - totalRead),
                        cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead < rawBytes.Length)
                {
                    Array.Resize(ref rawBytes, totalRead);
                }
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new UserFriendlyException($"读取配置文件失败：{ex.Message}");
            }

            if (ContainsNullByte(rawBytes, BinaryProbeBytes))
            {
                throw new UserFriendlyException("检测到二进制文件（前 8 KB 包含空字节），不支持作为文本打开。");
            }

            var (decodedText, encodingName) = DecodeTextBytes(rawBytes);
            var sha256 = ComputeSha256Hex(rawBytes);
            var fileName = Path.GetFileName(resolved.FullPath);
            var isBackup = IsBackupFileName(fileName);
            var patterns = _preserveMatcher.ParsePatterns(preservePatternsJson);
            var isPreserved = _preserveMatcher.IsMatch(resolved.RelativePath, patterns, isDirectory: false);
            var backups = FindRelatedBackups(resolved.FullPath, resolved.RelativePath, fileName, isBackup);

            return new ConfigFileContentResult
            {
                RelativePath = resolved.RelativePath,
                FileName = fileName,
                Content = decodedText,
                Encoding = encodingName,
                SizeBytes = rawBytes.Length,
                LastModifiedTime = fileInfo.LastWriteTime,
                Sha256 = sha256,
                IsPreserved = isPreserved,
                IsBackupFile = isBackup,
                IsReadOnly = isBackup,
                IsJson = fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase),
                Backups = backups
            };
        }

        public async Task<ConfigFileSaveResult> SaveFileAsync(
            string workDirectory,
            string relativePath,
            string content,
            CancellationToken cancellationToken = default)
        {
            var resolved = _pathGuard.ResolveFilePath(workDirectory, relativePath);

            if (Directory.Exists(resolved.FullPath))
            {
                throw new UserFriendlyException($"目标路径是目录，不能作为文件保存：{resolved.RelativePath}");
            }

            var fileName = Path.GetFileName(resolved.FullPath);
            if (IsBackupFileName(fileName))
            {
                throw new UserFriendlyException("备份文件 (.bak) 仅支持只读预览，禁止直接覆写编辑。");
            }

            content ??= string.Empty;

            // 保持原文件编码（默认无 BOM UTF-8），并先校验编码后字节数 <= 2 MB，再执行 JSON 校验
            var existingExists = File.Exists(resolved.FullPath);
            var targetEncodingName = "UTF-8";
            if (existingExists)
            {
                targetEncodingName = await DetectExistingFileEncodingAsync(resolved.FullPath, cancellationToken);
            }

            var encodedByteCount = GetEncodedByteCount(content, targetEncodingName);
            if (encodedByteCount > MaxFileSizeBytes)
            {
                throw new UserFriendlyException(
                    $"保存内容大小（{FormatSize(encodedByteCount)}）超过 2 MB 上限，已拒绝写入。");
            }

            var encodedBytes = EncodeTextBytes(content, targetEncodingName);
            if (encodedBytes.Length > MaxFileSizeBytes)
            {
                throw new UserFriendlyException(
                    $"保存内容大小（{FormatSize(encodedBytes.Length)}）超过 2 MB 上限，已拒绝写入。");
            }

            // .json 文件强制校验语法，失败绝不破坏原文件或创建垃圾备份
            if (fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                var validation = ValidateJson(content);
                if (!validation.IsValid)
                {
                    var posInfo = validation.LineNumber.HasValue
                        ? $"第 {validation.LineNumber.Value} 行，第 {validation.BytePositionInLine ?? 0} 字节"
                        : "语法错误";
                    throw new UserFriendlyException($"JSON 语法校验失败（{posInfo}）：{validation.ErrorMessage}");
                }
            }

            var parentDir = Path.GetDirectoryName(resolved.FullPath);
            if (string.IsNullOrWhiteSpace(parentDir))
            {
                throw new UserFriendlyException("无法确定配置文件父目录。");
            }

            Directory.CreateDirectory(parentDir);

            // 若原文件存在，先在同目录通过 FileMode.CreateNew 原子占位生成时间戳 .bak 备份（防同毫秒并发撞名）
            string? backupRelativePath = null;
            string? createdBackupFullPath = null;
            if (existingExists)
            {
                try
                {
                    createdBackupFullPath = await CreateUniqueBackupAsync(
                        resolved.FullPath,
                        parentDir,
                        fileName,
                        cancellationToken);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    throw new UserFriendlyException($"创建配置文件备份失败，已中止保存：{ex.Message}");
                }

                var parentRel = GetParentRelativePath(resolved.RelativePath);
                backupRelativePath = CombineRelativePath(parentRel, Path.GetFileName(createdBackupFullPath));
            }

            // 原子安全写入：先写同目录临时文件并刷盘，再原子替换目标文件
            var tempFullPath = Path.Combine(parentDir, $".{fileName}.{Guid.NewGuid():N}.sktmp");
            try
            {
                await using (var fs = new FileStream(
                    tempFullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    FileOptions.WriteThrough))
                {
                    await fs.WriteAsync(encodedBytes, cancellationToken);
                    await fs.FlushAsync(cancellationToken);
                }

                if (existingExists && File.Exists(resolved.FullPath))
                {
                    try
                    {
                        File.Replace(tempFullPath, resolved.FullPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
                    }
                    catch (PlatformNotSupportedException)
                    {
                        File.Move(tempFullPath, resolved.FullPath, overwrite: true);
                    }
                }
                else
                {
                    File.Move(tempFullPath, resolved.FullPath, overwrite: true);
                }
            }
            catch (Exception ex) when (ex is not UserFriendlyException)
            {
                TryDeleteFile(tempFullPath);
                if (!string.IsNullOrWhiteSpace(createdBackupFullPath))
                {
                    TryDeleteFile(createdBackupFullPath);
                }

                throw new UserFriendlyException($"保存配置文件失败：{ex.Message}");
            }

            var savedAt = File.GetLastWriteTime(resolved.FullPath);
            return new ConfigFileSaveResult
            {
                RelativePath = resolved.RelativePath,
                BackupRelativePath = backupRelativePath,
                SavedAt = savedAt,
                Sha256 = ComputeSha256Hex(encodedBytes),
                Encoding = targetEncodingName,
                SizeBytes = encodedBytes.Length
            };
        }

        public JsonValidationResult ValidateJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return new JsonValidationResult
                {
                    IsValid = false,
                    LineNumber = 1,
                    BytePositionInLine = 0,
                    ErrorMessage = "JSON 内容不能为空。"
                };
            }

            try
            {
                using var doc = JsonDocument.Parse(
                    content,
                    new JsonDocumentOptions
                    {
                        CommentHandling = JsonCommentHandling.Skip,
                        AllowTrailingCommas = true
                    });

                return new JsonValidationResult
                {
                    IsValid = true
                };
            }
            catch (JsonException ex)
            {
                return new JsonValidationResult
                {
                    IsValid = false,
                    LineNumber = ex.LineNumber.HasValue ? ex.LineNumber.Value + 1 : 1,
                    BytePositionInLine = ex.BytePositionInLine ?? 0,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<ConfigDiffResult> DiffFilesAsync(
            string workDirectory,
            string leftRelativePath,
            string rightRelativePath,
            CancellationToken cancellationToken = default)
        {
            var left = await ReadTextFileStrictlyAsync(workDirectory, leftRelativePath, "左侧文件", cancellationToken);
            var right = await ReadTextFileStrictlyAsync(workDirectory, rightRelativePath, "右侧文件", cancellationToken);

            var leftLines = SplitNormalizedLines(left.Content);
            var rightLines = SplitNormalizedLines(right.Content);

            var (lines, addedCount, removedCount, isFallback) = ComputeLineDiff(leftLines, rightLines);

            return new ConfigDiffResult
            {
                LeftRelativePath = left.RelativePath,
                RightRelativePath = right.RelativePath,
                LeftContent = left.Content,
                RightContent = right.Content,
                LeftEncoding = left.Encoding,
                RightEncoding = right.Encoding,
                AddedLineCount = addedCount,
                RemovedLineCount = removedCount,
                IsFallbackDiff = isFallback,
                Lines = lines
            };
        }

        public async Task<ConfigRestoreBackupResult> RestoreBackupAsync(
            string workDirectory,
            string targetRelativePath,
            string backupRelativePath,
            CancellationToken cancellationToken = default)
        {
            var targetResolved = _pathGuard.ResolveFilePath(workDirectory, targetRelativePath);
            var backupResolved = _pathGuard.ResolveFilePath(workDirectory, backupRelativePath);

            if (Directory.Exists(targetResolved.FullPath))
            {
                throw new UserFriendlyException($"目标路径是目录，不能作为配置文件还原：{targetResolved.RelativePath}");
            }

            var targetFileName = Path.GetFileName(targetResolved.FullPath);
            if (IsBackupFileName(targetFileName))
            {
                throw new UserFriendlyException("目标文件本身为 .bak 备份文件，禁止向 .bak 文件执行还原覆盖。");
            }

            var backupFileName = Path.GetFileName(backupResolved.FullPath);
            var targetParentRel = GetParentRelativePath(targetResolved.RelativePath);
            var backupParentRel = GetParentRelativePath(backupResolved.RelativePath);
            if (!string.Equals(targetParentRel, backupParentRel, StringComparison.OrdinalIgnoreCase) ||
                !IsValidBackupForTarget(targetFileName, backupFileName))
            {
                throw new UserFriendlyException(
                    $"安全拦截：\"{backupResolved.RelativePath}\" 不是 \"{targetResolved.RelativePath}\" 的同目录合法时间戳 .bak 备份文件，已拒绝还原。");
            }

            if (Directory.Exists(backupResolved.FullPath) || !File.Exists(backupResolved.FullPath))
            {
                throw new UserFriendlyException($"指定的备份文件不存在：{backupResolved.RelativePath}");
            }

            var backupData = await ReadTextFileStrictlyAsync(workDirectory, backupRelativePath, "备份文件", cancellationToken);

            // 若目标文件为 .json，还原前先校验备份内容 JSON 合法性，失败绝不破坏现网
            if (targetFileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                var validation = ValidateJson(backupData.Content);
                if (!validation.IsValid)
                {
                    var posInfo = validation.LineNumber.HasValue
                        ? $"第 {validation.LineNumber.Value} 行，第 {validation.BytePositionInLine ?? 0} 字节"
                        : "语法错误";
                    throw new UserFriendlyException($"备份文件 JSON 语法校验失败（{posInfo}），已中止还原以保护现网：{validation.ErrorMessage}");
                }
            }

            var parentDir = Path.GetDirectoryName(targetResolved.FullPath);
            if (string.IsNullOrWhiteSpace(parentDir))
            {
                throw new UserFriendlyException("无法确定目标配置文件父目录。");
            }

            Directory.CreateDirectory(parentDir);

            // 还原前先对当前现网目标文件自动生成新的时间戳 .bak 备份
            var existingExists = File.Exists(targetResolved.FullPath);
            string? newBackupRelativePath = null;
            string? createdBackupFullPath = null;
            if (existingExists)
            {
                try
                {
                    createdBackupFullPath = await CreateUniqueBackupAsync(
                        targetResolved.FullPath,
                        parentDir,
                        targetFileName,
                        cancellationToken);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    throw new UserFriendlyException($"还原前备份当前现网配置失败，已中止还原：{ex.Message}");
                }

                newBackupRelativePath = CombineRelativePath(targetParentRel, Path.GetFileName(createdBackupFullPath));
            }

            // 原子替换写入目标文件（完整保留备份文件原始字节与编码）
            var tempFullPath = Path.Combine(parentDir, $".{targetFileName}.{Guid.NewGuid():N}.sktmp");
            try
            {
                await using (var fs = new FileStream(
                    tempFullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    FileOptions.WriteThrough))
                {
                    await fs.WriteAsync(backupData.RawBytes, cancellationToken);
                    await fs.FlushAsync(cancellationToken);
                }

                if (existingExists && File.Exists(targetResolved.FullPath))
                {
                    try
                    {
                        File.Replace(tempFullPath, targetResolved.FullPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
                    }
                    catch (PlatformNotSupportedException)
                    {
                        File.Move(tempFullPath, targetResolved.FullPath, overwrite: true);
                    }
                }
                else
                {
                    File.Move(tempFullPath, targetResolved.FullPath, overwrite: true);
                }
            }
            catch (Exception ex) when (ex is not UserFriendlyException)
            {
                TryDeleteFile(tempFullPath);
                if (!string.IsNullOrWhiteSpace(createdBackupFullPath))
                {
                    TryDeleteFile(createdBackupFullPath);
                }

                throw new UserFriendlyException($"还原配置文件失败：{ex.Message}");
            }

            return new ConfigRestoreBackupResult
            {
                TargetRelativePath = targetResolved.RelativePath,
                RestoredFromBackup = backupResolved.RelativePath,
                NewBackupRelativePath = newBackupRelativePath,
                SavedAt = File.GetLastWriteTime(targetResolved.FullPath)
            };
        }

        internal static bool IsValidBackupForTarget(string targetFileName, string backupFileName)
        {
            if (string.IsNullOrWhiteSpace(targetFileName) || string.IsNullOrWhiteSpace(backupFileName))
            {
                return false;
            }

            var expectedPrefix = targetFileName + ".";
            if (!backupFileName.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase) ||
                !backupFileName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var suffixStart = expectedPrefix.Length;
            var suffixEnd = backupFileName.Length - 4;
            if (suffixEnd <= suffixStart)
            {
                return false;
            }

            var timestampPart = backupFileName[suffixStart..suffixEnd];
            return BackupTimestampSuffixRegex.IsMatch(timestampPart);
        }

        internal static (List<ConfigDiffLine> Lines, int AddedCount, int RemovedCount, bool IsFallback) ComputeLineDiff(
            string[] leftLines,
            string[] rightLines)
        {
            var m = leftLines.Length;
            var n = rightLines.Length;

            if ((long)m * n > MaxLcsCellProduct)
            {
                return ComputeFallbackLinearDiff(leftLines, rightLines);
            }

            // 先裁剪首尾相同行，降低 LCS 矩阵规模同时保持 100% 精确结果
            var prefixLen = 0;
            while (prefixLen < m && prefixLen < n && string.Equals(leftLines[prefixLen], rightLines[prefixLen], StringComparison.Ordinal))
            {
                prefixLen++;
            }

            var suffixLen = 0;
            while (suffixLen < (m - prefixLen) &&
                   suffixLen < (n - prefixLen) &&
                   string.Equals(leftLines[m - 1 - suffixLen], rightLines[n - 1 - suffixLen], StringComparison.Ordinal))
            {
                suffixLen++;
            }

            var midLeftLen = m - prefixLen - suffixLen;
            var midRightLen = n - prefixLen - suffixLen;

            var result = new List<ConfigDiffLine>(Math.Max(m, n) + 16);
            var addedCount = 0;
            var removedCount = 0;

            for (var i = 0; i < prefixLen; i++)
            {
                result.Add(new ConfigDiffLine
                {
                    Type = ConfigDiffLine.TypeUnchanged,
                    LeftLineNumber = i + 1,
                    RightLineNumber = i + 1,
                    Text = leftLines[i]
                });
            }

            if (midLeftLen > 0 || midRightLen > 0)
            {
                // 后向 LCS DP 表：dp[i, j] 表示 midLeft[i..] 与 midRight[j..] 的 LCS 长度
                var dp = new int[midLeftLen + 1, midRightLen + 1];
                for (var i = midLeftLen - 1; i >= 0; i--)
                {
                    var leftLine = leftLines[prefixLen + i];
                    for (var j = midRightLen - 1; j >= 0; j--)
                    {
                        if (string.Equals(leftLine, rightLines[prefixLen + j], StringComparison.Ordinal))
                        {
                            dp[i, j] = dp[i + 1, j + 1] + 1;
                        }
                        else
                        {
                            var down = dp[i + 1, j];
                            var right = dp[i, j + 1];
                            dp[i, j] = down >= right ? down : right;
                        }
                    }
                }

                var li = 0;
                var ri = 0;
                while (li < midLeftLen && ri < midRightLen)
                {
                    if (string.Equals(leftLines[prefixLen + li], rightLines[prefixLen + ri], StringComparison.Ordinal))
                    {
                        result.Add(new ConfigDiffLine
                        {
                            Type = ConfigDiffLine.TypeUnchanged,
                            LeftLineNumber = prefixLen + li + 1,
                            RightLineNumber = prefixLen + ri + 1,
                            Text = leftLines[prefixLen + li]
                        });
                        li++;
                        ri++;
                    }
                    else if (dp[li + 1, ri] >= dp[li, ri + 1])
                    {
                        result.Add(new ConfigDiffLine
                        {
                            Type = ConfigDiffLine.TypeRemoved,
                            LeftLineNumber = prefixLen + li + 1,
                            RightLineNumber = null,
                            Text = leftLines[prefixLen + li]
                        });
                        removedCount++;
                        li++;
                    }
                    else
                    {
                        result.Add(new ConfigDiffLine
                        {
                            Type = ConfigDiffLine.TypeAdded,
                            LeftLineNumber = null,
                            RightLineNumber = prefixLen + ri + 1,
                            Text = rightLines[prefixLen + ri]
                        });
                        addedCount++;
                        ri++;
                    }
                }

                while (li < midLeftLen)
                {
                    result.Add(new ConfigDiffLine
                    {
                        Type = ConfigDiffLine.TypeRemoved,
                        LeftLineNumber = prefixLen + li + 1,
                        RightLineNumber = null,
                        Text = leftLines[prefixLen + li]
                    });
                    removedCount++;
                    li++;
                }

                while (ri < midRightLen)
                {
                    result.Add(new ConfigDiffLine
                    {
                        Type = ConfigDiffLine.TypeAdded,
                        LeftLineNumber = null,
                        RightLineNumber = prefixLen + ri + 1,
                        Text = rightLines[prefixLen + ri]
                    });
                    addedCount++;
                    ri++;
                }
            }

            for (var s = 0; s < suffixLen; s++)
            {
                var leftIdx = m - suffixLen + s;
                var rightIdx = n - suffixLen + s;
                result.Add(new ConfigDiffLine
                {
                    Type = ConfigDiffLine.TypeUnchanged,
                    LeftLineNumber = leftIdx + 1,
                    RightLineNumber = rightIdx + 1,
                    Text = leftLines[leftIdx]
                });
            }

            return (result, addedCount, removedCount, false);
        }

        private static (List<ConfigDiffLine> Lines, int AddedCount, int RemovedCount, bool IsFallback) ComputeFallbackLinearDiff(
            string[] leftLines,
            string[] rightLines)
        {
            var maxLen = Math.Max(leftLines.Length, rightLines.Length);
            var lines = new List<ConfigDiffLine>(maxLen);
            var addedCount = 0;
            var removedCount = 0;

            for (var i = 0; i < maxLen; i++)
            {
                var hasLeft = i < leftLines.Length;
                var hasRight = i < rightLines.Length;

                if (hasLeft && hasRight && string.Equals(leftLines[i], rightLines[i], StringComparison.Ordinal))
                {
                    lines.Add(new ConfigDiffLine
                    {
                        Type = ConfigDiffLine.TypeUnchanged,
                        LeftLineNumber = i + 1,
                        RightLineNumber = i + 1,
                        Text = leftLines[i]
                    });
                }
                else
                {
                    if (hasLeft)
                    {
                        lines.Add(new ConfigDiffLine
                        {
                            Type = ConfigDiffLine.TypeRemoved,
                            LeftLineNumber = i + 1,
                            RightLineNumber = null,
                            Text = leftLines[i]
                        });
                        removedCount++;
                    }

                    if (hasRight)
                    {
                        lines.Add(new ConfigDiffLine
                        {
                            Type = ConfigDiffLine.TypeAdded,
                            LeftLineNumber = null,
                            RightLineNumber = i + 1,
                            Text = rightLines[i]
                        });
                        addedCount++;
                    }
                }
            }

            return (lines, addedCount, removedCount, true);
        }

        private static string[] SplitNormalizedLines(string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return Array.Empty<string>();
            }

            return content.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
        }

        private async Task<(string RelativePath, string Content, string Encoding, byte[] RawBytes)> ReadTextFileStrictlyAsync(
            string workDirectory,
            string relativePath,
            string fileLabel,
            CancellationToken cancellationToken)
        {
            var resolved = _pathGuard.ResolveFilePath(workDirectory, relativePath);
            if (!File.Exists(resolved.FullPath))
            {
                throw new UserFriendlyException($"{fileLabel}不存在：{resolved.RelativePath}");
            }

            var fileInfo = new FileInfo(resolved.FullPath);
            if (fileInfo.Length > MaxFileSizeBytes)
            {
                throw new UserFriendlyException(
                    $"{fileLabel}大小（{FormatSize(fileInfo.Length)}）超过上限（2 MB），已拒绝读取。");
            }

            byte[] rawBytes;
            try
            {
                await using var stream = new FileStream(
                    resolved.FullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);

                if (stream.Length > MaxFileSizeBytes)
                {
                    throw new UserFriendlyException($"{fileLabel}大小超过上限（2 MB）。");
                }

                rawBytes = new byte[stream.Length];
                var totalRead = 0;
                while (totalRead < rawBytes.Length)
                {
                    var read = await stream.ReadAsync(
                        rawBytes.AsMemory(totalRead, rawBytes.Length - totalRead),
                        cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    totalRead += read;
                }

                if (totalRead < rawBytes.Length)
                {
                    Array.Resize(ref rawBytes, totalRead);
                }
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new UserFriendlyException($"读取{fileLabel}失败：{ex.Message}");
            }

            if (ContainsNullByte(rawBytes, BinaryProbeBytes))
            {
                throw new UserFriendlyException($"检测到{fileLabel}为二进制文件（前 8 KB 包含空字节），不支持文本对比或还原。");
            }

            var (decodedText, encodingName) = DecodeTextBytes(rawBytes);
            return (resolved.RelativePath, decodedText, encodingName, rawBytes);
        }

        private static bool DetermineIsEditable(FileInfo file, long sizeBytes, bool isBackup)
        {
            if (isBackup || sizeBytes > MaxFileSizeBytes)
            {
                return false;
            }

            // 外部符号链接不可编辑；读取 Attributes 包裹异常防止并发删除/权限受限导致崩溃
            try
            {
                if ((file.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

            var ext = file.Extension;
            if (!string.IsNullOrEmpty(ext) && EditableTextExtensions.Contains(ext))
            {
                return true;
            }

            if (!string.IsNullOrEmpty(ext) && KnownBinaryExtensions.Contains(ext))
            {
                return false;
            }

            // 未知扩展名或无扩展名小文件：探测前 8 KB 是否含 '\0'
            try
            {
                using var stream = new FileStream(
                    file.FullName,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                var probeLen = (int)Math.Min(stream.Length, BinaryProbeBytes);
                var buffer = new byte[probeLen];
                var read = stream.Read(buffer, 0, probeLen);
                return !ContainsNullByte(buffer, read);
            }
            catch
            {
                return false;
            }
        }

        private static bool ContainsNullByte(byte[] bytes, int maxCheckLength)
        {
            var limit = Math.Min(bytes.Length, maxCheckLength);
            for (var i = 0; i < limit; i++)
            {
                if (bytes[i] == 0x00)
                {
                    return true;
                }
            }

            return false;
        }

        private static (string Text, string EncodingName) DecodeTextBytes(byte[] bytes)
        {
            if (bytes.Length == 0)
            {
                return (string.Empty, "UTF-8");
            }

            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                try
                {
                    return (StrictUtf8NoBom.GetString(bytes, 3, bytes.Length - 3), "UTF-8 BOM");
                }
                catch (DecoderFallbackException)
                {
                    // 回退 GBK
                }
            }

            try
            {
                return (StrictUtf8NoBom.GetString(bytes), "UTF-8");
            }
            catch (DecoderFallbackException)
            {
                var gbk = Encoding.GetEncoding(936);
                return (gbk.GetString(bytes), "GBK");
            }
        }

        private static int GetEncodedByteCount(string content, string encodingName)
        {
            return encodingName switch
            {
                "UTF-8 BOM" => Utf8WithBom.GetPreamble().Length + StrictUtf8NoBom.GetByteCount(content),
                "GBK" => Encoding.GetEncoding(936).GetByteCount(content),
                _ => StrictUtf8NoBom.GetByteCount(content)
            };
        }

        private static byte[] EncodeTextBytes(string content, string encodingName)
        {
            return encodingName switch
            {
                "UTF-8 BOM" => Utf8WithBom.GetPreamble().Concat(StrictUtf8NoBom.GetBytes(content)).ToArray(),
                "GBK" => Encoding.GetEncoding(936).GetBytes(content),
                _ => StrictUtf8NoBom.GetBytes(content)
            };
        }

        private static async Task<string> DetectExistingFileEncodingAsync(string fullPath, CancellationToken cancellationToken)
        {
            try
            {
                await using var stream = new FileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);

                if (stream.Length > MaxFileSizeBytes)
                {
                    return "UTF-8";
                }

                var buffer = new byte[stream.Length];
                var readTotal = 0;
                while (readTotal < buffer.Length)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(readTotal, buffer.Length - readTotal), cancellationToken);
                    if (read == 0)
                    {
                        break;
                    }

                    readTotal += read;
                }

                if (readTotal < buffer.Length)
                {
                    Array.Resize(ref buffer, readTotal);
                }

                var (_, encodingName) = DecodeTextBytes(buffer);
                return encodingName;
            }
            catch
            {
                return "UTF-8";
            }
        }

        private static List<ConfigBackupInfo> FindRelatedBackups(
            string fullPath,
            string normalizedRelativePath,
            string fileName,
            bool isBackupFile)
        {
            var parentDir = Path.GetDirectoryName(fullPath);
            if (string.IsNullOrWhiteSpace(parentDir) || !Directory.Exists(parentDir))
            {
                return new List<ConfigBackupInfo>();
            }

            var baseName = fileName;
            if (isBackupFile)
            {
                // 从 <name>.<timestamp>.bak 中提取原文件名用于关联同族历史备份
                var withoutBak = fileName[..^4];
                var lastDot = withoutBak.LastIndexOf('.');
                if (lastDot > 0)
                {
                    baseName = withoutBak[..lastDot];
                }
            }

            var prefix = baseName + ".";
            var parentRel = GetParentRelativePath(normalizedRelativePath);
            var backups = new List<ConfigBackupInfo>();

            try
            {
                foreach (var file in new DirectoryInfo(parentDir).EnumerateFiles("*.bak"))
                {
                    if (!file.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    backups.Add(new ConfigBackupInfo
                    {
                        RelativePath = CombineRelativePath(parentRel, file.Name),
                        FileName = file.Name,
                        SizeBytes = file.Length,
                        LastModifiedTime = file.LastWriteTime
                    });
                }
            }
            catch
            {
                // 忽略备份扫描异常
            }

            return backups
                .OrderByDescending(b => b.LastModifiedTime)
                .ThenByDescending(b => b.FileName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static async Task<string> CreateUniqueBackupAsync(
            string sourcePath,
            string parentDir,
            string fileName,
            CancellationToken cancellationToken)
        {
            var now = DateTime.Now;
            var candidates = EnumerateBackupCandidatePaths(parentDir, fileName, now);

            foreach (var candidate in candidates)
            {
                FileStream? dest = null;
                try
                {
                    dest = new FileStream(
                        candidate,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None);
                }
                catch (IOException) when (File.Exists(candidate))
                {
                    // 同毫秒并发或同名备份已存在，顺延下一个候选名
                    continue;
                }

                try
                {
                    await using (dest)
                    await using (var source = new FileStream(
                        sourcePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete))
                    {
                        await source.CopyToAsync(dest, cancellationToken);
                        await dest.FlushAsync(cancellationToken);
                    }

                    return candidate;
                }
                catch
                {
                    TryDeleteFile(candidate);
                    throw;
                }
            }

            throw new IOException("无法分配唯一的配置文件备份路径。");
        }

        private static IEnumerable<string> EnumerateBackupCandidatePaths(string parentDir, string fileName, DateTime now)
        {
            yield return Path.Combine(parentDir, $"{fileName}.{now:yyyyMMdd_HHmmss}.bak");
            yield return Path.Combine(parentDir, $"{fileName}.{now:yyyyMMdd_HHmmss_fff}.bak");

            for (var seq = 1; seq <= 1000; seq++)
            {
                yield return Path.Combine(parentDir, $"{fileName}.{now:yyyyMMdd_HHmmss_fff}_{seq}.bak");
            }

            for (var retry = 0; retry < 16; retry++)
            {
                yield return Path.Combine(parentDir, $"{fileName}.{now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.bak");
            }
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // 忽略临时或失败备份文件清理异常
            }
        }

        private static bool IsBackupFileName(string fileName)
            => fileName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase);

        private static string CombineRelativePath(string parentRel, string name)
            => string.IsNullOrEmpty(parentRel) ? name : $"{parentRel}/{name}";

        private static string GetParentRelativePath(string normalizedRelativePath)
        {
            var idx = normalizedRelativePath.LastIndexOf('/');
            return idx > 0 ? normalizedRelativePath[..idx] : string.Empty;
        }

        private static string ComputeSha256Hex(byte[] bytes)
            => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

        private static string FormatSize(long bytes)
            => bytes >= 1024 * 1024
                ? $"{bytes / (1024.0 * 1024.0):F2} MB"
                : $"{bytes / 1024.0:F1} KB";
    }
}
