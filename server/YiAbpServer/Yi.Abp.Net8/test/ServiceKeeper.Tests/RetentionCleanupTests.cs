using System.Diagnostics;
using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Xunit;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class RetentionCleanupTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly string _backupsRoot;
    private readonly List<string> _junctionsToRemove = new();
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepo;
    private readonly ISqlSugarRepository<NotificationRecordEntity, Guid> _notifyRepo;

    public RetentionCleanupTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"sk-retention-test-{Guid.NewGuid():N}");
        _backupsRoot = Path.Combine(_tempRoot, "backups");
        Directory.CreateDirectory(_backupsRoot);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/retention.db",
            IsAutoCloseConnection = true,
            ConfigureExternalServices = new ConfigureExternalServices
            {
                EntityService = (propertyInfo, columnInfo) =>
                {
                    if (new NullabilityInfoContext().Create(propertyInfo).WriteState is NullabilityState.Nullable)
                    {
                        columnInfo.IsNullable = true;
                    }

                    if (propertyInfo.Name == nameof(IHasConcurrencyStamp.ConcurrencyStamp))
                    {
                        columnInfo.IsEnableUpdateVersionValidation = true;
                    }

                    if (propertyInfo.PropertyType == typeof(ExtraPropertyDictionary))
                    {
                        columnInfo.IsIgnore = true;
                    }

                    if (propertyInfo.Name == nameof(Entity<object>.Id))
                    {
                        columnInfo.IsPrimarykey = true;
                    }
                }
            }
        };

        SqliteConnectionStringHelper.ConfigureSqliteConnectionConfig(config, 5000, _tempRoot);
        _db = new SqlSugarClient(config);
        SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(_db, 5000);
        SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(_db, 5000);
        _db.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity, NotificationRecordEntity>();

        var provider = new SimpleDbContextProvider(new SimpleDbContext(_db));
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _upgradeLogRepo = new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(provider);
        _notifyRepo = new SqlSugarRepository<NotificationRecordEntity, Guid>(provider);
    }

    public void Dispose()
    {
        // 非递归卸除测试创建的 NTFS Junction，避免触碰外部目录
        foreach (var junction in _junctionsToRemove)
        {
            try
            {
                if (Directory.Exists(junction))
                {
                    Directory.Delete(junction, recursive: false);
                }
            }
            catch
            {
            }
        }

        try
        {
            _db.Ado.Close();
            _db.Dispose();
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            FileSystemCleanupHelper.SafeDeleteDirectory(_tempRoot);
        }
    }

    [Fact]
    public async Task RunCleanupAsync_EnforcesGlobalAndPerServiceMaxBackups_RetentionDays_AndMinKeepFloor()
    {
        var now = new DateTime(2026, 6, 15, 12, 0, 0);

        // 服务 A：使用全局 MaxBackupsPerService=3 与 BackupRetentionDays=30
        var svcA = CreateService("SvcGlobalLimit", maxBackupsToKeep: null);
        // 服务 B：服务级覆盖 MaxBackupsToKeep=2
        var svcB = CreateService("SvcOverrideLimit", maxBackupsToKeep: 2);
        // 服务 C：全部备份都已过期(>30天)，但 MinBackupsToKeep=1 必须至少保留最新 1 份
        var svcC = CreateService("SvcMinFloor", maxBackupsToKeep: null);

        await _serviceRepo.InsertAsync(svcA);
        await _serviceRepo.InsertAsync(svcB);
        await _serviceRepo.InsertAsync(svcC);

        // SvcGlobalLimit: 5 份备份（2 份在 30 天内但超全局 3 份，加上更旧的共删 2 份，保留最新 3 份）
        var a1 = CreateBackupDir(svcA.ServiceName, "2026-06-15_100000", 1024);
        var a2 = CreateBackupDir(svcA.ServiceName, "2026-06-14_100000", 1024);
        var a3 = CreateBackupDir(svcA.ServiceName, "2026-06-13_100000", 1024);
        var a4 = CreateBackupDir(svcA.ServiceName, "2026-06-12_100000", 2048); // 超数量上限 -> 删
        var a5 = CreateBackupDir(svcA.ServiceName, "2026-04-01_100000", 2048); // 超天数与数量 -> 删

        // SvcOverrideLimit: 4 份新鲜备份，服务级限制 2 份 -> 删 2 份，留最新 2 份
        var b1 = CreateBackupDir(svcB.ServiceName, "2026-06-15_090000", 512);
        var b2 = CreateBackupDir(svcB.ServiceName, "2026-06-14_090000", 512);
        var b3 = CreateBackupDir(svcB.ServiceName, "2026-06-13_090000", 512); // 删
        var b4 = CreateBackupDir(svcB.ServiceName, "2026-06-12_090000", 512); // 删

        // SvcMinFloor: 2 份均早于 30 天 -> 必须保留最新 1 份，仅删较旧 1 份
        var c1 = CreateBackupDir(svcC.ServiceName, "2026-03-10_080000", 1000); // 保留（底线）
        var c2 = CreateBackupDir(svcC.ServiceName, "2026-02-10_080000", 1000); // 删

        var options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            Retention = new RetentionOptions
            {
                Enabled = true,
                MaxBackupsPerService = 3,
                MinBackupsToKeep = 1,
                BackupRetentionDays = 30,
                UpgradeLogRetentionDays = 0,
                NotificationRecordRetentionDays = 0
            }
        };

        using var sp = BuildServiceProvider();
        var manager = new RetentionCleanupManager(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new ServiceUpgradeLockRegistry(),
            new PathGuard(Options.Create(options)),
            options,
            NullLogger<RetentionCleanupManager>.Instance,
            clock: () => now);

        var summary = await manager.RunCleanupAsync();

        Assert.True(summary.IsSuccess);
        Assert.Equal(5, summary.DeletedBackupCount);
        Assert.True(summary.FreedBytes >= 2048 + 2048 + 512 + 512 + 1000);

        Assert.True(Directory.Exists(a1));
        Assert.True(Directory.Exists(a2));
        Assert.True(Directory.Exists(a3));
        Assert.False(Directory.Exists(a4));
        Assert.False(Directory.Exists(a5));

        Assert.True(Directory.Exists(b1));
        Assert.True(Directory.Exists(b2));
        Assert.False(Directory.Exists(b3));
        Assert.False(Directory.Exists(b4));

        Assert.True(Directory.Exists(c1));
        Assert.False(Directory.Exists(c2));
    }

    [Fact]
    public async Task RunCleanupAsync_SkipsLockedServiceBackups()
    {
        var now = new DateTime(2026, 6, 15, 12, 0, 0);
        var lockedSvc = CreateService("LockedSvc", maxBackupsToKeep: 1);
        await _serviceRepo.InsertAsync(lockedSvc);

        var d1 = CreateBackupDir(lockedSvc.ServiceName, "2026-06-15_100000", 512);
        var d2 = CreateBackupDir(lockedSvc.ServiceName, "2026-01-01_100000", 512);

        var lockRegistry = new ServiceUpgradeLockRegistry();
        Assert.True(lockRegistry.TryAcquire(lockedSvc.Id));
        try
        {
            var options = new ServiceKeeperOptions
            {
                BackupsRootDir = _backupsRoot,
                Retention = new RetentionOptions
                {
                    MaxBackupsPerService = 1,
                    MinBackupsToKeep = 1,
                    BackupRetentionDays = 7,
                    UpgradeLogRetentionDays = 0,
                    NotificationRecordRetentionDays = 0
                }
            };

            using var sp = BuildServiceProvider();
            var manager = new RetentionCleanupManager(
                sp.GetRequiredService<IServiceScopeFactory>(),
                lockRegistry,
                new PathGuard(Options.Create(options)),
                options,
                NullLogger<RetentionCleanupManager>.Instance,
                clock: () => now);

            var summary = await manager.RunCleanupAsync();

            Assert.True(summary.IsSuccess);
            Assert.Equal(1, summary.SkippedLockedServiceCount);
            Assert.Equal(0, summary.DeletedBackupCount);
            Assert.True(Directory.Exists(d1));
            Assert.True(Directory.Exists(d2));
        }
        finally
        {
            lockRegistry.Release(lockedSvc.Id);
        }
    }

    [Fact]
    public async Task RunCleanupAsync_SkipsNtfsJunctionAndNeverDeletesExternalDirectory()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var now = new DateTime(2026, 6, 15, 12, 0, 0);
        var svc = CreateService("JunctionSvc", maxBackupsToKeep: 1);
        await _serviceRepo.InsertAsync(svc);

        var validNewest = CreateBackupDir(svc.ServiceName, "2026-06-15_100000", 256);

        // 构造外部敏感目录及哨兵文件
        var externalTarget = Path.Combine(_tempRoot, "external-sensitive");
        Directory.CreateDirectory(externalTarget);
        var sentinelFile = Path.Combine(externalTarget, "keep-me.txt");
        await File.WriteAllTextAsync(sentinelFile, "DO_NOT_DELETE");

        // 在服务备份目录下挂接一个伪装成老时间戳的 NTFS Junction
        var svcBackupRoot = Path.Combine(_backupsRoot, svc.ServiceName);
        var junctionDir = Path.Combine(svcBackupRoot, "2020-01-01_000000");
        CreateNtfsJunction(junctionDir, externalTarget);
        _junctionsToRemove.Add(junctionDir);

        var options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            Retention = new RetentionOptions
            {
                MaxBackupsPerService = 1,
                MinBackupsToKeep = 1,
                BackupRetentionDays = 1,
                UpgradeLogRetentionDays = 0,
                NotificationRecordRetentionDays = 0
            }
        };

        using var sp = BuildServiceProvider();
        var manager = new RetentionCleanupManager(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new ServiceUpgradeLockRegistry(),
            new PathGuard(Options.Create(options)),
            options,
            NullLogger<RetentionCleanupManager>.Instance,
            clock: () => now);

        var summary = await manager.RunCleanupAsync();

        Assert.True(summary.IsSuccess);
        Assert.Equal(0, summary.DeletedBackupCount);
        Assert.True(Directory.Exists(validNewest));
        Assert.True(Directory.Exists(externalTarget));
        Assert.True(File.Exists(sentinelFile));
        Assert.Equal("DO_NOT_DELETE", await File.ReadAllTextAsync(sentinelFile));
    }

    [Fact]
    public async Task RunCleanupAsync_CleansExpiredTerminalUpgradeLogsAndNotifications_NeverDeletesInProgressLogs()
    {
        var now = new DateTime(2026, 6, 15, 12, 0, 0);
        var svcId = Guid.NewGuid();

        // 过期终态（应删除）
        var oldSucceeded = CreateUpgradeLog(svcId, UpgradeStatusEnum.Succeeded, now.AddDays(-100), now.AddDays(-100));
        var oldFailed = CreateUpgradeLog(svcId, UpgradeStatusEnum.Failed, now.AddDays(-95), now.AddDays(-95));
        var oldRolledBack = CreateUpgradeLog(svcId, UpgradeStatusEnum.RolledBack, now.AddDays(-91), now.AddDays(-91));

        // 过期但仍在进行中（绝不可删除！）
        var oldPending = CreateUpgradeLog(svcId, UpgradeStatusEnum.Pending, now.AddDays(-120), null);
        var oldDeploying = CreateUpgradeLog(svcId, UpgradeStatusEnum.Deploying, now.AddDays(-120), null);
        var oldHealthChecking = CreateUpgradeLog(svcId, UpgradeStatusEnum.HealthChecking, now.AddDays(-120), null);

        // 未过期终态（应保留）
        var recentSucceeded = CreateUpgradeLog(svcId, UpgradeStatusEnum.Succeeded, now.AddDays(-10), now.AddDays(-10));

        await _upgradeLogRepo.InsertManyAsync(new List<ServiceUpgradeLogEntity>
        {
            oldSucceeded, oldFailed, oldRolledBack,
            oldPending, oldDeploying, oldHealthChecking,
            recentSucceeded
        });

        // 通知历史：1 条过期应删，1 条新鲜应保留
        var oldNotify = CreateNotificationRecord(now.AddDays(-45));
        var freshNotify = CreateNotificationRecord(now.AddDays(-5));
        await _notifyRepo.InsertManyAsync(new List<NotificationRecordEntity> { oldNotify, freshNotify });

        var options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            Retention = new RetentionOptions
            {
                Enabled = true,
                MaxBackupsPerService = 10,
                MinBackupsToKeep = 1,
                BackupRetentionDays = 30,
                UpgradeLogRetentionDays = 90,
                NotificationRecordRetentionDays = 30
            }
        };

        using var sp = BuildServiceProvider();
        var manager = new RetentionCleanupManager(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new ServiceUpgradeLockRegistry(),
            new PathGuard(Options.Create(options)),
            options,
            NullLogger<RetentionCleanupManager>.Instance,
            clock: () => now);

        var summary = await manager.RunCleanupAsync();

        Assert.True(summary.IsSuccess);
        Assert.Equal(3, summary.DeletedUpgradeLogCount);
        Assert.Equal(1, summary.DeletedNotificationRecordCount);

        var remainingLogs = await _upgradeLogRepo._DbQueryable.ToListAsync();
        Assert.Equal(4, remainingLogs.Count);
        Assert.Contains(remainingLogs, x => x.Id == oldPending.Id);
        Assert.Contains(remainingLogs, x => x.Id == oldDeploying.Id);
        Assert.Contains(remainingLogs, x => x.Id == oldHealthChecking.Id);
        Assert.Contains(remainingLogs, x => x.Id == recentSucceeded.Id);

        var remainingNotifies = await _notifyRepo._DbQueryable.ToListAsync();
        var keptNotify = Assert.Single(remainingNotifies);
        Assert.Equal(freshNotify.Id, keptNotify.Id);

        // 验证缓存的最近一次摘要可读取
        var cached = manager.GetLastSummary();
        Assert.NotNull(cached);
        Assert.Equal(3, cached!.DeletedUpgradeLogCount);
        Assert.Equal(1, cached.DeletedNotificationRecordCount);
    }

    [Fact]
    public async Task RunRetentionCleanupAsync_ConcurrentManualTrigger_ThrowsImmediatelyWithoutQueueing_AndAllowsRetryAfterFinish()
    {
        var now = new DateTime(2026, 6, 15, 12, 0, 0);
        var options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            Retention = new RetentionOptions
            {
                Enabled = true,
                MaxBackupsPerService = 5,
                MinBackupsToKeep = 1,
                BackupRetentionDays = 30,
                UpgradeLogRetentionDays = 0,
                NotificationRecordRetentionDays = 0
            }
        };

        var enteredFirstCleanup = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirstCleanup = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        using var sp = BuildServiceProvider();
        var gatingScopeFactory = new GatingServiceScopeFactory(
            sp.GetRequiredService<IServiceScopeFactory>(),
            onCreateFirstScope: () =>
            {
                enteredFirstCleanup.TrySetResult();
                releaseFirstCleanup.Task.GetAwaiter().GetResult();
            });

        var manager = new RetentionCleanupManager(
            gatingScopeFactory,
            new ServiceUpgradeLockRegistry(),
            new PathGuard(Options.Create(options)),
            options,
            NullLogger<RetentionCleanupManager>.Instance,
            clock: () => now);

        var monitorAppService = new ServiceMonitorAppService(
            _serviceRepo,
            new ServiceMonitorStore(),
            new NoOpMonitorPoller(),
            new ServiceLogReader(new PathGuard(Options.Create(options))),
            new NoOpNssmExecutor(),
            new NoOpAppHealthProbe(),
            manager);

        // 1. 预取消令牌应立即抛出 OperationCanceledException
        using var preCancelled = new CancellationTokenSource();
        preCancelled.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            monitorAppService.RunRetentionCleanupAsync(preCancelled.Token));

        // 2. 启动首个清理任务并等待其占用清理锁
        var firstRunTask = Task.Run(() => manager.RunCleanupAsync(CancellationToken.None));
        await enteredFirstCleanup.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // 3. 并发手动触发必须立即抛出 UserFriendlyException（不排队阻塞）
        var sw = Stopwatch.StartNew();
        var busyEx = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            monitorAppService.RunRetentionCleanupAsync(CancellationToken.None));
        sw.Stop();
        Assert.Contains("轮转清理正在执行中", busyEx.Message);
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(2), $"并发手动触发不应排队等待，实际耗时：{sw.ElapsedMilliseconds}ms");

        // 4. 放行首个清理任务并等待完成
        releaseFirstCleanup.TrySetResult();
        var firstSummary = await firstRunTask.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(firstSummary.IsSuccess);

        // 5. 完成后再次手动触发应正常成功
        var secondRun = await monitorAppService.RunRetentionCleanupAsync(CancellationToken.None);
        Assert.True(secondRun.IsSuccess);
    }

    private ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddScoped<ISqlSugarRepository<ManagedServiceEntity, Guid>>(_ => _serviceRepo);
        services.AddScoped<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>(_ => _upgradeLogRepo);
        services.AddScoped<ISqlSugarRepository<NotificationRecordEntity, Guid>>(_ => _notifyRepo);
        return services.BuildServiceProvider();
    }

    private ManagedServiceEntity CreateService(string serviceName, int? maxBackupsToKeep)
    {
        return new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = serviceName,
            DisplayName = serviceName,
            WorkDirectory = _tempRoot,
            ExecutablePath = "App.exe",
            StdoutLogPath = Path.Combine(_tempRoot, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_tempRoot, "logs", "stderr.log"),
            MaxBackupsToKeep = maxBackupsToKeep
        };
    }

    private string CreateBackupDir(string serviceName, string backupId, int payloadBytes)
    {
        var dir = Path.Combine(_backupsRoot, serviceName, backupId);
        Directory.CreateDirectory(dir);
        var payload = new byte[payloadBytes];
        File.WriteAllBytes(Path.Combine(dir, ServiceBackupManager.BackupArchiveFileName), payload);
        return dir;
    }

    private static ServiceUpgradeLogEntity CreateUpgradeLog(
        Guid serviceId,
        UpgradeStatusEnum status,
        DateTime startedAt,
        DateTime? finishedAt)
    {
        return new ServiceUpgradeLogEntity(Guid.NewGuid())
        {
            ServiceId = serviceId,
            ServiceName = "AuditSvc",
            OperationType = UpgradeOperationTypeEnum.Upgrade,
            Status = status,
            StartedAt = startedAt,
            FinishedAt = finishedAt,
            CreationTime = startedAt
        };
    }

    private static NotificationRecordEntity CreateNotificationRecord(DateTime sentAt)
    {
        return new NotificationRecordEntity(Guid.NewGuid())
        {
            ChannelId = Guid.NewGuid(),
            ChannelName = "TestChannel",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Title = "Alert",
            Content = "Body",
            IsSuccess = true,
            SentAt = sentAt,
            CreationTime = sentAt
        };
    }

    private static void CreateNtfsJunction(string junctionPath, string targetPath)
    {
        using var proc = Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c mklink /J \"{junctionPath}\" \"{targetPath}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        })!;
        proc.WaitForExit(10000);
        if (proc.ExitCode != 0)
        {
            throw new InvalidOperationException($"创建测试 NTFS Junction 失败：{proc.StandardError.ReadToEnd()}");
        }
    }

    private sealed class SimpleDbContext : ISqlSugarDbContext
    {
        public SimpleDbContext(ISqlSugarClient client) => SqlSugarClient = client;
        public ISqlSugarClient SqlSugarClient { get; set; }
        public void BackupDataBase() { }
    }

    private sealed class SimpleDbContextProvider : ISugarDbContextProvider<ISqlSugarDbContext>
    {
        private readonly ISqlSugarDbContext _dbContext;
        public SimpleDbContextProvider(ISqlSugarDbContext dbContext) => _dbContext = dbContext;
        public Task<ISqlSugarDbContext> GetDbContextAsync() => Task.FromResult(_dbContext);
    }

    private sealed class GatingServiceScopeFactory : IServiceScopeFactory
    {
        private readonly IServiceScopeFactory _inner;
        private readonly Action _onCreateFirstScope;
        private int _calls;

        public GatingServiceScopeFactory(IServiceScopeFactory inner, Action onCreateFirstScope)
        {
            _inner = inner;
            _onCreateFirstScope = onCreateFirstScope;
        }

        public IServiceScope CreateScope()
        {
            if (Interlocked.Increment(ref _calls) == 1)
            {
                _onCreateFirstScope();
            }

            return _inner.CreateScope();
        }
    }

    private sealed class NoOpMonitorPoller : IServiceMonitorPoller
    {
        public Task<IReadOnlyList<ServiceMonitorSnapshot>> PollAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ServiceMonitorSnapshot>>(Array.Empty<ServiceMonitorSnapshot>());
    }

    private sealed class NoOpAppHealthProbe : IAppHealthProbe
    {
        public Task<AppHealthProbeResult> ProbeAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new AppHealthProbeResult { Enabled = false, IsHealthy = true });
    }

    private sealed class NoOpNssmExecutor : INssmExecutor
    {
        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });
        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmStatusResult { Status = ServiceStatusEnum.Running });
    }
}
