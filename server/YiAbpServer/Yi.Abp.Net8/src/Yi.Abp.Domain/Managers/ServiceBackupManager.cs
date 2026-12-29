using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 备份清单 manifest.json 持久化结构
    /// </summary>
    public class ServiceBackupManifest
    {
        public string BackupId { get; set; } = string.Empty;

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? Version { get; set; }

        public DateTime CreatedAt { get; set; }

        public int FileCount { get; set; }

        public long ArchiveSizeBytes { get; set; }

        public string ArchiveSha256 { get; set; } = string.Empty;

        public string WorkDirectory { get; set; } = string.Empty;
    }

    /// <summary>
    /// 日期备份元数据信息
    /// </summary>
    public class ServiceBackupInfo
    {
        public string BackupId { get; set; } = string.Empty;

        public string ServiceName { get; set; } = string.Empty;

        public string? DisplayName { get; set; }

        public string? Version { get; set; }

        public DateTime CreatedAt { get; set; }

        public int FileCount { get; set; }

        public long ArchiveSizeBytes { get; set; }

        public string? ArchiveSha256 { get; set; }

        /// <summary>
        /// 相对路径表示，如 backups/&lt;ServiceName&gt;/&lt;yyyy-MM-dd_HHmmss&gt;/
        /// </summary>
        public string RelativePath { get; set; } = string.Empty;

        public string FullDirectoryPath { get; set; } = string.Empty;

        public string ArchiveFullPath { get; set; } = string.Empty;

        public bool HasValidArchive { get; set; }
    }

    public sealed record VerifiedBackupArchive(
        string BackupId,
        string BackupDirectory,
        string ArchiveFullPath,
        string RelativeBackupPath,
        long ArchiveSizeBytes,
        string ArchiveSha256,
        ServiceBackupManifest? Manifest);

    /// <summary>
    /// 日期备份创建、历史列表与安全路径解析管理器
    /// </summary>
    public interface IServiceBackupManager
    {
        Task<ServiceBackupInfo> CreateBackupAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default);

        Task<List<ServiceBackupInfo>> ListBackupsAsync(
            string serviceName,
            CancellationToken cancellationToken = default);

        string ResolveBackupDir(string serviceName, string backupId);

        Task<VerifiedBackupArchive> VerifyAndGetBackupArchiveAsync(
            string serviceName,
            string backupId,
            CancellationToken cancellationToken = default);
    }

    public class ServiceBackupManager : IServiceBackupManager, ITransientDependency
    {
        public const string BackupArchiveFileName = "backup.zip";
        public const string ManifestFileName = "manifest.json";
        private const string TempFileExtension = ".sktmp";

        public static readonly Regex BackupIdRegex = new(
            @"^[0-9]{4}-[0-9]{2}-[0-9]{2}_[0-9]{6}(?:_[0-9]{3})?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly JsonSerializerOptions ManifestJsonOptions = new()
        {
            WriteIndented = true
        };

        private static readonly object AllocationLock = new();

        private readonly IPathGuard _pathGuard;
        private readonly ServiceKeeperOptions _options;
        private readonly ILogger<ServiceBackupManager> _logger;
        private readonly Func<DateTime> _clock;

        [ActivatorUtilitiesConstructor]
        public ServiceBackupManager(
            IPathGuard pathGuard,
            IOptions<ServiceKeeperOptions> options,
            ILogger<ServiceBackupManager> logger)
            : this(pathGuard, options.Value, logger, null)
        {
        }

        internal ServiceBackupManager(
            IPathGuard pathGuard,
            ServiceKeeperOptions options,
            ILogger<ServiceBackupManager> logger,
            Func<DateTime>? clock = null)
        {
            _pathGuard = pathGuard;
            _options = options;
            _logger = logger;
            _clock = clock ?? (() => DateTime.Now);
        }

        public async Task<ServiceBackupInfo> CreateBackupAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(service);
            NssmExecutor.ValidateServiceName(service.ServiceName);

            var normalizedWorkDir = _pathGuard.ValidateRootDirectory(service.WorkDirectory);
            var backupsRoot = Path.TrimEndingDirectorySeparator(_options.ResolveBackupsRootDir());
            var serviceBackupsRoot = Path.GetFullPath(Path.Combine(backupsRoot, service.ServiceName));

            if (!_pathGuard.IsPathWithinRoot(serviceBackupsRoot, backupsRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：备份目录越出 BackupsRootDir 边界。");
            }

            if (Directory.Exists(backupsRoot) && IsReparsePoint(backupsRoot))
            {
                throw new UserFriendlyException("安全拦截：备份根目录 BackupsRootDir 为符号链接或目录联接，已拒绝创建备份。");
            }

            if (Directory.Exists(serviceBackupsRoot) && IsReparsePoint(serviceBackupsRoot))
            {
                throw new UserFriendlyException("安全拦截：服务备份目录为符号链接或目录联接，已拒绝创建备份。");
            }

            Directory.CreateDirectory(serviceBackupsRoot);

            var now = _clock();
            var (backupId, backupDir) = AllocateUniqueBackupDirectory(serviceBackupsRoot, backupsRoot, now);
            var tempArchivePath = Path.Combine(backupDir, BackupArchiveFileName + TempFileExtension);
            var finalArchivePath = Path.Combine(backupDir, BackupArchiveFileName);
            var tempManifestPath = Path.Combine(backupDir, ManifestFileName + TempFileExtension);
            var finalManifestPath = Path.Combine(backupDir, ManifestFileName);
            var committedBoth = false;

            try
            {
                var fileCount = await PackWorkDirectoryAsync(
                    normalizedWorkDir,
                    backupsRoot,
                    tempArchivePath,
                    cancellationToken);

                var archiveInfo = new FileInfo(tempArchivePath);
                var archiveSha256 = await ZipPackageValidator.ComputeFileSha256Async(tempArchivePath, cancellationToken);

                var manifest = new ServiceBackupManifest
                {
                    BackupId = backupId,
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    Version = service.CurrentVersion,
                    CreatedAt = now,
                    FileCount = fileCount,
                    ArchiveSizeBytes = archiveInfo.Length,
                    ArchiveSha256 = archiveSha256,
                    WorkDirectory = normalizedWorkDir
                };

                var manifestJson = JsonSerializer.Serialize(manifest, ManifestJsonOptions);
                await File.WriteAllTextAsync(tempManifestPath, manifestJson, cancellationToken);

                File.Move(tempArchivePath, finalArchivePath, overwrite: true);
                File.Move(tempManifestPath, finalManifestPath, overwrite: true);
                committedBoth = true;

                var relativePath = BuildRelativeBackupPath(service.ServiceName, backupId);
                return new ServiceBackupInfo
                {
                    BackupId = backupId,
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    Version = service.CurrentVersion,
                    CreatedAt = now,
                    FileCount = fileCount,
                    ArchiveSizeBytes = archiveInfo.Length,
                    ArchiveSha256 = archiveSha256,
                    RelativePath = relativePath,
                    FullDirectoryPath = backupDir,
                    ArchiveFullPath = finalArchivePath,
                    HasValidArchive = true
                };
            }
            catch
            {
                SafeDeleteFile(tempArchivePath);
                SafeDeleteFile(tempManifestPath);
                if (!committedBoth || !File.Exists(finalArchivePath) || !File.Exists(finalManifestPath))
                {
                    SafeDeleteDirectory(backupDir);
                }

                throw;
            }
        }

        public async Task<List<ServiceBackupInfo>> ListBackupsAsync(
            string serviceName,
            CancellationToken cancellationToken = default)
        {
            NssmExecutor.ValidateServiceName(serviceName);

            var backupsRoot = Path.TrimEndingDirectorySeparator(_options.ResolveBackupsRootDir());
            var serviceBackupsRoot = Path.GetFullPath(Path.Combine(backupsRoot, serviceName));
            if (!_pathGuard.IsPathWithinRoot(serviceBackupsRoot, backupsRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：备份目录越出 BackupsRootDir 边界。");
            }

            if (!Directory.Exists(serviceBackupsRoot))
            {
                return new List<ServiceBackupInfo>();
            }

            var serviceDirInfo = new DirectoryInfo(serviceBackupsRoot);
            if ((serviceDirInfo.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                _logger.LogWarning("安全跳过：服务备份根目录为符号链接/目录联接：{Path}", serviceBackupsRoot);
                return new List<ServiceBackupInfo>();
            }

            var results = new List<ServiceBackupInfo>();
            foreach (var subDir in serviceDirInfo.EnumerateDirectories())
            {
                cancellationToken.ThrowIfCancellationRequested();

                if ((subDir.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    _logger.LogWarning("安全跳过：备份子目录为符号链接/目录联接：{Path}", subDir.FullName);
                    continue;
                }

                var backupId = subDir.Name;
                if (!BackupIdRegex.IsMatch(backupId))
                {
                    continue;
                }

                var archivePath = Path.Combine(subDir.FullName, BackupArchiveFileName);
                var manifestPath = Path.Combine(subDir.FullName, ManifestFileName);

                var hasArchiveFile = File.Exists(archivePath) &&
                                     !IsReparsePoint(archivePath) &&
                                     TryGetFileLength(archivePath) > 0;

                ServiceBackupManifest? manifest = null;
                if (File.Exists(manifestPath) && !IsReparsePoint(manifestPath))
                {
                    try
                    {
                        var json = await File.ReadAllTextAsync(manifestPath, cancellationToken);
                        manifest = JsonSerializer.Deserialize<ServiceBackupManifest>(json);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "读取备份清单 manifest.json 失败，将回退基础文件元数据：{Path}", manifestPath);
                    }
                }

                var hasValidArchive = hasArchiveFile &&
                                      manifest != null &&
                                      !string.IsNullOrWhiteSpace(manifest.ArchiveSha256);

                var createdAt = manifest?.CreatedAt ?? TryParseBackupIdTimestamp(backupId) ?? subDir.CreationTime;
                var archiveSize = hasArchiveFile
                    ? TryGetFileLength(archivePath)
                    : (manifest?.ArchiveSizeBytes ?? 0);

                results.Add(new ServiceBackupInfo
                {
                    BackupId = backupId,
                    ServiceName = manifest?.ServiceName ?? serviceName,
                    DisplayName = manifest?.DisplayName,
                    Version = manifest?.Version,
                    CreatedAt = createdAt,
                    FileCount = manifest?.FileCount ?? 0,
                    ArchiveSizeBytes = archiveSize,
                    ArchiveSha256 = manifest?.ArchiveSha256,
                    RelativePath = BuildRelativeBackupPath(serviceName, backupId),
                    FullDirectoryPath = subDir.FullName,
                    ArchiveFullPath = archivePath,
                    HasValidArchive = hasValidArchive
                });
            }

            return results
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.BackupId, StringComparer.Ordinal)
                .ToList();
        }

        public string ResolveBackupDir(string serviceName, string backupId)
        {
            NssmExecutor.ValidateServiceName(serviceName);

            if (string.IsNullOrWhiteSpace(backupId) || !BackupIdRegex.IsMatch(backupId.Trim()))
            {
                throw new UserFriendlyException(
                    "备份标识 BackupId 格式不合法，仅允许标准日期时间戳格式（yyyy-MM-dd_HHmmss 或 yyyy-MM-dd_HHmmss_fff）。");
            }

            var cleanBackupId = backupId.Trim();
            var backupsRoot = Path.TrimEndingDirectorySeparator(_options.ResolveBackupsRootDir());
            var serviceDir = Path.GetFullPath(Path.Combine(backupsRoot, serviceName));
            var fullBackupDir = Path.GetFullPath(Path.Combine(serviceDir, cleanBackupId));

            if (!_pathGuard.IsPathWithinRoot(serviceDir, backupsRoot, allowEqual: false) ||
                !_pathGuard.IsPathWithinRoot(fullBackupDir, serviceDir, allowEqual: false) ||
                !_pathGuard.IsPathWithinRoot(fullBackupDir, backupsRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：备份目录路径越出受信任备份根目录边界。");
            }

            if (Directory.Exists(serviceDir) && IsReparsePoint(serviceDir))
            {
                throw new UserFriendlyException("安全拦截：服务备份目录为符号链接或目录联接，已拒绝访问。");
            }

            if (Directory.Exists(fullBackupDir) && IsReparsePoint(fullBackupDir))
            {
                throw new UserFriendlyException("安全拦截：目标备份目录为符号链接或目录联接，已拒绝访问。");
            }

            return fullBackupDir;
        }

        public async Task<VerifiedBackupArchive> VerifyAndGetBackupArchiveAsync(
            string serviceName,
            string backupId,
            CancellationToken cancellationToken = default)
        {
            var backupDir = ResolveBackupDir(serviceName, backupId);
            if (!Directory.Exists(backupDir))
            {
                throw new UserFriendlyException($"未找到指定的历史备份目录：{backupId}");
            }

            var archivePath = Path.Combine(backupDir, BackupArchiveFileName);
            if (!File.Exists(archivePath))
            {
                throw new UserFriendlyException($"历史备份 \"{backupId}\" 缺少 backup.zip 归档文件，无法回滚。");
            }

            if (IsReparsePoint(archivePath))
            {
                throw new UserFriendlyException("安全拦截：backup.zip 为符号链接，已拒绝回滚。");
            }

            var actualSha256 = await ZipPackageValidator.ComputeFileSha256Async(archivePath, cancellationToken);
            var archiveSize = new FileInfo(archivePath).Length;

            var manifestPath = Path.Combine(backupDir, ManifestFileName);
            if (!File.Exists(manifestPath))
            {
                throw new UserFriendlyException(
                    $"安全拦截：历史备份 \"{backupId}\" 缺少完整性清单 manifest.json，已拒绝回滚。");
            }

            if (IsReparsePoint(manifestPath))
            {
                throw new UserFriendlyException("安全拦截：manifest.json 为符号链接，已拒绝回滚。");
            }

            ServiceBackupManifest? manifest;
            try
            {
                var json = await File.ReadAllTextAsync(manifestPath, cancellationToken);
                manifest = JsonSerializer.Deserialize<ServiceBackupManifest>(json);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    $"安全拦截：历史备份 \"{backupId}\" 的完整性清单 manifest.json 解析失败，已拒绝回滚（{ex.Message}）。");
            }

            if (manifest == null || string.IsNullOrWhiteSpace(manifest.ArchiveSha256))
            {
                throw new UserFriendlyException(
                    $"安全拦截：历史备份 \"{backupId}\" 的 manifest.json 缺少有效的 ArchiveSha256 校验值，已拒绝回滚。");
            }

            if (!string.Equals(manifest.ArchiveSha256.Trim(), actualSha256, StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException(
                    $"安全拦截：历史备份 \"{backupId}\" 的 backup.zip SHA256 校验不匹配（文件可能已损坏或被篡改），已拒绝回滚。");
            }

            var cleanBackupId = backupId.Trim();
            return new VerifiedBackupArchive(
                cleanBackupId,
                backupDir,
                archivePath,
                BuildRelativeBackupPath(serviceName, cleanBackupId),
                archiveSize,
                actualSha256,
                manifest);
        }

        private (string BackupId, string FullPath) AllocateUniqueBackupDirectory(
            string serviceBackupsRoot,
            string backupsRoot,
            DateTime now)
        {
            var baseStamp = now.ToString("yyyy-MM-dd_HHmmss", CultureInfo.InvariantCulture);

            lock (AllocationLock)
            {
                // 优先尝试 yyyy-MM-dd_HHmmss
                var candidateId = baseStamp;
                var candidateDir = Path.GetFullPath(Path.Combine(serviceBackupsRoot, candidateId));
                if (!Directory.Exists(candidateDir))
                {
                    EnsureWithinRoot(candidateDir, backupsRoot);
                    Directory.CreateDirectory(candidateDir);
                    return (candidateId, candidateDir);
                }

                // 同秒冲突时优先尝试 3 位毫秒，再顺序尝试 _000.._999
                var startMs = now.Millisecond;
                for (var offset = 0; offset < 1000; offset++)
                {
                    var seq = (startMs + offset) % 1000;
                    candidateId = $"{baseStamp}_{seq:000}";
                    candidateDir = Path.GetFullPath(Path.Combine(serviceBackupsRoot, candidateId));
                    if (!Directory.Exists(candidateDir))
                    {
                        EnsureWithinRoot(candidateDir, backupsRoot);
                        Directory.CreateDirectory(candidateDir);
                        return (candidateId, candidateDir);
                    }
                }
            }

            throw new UserFriendlyException($"同秒备份目录冲突已达上限（{baseStamp}_000..999），请稍后重试。");
        }

        private async Task<int> PackWorkDirectoryAsync(
            string workDirectory,
            string backupsRoot,
            string tempArchivePath,
            CancellationToken cancellationToken)
        {
            var fileCount = 0;
            var stack = new Stack<(string FullDir, string RelPrefix)>();
            stack.Push((workDirectory, string.Empty));

            await using var zipStream = new FileStream(
                tempArchivePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true);

            using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true);

            while (stack.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (currentDir, relPrefix) = stack.Pop();
                var dirInfo = new DirectoryInfo(currentDir);

                IEnumerable<FileSystemInfo> entries;
                try
                {
                    entries = dirInfo.EnumerateFileSystemInfos();
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException or DirectoryNotFoundException)
                {
                    _logger.LogWarning(ex, "备份扫描目录受限，已跳过：{Dir}", currentDir);
                    continue;
                }

                foreach (var entry in entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    FileAttributes attrs;
                    try
                    {
                        attrs = entry.Attributes;
                    }
                    catch
                    {
                        continue;
                    }

                    if ((attrs & FileAttributes.ReparsePoint) != 0)
                    {
                        _logger.LogWarning(
                            "备份跳过 NTFS 符号链接/目录联接（防逃逸打包）：{Path}",
                            entry.FullName);
                        continue;
                    }

                    var entryRel = string.IsNullOrEmpty(relPrefix)
                        ? entry.Name
                        : $"{relPrefix}/{entry.Name}";

                    if (entry is DirectoryInfo subDir)
                    {
                        // 防止 WorkDirectory 包含备份根目录时自递归打包
                        if (_pathGuard.IsPathWithinRoot(subDir.FullName, backupsRoot, allowEqual: true))
                        {
                            _logger.LogWarning("备份跳过备份根目录自身，避免递归打包：{Path}", subDir.FullName);
                            continue;
                        }

                        stack.Push((subDir.FullName, entryRel));
                    }
                    else if (entry is FileInfo file)
                    {
                        if (file.Name.EndsWith(TempFileExtension, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        var zipEntry = archive.CreateEntry(entryRel, CompressionLevel.Optimal);
                        zipEntry.LastWriteTime = file.LastWriteTime;

                        await using var sourceStream = new FileStream(
                            file.FullName,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.ReadWrite | FileShare.Delete,
                            81920,
                            useAsync: true);

                        await using var entryStream = zipEntry.Open();
                        await sourceStream.CopyToAsync(entryStream, 81920, cancellationToken);
                        fileCount++;
                    }
                }
            }

            return fileCount;
        }

        private void EnsureWithinRoot(string candidatePath, string backupsRoot)
        {
            if (!_pathGuard.IsPathWithinRoot(candidatePath, backupsRoot, allowEqual: false))
            {
                throw new UserFriendlyException("安全拦截：备份目录越出 BackupsRootDir 边界。");
            }
        }

        private static string BuildRelativeBackupPath(string serviceName, string backupId)
            => $"backups/{serviceName}/{backupId}/";

        private static DateTime? TryParseBackupIdTimestamp(string backupId)
        {
            var basePart = backupId.Length >= 17 ? backupId[..17] : backupId;
            if (DateTime.TryParseExact(
                    basePart,
                    "yyyy-MM-dd_HHmmss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static bool IsReparsePoint(string path)
            => FileSystemCleanupHelper.IsReparsePoint(path);

        private static long TryGetFileLength(string path)
        {
            try
            {
                return new FileInfo(path).Length;
            }
            catch
            {
                return 0;
            }
        }

        private static void SafeDeleteFile(string path)
            => FileSystemCleanupHelper.SafeDeleteFile(path);

        private static void SafeDeleteDirectory(string path)
            => FileSystemCleanupHelper.SafeDeleteDirectory(path);
    }
}
