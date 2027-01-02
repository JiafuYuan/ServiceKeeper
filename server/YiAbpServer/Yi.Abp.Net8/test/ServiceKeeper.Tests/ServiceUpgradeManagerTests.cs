using System.IO.Compression;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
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
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Shared.Consts;
using Yi.Framework.Rbac.Domain.Shared.Enums;
using Yi.Framework.Rbac.SqlSugarCore.DataSeeds;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class ServiceUpgradeManagerTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _workDir;
    private readonly string _backupsRoot;
    private readonly string _packagesRoot;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _upgradeLogRepo;
    private readonly ServiceKeeperOptions _options;
    private readonly PathGuard _pathGuard;
    private readonly PreservePatternMatcher _preserveMatcher;

    public ServiceUpgradeManagerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-upgrade-test-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_tempDir, "work");
        _backupsRoot = Path.Combine(_tempDir, "backups");
        _packagesRoot = Path.Combine(_tempDir, "packages");
        Directory.CreateDirectory(_workDir);
        Directory.CreateDirectory(_backupsRoot);
        Directory.CreateDirectory(_packagesRoot);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/upgrade_test.db",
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

        _db = new SqlSugarClient(config);
        SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(_db, 5000);
        SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(_db, 5000);
        _db.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity, MenuAggregateRoot, RoleAggregateRoot, RoleMenuEntity>();

        var dbContext = new TestSqlSugarDbContext(_db);
        var provider = new TestSugarDbContextProvider(dbContext);
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _upgradeLogRepo = new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(provider);

        _options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            PackagesRootDir = _packagesRoot
        };
        _pathGuard = new PathGuard(Options.Create(_options));
        _preserveMatcher = new PreservePatternMatcher();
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
        string serviceName = "DemoUpgradeSvc",
        string currentVersion = "v1.0.0",
        int healthCheckSeconds = 1,
        bool autoRollback = true)
    {
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = serviceName,
            DisplayName = $"{serviceName} Display",
            WorkDirectory = _workDir,
            ExecutablePath = "App.exe",
            StdoutLogPath = Path.Combine(_workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_workDir, "logs", "stderr.log"),
            PreservePatternsJson = ManagedServiceEntity.DefaultPreservePatternsJson,
            StopTimeoutSeconds = 5,
            HealthCheckSeconds = healthCheckSeconds,
            AutoRollbackOnFail = autoRollback,
            CurrentVersion = currentVersion,
            LastKnownStatus = ServiceStatusEnum.Running,
            LastPid = 1234
        };
        await _serviceRepo.InsertAsync(entity);
        return entity;
    }

    private string CreatePackageZip(string fileName, Dictionary<string, string> files)
    {
        var zipPath = Path.Combine(_tempDir, fileName);
        using var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var archive = new ZipArchive(fs, ZipArchiveMode.Create);
        foreach (var (relPath, content) in files)
        {
            var entry = archive.CreateEntry(relPath, CompressionLevel.Optimal);
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(content);
        }

        return zipPath;
    }

    private ServiceUpgradeManager BuildManager(
        INssmExecutor nssm,
        IServiceProcessInspector inspector,
        IServiceUpgradeEventHandler[]? handlers = null,
        Func<DateTime>? backupClock = null,
        IUnitOfWorkManager? unitOfWorkManager = null,
        IServiceMonitorStore? monitorStore = null,
        TimeSpan? cleanupTimeoutOverride = null,
        ISqlSugarRepository<ManagedServiceEntity, Guid>? serviceRepoOverride = null)
    {
        var processGuard = new ProcessGuard(
            nssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(20),
            isProcessAliveProbe: _ => false);

        var validator = new ZipPackageValidator(_pathGuard, _options);
        var backupManager = new ServiceBackupManager(
            _pathGuard,
            _options,
            NullLogger<ServiceBackupManager>.Instance,
            clock: backupClock);

        return new ServiceUpgradeManager(
            serviceRepoOverride ?? _serviceRepo,
            _upgradeLogRepo,
            nssm,
            inspector,
            processGuard,
            validator,
            backupManager,
            _preserveMatcher,
            _pathGuard,
            handlers ?? Array.Empty<IServiceUpgradeEventHandler>(),
            _options,
            new SimpleGuidGenerator(),
            NullLogger<ServiceUpgradeManager>.Instance,
            healthCheckPollInterval: TimeSpan.FromMilliseconds(40),
            fileRetryDelay: TimeSpan.FromMilliseconds(10),
            unitOfWorkManager: unitOfWorkManager,
            monitorStore: monitorStore,
            cleanupTimeoutOverride: cleanupTimeoutOverride);
    }

    [Fact]
    public async Task UpgradeAsync_FullPipeline_PreservesLiveConfigAndLogs_SavesNewAndCleansStaging()
    {
        // 准备 v1 现网目录
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "app-binary-v1");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "obsolete.dll"), "old-obsolete");
        Directory.CreateDirectory(Path.Combine(_workDir, "oldsub"));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "oldsub", "legacy.dll"), "legacy");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"env\":\"prod-live\"}");
        Directory.CreateDirectory(Path.Combine(_workDir, "logs"));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "logs", "stdout.log"), "live-log-content");
        Directory.CreateDirectory(Path.Combine(_workDir, "data"));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "data", "state.db"), "live-data");

        var service = await SeedServiceAsync();
        var v2Zip = CreatePackageZip("app-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "app-binary-v2",
            ["new-module.dll"] = "module-v2",
            ["appsettings.json"] = "{\"env\":\"template-v2\"}",
            ["appsettings.Production.json"] = "{\"mode\":\"created-missing\"}"
        });

        var fakeNssm = new MockUpgradeNssmExecutor();
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot
        {
            IsFound = true,
            ScmStatus = fakeNssm.CurrentStatus,
            Pid = fakeNssm.CurrentStatus == ServiceStatusEnum.Running ? 5678 : null,
            IsProcessAlive = fakeNssm.CurrentStatus == ServiceStatusEnum.Running
        });
        var recorderHandler = new RecordingUpgradeEventHandler();
        var throwingHandler = new ThrowingUpgradeEventHandler();

        var manager = BuildManager(fakeNssm, fakeInspector, new IServiceUpgradeEventHandler[] { throwingHandler, recorderHandler });
        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0",
            OperatorName = "admin"
        });

        // 1. 审计日志完整落库
        Assert.Equal(UpgradeStatusEnum.Succeeded, log.Status);
        Assert.Equal(UpgradeOperationTypeEnum.Upgrade, log.OperationType);
        Assert.False(log.AutoRolledBack);
        Assert.Equal("v2.0.0", log.TargetVersion);
        Assert.NotNull(log.BackupPath);
        Assert.NotNull(log.FinishedAt);
        var dbLog = await _upgradeLogRepo.GetFirstAsync(x => x.Id == log.Id);
        Assert.NotNull(dbLog);
        Assert.Equal(UpgradeStatusEnum.Succeeded, dbLog!.Status);

        var steps = JsonSerializer.Deserialize<List<UpgradeStepRecord>>(
            log.StepsLogJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal(6, steps.Count);
        Assert.All(steps, s => Assert.True(s.IsSuccess));
        Assert.Equal(
            new[] { "Pending", "Stopping", "BackingUp", "Deploying", "Starting", "HealthChecking" },
            steps.Select(s => s.Stage).ToArray());

        // 2. 老旧非保留文件与空旧目录已清理，新文件已部署
        Assert.False(File.Exists(Path.Combine(_workDir, "obsolete.dll")));
        Assert.False(Directory.Exists(Path.Combine(_workDir, "oldsub")));
        Assert.Equal("app-binary-v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
        Assert.Equal("module-v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "new-module.dll")));

        // 3. 现网保留文件未被覆盖，且新包同名文件另存为 .new；缺失保留文件被补建；logs/ 和 data/ 完整保留
        Assert.Equal("{\"env\":\"prod-live\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
        Assert.Equal("{\"env\":\"template-v2\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json.new")));
        Assert.Equal("{\"mode\":\"created-missing\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.Production.json")));
        Assert.Equal("live-log-content", await File.ReadAllTextAsync(Path.Combine(_workDir, "logs", "stdout.log")));
        Assert.Equal("live-data", await File.ReadAllTextAsync(Path.Combine(_workDir, "data", "state.db")));

        var skipped = JsonSerializer.Deserialize<List<SkippedPreserveFileRecord>>(
            log.SkippedFilesJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Contains(skipped, s =>
            s.RelativePath == "appsettings.json" &&
            s.Action == SkippedPreserveFileRecord.ActionPreservedAndSavedAsNew &&
            s.NewFileRelativePath == "appsettings.json.new");
        Assert.Contains(skipped, s =>
            s.RelativePath == "appsettings.Production.json" &&
            s.Action == SkippedPreserveFileRecord.ActionCreatedMissingPreserved);

        // 4. 服务记录已更新版本与运行状态
        var dbService = await _serviceRepo.GetFirstAsync(x => x.Id == service.Id);
        Assert.Equal("v2.0.0", dbService!.CurrentVersion);
        Assert.Equal(ServiceStatusEnum.Running, dbService.LastKnownStatus);

        // 5. 暂存 staging 目录已被彻底清理
        var stagingRoot = Path.Combine(_packagesRoot, "staging");
        Assert.True(!Directory.Exists(stagingRoot) || !Directory.EnumerateFileSystemEntries(stagingRoot).Any());

        // 6. 事件留口触发且已隔离坏处理器异常
        Assert.Single(recorderHandler.CompletedEvents);
    }

    [Fact]
    public async Task UpgradeAsync_CrashDuringHealthCheck_TriggersAutoRollbackAndRestoresV1()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "app-binary-v1");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"env\":\"live-untouched\"}");

        var service = await SeedServiceAsync(currentVersion: "v1.0.0", healthCheckSeconds: 1, autoRollback: true);
        var brokenV2Zip = CreatePackageZip("broken-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "broken-binary-v2",
            ["appsettings.json"] = "{\"env\":\"v2-config\"}"
        });

        // 第 1 次启动后健康观察第 2 次轮询模拟崩溃（返回 Stopped），自动回滚重新启动后持续保持 Running
        var startCount = 0;
        var postStartStatusPolls = 0;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () =>
            {
                startCount++;
                postStartStatusPolls = 0;
            },
            CustomGetStatus = current =>
            {
                if (startCount == 1 && current == ServiceStatusEnum.Running)
                {
                    postStartStatusPolls++;
                    if (postStartStatusPolls >= 2)
                    {
                        return ServiceStatusEnum.Stopped;
                    }
                }

                return current;
            }
        };

        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var recorderHandler = new RecordingUpgradeEventHandler();
        var manager = BuildManager(fakeNssm, fakeInspector, new IServiceUpgradeEventHandler[] { recorderHandler });

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = brokenV2Zip,
            TargetVersion = "v2.0.0-bad",
            OperatorName = "admin"
        });

        Assert.Equal(UpgradeStatusEnum.RolledBack, log.Status);
        Assert.True(log.AutoRolledBack);
        Assert.NotNull(log.ErrorMessage);
        Assert.Equal(2, startCount);

        // 程序已还原为 v1，现网 appsettings.json 保持原样，且失败产生的 .new 已被清理
        Assert.Equal("app-binary-v1", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
        Assert.Equal("{\"env\":\"live-untouched\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
        Assert.False(File.Exists(Path.Combine(_workDir, "appsettings.json.new")));

        var dbService = await _serviceRepo.GetFirstAsync(x => x.Id == service.Id);
        Assert.Equal("v1.0.0", dbService!.CurrentVersion);
        Assert.Equal(ServiceStatusEnum.Running, dbService.LastKnownStatus);

        Assert.Single(recorderHandler.RollbackEvents);
        Assert.True(recorderHandler.RollbackEvents[0].AutoRolledBack);
    }

    [Fact]
    public async Task RollbackAsync_SupportsAnyHistoricalBackup_WithAndWithoutPreservedFilesRestore()
    {
        // 初始 v1
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "binary-v1");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"cfg\":\"v1\"}");

        var service = await SeedServiceAsync(serviceName: "RollbackSvc", currentVersion: "v1.0.0", healthCheckSeconds: 0);
        var fakeNssm = new MockUpgradeNssmExecutor();
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });

        var clock = new DateTime(2026, 12, 28, 10, 0, 0);
        var manager = BuildManager(fakeNssm, fakeInspector, backupClock: () => clock);

        // 升级 1：v1 -> v2（生成第 1 个备份：包含 v1）
        var v2Zip = CreatePackageZip("v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "binary-v2",
            ["appsettings.json"] = "{\"cfg\":\"v2\"}"
        });
        var up1 = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0"
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, up1.Status);

        // 升级 2：v2 -> v3（生成第 2 个备份：包含 v2）
        clock = new DateTime(2026, 12, 28, 11, 0, 0);
        var v3Zip = CreatePackageZip("v3.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "binary-v3",
            ["appsettings.json"] = "{\"cfg\":\"v3\"}"
        });
        var up2 = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v3Zip,
            TargetVersion = "v3.0.0"
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, up2.Status);
        Assert.Equal("binary-v3", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));

        // 模拟现网运维在 v3 期间修改了 appsettings.json
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"cfg\":\"prod-latest\"}");

        var backupManager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var backups = await backupManager.ListBackupsAsync("RollbackSvc");
        Assert.Equal(2, backups.Count);
        var v1BackupId = backups.Last().BackupId; // 较早的 v1 备份

        // 回滚 A：默认 restorePreservedFiles = false -> 程序还原为 v1，但保留现网最新 appsettings.json
        var rb1 = await manager.RollbackAsync(service, v1BackupId, restorePreservedFiles: false, operatorName: "admin");
        Assert.Equal(UpgradeOperationTypeEnum.Rollback, rb1.OperationType);
        Assert.Equal(UpgradeStatusEnum.Succeeded, rb1.Status);
        Assert.Equal("binary-v1", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
        Assert.Equal("{\"cfg\":\"prod-latest\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
        var rb1Skipped = JsonSerializer.Deserialize<List<SkippedPreserveFileRecord>>(
            rb1.SkippedFilesJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Contains(rb1Skipped, s =>
            s.RelativePath == "appsettings.json" &&
            s.Action == SkippedPreserveFileRecord.ActionPreservedSkipped);

        // 回滚 B：勾选 restorePreservedFiles = true -> 连同 v1 的 appsettings.json 一并还原
        var rb2 = await manager.RollbackAsync(service, v1BackupId, restorePreservedFiles: true, operatorName: "admin");
        Assert.Equal(UpgradeStatusEnum.Succeeded, rb2.Status);
        Assert.Equal("{\"cfg\":\"v1\"}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
    }

    [Fact]
    public async Task UpgradeAsync_RejectsConcurrentExecutionForSameService()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync(serviceName: "MutexSvc", healthCheckSeconds: 0);
        var zip = CreatePackageZip("mutex.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "v2"
        });

        var stopEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseStop = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var blockingNssm = new MockUpgradeNssmExecutor
        {
            AsyncStopHook = async () =>
            {
                stopEntered.TrySetResult();
                await releaseStop.Task;
            }
        };

        var inspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var manager = BuildManager(blockingNssm, inspector);

        var firstTask = manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = zip,
            TargetVersion = "v2"
        });

        await stopEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // 并发第 2 次请求必须立即被互斥锁拒绝
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            manager.UpgradeAsync(new UpgradeExecutionRequest
            {
                Service = service,
                PackageZipPath = zip,
                TargetVersion = "v3"
            }));
        Assert.Contains("正在执行", ex.Message);

        releaseStop.TrySetResult();
        var firstResult = await firstTask;
        Assert.Equal(UpgradeStatusEnum.Succeeded, firstResult.Status);
    }

    [Fact]
    public async Task ServiceUpgradeAppService_UploadPreflight_AndTokenBindingSandbox()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var svcA = await SeedServiceAsync(serviceName: "UploadSvcA", healthCheckSeconds: 0);
        var svcB = await SeedServiceAsync(serviceName: "UploadSvcB", healthCheckSeconds: 0);

        var nssm = new MockUpgradeNssmExecutor();
        var inspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var manager = BuildManager(nssm, inspector);
        var validator = new ZipPackageValidator(_pathGuard, _options);
        var backupManager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);

        var appService = new ServiceUpgradeAppService(
            _serviceRepo,
            _upgradeLogRepo,
            validator,
            backupManager,
            manager,
            _pathGuard,
            new TestCurrentUser(),
            Options.Create(_options));

        // 1. 上传合法 .zip 返回 PackageToken / SHA256 / 建议剥离顶层目录
        var validBytes = BuildZipBytes(new Dictionary<string, string>
        {
            ["ReleasePkg/App.exe"] = "v2-exe",
            ["ReleasePkg/appsettings.json"] = "{}"
        });
        var uploaded = await appService.UploadPackageAsync(svcA.Id, CreateFormFile("release.zip", validBytes));
        Assert.Equal(32, uploaded.PackageToken.Length);
        Assert.Equal(64, uploaded.Sha256.Length);
        Assert.True(uploaded.SuggestedStripTopLevel);

        // 2. 跨服务复用 PackageToken 必须被拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(svcB.Id, new ExecuteUpgradeInput
            {
                PackageToken = uploaded.PackageToken
            }));

        // 3. 传入任意宿主机绝对路径必须被拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(svcA.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = @"C:\Windows\Temp\evil.zip"
            }));

        // 4. 上传恶意 ZipSlip 包必须被拒绝且不残留上传文件
        var evilBytes = BuildZipBytes(new Dictionary<string, string>
        {
            ["../escape.dll"] = "evil"
        });
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.UploadPackageAsync(svcA.Id, CreateFormFile("evil.zip", evilBytes)));

        var svcAUploadDir = Path.Combine(_packagesRoot, "uploads", svcA.Id.ToString("N"));
        Assert.Single(Directory.EnumerateFiles(svcAUploadDir, "*.zip")); // 仅剩合法上传的 1 个包

        // 5. 使用绑定正确的 PackageToken 执行升级成功并可查询日志与明细
        var detail = await appService.ExecuteAsync(svcA.Id, new ExecuteUpgradeInput
        {
            PackageToken = uploaded.PackageToken,
            TargetVersion = "v2.1.0",
            StripTopLevelDirectory = true
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, detail.Status);

        var pagedLogs = await appService.GetLogsAsync(new ServiceUpgradeLogGetListInput { ServiceId = svcA.Id });
        Assert.Equal(1, pagedLogs.TotalCount);
        var fetchedDetail = await appService.GetLogDetailAsync(detail.Id);
        Assert.Equal(6, fetchedDetail.Steps.Count);
    }

    [Fact]
    public async Task MenuPureDataSeed_IdempotentUpgradeFromM2ToM3()
    {
        var dbContext = new TestSqlSugarDbContext(_db);
        var provider = new TestSugarDbContextProvider(dbContext);
        var menuRepo = new SqlSugarRepository<MenuAggregateRoot, Guid>(provider);

        // 模拟 M2 旧库：仅有 admin 角色及 M2 菜单（无 /keeper/upgrades）
        var adminRole = new RoleAggregateRoot
        {
            RoleName = "管理员",
            RoleCode = UserConst.AdminRolesCode,
            State = true,
            IsDeleted = false
        };
        EntityHelper.TrySetId(adminRole, () => Guid.NewGuid());
        await _db.Insertable(adminRole).ExecuteCommandAsync();

        var keeperRootId = Guid.NewGuid();
        var m2Menus = new List<MenuAggregateRoot>
        {
            new(keeperRootId, Guid.Empty)
            {
                MenuName = "服务托管",
                MenuType = MenuTypeEnum.Catalogue,
                Router = "/keeper",
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsDeleted = false
            },
            new(Guid.NewGuid(), keeperRootId)
            {
                MenuName = "服务管理",
                MenuType = MenuTypeEnum.Menu,
                Router = "/keeper/services",
                Component = "keeper/services/index",
                PermissionCode = "keeper:service:list",
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsDeleted = false
            },
            new(Guid.NewGuid(), keeperRootId)
            {
                MenuName = "运行监控",
                MenuType = MenuTypeEnum.Menu,
                Router = "/keeper/monitor",
                Component = "keeper/monitor/index",
                PermissionCode = "keeper:monitor:view",
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsDeleted = false
            }
        };
        await menuRepo.InsertManyAsync(m2Menus);

        var seeder = new MenuPureDataSeed(menuRepo, new SimpleGuidGenerator());

        // 第一次执行：自动补齐 M3 菜单与权限，并绑定给 admin 角色
        await seeder.SeedAsync(new DataSeedContext());

        var afterFirst = await _db.Queryable<MenuAggregateRoot>()
            .Where(m => !m.IsDeleted && m.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();
        var upgradesMenu = afterFirst.SingleOrDefault(m => m.Router == "/keeper/upgrades");
        Assert.NotNull(upgradesMenu);
        Assert.Equal(keeperRootId, upgradesMenu!.ParentId);
        Assert.Equal("keeper/upgrades/index", upgradesMenu.Component);
        Assert.Equal("keeper:upgrade:list", upgradesMenu.PermissionCode);

        Assert.Single(afterFirst, m => m.PermissionCode == "keeper:upgrade:execute");
        Assert.Single(afterFirst, m => m.PermissionCode == "keeper:upgrade:rollback");

        var firstRoleLinks = await _db.Queryable<RoleMenuEntity>()
            .Where(rm => rm.RoleId == adminRole.Id)
            .ToListAsync();
        Assert.Contains(firstRoleLinks, rm => rm.MenuId == upgradesMenu.Id);

        // 第二次重复执行：完全幂等，无任何冗余菜单或角色映射
        await seeder.SeedAsync(new DataSeedContext());

        var afterSecond = await _db.Queryable<MenuAggregateRoot>()
            .Where(m => !m.IsDeleted && m.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();
        var secondRoleLinks = await _db.Queryable<RoleMenuEntity>()
            .Where(rm => rm.RoleId == adminRole.Id)
            .ToListAsync();

        Assert.Equal(afterFirst.Count, afterSecond.Count);
        Assert.Equal(firstRoleLinks.Count, secondRoleLinks.Count);
    }

    [Fact]
    public async Task UpgradeAsync_CorruptZipFailsAtPending_PersistsFailedLogViaShortNonTransactionalUow()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync(serviceName: "CorruptZipSvc", healthCheckSeconds: 0);
        var corruptZip = Path.Combine(_tempDir, "corrupt.zip");
        await File.WriteAllTextAsync(corruptZip, "not-a-valid-zip-archive");

        var uowManager = new RecordingUnitOfWorkManager();
        var nssm = new MockUpgradeNssmExecutor();
        var inspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var manager = BuildManager(nssm, inspector, unitOfWorkManager: uowManager);

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            manager.UpgradeAsync(new UpgradeExecutionRequest
            {
                Service = service,
                PackageZipPath = corruptZip,
                TargetVersion = "v2.0.0",
                OperatorName = "qa-tester"
            }));

        Assert.Contains("ZIP", ex.Message, StringComparison.OrdinalIgnoreCase);

        // 验证全程使用短生命周期独立非事务 UoW，且全部及时提交释放
        Assert.True(uowManager.BegunRecords.Count >= 3);
        Assert.All(uowManager.BegunRecords, r =>
        {
            Assert.False(r.Options.IsTransactional);
            Assert.True(r.RequiresNew);
            Assert.True(r.Completed);
            Assert.True(r.Disposed);
        });
        Assert.Null(uowManager.Current);

        // 验证失败审计日志已可靠落盘
        var logs = await _upgradeLogRepo.GetListAsync(x => x.ServiceId == service.Id);
        var failedLog = Assert.Single(logs);
        Assert.Equal(UpgradeStatusEnum.Failed, failedLog.Status);
        Assert.False(failedLog.AutoRolledBack);
        Assert.NotNull(failedLog.FinishedAt);
        Assert.Contains("ZIP", failedLog.ErrorMessage ?? string.Empty, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpgradeAsync_ConcurrentDisplayNameEditDuringStart_SucceedsWithoutAutoRollbackAndPreservesEdit()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "app-binary-v1");
        var service = await SeedServiceAsync(serviceName: "ConcurrencySvc", currentVersion: "v1.0.0", healthCheckSeconds: 0);
        var v2Zip = CreatePackageZip("conc-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "app-binary-v2"
        });

        var startCalls = 0;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () =>
            {
                startCalls++;
                // 模拟并发修改数据库中的 DisplayName（刷新 ConcurrencyStamp）
                var concurrent = _serviceRepo.GetFirstAsync(x => x.Id == service.Id).GetAwaiter().GetResult();
                concurrent.DisplayName = "Concurrently Updated Display";
                concurrent.Description = "Updated By Another Operator";
                _serviceRepo.UpdateAsync(concurrent).GetAwaiter().GetResult();
            }
        };

        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot
        {
            IsFound = true,
            ScmStatus = fakeNssm.CurrentStatus,
            Pid = fakeNssm.CurrentStatus == ServiceStatusEnum.Running ? 7777 : null,
            IsProcessAlive = fakeNssm.CurrentStatus == ServiceStatusEnum.Running
        });

        var manager = BuildManager(fakeNssm, fakeInspector);
        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0",
            OperatorName = "admin"
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, log.Status);
        Assert.False(log.AutoRolledBack);
        Assert.Equal(1, startCalls);
        Assert.Equal("app-binary-v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));

        var dbService = await _serviceRepo.GetFirstAsync(x => x.Id == service.Id);
        Assert.Equal("Concurrently Updated Display", dbService.DisplayName);
        Assert.Equal("Updated By Another Operator", dbService.Description);
        Assert.Equal("v2.0.0", dbService.CurrentVersion);
        Assert.Equal(ServiceStatusEnum.Running, dbService.LastKnownStatus);
        Assert.Equal(7777, dbService.LastPid);
    }

    [Fact]
    public async Task UpgradeAsync_PostHealthCheckMetadataFailure_NeverTriggersAutoRollback()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "app-binary-v1");
        var service = await SeedServiceAsync(serviceName: "IsolatedFinalizeSvc", currentVersion: "v1.0.0", healthCheckSeconds: 0);
        var v2Zip = CreatePackageZip("iso-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "app-binary-v2"
        });

        var startCalls = 0;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () => startCalls++
        };
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });

        // 注入在 GetDbContextAsync 时抛异常的故障服务仓储（仅影响最终元数据回写）
        var throwingServiceRepo = new ThrowingOnDbContextServiceRepository(_serviceRepo);
        var manager = BuildManager(fakeNssm, fakeInspector, serviceRepoOverride: throwingServiceRepo);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, log.Status);
        Assert.False(log.AutoRolledBack);
        Assert.Equal(1, startCalls);
        Assert.Equal("app-binary-v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));
    }

    [Fact]
    public async Task UpgradeAsync_RemovesReadOnlyDirectoryAndFiles_AndSafeDeleteRespectsReadOnlyAndJunction()
    {
        // QA 探针 [3C-1]：现网存在带 ReadOnly 属性的旧目录与只读文件
        var oldRoDir = Path.Combine(_workDir, "old-ro-dir");
        Directory.CreateDirectory(oldRoDir);
        var oldRoFile = Path.Combine(oldRoDir, "legacy-ro.dll");
        await File.WriteAllTextAsync(oldRoFile, "legacy-ro");
        File.SetAttributes(oldRoFile, File.GetAttributes(oldRoFile) | FileAttributes.ReadOnly);
        File.SetAttributes(oldRoDir, File.GetAttributes(oldRoDir) | FileAttributes.ReadOnly);
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");

        var service = await SeedServiceAsync(serviceName: "ReadOnlyCleanupSvc", healthCheckSeconds: 0);
        var v2Zip = CreatePackageZip("ro-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "v2"
        });

        var fakeNssm = new MockUpgradeNssmExecutor();
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var manager = BuildManager(fakeNssm, fakeInspector);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, log.Status);
        Assert.False(Directory.Exists(oldRoDir));
        Assert.Equal("v2", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));

        // 验证 SafeDeleteDirectory 能彻底清理只读暂存目录且绝不跟随 NTFS Junction 误删外部目标
        var stagingLikeDir = Path.Combine(_tempDir, "ro-staging-cleanup");
        var nestedRoDir = Path.Combine(stagingLikeDir, "nested-ro");
        Directory.CreateDirectory(nestedRoDir);
        var nestedRoFile = Path.Combine(nestedRoDir, "locked-attr.txt");
        await File.WriteAllTextAsync(nestedRoFile, "ro-content");
        File.SetAttributes(nestedRoFile, File.GetAttributes(nestedRoFile) | FileAttributes.ReadOnly);
        File.SetAttributes(nestedRoDir, File.GetAttributes(nestedRoDir) | FileAttributes.ReadOnly);
        File.SetAttributes(stagingLikeDir, File.GetAttributes(stagingLikeDir) | FileAttributes.ReadOnly);

        string? externalTargetDir = null;
        if (OperatingSystem.IsWindows())
        {
            externalTargetDir = Path.Combine(_tempDir, "external-keep");
            Directory.CreateDirectory(externalTargetDir);
            await File.WriteAllTextAsync(Path.Combine(externalTargetDir, "keep.txt"), "do-not-delete");

            var junctionPath = Path.Combine(stagingLikeDir, "ext-junction");
            var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c mklink /J \"{junctionPath}\" \"{externalTargetDir}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = System.Diagnostics.Process.Start(psi)!;
            await proc.WaitForExitAsync();
            Assert.Equal(0, proc.ExitCode);
        }

        FileSystemCleanupHelper.SafeDeleteDirectory(stagingLikeDir);
        Assert.False(Directory.Exists(stagingLikeDir));
        if (externalTargetDir != null)
        {
            Assert.True(File.Exists(Path.Combine(externalTargetDir, "keep.txt")));
        }
    }

    [Fact]
    public async Task UpgradeAsync_ClientDisconnectDuringHealthCheck_StillCompletesAutoRollbackAndPersistsLog()
    {
        // QA 探针 [3C-4]：HealthChecking 阶段外部 CancellationToken 取消，自动回滚必须隔离令牌完整闭环
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "app-binary-v1");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"env\":\"live\"}");

        var service = await SeedServiceAsync(serviceName: "CancelRollbackSvc", currentVersion: "v1.0.0", healthCheckSeconds: 1, autoRollback: true);
        var v2Zip = CreatePackageZip("cancel-v2.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "app-binary-v2"
        });

        using var externalCts = new CancellationTokenSource();
        var startCount = 0;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () => startCount++,
            CustomGetStatus = current =>
            {
                // 第 1 次启动进入健康检查时模拟客户端断连取消外部 token
                if (startCount == 1 && current == ServiceStatusEnum.Running && !externalCts.IsCancellationRequested)
                {
                    externalCts.Cancel();
                }

                return current;
            }
        };

        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot
        {
            IsFound = true,
            ScmStatus = fakeNssm.CurrentStatus,
            Pid = fakeNssm.CurrentStatus == ServiceStatusEnum.Running ? (startCount == 1 ? 3001 : 4002) : null,
            IsProcessAlive = fakeNssm.CurrentStatus == ServiceStatusEnum.Running
        });
        var recorder = new RecordingUpgradeEventHandler();
        var monitorStore = new ServiceMonitorStore();

        var manager = BuildManager(
            fakeNssm,
            fakeInspector,
            new IServiceUpgradeEventHandler[] { recorder },
            monitorStore: monitorStore,
            cleanupTimeoutOverride: TimeSpan.FromSeconds(10));

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0"
        }, externalCts.Token);

        Assert.True(externalCts.IsCancellationRequested);
        Assert.Equal(UpgradeStatusEnum.RolledBack, log.Status);
        Assert.True(log.AutoRolledBack);
        Assert.Equal(2, startCount);
        Assert.Equal("app-binary-v1", await File.ReadAllTextAsync(Path.Combine(_workDir, "App.exe")));

        var dbLog = await _upgradeLogRepo.GetFirstAsync(x => x.Id == log.Id);
        Assert.NotNull(dbLog);
        Assert.Equal(UpgradeStatusEnum.RolledBack, dbLog!.Status);
        Assert.True(dbLog.AutoRolledBack);

        // Minor-4：同时验证自动回滚后 LastPid 同步回写到 DB 与监控快照
        var dbService = await _serviceRepo.GetFirstAsync(x => x.Id == service.Id);
        Assert.Equal(4002, dbService.LastPid);
        var snapshot = monitorStore.GetSnapshot(service.Id);
        Assert.NotNull(snapshot);
        Assert.Equal(4002, snapshot!.Pid);
        Assert.Equal(ServiceStatusEnum.Running, snapshot.Status);
        Assert.True(snapshot.IsProcessAlive);
        Assert.Single(recorder.RollbackEvents);
    }

    [Fact]
    public async Task EmptyWorkDirectory_SupportsFirstUpgradeAutoRollbackAndManualRollback()
    {
        // 空工作目录（0 文件）首次升级
        Assert.Empty(Directory.EnumerateFileSystemEntries(_workDir));
        var service = await SeedServiceAsync(serviceName: "EmptyWorkDirSvc", currentVersion: "v0.0.0", healthCheckSeconds: 1, autoRollback: true);
        var v1Zip = CreatePackageZip("first-v1.zip", new Dictionary<string, string>
        {
            ["App.exe"] = "first-binary",
            ["appsettings.json"] = "{\"init\":true}"
        });

        // 场景 A：首次升级健康检查失败触发自动回滚至 0 文件备份
        var startCount = 0;
        var pollsAfterStart = 0;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () =>
            {
                startCount++;
                pollsAfterStart = 0;
            },
            CustomGetStatus = current =>
            {
                if (startCount == 1 && current == ServiceStatusEnum.Running)
                {
                    pollsAfterStart++;
                    if (pollsAfterStart >= 2)
                    {
                        return ServiceStatusEnum.Stopped;
                    }
                }

                return current;
            }
        };
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var clock = new DateTime(2026, 12, 29, 10, 0, 0);
        var manager = BuildManager(fakeNssm, fakeInspector, backupClock: () => clock);

        var failedFirst = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v1Zip,
            TargetVersion = "v1.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.RolledBack, failedFirst.Status);
        Assert.True(failedFirst.AutoRolledBack);
        // 新增的非保留程序文件 App.exe 已清理，而保留配置文件 appsettings.json 保留
        Assert.False(File.Exists(Path.Combine(_workDir, "App.exe")));
        Assert.True(File.Exists(Path.Combine(_workDir, "appsettings.json")));

        // 清理残留保留文件回到真正空目录，验证场景 B：手动回滚至 0 文件备份
        File.Delete(Path.Combine(_workDir, "appsettings.json"));
        clock = new DateTime(2026, 12, 29, 11, 0, 0);
        var healthyNssm = new MockUpgradeNssmExecutor();
        var healthyManager = BuildManager(healthyNssm, fakeInspector, backupClock: () => clock);
        service.HealthCheckSeconds = 0;

        var okUpgrade = await healthyManager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v1Zip,
            TargetVersion = "v1.0.0"
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, okUpgrade.Status);
        Assert.True(File.Exists(Path.Combine(_workDir, "App.exe")));

        var backupManager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var backups = await backupManager.ListBackupsAsync("EmptyWorkDirSvc");
        var emptyBackup = backups.First(b => b.BackupId == "2026-12-29_110000");
        Assert.Equal(0, emptyBackup.FileCount);
        Assert.True(emptyBackup.HasValidArchive);

        // 手动回滚（默认不清理保留文件）
        var manualRb = await healthyManager.RollbackAsync(service, emptyBackup.BackupId, restorePreservedFiles: false);
        Assert.Equal(UpgradeStatusEnum.Succeeded, manualRb.Status);
        Assert.False(File.Exists(Path.Combine(_workDir, "App.exe")));
        Assert.True(File.Exists(Path.Combine(_workDir, "appsettings.json")));

        // 手动回滚（勾选同时还原保留文件 -> 连同 appsettings.json 一并清空）
        var manualRbFull = await healthyManager.RollbackAsync(service, emptyBackup.BackupId, restorePreservedFiles: true);
        Assert.Equal(UpgradeStatusEnum.Succeeded, manualRbFull.Status);
        Assert.False(File.Exists(Path.Combine(_workDir, "appsettings.json")));
    }

    [Fact]
    public async Task WebDirectoryMode_SupportsMirrorAndIncrementalOverlayWithoutCallingNssm()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "index.html"), "<h1>v1</h1>");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "old.js"), "legacy");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "cert.pfx"), "live-cert");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "keep-unlisted.txt"), "unlisted-file");

        var service = await SeedServiceAsync(serviceName: "StaticWebPortal", currentVersion: "v1.0.0");
        service.DeployMode = ServiceDeployModeEnum.WebDirectory;
        service.PreservePatternsJson = "[\"**/*.pfx\"]";
        await _serviceRepo.UpdateAsync(service);

        var nssmCalled = false;
        var fakeNssm = new MockUpgradeNssmExecutor
        {
            OnStart = () => nssmCalled = true,
            AsyncStopHook = () =>
            {
                nssmCalled = true;
                return Task.CompletedTask;
            }
        };
        var fakeInspector = new MockProcessInspector(() => new ServiceProcessSnapshot { IsFound = false });
        var clock = new DateTime(2026, 12, 30, 13, 30, 0);
        var manager = BuildManager(fakeNssm, fakeInspector, backupClock: () => clock);

        // 1. 增量覆盖模式：只覆盖/新增包内文件，绝不删除老目录里的其他文件
        var patchZip = CreatePackageZip("web-patch.zip", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v1.1-patch</h1>",
            ["patch.js"] = "patch-code"
        });

        var patchLog = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = patchZip,
            TargetVersion = "v1.1.0",
            IncrementalOverlay = true
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, patchLog.Status);
        Assert.False(nssmCalled);
        Assert.Equal("<h1>v1.1-patch</h1>", await File.ReadAllTextAsync(Path.Combine(_workDir, "index.html")));
        Assert.Equal("patch-code", await File.ReadAllTextAsync(Path.Combine(_workDir, "patch.js")));
        Assert.True(File.Exists(Path.Combine(_workDir, "old.js")));
        Assert.True(File.Exists(Path.Combine(_workDir, "keep-unlisted.txt")));
        Assert.Equal("live-cert", await File.ReadAllTextAsync(Path.Combine(_workDir, "cert.pfx")));

        // 2. 镜像替换模式：清理不在新包中的旧文件，但保留白名单 **/*.pfx 绝不删除
        clock = new DateTime(2026, 12, 30, 13, 35, 0);
        var v2Zip = CreatePackageZip("web-v2.zip", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v2</h1>"
        });

        var mirrorLog = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = service,
            PackageZipPath = v2Zip,
            TargetVersion = "v2.0.0",
            IncrementalOverlay = false
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, mirrorLog.Status);
        Assert.False(nssmCalled);
        Assert.Equal("<h1>v2</h1>", await File.ReadAllTextAsync(Path.Combine(_workDir, "index.html")));
        Assert.False(File.Exists(Path.Combine(_workDir, "old.js")));
        Assert.False(File.Exists(Path.Combine(_workDir, "keep-unlisted.txt")));
        Assert.Equal("live-cert", await File.ReadAllTextAsync(Path.Combine(_workDir, "cert.pfx")));

        // 3. 回滚到 v1.0.0 备份，同样不调用 NSSM
        var rollbackLog = await manager.RollbackAsync(service, "2026-12-30_133000", restorePreservedFiles: false);
        Assert.Equal(UpgradeStatusEnum.Succeeded, rollbackLog.Status);
        Assert.False(nssmCalled);
        Assert.Equal("<h1>v1</h1>", await File.ReadAllTextAsync(Path.Combine(_workDir, "index.html")));
        Assert.True(File.Exists(Path.Combine(_workDir, "old.js")));
        Assert.Equal("live-cert", await File.ReadAllTextAsync(Path.Combine(_workDir, "cert.pfx")));
    }

    [Fact]
    public void DomainManagersAndAppService_StrictlyHaveSinglePublicConstructor()
    {
        var types = new[]
        {
            typeof(ServiceUpgradeManager),
            typeof(ServiceBackupManager),
            typeof(ZipPackageValidator),
            typeof(ServiceUpgradeAppService)
        };

        foreach (var type in types)
        {
            var publicCtors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            Assert.Single(publicCtors);
        }
    }

    private static byte[] BuildZipBytes(Dictionary<string, string> files)
    {
        using var ms = new MemoryStream();
        using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in files)
            {
                var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
                using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
                writer.Write(content);
            }
        }

        return ms.ToArray();
    }

    private static IFormFile CreateFormFile(string fileName, byte[] bytes)
    {
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "file", fileName);
    }

    private sealed class MockUpgradeNssmExecutor : INssmExecutor
    {
        public ServiceStatusEnum CurrentStatus { get; set; } = ServiceStatusEnum.Running;

        public Action? OnStart { get; set; }

        public Func<Task>? AsyncStopHook { get; set; }

        public Func<ServiceStatusEnum, ServiceStatusEnum>? CustomGetStatus { get; set; }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            CurrentStatus = ServiceStatusEnum.Running;
            OnStart?.Invoke();
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public async Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            if (AsyncStopHook != null)
            {
                await AsyncStopHook();
            }

            CurrentStatus = ServiceStatusEnum.Stopped;
            return new NssmCommandResult { IsSuccess = true };
        }

        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            CurrentStatus = ServiceStatusEnum.Running;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            CurrentStatus = ServiceStatusEnum.NotInstalled;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            var effective = CustomGetStatus != null ? CustomGetStatus(CurrentStatus) : CurrentStatus;
            return Task.FromResult(new NssmStatusResult { Status = effective });
        }
    }

    private sealed class MockProcessInspector : IServiceProcessInspector
    {
        private readonly Func<ServiceProcessSnapshot> _factory;

        public MockProcessInspector(Func<ServiceProcessSnapshot> factory)
        {
            _factory = factory;
        }

        public ServiceProcessSnapshot Inspect(string serviceName) => _factory();
    }

    private sealed class RecordingUpgradeEventHandler : IServiceUpgradeEventHandler
    {
        public List<ServiceUpgradeEvent> CompletedEvents { get; } = new();
        public List<ServiceUpgradeEvent> FailedEvents { get; } = new();
        public List<ServiceUpgradeEvent> RollbackEvents { get; } = new();

        public Task OnUpgradeCompletedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            CompletedEvents.Add(upgradeEvent);
            return Task.CompletedTask;
        }

        public Task OnUpgradeFailedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            FailedEvents.Add(upgradeEvent);
            return Task.CompletedTask;
        }

        public Task OnRollbackTriggeredAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            RollbackEvents.Add(upgradeEvent);
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingUpgradeEventHandler : IServiceUpgradeEventHandler
    {
        public Task OnUpgradeCompletedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Simulated M4 alert failure");

        public Task OnUpgradeFailedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Simulated M4 alert failure");

        public Task OnRollbackTriggeredAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Simulated M4 alert failure");
    }

    private sealed class TestSqlSugarDbContext : ISqlSugarDbContext
    {
        public TestSqlSugarDbContext(ISqlSugarClient client) => SqlSugarClient = client;

        public ISqlSugarClient SqlSugarClient { get; set; }

        public void BackupDataBase()
        {
        }
    }

    private sealed class TestSugarDbContextProvider : ISugarDbContextProvider<ISqlSugarDbContext>
    {
        private readonly ISqlSugarDbContext _dbContext;

        public TestSugarDbContextProvider(ISqlSugarDbContext dbContext) => _dbContext = dbContext;

        public Task<ISqlSugarDbContext> GetDbContextAsync() => Task.FromResult(_dbContext);
    }

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Parse("11111111-1111-1111-1111-111111111111");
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

    internal sealed class RecordingUnitOfWorkManager : IUnitOfWorkManager
    {
        public sealed class BegunRecord
        {
            public AbpUnitOfWorkOptions Options { get; init; } = new();
            public bool RequiresNew { get; init; }
            public bool Completed { get; set; }
            public bool Disposed { get; set; }
        }

        private readonly Stack<FakeUnitOfWork> _stack = new();

        public List<BegunRecord> BegunRecords { get; } = new();

        public IUnitOfWork? Current => _stack.Count > 0 ? _stack.Peek() : null;

        public IUnitOfWork Begin(AbpUnitOfWorkOptions options, bool requiresNew = false)
        {
            var record = new BegunRecord { Options = options, RequiresNew = requiresNew };
            BegunRecords.Add(record);
            var uow = new FakeUnitOfWork(options, record, () =>
            {
                if (_stack.Count > 0)
                {
                    _stack.Pop();
                }
            });
            _stack.Push(uow);
            return uow;
        }

        public IUnitOfWork Reserve(string reservationName, bool requiresNew = false)
            => Begin(new AbpUnitOfWorkOptions(), requiresNew);

        public void BeginReserved(string reservationName, AbpUnitOfWorkOptions options)
        {
        }

        public bool TryBeginReserved(string reservationName, AbpUnitOfWorkOptions options) => true;

        private sealed class FakeUnitOfWork : IUnitOfWork
        {
            private readonly BegunRecord _record;
            private readonly Action _onDispose;

            public FakeUnitOfWork(AbpUnitOfWorkOptions options, BegunRecord record, Action onDispose)
            {
                Options = options;
                _record = record;
                _onDispose = onDispose;
            }

            public Guid Id { get; } = Guid.NewGuid();
            public event EventHandler<UnitOfWorkFailedEventArgs>? Failed { add { } remove { } }
            public event EventHandler<UnitOfWorkEventArgs>? Disposed { add { } remove { } }
            public IAbpUnitOfWorkOptions Options { get; }
            public IUnitOfWork? Outer => null;
            public bool IsReserved => false;
            public bool IsDisposed { get; private set; }
            public bool IsCompleted => _record.Completed;
            public string? ReservationName => null;
            public IServiceProvider ServiceProvider => null!;
            public Dictionary<string, object> Items { get; } = new();

            public void SetOuter(IUnitOfWork? outer) { }
            public void Initialize(AbpUnitOfWorkOptions options) { }
            public void Reserve(string reservationName) { }
            public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public Task CompleteAsync(CancellationToken cancellationToken = default)
            {
                _record.Completed = true;
                return Task.CompletedTask;
            }
            public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public void OnCompleted(Func<Task> handler) { }
            public IDatabaseApi? FindDatabaseApi(string key) => null;
            public void AddDatabaseApi(string key, IDatabaseApi api) { }
            public IDatabaseApi GetOrAddDatabaseApi(string key, Func<IDatabaseApi> factory) => factory();
            public ITransactionApi? FindTransactionApi(string key) => null;
            public void AddTransactionApi(string key, ITransactionApi api) { }
            public ITransactionApi GetOrAddTransactionApi(string key, Func<ITransactionApi> factory) => factory();
            public void AddOrReplaceLocalEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null) { }
            public void AddOrReplaceDistributedEvent(UnitOfWorkEventRecord eventRecord, Predicate<UnitOfWorkEventRecord>? replacementSelector = null) { }

            public void Dispose()
            {
                if (!IsDisposed)
                {
                    IsDisposed = true;
                    _record.Disposed = true;
                    _onDispose();
                }
            }
        }
    }

    private sealed class ThrowingOnDbContextServiceRepository : SqlSugarRepository<ManagedServiceEntity, Guid>
    {
        public ThrowingOnDbContextServiceRepository(ISqlSugarRepository<ManagedServiceEntity, Guid> inner)
            : base(new NullProvider())
        {
            _ = inner;
        }

        public override Task<ISqlSugarClient> GetDbContextAsync()
            => throw new InvalidOperationException("Simulated post-health-check DB failure");

        private sealed class NullProvider : ISugarDbContextProvider<ISqlSugarDbContext>
        {
            public Task<ISqlSugarDbContext> GetDbContextAsync()
                => throw new InvalidOperationException("Simulated post-health-check DB failure");
        }
    }
}
