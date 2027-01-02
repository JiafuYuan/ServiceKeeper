using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Domain.Managers
{
    public sealed class RetentionPolicySnapshot
    {
        public bool Enabled { get; set; }

        public int CleanupIntervalHours { get; set; }

        public int MaxBackupsPerService { get; set; }

        public int MinBackupsToKeep { get; set; }

        public int BackupRetentionDays { get; set; }

        public int UpgradeLogRetentionDays { get; set; }

        public int NotificationRecordRetentionDays { get; set; }
    }

    public sealed class RetentionCleanupSummary
    {
        public DateTime ExecutedAt { get; set; }

        public long DurationMs { get; set; }

        public bool IsSuccess { get; set; }

        public int DeletedBackupCount { get; set; }

        public long FreedBytes { get; set; }

        public int SkippedLockedServiceCount { get; set; }

        public int DeletedUpgradeLogCount { get; set; }

        public int DeletedNotificationRecordCount { get; set; }

        public string? ErrorMessage { get; set; }

        public RetentionCleanupSummary Clone()
        {
            return new RetentionCleanupSummary
            {
                ExecutedAt = ExecutedAt,
                DurationMs = DurationMs,
                IsSuccess = IsSuccess,
                DeletedBackupCount = DeletedBackupCount,
                FreedBytes = FreedBytes,
                SkippedLockedServiceCount = SkippedLockedServiceCount,
                DeletedUpgradeLogCount = DeletedUpgradeLogCount,
                DeletedNotificationRecordCount = DeletedNotificationRecordCount,
                ErrorMessage = ErrorMessage
            };
        }
    }

    /// <summary>
    /// 备份与审计日志自动轮转清理引擎抽象
    /// </summary>
    public interface IRetentionCleanupManager
    {
        Task<RetentionCleanupSummary> RunCleanupAsync(
            CancellationToken cancellationToken = default,
            bool failIfBusy = false);

        RetentionCleanupSummary? GetLastSummary();

        RetentionPolicySnapshot GetEffectivePolicy();
    }

    public class RetentionCleanupManager : IRetentionCleanupManager, ISingletonDependency
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IServiceUpgradeLockRegistry _lockRegistry;
        private readonly IPathGuard _pathGuard;
        private readonly ServiceKeeperOptions _options;
        private readonly ILogger<RetentionCleanupManager> _logger;
        private readonly Func<DateTime> _clock;
        private readonly SemaphoreSlim _cleanupLock = new(1, 1);
        private readonly object _summaryLock = new();
        private RetentionCleanupSummary? _lastSummary;

        [ActivatorUtilitiesConstructor]
        public RetentionCleanupManager(
            IServiceScopeFactory scopeFactory,
            IServiceUpgradeLockRegistry lockRegistry,
            IPathGuard pathGuard,
            IOptions<ServiceKeeperOptions> options,
            ILogger<RetentionCleanupManager> logger)
            : this(scopeFactory, lockRegistry, pathGuard, options.Value, logger, null)
        {
        }

        internal RetentionCleanupManager(
            IServiceScopeFactory scopeFactory,
            IServiceUpgradeLockRegistry lockRegistry,
            IPathGuard pathGuard,
            ServiceKeeperOptions options,
            ILogger<RetentionCleanupManager> logger,
            Func<DateTime>? clock = null)
        {
            _scopeFactory = scopeFactory;
            _lockRegistry = lockRegistry;
            _pathGuard = pathGuard;
            _options = options;
            _logger = logger;
            _clock = clock ?? (() => DateTime.Now);
        }

        public RetentionPolicySnapshot GetEffectivePolicy()
        {
            var r = _options.Retention ?? new RetentionOptions();
            return new RetentionPolicySnapshot
            {
                Enabled = r.Enabled,
                CleanupIntervalHours = r.GetEffectiveCleanupIntervalHours(),
                MaxBackupsPerService = r.GetEffectiveMaxBackupsPerService(),
                MinBackupsToKeep = r.GetEffectiveMinBackupsToKeep(),
                BackupRetentionDays = r.GetEffectiveBackupRetentionDays(),
                UpgradeLogRetentionDays = r.GetEffectiveUpgradeLogRetentionDays(),
                NotificationRecordRetentionDays = r.GetEffectiveNotificationRecordRetentionDays()
            };
        }

        public RetentionCleanupSummary? GetLastSummary()
        {
            lock (_summaryLock)
            {
                return _lastSummary?.Clone();
            }
        }

        public async Task<RetentionCleanupSummary> RunCleanupAsync(
            CancellationToken cancellationToken = default,
            bool failIfBusy = false)
        {
            if (failIfBusy)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!_cleanupLock.Wait(0))
                {
                    throw new UserFriendlyException("轮转清理正在执行中，请稍后重试。");
                }
            }
            else
            {
                await _cleanupLock.WaitAsync(cancellationToken);
            }

            var sw = Stopwatch.StartNew();
            var now = _clock();
            try
            {
                var policy = GetEffectivePolicy();

                // 1. 短 UoW 读取活跃托管服务列表（服务名 -> 服务 ID 与单服务保留覆盖）
                var serviceMap = await LoadActiveServicesMapAsync(cancellationToken);

                // 2. 清理超期/超量日期备份（完全位于数据库 UoW 之外，避免磁盘 I/O 占用 SQLite 锁）
                var (deletedBackups, freedBytes, skippedLocked) = CleanExpiredBackups(
                    serviceMap,
                    policy,
                    now,
                    cancellationToken);

                // 3. 短非事务独立 UoW 清理超期终态审计日志与通知历史
                var (deletedUpgradeLogs, deletedNotifyRecords) = await CleanExpiredAuditTablesAsync(
                    policy,
                    now,
                    cancellationToken);

                sw.Stop();
                var summary = new RetentionCleanupSummary
                {
                    ExecutedAt = now,
                    DurationMs = sw.ElapsedMilliseconds,
                    IsSuccess = true,
                    DeletedBackupCount = deletedBackups,
                    FreedBytes = freedBytes,
                    SkippedLockedServiceCount = skippedLocked,
                    DeletedUpgradeLogCount = deletedUpgradeLogs,
                    DeletedNotificationRecordCount = deletedNotifyRecords,
                    ErrorMessage = null
                };

                StoreSummary(summary);
                _logger.LogInformation(
                    "轮转清理执行完成：删除备份 {DeletedBackups} 份（释放 {FreedBytes} 字节，跳过加锁服务 {SkippedLocked} 个），清理终态升级日志 {DeletedLogs} 条，清理通知记录 {DeletedNotifies} 条，耗时 {DurationMs}ms。",
                    deletedBackups,
                    freedBytes,
                    skippedLocked,
                    deletedUpgradeLogs,
                    deletedNotifyRecords,
                    sw.ElapsedMilliseconds);

                return summary.Clone();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                sw.Stop();
                _logger.LogError(ex, "轮转清理执行发生异常。");
                var failed = new RetentionCleanupSummary
                {
                    ExecutedAt = now,
                    DurationMs = sw.ElapsedMilliseconds,
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
                StoreSummary(failed);
                return failed.Clone();
            }
            finally
            {
                _cleanupLock.Release();
            }
        }

        private async Task<Dictionary<string, ManagedServiceEntity>> LoadActiveServicesMapAsync(
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var sp = scope.ServiceProvider;
            var uowManager = sp.GetService<IUnitOfWorkManager>();
            using var uow = uowManager?.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);

            var effectiveSp = uow?.ServiceProvider ?? sp;
            var serviceRepo = effectiveSp.GetRequiredService<ISqlSugarRepository<ManagedServiceEntity, Guid>>();
            var services = await serviceRepo._DbQueryable
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            if (uow != null)
            {
                await uow.CompleteAsync(cancellationToken);
            }

            var map = new Dictionary<string, ManagedServiceEntity>(StringComparer.OrdinalIgnoreCase);
            foreach (var svc in services)
            {
                if (!string.IsNullOrWhiteSpace(svc.ServiceName))
                {
                    map[svc.ServiceName.Trim()] = svc;
                }
            }

            return map;
        }

        private (int DeletedBackups, long FreedBytes, int SkippedLockedServices) CleanExpiredBackups(
            Dictionary<string, ManagedServiceEntity> serviceMap,
            RetentionPolicySnapshot policy,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var backupsRoot = Path.TrimEndingDirectorySeparator(_options.ResolveBackupsRootDir());
            if (!Directory.Exists(backupsRoot))
            {
                return (0, 0L, 0);
            }

            try
            {
                FileSystemCleanupHelper.EnsureNoReparsePointOnTargetOrAncestors(backupsRoot);
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning("备份轮转清理安全跳过：{Message}", ex.Message);
                return (0, 0L, 0);
            }

            var deletedBackups = 0;
            var freedBytes = 0L;
            var skippedLockedServices = 0;

            var rootInfo = new DirectoryInfo(backupsRoot);
            IEnumerable<DirectoryInfo> serviceDirs;
            try
            {
                serviceDirs = rootInfo.EnumerateDirectories();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "遍历备份根目录失败：{BackupsRoot}", backupsRoot);
                return (0, 0L, 0);
            }

            var minKeep = Math.Max(1, policy.MinBackupsToKeep);

            foreach (var serviceDir in serviceDirs)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (IsReparsePointSafe(serviceDir) ||
                    !_pathGuard.IsPathWithinRoot(serviceDir.FullName, backupsRoot, allowEqual: false))
                {
                    _logger.LogWarning("轮转清理安全跳过符号链接或越界服务备份目录：{Path}", serviceDir.FullName);
                    continue;
                }

                serviceMap.TryGetValue(serviceDir.Name, out var matchedService);
                if (matchedService != null && _lockRegistry.IsLocked(matchedService.Id))
                {
                    skippedLockedServices++;
                    _logger.LogInformation(
                        "服务 {ServiceName} 当前正处于升级/回滚互斥锁中，本轮跳过其备份清理。",
                        matchedService.ServiceName);
                    continue;
                }

                var effectiveMaxBackups = matchedService?.MaxBackupsToKeep is > 0
                    ? matchedService.MaxBackupsToKeep.Value
                    : policy.MaxBackupsPerService;

                var candidates = CollectBackupCandidates(serviceDir, cancellationToken);
                if (candidates.Count <= minKeep)
                {
                    continue;
                }

                var ordered = candidates
                    .OrderByDescending(c => c.Timestamp)
                    .ThenByDescending(c => c.BackupId, StringComparer.Ordinal)
                    .ToList();

                var ageCutoff = policy.BackupRetentionDays > 0
                    ? now.AddDays(-policy.BackupRetentionDays)
                    : (DateTime?)null;

                for (var i = minKeep; i < ordered.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var candidate = ordered[i];
                    var exceedsCount = effectiveMaxBackups > 0 && i >= effectiveMaxBackups;
                    var exceedsAge = ageCutoff.HasValue && candidate.Timestamp < ageCutoff.Value;

                    if (!exceedsCount && !exceedsAge)
                    {
                        continue;
                    }

                    if (FileSystemCleanupHelper.IsReparsePoint(candidate.FullPath) ||
                        !_pathGuard.IsPathWithinRoot(candidate.FullPath, serviceDir.FullName, allowEqual: false))
                    {
                        _logger.LogWarning("轮转清理安全跳过符号链接或越界备份目录：{Path}", candidate.FullPath);
                        continue;
                    }

                    var dirBytes = ComputeDirectoryBytesSafe(candidate.FullPath);
                    FileSystemCleanupHelper.SafeDeleteDirectory(candidate.FullPath);

                    if (!Directory.Exists(candidate.FullPath))
                    {
                        deletedBackups++;
                        freedBytes += dirBytes;
                    }
                }
            }

            return (deletedBackups, freedBytes, skippedLockedServices);
        }

        private List<BackupCandidate> CollectBackupCandidates(
            DirectoryInfo serviceDir,
            CancellationToken cancellationToken)
        {
            var results = new List<BackupCandidate>();
            IEnumerable<DirectoryInfo> subDirs;
            try
            {
                subDirs = serviceDir.EnumerateDirectories();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "遍历服务备份目录失败：{Path}", serviceDir.FullName);
                return results;
            }

            foreach (var subDir in subDirs)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (IsReparsePointSafe(subDir))
                {
                    _logger.LogWarning("轮转清理安全跳过 NTFS 联接/符号链接备份目录：{Path}", subDir.FullName);
                    continue;
                }

                if (!ServiceBackupManager.BackupIdRegex.IsMatch(subDir.Name))
                {
                    continue;
                }

                var timestamp = ResolveBackupTimestamp(subDir);
                results.Add(new BackupCandidate(subDir.Name, subDir.FullName, timestamp));
            }

            return results;
        }

        private static DateTime ResolveBackupTimestamp(DirectoryInfo backupDir)
        {
            var manifestPath = Path.Combine(backupDir.FullName, ServiceBackupManager.ManifestFileName);
            if (File.Exists(manifestPath) && !FileSystemCleanupHelper.IsReparsePoint(manifestPath))
            {
                try
                {
                    var json = File.ReadAllText(manifestPath);
                    var manifest = JsonSerializer.Deserialize<ServiceBackupManifest>(json);
                    if (manifest != null && manifest.CreatedAt != default)
                    {
                        return manifest.CreatedAt;
                    }
                }
                catch
                {
                    // 忽略损坏清单，回退目录名时间戳解析
                }
            }

            var basePart = backupDir.Name.Length >= 17 ? backupDir.Name[..17] : backupDir.Name;
            if (DateTime.TryParseExact(
                    basePart,
                    "yyyy-MM-dd_HHmmss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsed))
            {
                return parsed;
            }

            return backupDir.LastWriteTime;
        }

        private async Task<(int DeletedUpgradeLogs, int DeletedNotificationRecords)> CleanExpiredAuditTablesAsync(
            RetentionPolicySnapshot policy,
            DateTime now,
            CancellationToken cancellationToken)
        {
            if (policy.UpgradeLogRetentionDays <= 0 && policy.NotificationRecordRetentionDays <= 0)
            {
                return (0, 0);
            }

            using var scope = _scopeFactory.CreateScope();
            var sp = scope.ServiceProvider;
            var uowManager = sp.GetService<IUnitOfWorkManager>();
            using var uow = uowManager?.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);

            var effectiveSp = uow?.ServiceProvider ?? sp;
            var deletedUpgradeLogs = 0;
            var deletedNotifyRecords = 0;

            if (policy.UpgradeLogRetentionDays > 0)
            {
                var upgradeLogRepo = effectiveSp.GetRequiredService<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>();
                var upgradeCutoff = now.AddDays(-policy.UpgradeLogRetentionDays);
                var db = await upgradeLogRepo.GetDbContextAsync();

                // 仅清理终态记录（Succeeded | Failed | RolledBack），绝不删除任何进行中的升级/回滚记录
                deletedUpgradeLogs = await db.Deleteable<ServiceUpgradeLogEntity>()
                    .Where(x =>
                        (x.Status == UpgradeStatusEnum.Succeeded ||
                         x.Status == UpgradeStatusEnum.Failed ||
                         x.Status == UpgradeStatusEnum.RolledBack) &&
                        ((x.FinishedAt != null && x.FinishedAt < upgradeCutoff) ||
                         (x.FinishedAt == null && x.StartedAt < upgradeCutoff)))
                    .ExecuteCommandAsync();
            }

            if (policy.NotificationRecordRetentionDays > 0)
            {
                var notifyRepo = effectiveSp.GetRequiredService<ISqlSugarRepository<NotificationRecordEntity, Guid>>();
                var notifyCutoff = now.AddDays(-policy.NotificationRecordRetentionDays);
                var db = await notifyRepo.GetDbContextAsync();

                deletedNotifyRecords = await db.Deleteable<NotificationRecordEntity>()
                    .Where(x => x.SentAt < notifyCutoff)
                    .ExecuteCommandAsync();
            }

            if (uow != null)
            {
                await uow.CompleteAsync(cancellationToken);
            }

            return (deletedUpgradeLogs, deletedNotifyRecords);
        }

        private static long ComputeDirectoryBytesSafe(string rootDirectory)
        {
            long total = 0;
            var stack = new Stack<string>();
            stack.Push(rootDirectory);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (FileSystemCleanupHelper.IsReparsePoint(current))
                {
                    continue;
                }

                IEnumerable<FileSystemInfo> entries;
                try
                {
                    entries = new DirectoryInfo(current).EnumerateFileSystemInfos();
                }
                catch
                {
                    continue;
                }

                foreach (var entry in entries)
                {
                    if (IsReparsePointSafe(entry))
                    {
                        continue;
                    }

                    if (entry is DirectoryInfo subDir)
                    {
                        stack.Push(subDir.FullName);
                    }
                    else if (entry is FileInfo file)
                    {
                        try
                        {
                            total += file.Length;
                        }
                        catch
                        {
                        }
                    }
                }
            }

            return total;
        }

        private static bool IsReparsePointSafe(FileSystemInfo info)
        {
            try
            {
                return (info.Attributes & FileAttributes.ReparsePoint) != 0;
            }
            catch
            {
                return true;
            }
        }

        private void StoreSummary(RetentionCleanupSummary summary)
        {
            lock (_summaryLock)
            {
                _lastSummary = summary.Clone();
            }
        }

        private sealed record BackupCandidate(string BackupId, string FullPath, DateTime Timestamp);
    }
}
