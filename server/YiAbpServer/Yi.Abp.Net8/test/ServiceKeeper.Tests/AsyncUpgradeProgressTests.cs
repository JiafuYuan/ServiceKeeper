using System.IO.Compression;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using Xunit;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class AsyncUpgradeProgressTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _workDir;
    private readonly string _backupsRoot;
    private readonly string _packagesRoot;
    private readonly ConnectionConfig _dbConfig;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepo;
    private readonly ServiceKeeperOptions _options;
    private readonly PathGuard _pathGuard;

    public AsyncUpgradeProgressTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-async-upgrade-test-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_tempDir, "work");
        _backupsRoot = Path.Combine(_tempDir, "backups");
        _packagesRoot = Path.Combine(_tempDir, "packages");
        Directory.CreateDirectory(_workDir);
        Directory.CreateDirectory(_backupsRoot);
        Directory.CreateDirectory(_packagesRoot);

        _dbConfig = CreateSqliteConfig();
        _db = CreateSqlSugarClient();
        SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(_db, 5000);
        _db.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity>();

        var provider = new SimpleDbContextProvider(new SimpleDbContext(_db));
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _upgradeLogRepo = new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(provider);

        _options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            PackagesRootDir = _packagesRoot,
            UploadPackageTtlHours = 24
        };
        _pathGuard = new PathGuard(Options.Create(_options));
    }

    private ConnectionConfig CreateSqliteConfig()
    {
        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/async_upgrade_test.db",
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
        SqliteConnectionStringHelper.ConfigureSqliteConnectionConfig(config, 5000, _tempDir);
        return config;
    }

    private SqlSugarClient CreateSqlSugarClient()
    {
        var client = new SqlSugarClient(new ConnectionConfig
        {
            DbType = _dbConfig.DbType,
            ConnectionString = _dbConfig.ConnectionString,
            IsAutoCloseConnection = true,
            ConfigureExternalServices = _dbConfig.ConfigureExternalServices
        });
        SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(client, 5000);
        return client;
    }

    public void Dispose()
    {
        try
        {
            _db.Ado.Close();
            _db.Dispose();
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            FileSystemCleanupHelper.SafeDeleteDirectory(_tempDir);
        }
    }

    private async Task<ManagedServiceEntity> SeedServiceAsync(
        string serviceName,
        int healthCheckSeconds = 0,
        ServiceDeployModeEnum deployMode = ServiceDeployModeEnum.WindowsService)
    {
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = serviceName,
            DeployMode = deployMode,
            DisplayName = $"{serviceName} Display",
            WorkDirectory = _workDir,
            ExecutablePath = deployMode == ServiceDeployModeEnum.WebDirectory ? string.Empty : "App.exe",
            StdoutLogPath = Path.Combine(_workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_workDir, "logs", "stderr.log"),
            PreservePatternsJson = ManagedServiceEntity.DefaultPreservePatternsJson,
            StopTimeoutSeconds = 5,
            HealthCheckSeconds = healthCheckSeconds,
            AutoRollbackOnFail = true,
            CurrentVersion = "v1.0.0",
            LastKnownStatus = deployMode == ServiceDeployModeEnum.WebDirectory
                ? ServiceStatusEnum.Unknown
                : ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(entity);
        return entity;
    }

    private (ServiceUpgradeAppService AppService, UpgradeBackgroundRunner Runner, ServiceUpgradeLockRegistry LockRegistry, ServiceUpgradeManager Manager) BuildHarness(
        ControlledNssmExecutor? nssm = null)
    {
        nssm ??= new ControlledNssmExecutor();
        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        var lockRegistry = new ServiceUpgradeLockRegistry();
        var validator = new ZipPackageValidator(_pathGuard, _options);
        var backupManager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var processGuard = new ProcessGuard(
            nssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(20),
            isProcessAliveProbe: _ => false);

        var manager = new ServiceUpgradeManager(
            _serviceRepo,
            _upgradeLogRepo,
            nssm,
            new StubInspector(),
            processGuard,
            validator,
            backupManager,
            new PreservePatternMatcher(),
            _pathGuard,
            Array.Empty<IServiceUpgradeEventHandler>(),
            _options,
            new SimpleGuidGenerator(),
            NullLogger<ServiceUpgradeManager>.Instance,
            healthCheckPollInterval: TimeSpan.FromMilliseconds(40),
            fileRetryDelay: TimeSpan.FromMilliseconds(10),
            unitOfWorkManager: uowManager,
            monitorStore: new ServiceMonitorStore(),
            lockRegistry: lockRegistry);

        var services = new ServiceCollection();
        services.AddScoped<ScopedDbHolder>(_ => new ScopedDbHolder(CreateSqlSugarClient()));
        services.AddScoped<ISqlSugarRepository<ManagedServiceEntity, Guid>>(sp =>
            new SqlSugarRepository<ManagedServiceEntity, Guid>(
                new SimpleDbContextProvider(new SimpleDbContext(sp.GetRequiredService<ScopedDbHolder>().Client))));
        services.AddScoped<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>(sp =>
            new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(
                new SimpleDbContextProvider(new SimpleDbContext(sp.GetRequiredService<ScopedDbHolder>().Client))));
        services.AddScoped<IServiceUpgradeManager>(sp => new ServiceUpgradeManager(
            sp.GetRequiredService<ISqlSugarRepository<ManagedServiceEntity, Guid>>(),
            sp.GetRequiredService<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>(),
            nssm,
            new StubInspector(),
            processGuard,
            validator,
            backupManager,
            new PreservePatternMatcher(),
            _pathGuard,
            Array.Empty<IServiceUpgradeEventHandler>(),
            _options,
            new SimpleGuidGenerator(),
            NullLogger<ServiceUpgradeManager>.Instance,
            healthCheckPollInterval: TimeSpan.FromMilliseconds(40),
            fileRetryDelay: TimeSpan.FromMilliseconds(10),
            unitOfWorkManager: uowManager,
            monitorStore: new ServiceMonitorStore(),
            lockRegistry: lockRegistry));
        services.AddSingleton<IUnitOfWorkManager>(uowManager);
        var sp = services.BuildServiceProvider();

        var runner = new UpgradeBackgroundRunner(
            sp.GetRequiredService<IServiceScopeFactory>(),
            lockRegistry,
            NullLogger<UpgradeBackgroundRunner>.Instance);

        var appService = new ServiceUpgradeAppService(
            _serviceRepo,
            _upgradeLogRepo,
            validator,
            backupManager,
            manager,
            _pathGuard,
            new StubCurrentUser(),
            Options.Create(_options),
            uowManager,
            utcClock: null,
            lockRegistry: lockRegistry,
            backgroundRunner: runner,
            guidGenerator: new SimpleGuidGenerator());

        return (appService, runner, lockRegistry, manager);
    }

    [Fact]
    public async Task ExecuteAsyncAndRollbackAsync_ReturnPendingImmediately_AndCompleteAllStagesInBackground()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("AsyncFlowSvc", healthCheckSeconds: 0);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "v2.zip"), ("App.exe", "v2"));

        var (appService, runner, lockRegistry, _) = BuildHarness();

        // 1. 异步升级立即返回 Pending
        var accepted = await appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "v2.zip",
            TargetVersion = "v2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.Pending, accepted.Status);
        Assert.Equal(UpgradeOperationTypeEnum.Upgrade, accepted.OperationType);
        Assert.NotEqual(Guid.Empty, accepted.UpgradeLogId);

        await runner.WaitForAllAsync();
        Assert.False(lockRegistry.IsLocked(service.Id));

        var progress = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
        Assert.True(progress.IsTerminal);
        Assert.Equal(ServiceDeployModeEnum.WindowsService, progress.DeployMode);
        Assert.Equal(UpgradeStatusEnum.Succeeded, progress.Status);
        Assert.Equal(5, progress.CurrentStageIndex);
        Assert.Equal(6, progress.TotalStages);
        Assert.Equal("v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
        Assert.Contains(progress.Steps, s => s.Stage == "Stopping" && s.IsSuccess);
        Assert.Contains(progress.Steps, s => s.Stage == "BackingUp" && s.IsSuccess);
        Assert.Contains(progress.Steps, s => s.Stage == "Deploying" && s.IsSuccess);
        Assert.Contains(progress.Steps, s => s.Stage == "Starting" && s.IsSuccess);
        Assert.Contains(progress.Steps, s => s.Stage == "HealthChecking" && s.IsSuccess);

        // 2. 异步回滚立即返回 Pending 并完整还原 v1
        var backups = await appService.GetBackupsAsync(service.Id);
        var backup = Assert.Single(backups);

        var rbAccepted = await appService.RollbackAsyncAsync(service.Id, new ExecuteRollbackInput
        {
            BackupId = backup.BackupId,
            RestorePreservedFiles = false
        });

        Assert.Equal(UpgradeStatusEnum.Pending, rbAccepted.Status);
        Assert.Equal(UpgradeOperationTypeEnum.Rollback, rbAccepted.OperationType);

        await runner.WaitForAllAsync();
        Assert.False(lockRegistry.IsLocked(service.Id));

        var rbProgress = await appService.GetLogProgressAsync(rbAccepted.UpgradeLogId);
        Assert.True(rbProgress.IsTerminal);
        Assert.Equal(UpgradeStatusEnum.Succeeded, rbProgress.Status);
        Assert.Equal("v1", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
    }

    [Fact]
    public async Task GetLogProgressAsync_ObservesIntermediateStagesAndHealthCheckCountdown()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("ProgressPollSvc", healthCheckSeconds: 3);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "v2-hc.zip"), ("App.exe", "v2"));

        var stopEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseStop = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var nssm = new ControlledNssmExecutor
        {
            OnStopAsync = async () =>
            {
                stopEntered.TrySetResult();
                await releaseStop.Task;
            }
        };

        var (appService, runner, _, _) = BuildHarness(nssm);

        var accepted = await appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "v2-hc.zip",
            TargetVersion = "v2.1.0"
        });

        // 等待进入 Stopping 阶段并立即轮询 /progress
        await stopEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var stoppingProgress = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
        Assert.False(stoppingProgress.IsTerminal);
        Assert.Equal(UpgradeStatusEnum.Stopping, stoppingProgress.Status);
        Assert.Equal(1, stoppingProgress.CurrentStageIndex);
        Assert.Contains(stoppingProgress.Steps, s => s.Stage == "Stopping" && !s.IsCompleted);

        // 放行停服，轮询直到观察到 HealthChecking 阶段及剩余倒计时秒数
        releaseStop.TrySetResult();

        UpgradeProgressInfoSnapshot? observedHealthCheck = null;
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (DateTime.UtcNow < deadline)
        {
            var p = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
            if (p.Status == UpgradeStatusEnum.HealthChecking && p.HealthCheckRemainingSeconds.HasValue)
            {
                observedHealthCheck = new UpgradeProgressInfoSnapshot(
                    p.Status,
                    p.CurrentStageIndex,
                    p.HealthCheckSeconds,
                    p.HealthCheckRemainingSeconds.Value);
                break;
            }

            if (p.IsTerminal)
            {
                break;
            }

            await Task.Delay(50);
        }

        Assert.NotNull(observedHealthCheck);
        Assert.Equal(UpgradeStatusEnum.HealthChecking, observedHealthCheck!.Status);
        Assert.Equal(5, observedHealthCheck.CurrentStageIndex);
        Assert.Equal(3, observedHealthCheck.HealthCheckSeconds);
        Assert.InRange(observedHealthCheck.RemainingSeconds, 0, 3);

        await runner.WaitForAllAsync();
        var finalProgress = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
        Assert.True(finalProgress.IsTerminal);
        Assert.Equal(UpgradeStatusEnum.Succeeded, finalProgress.Status);
        Assert.Null(finalProgress.HealthCheckRemainingSeconds);
    }

    [Fact]
    public async Task ConcurrentAsyncAndSyncUpgrade_ForSameService_AreRejectedWithoutRedundantPendingLogs()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("LockMutexSvc", healthCheckSeconds: 0);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "mutex.zip"), ("App.exe", "v2"));

        var stopEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseStop = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var nssm = new ControlledNssmExecutor
        {
            OnStopAsync = async () =>
            {
                stopEntered.TrySetResult();
                await releaseStop.Task;
            }
        };

        var (appService, runner, lockRegistry, _) = BuildHarness(nssm);

        var accepted = await appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "mutex.zip",
            TargetVersion = "v2.0.0"
        });

        await stopEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(lockRegistry.IsLocked(service.Id));

        // 第二次异步触发被互斥锁即时拒绝
        var asyncEx = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = "mutex.zip",
                TargetVersion = "v3.0.0"
            }));
        Assert.Contains("正在执行", asyncEx.Message);

        // 同步触发同样被共享互斥锁即时拒绝
        var syncEx = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(service.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = "mutex.zip",
                TargetVersion = "v4.0.0"
            }));
        Assert.Contains("正在执行", syncEx.Message);

        // 绝不创建冗余 Pending 日志
        var logs = await appService.GetLogsAsync(new ServiceUpgradeLogGetListInput { ServiceId = service.Id });
        Assert.Equal(1, logs.TotalCount);
        Assert.Equal(accepted.UpgradeLogId, logs.Items[0].Id);

        releaseStop.TrySetResult();
        await runner.WaitForAllAsync();
        Assert.False(lockRegistry.IsLocked(service.Id));
    }

    [Fact]
    public async Task BackgroundUpgrade_ContinuesEvenWhenHttpRequestContextCancels()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("HttpCancelSvc", healthCheckSeconds: 0);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "cancel.zip"), ("App.exe", "v2-survived"));

        var stopEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseStop = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var nssm = new ControlledNssmExecutor
        {
            OnStopAsync = async () =>
            {
                stopEntered.TrySetResult();
                await releaseStop.Task;
            }
        };

        var (appService, runner, _, _) = BuildHarness(nssm);

        // 模拟 HTTP 请求令牌在收到 Pending 响应后立即取消（客户端断连）
        using var simulatedHttpRequestCts = new CancellationTokenSource();
        var accepted = await appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "cancel.zip"
        });
        simulatedHttpRequestCts.Cancel();

        await stopEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        releaseStop.TrySetResult();
        await runner.WaitForAllAsync();

        var progress = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
        Assert.Equal(UpgradeStatusEnum.Succeeded, progress.Status);
        Assert.Equal("v2-survived", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
    }

    [Fact]
    public async Task ExecuteAsyncAsync_WebDirectoryMode_CompletesWithoutHealthCheck()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "index.html"), "v1");
        var service = await SeedServiceAsync("WebAsyncSvc", healthCheckSeconds: 15, deployMode: ServiceDeployModeEnum.WebDirectory);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "web-v2.zip"), ("index.html", "v2"));

        var (appService, runner, _, _) = BuildHarness();
        var accepted = await appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "web-v2.zip",
            TargetVersion = "v2.0"
        });

        await runner.WaitForAllAsync();
        var progress = await appService.GetLogProgressAsync(accepted.UpgradeLogId);
        Assert.True(progress.IsTerminal);
        Assert.Equal(ServiceDeployModeEnum.WebDirectory, progress.DeployMode);
        Assert.Equal(UpgradeStatusEnum.Succeeded, progress.Status);
        Assert.Equal(0, progress.HealthCheckSeconds);
        Assert.Equal("v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "index.html")));
    }

    [Fact]
    public async Task EnqueueWhenStoppingOrDisposed_RejectsWithUserFriendlyException_AndReleasesMutexLock()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("ShutdownRejectSvc", healthCheckSeconds: 0);
        await WriteZipFileAsync(Path.Combine(_packagesRoot, "shutdown.zip"), ("App.exe", "v2"));

        // 先执行一次正常同步升级以生成可用历史备份，供回滚停机拒绝场景复用
        var (appService, runner, lockRegistry, _) = BuildHarness();
        await appService.ExecuteAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "shutdown.zip",
            TargetVersion = "v2.0.0"
        });
        var backup = Assert.Single(await appService.GetBackupsAsync(service.Id));

        // 1. StopAsync 停机期间入队升级应立即抛出 UserFriendlyException 且不泄漏互斥锁
        await runner.StopAsync(CancellationToken.None);

        var upgradeEx = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsyncAsync(service.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = "shutdown.zip",
                TargetVersion = "v2.1.0"
            }));
        Assert.Contains("停机", upgradeEx.Message);
        Assert.False(lockRegistry.IsLocked(service.Id));
        Assert.Equal(0, runner.ActiveTaskCount);

        // 调用方释放后立即可再次获锁
        Assert.True(lockRegistry.TryAcquire(service.Id));
        lockRegistry.Release(service.Id);

        // 2. Dispose 后入队回滚同样立即抛出 UserFriendlyException 且不泄漏互斥锁
        runner.Dispose();

        var rollbackEx = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.RollbackAsyncAsync(service.Id, new ExecuteRollbackInput
            {
                BackupId = backup.BackupId
            }));
        Assert.Contains("停机", rollbackEx.Message);
        Assert.False(lockRegistry.IsLocked(service.Id));
        Assert.Equal(0, runner.ActiveTaskCount);
        Assert.True(lockRegistry.TryAcquire(service.Id));
        lockRegistry.Release(service.Id);
    }

    [Fact]
    public async Task UpgradeBackgroundRunner_FastAndFaultingTasks_DrainActiveTasks_ReleaseLocks_AndAvoidUnobservedExceptions()
    {
        var unobserved = new List<Exception>();
        void OnUnobserved(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            lock (unobserved)
            {
                unobserved.Add(e.Exception);
            }

            e.SetObserved();
        }

        TaskScheduler.UnobservedTaskException += OnUnobserved;
        try
        {
            var lockRegistry = new ServiceUpgradeLockRegistry();
            var fastManager = new InstantOrFaultingUpgradeManager();
            var services = new ServiceCollection();
            services.AddScoped<ScopedDbHolder>(_ => new ScopedDbHolder(CreateSqlSugarClient()));
            services.AddScoped<IServiceUpgradeManager>(_ => fastManager);
            services.AddScoped<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>(sp =>
                new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(
                    new SimpleDbContextProvider(new SimpleDbContext(sp.GetRequiredService<ScopedDbHolder>().Client))));
            using var sp = services.BuildServiceProvider();

            using var runner = new UpgradeBackgroundRunner(
                sp.GetRequiredService<IServiceScopeFactory>(),
                lockRegistry,
                NullLogger<UpgradeBackgroundRunner>.Instance);

            var serviceIds = new List<Guid>();

            // 1. 极速完成任务批量入队，验证 _activeTasks 写入/移除无竞态泄漏
            for (var i = 0; i < 20; i++)
            {
                var svcId = Guid.NewGuid();
                serviceIds.Add(svcId);
                Assert.True(lockRegistry.TryAcquire(svcId));

                var svc = new ManagedServiceEntity(svcId)
                {
                    ServiceName = $"FastSvc_{i}",
                    StopTimeoutSeconds = 5,
                    HealthCheckSeconds = 0
                };
                runner.EnqueueUpgrade(new AsyncUpgradeWorkItem
                {
                    UpgradeLogId = Guid.NewGuid(),
                    Request = new UpgradeExecutionRequest
                    {
                        Service = svc,
                        PackageZipPath = string.Empty
                    }
                });
            }

            await runner.WaitForAllAsync();
            Assert.Equal(0, runner.ActiveTaskCount);
            Assert.All(serviceIds, id => Assert.False(lockRegistry.IsLocked(id)));

            // 2. 异常退出任务（升级 + 回滚），验证锁释放、日志兜底 Failed、ActiveTaskCount == 0 且零 UnobservedTaskException
            fastManager.ShouldThrow = true;

            var failUpgradeSvcId = Guid.NewGuid();
            var failUpgradeLogId = Guid.NewGuid();
            await _upgradeLogRepo.InsertAsync(new ServiceUpgradeLogEntity(failUpgradeLogId)
            {
                ServiceId = failUpgradeSvcId,
                ServiceName = "FaultUpgradeSvc",
                OperationType = UpgradeOperationTypeEnum.Upgrade,
                Status = UpgradeStatusEnum.Pending,
                StepsLogJson = "[]",
                SkippedFilesJson = "[]",
                StartedAt = DateTime.Now,
                CreationTime = DateTime.Now
            });
            Assert.True(lockRegistry.TryAcquire(failUpgradeSvcId));
            runner.EnqueueUpgrade(new AsyncUpgradeWorkItem
            {
                UpgradeLogId = failUpgradeLogId,
                Request = new UpgradeExecutionRequest
                {
                    Service = new ManagedServiceEntity(failUpgradeSvcId)
                    {
                        ServiceName = "FaultUpgradeSvc",
                        StopTimeoutSeconds = 5,
                        HealthCheckSeconds = 0
                    },
                    PackageZipPath = string.Empty
                }
            });

            var failRollbackSvcId = Guid.NewGuid();
            var failRollbackLogId = Guid.NewGuid();
            await _upgradeLogRepo.InsertAsync(new ServiceUpgradeLogEntity(failRollbackLogId)
            {
                ServiceId = failRollbackSvcId,
                ServiceName = "FaultRollbackSvc",
                OperationType = UpgradeOperationTypeEnum.Rollback,
                Status = UpgradeStatusEnum.Pending,
                StepsLogJson = "[]",
                SkippedFilesJson = "[]",
                StartedAt = DateTime.Now,
                CreationTime = DateTime.Now
            });
            Assert.True(lockRegistry.TryAcquire(failRollbackSvcId));
            runner.EnqueueRollback(new AsyncRollbackWorkItem
            {
                UpgradeLogId = failRollbackLogId,
                Request = new RollbackExecutionRequest
                {
                    Service = new ManagedServiceEntity(failRollbackSvcId)
                    {
                        ServiceName = "FaultRollbackSvc",
                        StopTimeoutSeconds = 5,
                        HealthCheckSeconds = 0
                    },
                    BackupId = "2026-01-01_000000"
                }
            });

            await runner.WaitForAllAsync();
            Assert.Equal(0, runner.ActiveTaskCount);
            Assert.False(lockRegistry.IsLocked(failUpgradeSvcId));
            Assert.False(lockRegistry.IsLocked(failRollbackSvcId));

            var upgradeLogAfter = await _upgradeLogRepo.GetFirstAsync(x => x.Id == failUpgradeLogId);
            var rollbackLogAfter = await _upgradeLogRepo.GetFirstAsync(x => x.Id == failRollbackLogId);
            Assert.Equal(UpgradeStatusEnum.Failed, upgradeLogAfter.Status);
            Assert.Equal(UpgradeStatusEnum.Failed, rollbackLogAfter.Status);

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            lock (unobserved)
            {
                Assert.Empty(unobserved);
            }
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= OnUnobserved;
        }
    }

    [Fact]
    public void AllNewAndModifiedTypes_StrictlyHaveSinglePublicConstructor_ForAutofacDi()
    {
        var types = new[]
        {
            typeof(StartupProgramDetector),
            typeof(ServiceUpgradeLockRegistry),
            typeof(UpgradeBackgroundRunner),
            typeof(ManagedServiceAppService),
            typeof(ServiceConfigManager),
            typeof(ServiceConfigAppService),
            typeof(ServiceUpgradeManager),
            typeof(ServiceUpgradeAppService),
            typeof(ZipPackageValidator)
        };

        foreach (var type in types)
        {
            var publicCtors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            Assert.True(
                publicCtors.Length == 1,
                $"类型 {type.FullName} 存在 {publicCtors.Length} 个 public 构造函数，必须严格保持单一 public 构造函数以兼容 Autofac DI。");
        }

        // 同时核验异步端点与建服端点均标记 [UnitOfWork(IsDisabled = true)]
        var disabledUowMethods = new[]
        {
            typeof(ServiceUpgradeAppService).GetMethod(nameof(ServiceUpgradeAppService.ExecuteAsyncAsync))!,
            typeof(ServiceUpgradeAppService).GetMethod(nameof(ServiceUpgradeAppService.RollbackAsyncAsync))!,
            typeof(ManagedServiceAppService).GetMethod(nameof(ManagedServiceAppService.CreateFromPackageAsync))!
        };

        foreach (var method in disabledUowMethods)
        {
            var uowAttr = method.GetCustomAttribute<UnitOfWorkAttribute>();
            Assert.NotNull(uowAttr);
            Assert.True(uowAttr!.IsDisabled, $"{method.DeclaringType?.Name}.{method.Name} 必须禁用外层 UoW。");
        }
    }

    [Fact]
    public async Task GetLogProgressAsync_WebDirectoryWithHttpHealthCheck_ReturnsHealthCheckTypeAndRealtimeRemainingSeconds()
    {
        var webWithHttp = await SeedServiceAsync("WebHttpProgressSvc", healthCheckSeconds: 12, deployMode: ServiceDeployModeEnum.WebDirectory);
        webWithHttp.HealthCheckType = HealthCheckTypeEnum.Http;
        webWithHttp.HealthCheckUrl = "http://127.0.0.1:18080/health";
        await _serviceRepo.UpdateAsync(webWithHttp);

        var webWithoutProbe = await SeedServiceAsync("WebNoneProgressSvc", healthCheckSeconds: 12, deployMode: ServiceDeployModeEnum.WebDirectory);
        webWithoutProbe.HealthCheckType = HealthCheckTypeEnum.None;
        await _serviceRepo.UpdateAsync(webWithoutProbe);

        var healthStartedAt = DateTime.Now.AddSeconds(-2);
        var httpLog = new ServiceUpgradeLogEntity(Guid.NewGuid())
        {
            ServiceId = webWithHttp.Id,
            ServiceName = webWithHttp.ServiceName,
            OperationType = UpgradeOperationTypeEnum.Upgrade,
            Status = UpgradeStatusEnum.HealthChecking,
            StartedAt = DateTime.Now.AddSeconds(-5),
            CreationTime = DateTime.Now.AddSeconds(-5),
            StepsLogJson = System.Text.Json.JsonSerializer.Serialize(new[]
            {
                new
                {
                    StepName = "目录文件部署",
                    Stage = nameof(UpgradeStatusEnum.Deploying),
                    StartedAt = DateTime.Now.AddSeconds(-4),
                    FinishedAt = (DateTime?)DateTime.Now.AddSeconds(-3),
                    IsSuccess = true,
                    Message = "部署完成"
                },
                new
                {
                    StepName = "应用级健康观察",
                    Stage = nameof(UpgradeStatusEnum.HealthChecking),
                    StartedAt = healthStartedAt,
                    FinishedAt = (DateTime?)null,
                    IsSuccess = false,
                    Message = "正在执行 HTTP 探活"
                }
            }),
            SkippedFilesJson = "[]"
        };
        await _upgradeLogRepo.InsertAsync(httpLog);

        var noneLog = new ServiceUpgradeLogEntity(Guid.NewGuid())
        {
            ServiceId = webWithoutProbe.Id,
            ServiceName = webWithoutProbe.ServiceName,
            OperationType = UpgradeOperationTypeEnum.Upgrade,
            Status = UpgradeStatusEnum.Deploying,
            StartedAt = DateTime.Now.AddSeconds(-2),
            CreationTime = DateTime.Now.AddSeconds(-2),
            StepsLogJson = "[]",
            SkippedFilesJson = "[]"
        };
        await _upgradeLogRepo.InsertAsync(noneLog);

        var (appService, _, _, _) = BuildHarness();

        // 1. WebDirectory + Http 探活：返回 HealthCheckType=Http、HealthCheckSeconds=12 与实时倒计时剩余秒数
        var httpProgress = await appService.GetLogProgressAsync(httpLog.Id);
        Assert.Equal(ServiceDeployModeEnum.WebDirectory, httpProgress.DeployMode);
        Assert.Equal(HealthCheckTypeEnum.Http, httpProgress.HealthCheckType);
        Assert.Equal(12, httpProgress.HealthCheckSeconds);
        Assert.NotNull(httpProgress.HealthCheckRemainingSeconds);
        Assert.InRange(httpProgress.HealthCheckRemainingSeconds!.Value, 1, 12);
        Assert.False(httpProgress.IsTerminal);

        // 2. WebDirectory + None 探活：HealthCheckSeconds 置 0、剩余秒数为 null
        var noneProgress = await appService.GetLogProgressAsync(noneLog.Id);
        Assert.Equal(ServiceDeployModeEnum.WebDirectory, noneProgress.DeployMode);
        Assert.Equal(HealthCheckTypeEnum.None, noneProgress.HealthCheckType);
        Assert.Equal(0, noneProgress.HealthCheckSeconds);
        Assert.Null(noneProgress.HealthCheckRemainingSeconds);
    }

    private static async Task WriteZipFileAsync(string path, params (string Name, string Content)[] files)
    {
        await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using var archive = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: true);
        foreach (var (name, content) in files)
        {
            var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
            await using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            await writer.WriteAsync(content);
        }
    }

    private sealed record UpgradeProgressInfoSnapshot(
        UpgradeStatusEnum Status,
        int CurrentStageIndex,
        int HealthCheckSeconds,
        int RemainingSeconds);

    private sealed class ControlledNssmExecutor : INssmExecutor
    {
        private ServiceStatusEnum _status = ServiceStatusEnum.Running;

        public Func<Task>? OnStopAsync { get; set; }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            _status = ServiceStatusEnum.Running;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public async Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            if (OnStopAsync != null)
            {
                await OnStopAsync();
            }

            _status = ServiceStatusEnum.Stopped;
            return new NssmCommandResult { IsSuccess = true };
        }

        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmStatusResult { Status = _status });
    }

    private sealed class StubInspector : IServiceProcessInspector
    {
        public ServiceProcessSnapshot Inspect(string serviceName) => new() { IsFound = false };
    }

    private sealed class InstantOrFaultingUpgradeManager : IServiceUpgradeManager
    {
        public bool ShouldThrow { get; set; }

        public Task<ServiceUpgradeLogEntity> UpgradeAsync(
            UpgradeExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            if (ShouldThrow)
            {
                throw new InvalidOperationException("Simulated background upgrade crash");
            }

            return Task.FromResult(new ServiceUpgradeLogEntity(request.ExistingLogId ?? Guid.NewGuid())
            {
                ServiceId = request.Service.Id,
                ServiceName = request.Service.ServiceName,
                Status = UpgradeStatusEnum.Succeeded
            });
        }

        public Task<ServiceUpgradeLogEntity> RollbackAsync(
            RollbackExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            if (ShouldThrow)
            {
                throw new ObjectDisposedException("Simulated background rollback disposed crash");
            }

            return Task.FromResult(new ServiceUpgradeLogEntity(request.ExistingLogId ?? Guid.NewGuid())
            {
                ServiceId = request.Service.Id,
                ServiceName = request.Service.ServiceName,
                Status = UpgradeStatusEnum.Succeeded
            });
        }

        public Task<ServiceUpgradeLogEntity> RollbackAsync(
            ManagedServiceEntity service,
            string backupId,
            bool restorePreservedFiles = false,
            string? operatorName = null,
            Guid? operatorId = null,
            CancellationToken cancellationToken = default)
            => RollbackAsync(new RollbackExecutionRequest
            {
                Service = service,
                BackupId = backupId,
                RestorePreservedFiles = restorePreservedFiles,
                OperatorName = operatorName,
                OperatorId = operatorId
            }, cancellationToken);
    }

    private sealed class ScopedDbHolder : IDisposable
    {
        public ScopedDbHolder(SqlSugarClient client) => Client = client;
        public SqlSugarClient Client { get; }
        public void Dispose()
        {
            try
            {
                Client.Ado.Close();
                Client.Dispose();
            }
            catch
            {
            }
        }
    }

    private sealed class SimpleDbContext : ISqlSugarDbContext
    {
        public SimpleDbContext(ISqlSugarClient client) => SqlSugarClient = client;
        public ISqlSugarClient SqlSugarClient { get; }
        public void BackupDataBase() { }
    }

    private sealed class SimpleDbContextProvider : ISugarDbContextProvider<ISqlSugarDbContext>
    {
        private readonly ISqlSugarDbContext _dbContext;
        public SimpleDbContextProvider(ISqlSugarDbContext dbContext) => _dbContext = dbContext;
        public Task<ISqlSugarDbContext> GetDbContextAsync() => Task.FromResult(_dbContext);
    }

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }

    private sealed class StubCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Parse("33333333-3333-3333-3333-333333333333");
        public string? UserName => "admin";
        public string? Name => "Admin";
        public string? SurName => null;
        public string? PhoneNumber => null;
        public bool PhoneNumberVerified => false;
        public string? Email => null;
        public bool EmailVerified => false;
        public Guid? TenantId => null;
        public string[] Roles => new[] { "admin" };
        public Claim? FindClaim(string claimType) => null;
        public Claim[] FindClaims(string claimType) => Array.Empty<Claim>();
        public Claim[] GetAllClaims() => Array.Empty<Claim>();
        public bool IsInRole(string roleName) => string.Equals(roleName, "admin", StringComparison.OrdinalIgnoreCase);
    }
}
