using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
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

    /// <summary>
    /// 在线配置浏览、安全读取、JSON 校验、自动 .bak 备份与原子落盘管理器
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
    }

    public class ServiceConfigManager : IServiceConfigManager, ITransientDependency
    {
        public const int MaxFileSizeBytes = 2 * 1024 * 1024;
        public const int MaxDirectoryEntries = 500;
        public const int BinaryProbeBytes = 8192;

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
