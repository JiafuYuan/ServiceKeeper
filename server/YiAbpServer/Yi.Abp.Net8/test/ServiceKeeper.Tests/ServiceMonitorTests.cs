using System.ComponentModel;
using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Xunit;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Shared.Consts;
using Yi.Framework.Rbac.Domain.Shared.Enums;
using Yi.Framework.Rbac.SqlSugarCore.DataSeeds;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class ServiceMonitorTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<MenuAggregateRoot> _menuRepo;

    public ServiceMonitorTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-monitor-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/monitor-test.db",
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
        _db.CodeFirst.InitTables<ManagedServiceEntity, MenuAggregateRoot, RoleAggregateRoot, RoleMenuEntity>();

        var dbContext = new TestSqlSugarDbContext(_db);
        var provider = new TestSugarDbContextProvider(dbContext);
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _menuRepo = new SqlSugarRepository<MenuAggregateRoot>(provider);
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
            if (Directory.Exists(_tempDir))
            {
                try
                {
                    Directory.Delete(_tempDir, recursive: true);
                }
                catch
                {
                    // 忽略瞬时句柄释放延迟
                }
            }
        }
    }

    [Fact]
    public async Task Poller_UpdatesSnapshotsAndFiresStatusChangeHandlersWithFaultIsolation()
    {
        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "OrderWorker",
            DisplayName = "订单服务",
            WorkDirectory = _tempDir,
            ExecutablePath = "OrderWorker.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "stderr.log"),
            LastKnownStatus = ServiceStatusEnum.Stopped,
            MonitorEnabled = true
        };
        await _serviceRepo.InsertAsync(svc);

        var currentStatus = ServiceStatusEnum.Running;
        var currentPid = 4321;

        var fakeNssm = new DelegateNssmExecutor(name =>
            Task.FromResult(new NssmStatusResult { Status = currentStatus, Message = currentStatus.ToString() }));
        var fakeInspector = new DelegateProcessInspector(name =>
            currentStatus == ServiceStatusEnum.Running
                ? new ServiceProcessSnapshot
                {
                    IsFound = true,
                    ScmStatus = ServiceStatusEnum.Running,
                    Pid = currentPid,
                    IsProcessAlive = true,
                    WorkingSetMb = 128.5,
                    ProcessStartTime = DateTime.Now.AddMinutes(-10)
                }
                : new ServiceProcessSnapshot { IsFound = true, ScmStatus = ServiceStatusEnum.Stopped });

        var recordedEvents = new List<ServiceStatusChangedEvent>();
        var store = new ServiceMonitorStore();
        store.MarkEngineStarted(10);

        using var sp = BuildServiceProvider(
            fakeNssm,
            fakeInspector,
            new ThrowingStatusChangeHandler(),
            new RecordingStatusChangeHandler(recordedEvents));

        var poller = new ServiceMonitorPoller(
            sp.GetRequiredService<IServiceScopeFactory>(),
            store,
            NullLogger<ServiceMonitorPoller>.Instance);

        // 第一轮：Stopped -> Running，应触发边沿事件并写入内存快照与数据库
        var firstPoll = await poller.PollAllAsync();
        var snap1 = Assert.Single(firstPoll);
        Assert.Equal(ServiceStatusEnum.Running, snap1.Status);
        Assert.Equal(ServiceStatusEnum.Stopped, snap1.PreviousStatus);
        Assert.Equal(4321, snap1.Pid);
        Assert.True(snap1.IsProcessAlive);
        Assert.Equal(128.5, snap1.WorkingSetMb);
        Assert.NotNull(snap1.LastStatusChangedTime);

        Assert.Single(recordedEvents);
        Assert.Equal(ServiceStatusEnum.Stopped, recordedEvents[0].PreviousStatus);
        Assert.Equal(ServiceStatusEnum.Running, recordedEvents[0].CurrentStatus);

        var dbRow1 = await _db.Queryable<ManagedServiceEntity>().FirstAsync(x => x.Id == svc.Id);
        Assert.Equal(ServiceStatusEnum.Running, dbRow1.LastKnownStatus);
        Assert.Equal(4321, dbRow1.LastPid);

        // 第二轮：状态与 PID 未变化 -> 不重复触发状态变更事件
        await poller.PollAllAsync();
        Assert.Single(recordedEvents);

        // 第三轮：Running -> Stopped -> 再次触发边沿变化事件并清空 PID
        currentStatus = ServiceStatusEnum.Stopped;
        var thirdPoll = await poller.PollAllAsync();
        var snap3 = Assert.Single(thirdPoll);
        Assert.Equal(ServiceStatusEnum.Stopped, snap3.Status);
        Assert.Equal(ServiceStatusEnum.Running, snap3.PreviousStatus);
        Assert.Null(snap3.Pid);
        Assert.False(snap3.IsProcessAlive);
        Assert.Equal(2, recordedEvents.Count);
        Assert.Equal(ServiceStatusEnum.Running, recordedEvents[1].PreviousStatus);
        Assert.Equal(ServiceStatusEnum.Stopped, recordedEvents[1].CurrentStatus);
        Assert.Equal(3, store.GetEngineState().TotalPollCycles);
    }

    [Fact]
    public async Task Poller_IsolatesSingleServiceProbeException_DoesNotInterruptOtherServices()
    {
        var badSvc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "BrokenSvc",
            DisplayName = "异常服务",
            WorkDirectory = _tempDir,
            ExecutablePath = "broken.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "b_out.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "b_err.log"),
            LastKnownStatus = ServiceStatusEnum.NotInstalled,
            MonitorEnabled = true
        };
        var goodSvc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "HealthySvc",
            DisplayName = "健康服务",
            WorkDirectory = _tempDir,
            ExecutablePath = "healthy.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "h_out.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "h_err.log"),
            LastKnownStatus = ServiceStatusEnum.NotInstalled,
            MonitorEnabled = true
        };
        await _serviceRepo.InsertManyAsync(new List<ManagedServiceEntity> { badSvc, goodSvc });

        var fakeNssm = new DelegateNssmExecutor(name =>
        {
            if (name == "BrokenSvc")
            {
                throw new InvalidOperationException("模拟 NSSM 探测崩溃");
            }

            return Task.FromResult(new NssmStatusResult { Status = ServiceStatusEnum.Running });
        });

        var fakeInspector = new DelegateProcessInspector(name =>
            new ServiceProcessSnapshot
            {
                IsFound = true,
                ScmStatus = ServiceStatusEnum.Running,
                Pid = 9999,
                IsProcessAlive = true,
                WorkingSetMb = 64.0
            });

        var store = new ServiceMonitorStore();
        using var sp = BuildServiceProvider(fakeNssm, fakeInspector);
        var poller = new ServiceMonitorPoller(
            sp.GetRequiredService<IServiceScopeFactory>(),
            store,
            NullLogger<ServiceMonitorPoller>.Instance);

        var snapshots = await poller.PollAllAsync();
        Assert.Equal(2, snapshots.Count);

        var badSnap = Assert.Single(snapshots, s => s.ServiceName == "BrokenSvc");
        Assert.Equal(ServiceStatusEnum.Error, badSnap.Status);
        Assert.Contains("模拟 NSSM 探测崩溃", badSnap.LastError);

        // [m-3] 异常进入 Error 状态必须同步回写数据库 LastKnownStatus = Error 与 LastCheckTime
        var badDbRow = await _db.Queryable<ManagedServiceEntity>().FirstAsync(x => x.Id == badSvc.Id);
        Assert.Equal(ServiceStatusEnum.Error, badDbRow.LastKnownStatus);
        Assert.Null(badDbRow.LastPid);
        Assert.NotNull(badDbRow.LastCheckTime);

        var goodSnap = Assert.Single(snapshots, s => s.ServiceName == "HealthySvc");
        Assert.Equal(ServiceStatusEnum.Running, goodSnap.Status);
        Assert.Equal(9999, goodSnap.Pid);
        Assert.True(goodSnap.IsProcessAlive);
    }

    [Fact]
    public async Task Poller_WhenMonitorDisabled_ClearsTransientProcessMetricsAndError()
    {
        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "PausedMonitorSvc",
            DisplayName = "停用监控服务",
            WorkDirectory = _tempDir,
            ExecutablePath = "app.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "out.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "err.log"),
            LastKnownStatus = ServiceStatusEnum.Running,
            LastPid = 8888,
            MonitorEnabled = false
        };
        await _serviceRepo.InsertAsync(svc);

        var store = new ServiceMonitorStore();
        store.UpsertSnapshot(new ServiceMonitorSnapshot
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            DisplayName = svc.DisplayName,
            MonitorEnabled = true,
            Status = ServiceStatusEnum.Running,
            Pid = 8888,
            IsProcessAlive = true,
            WorkingSetMb = 256.5,
            ProcessStartTime = DateTime.Now.AddHours(-1),
            LastError = "stale error"
        });

        var fakeNssm = new DelegateNssmExecutor(_ => Task.FromResult(new NssmStatusResult { Status = ServiceStatusEnum.Running }));
        var fakeInspector = new DelegateProcessInspector(_ => new ServiceProcessSnapshot());
        using var sp = BuildServiceProvider(fakeNssm, fakeInspector);
        var poller = new ServiceMonitorPoller(
            sp.GetRequiredService<IServiceScopeFactory>(),
            store,
            NullLogger<ServiceMonitorPoller>.Instance);

        var snapshots = await poller.PollAllAsync();
        var snap = Assert.Single(snapshots);
        Assert.False(snap.MonitorEnabled);
        Assert.Null(snap.Pid);
        Assert.False(snap.IsProcessAlive);
        Assert.Null(snap.WorkingSetMb);
        Assert.Null(snap.ProcessStartTime);
        Assert.Null(snap.LastError);
    }

    [Fact]
    public void ProcessInspector_EnrichProcessMetricsCore_IsolatesHasExitedFailureAndPreservesMemoryAndStartTime()
    {
        var expectedStart = new DateTime(2026, 12, 28, 8, 0, 0);
        var snapshot = new ServiceProcessSnapshot
        {
            IsFound = true,
            ScmStatus = ServiceStatusEnum.Running,
            Pid = 1234
        };

        // 模拟非管理员调用 HasExited 触发 Win32Exception(Access Denied)，但 WorkingSet64 与 StartTime 可采集
        WindowsServiceProcessInspector.EnrichProcessMetricsCore(
            snapshot,
            getHasExited: () => throw new Win32Exception(5, "Access is denied"),
            getWorkingSet64: () => 64L * 1024 * 1024,
            getStartTime: () => expectedStart);

        Assert.True(snapshot.IsProcessAlive);
        Assert.Equal(64.0, snapshot.WorkingSetMb);
        Assert.Equal(expectedStart, snapshot.ProcessStartTime);
    }

    [Fact]
    public void MergeSnapshot_WhenUseEntityStatus_EliminatesStalePidWithExitedMisleadingState()
    {
        var now = DateTime.Now;
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "MergeTestSvc",
            DisplayName = "合并测试",
            WorkDirectory = _tempDir,
            ExecutablePath = "app.exe",
            MonitorEnabled = true,
            LastKnownStatus = ServiceStatusEnum.Stopped,
            LastPid = 5555,
            LastCheckTime = now
        };

        var olderSnapshot = new ServiceMonitorSnapshot
        {
            ServiceId = entity.Id,
            ServiceName = entity.ServiceName,
            Status = ServiceStatusEnum.Running,
            Pid = 5555,
            IsProcessAlive = true,
            LastCheckTime = now.AddSeconds(-10)
        };

        // 1. useEntityStatus=true 且非运行态（Stopped）：Pid 必须置 null，IsProcessAlive 为 false
        var stoppedDto = ServiceMonitorAppService.MergeSnapshot(entity, olderSnapshot, now);
        Assert.Equal(ServiceStatusEnum.Stopped, stoppedDto.Status);
        Assert.Null(stoppedDto.Pid);
        Assert.False(stoppedDto.IsProcessAlive);

        // 2. useEntityStatus=true 且为 Running 且有有效 PID：IsProcessAlive 为 true（不再出现非空 PID + 已退出）
        entity.LastKnownStatus = ServiceStatusEnum.Running;
        var runningDto = ServiceMonitorAppService.MergeSnapshot(entity, olderSnapshot, now);
        Assert.Equal(ServiceStatusEnum.Running, runningDto.Status);
        Assert.Equal(5555, runningDto.Pid);
        Assert.True(runningDto.IsProcessAlive);

        // 3. useEntityStatus=true 且为 Paused/Error：Pid 置 null，IsProcessAlive 为 false
        entity.LastKnownStatus = ServiceStatusEnum.Paused;
        var pausedDto = ServiceMonitorAppService.MergeSnapshot(entity, olderSnapshot, now);
        Assert.Null(pausedDto.Pid);
        Assert.False(pausedDto.IsProcessAlive);
    }

    [Fact]
    public void MergeSnapshot_WhenHealthCheckTypeSwitchesBetweenHttpAndTcp_ClearsStaleHealthMessageAndLatency()
    {
        var now = DateTime.Now;
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "HealthSwitchSvc",
            DisplayName = "探活切换测试",
            WorkDirectory = _tempDir,
            ExecutablePath = "app.exe",
            MonitorEnabled = true,
            LastKnownStatus = ServiceStatusEnum.Running,
            HealthCheckType = HealthCheckTypeEnum.Tcp,
            HealthCheckTcpHost = "127.0.0.1",
            HealthCheckTcpPort = 8080
        };

        var staleHttpSnapshot = new ServiceMonitorSnapshot
        {
            ServiceId = entity.Id,
            ServiceName = entity.ServiceName,
            Status = ServiceStatusEnum.Running,
            HealthCheckType = HealthCheckTypeEnum.Http,
            AppHealthStatus = AppHealthProbeConsts.StatusHealthy,
            AppHealthLatencyMs = 42,
            AppHealthMessage = "HTTP 200 正常",
            AppHealthCheckedAt = now.AddSeconds(-5)
        };

        // Http -> Tcp 切换后，绝不残留旧 HTTP 探活消息与耗时
        var switchedToTcp = ServiceMonitorAppService.MergeSnapshot(entity, staleHttpSnapshot, now);
        Assert.Equal(HealthCheckTypeEnum.Tcp, switchedToTcp.HealthCheckType);
        Assert.Equal(AppHealthProbeConsts.StatusUnknown, switchedToTcp.AppHealthStatus);
        Assert.Null(switchedToTcp.AppHealthLatencyMs);
        Assert.Null(switchedToTcp.AppHealthMessage);
        Assert.Null(switchedToTcp.AppHealthCheckedAt);

        // 反向 Tcp -> Http 切换同样复位
        entity.HealthCheckType = HealthCheckTypeEnum.Http;
        var staleTcpSnapshot = new ServiceMonitorSnapshot
        {
            ServiceId = entity.Id,
            ServiceName = entity.ServiceName,
            Status = ServiceStatusEnum.Running,
            HealthCheckType = HealthCheckTypeEnum.Tcp,
            AppHealthStatus = AppHealthProbeConsts.StatusHealthy,
            AppHealthLatencyMs = 9,
            AppHealthMessage = "TCP 127.0.0.1:8080 连通",
            AppHealthCheckedAt = now.AddSeconds(-3)
        };

        var switchedToHttp = ServiceMonitorAppService.MergeSnapshot(entity, staleTcpSnapshot, now);
        Assert.Equal(HealthCheckTypeEnum.Http, switchedToHttp.HealthCheckType);
        Assert.Equal(AppHealthProbeConsts.StatusUnknown, switchedToHttp.AppHealthStatus);
        Assert.Null(switchedToHttp.AppHealthLatencyMs);
        Assert.Null(switchedToHttp.AppHealthMessage);
        Assert.Null(switchedToHttp.AppHealthCheckedAt);

        // 匹配同类型时正常保留快照字段
        var matchedHttp = ServiceMonitorAppService.MergeSnapshot(entity, staleHttpSnapshot, now);
        Assert.Equal(AppHealthProbeConsts.StatusHealthy, matchedHttp.AppHealthStatus);
        Assert.Equal(42, matchedHttp.AppHealthLatencyMs);
        Assert.Equal("HTTP 200 正常", matchedHttp.AppHealthMessage);
        Assert.Equal(staleHttpSnapshot.AppHealthCheckedAt, matchedHttp.AppHealthCheckedAt);
    }

    [Fact]
    public async Task Poller_WhenHealthCheckTypeSwitchesInPassiveMode_ClearsStaleHealthFields()
    {
        var now = DateTime.Now;
        var webSvc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WebPassiveSwitchSvc",
            DisplayName = "Web 被动切换",
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            WorkDirectory = _tempDir,
            ExecutablePath = string.Empty,
            StdoutLogPath = Path.Combine(_tempDir, "logs", "w_out.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "w_err.log"),
            MonitorEnabled = false,
            HealthCheckType = HealthCheckTypeEnum.Tcp,
            HealthCheckTcpHost = "127.0.0.1",
            HealthCheckTcpPort = 9000,
            LastKnownStatus = ServiceStatusEnum.Unknown
        };
        var winSvc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WinPassiveSwitchSvc",
            DisplayName = "Win 被动切换",
            DeployMode = ServiceDeployModeEnum.WindowsService,
            WorkDirectory = _tempDir,
            ExecutablePath = "app.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "s_out.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "s_err.log"),
            MonitorEnabled = false,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:9001/health",
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertManyAsync(new List<ManagedServiceEntity> { webSvc, winSvc });

        var store = new ServiceMonitorStore();
        store.UpsertSnapshot(new ServiceMonitorSnapshot
        {
            ServiceId = webSvc.Id,
            ServiceName = webSvc.ServiceName,
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            HealthCheckType = HealthCheckTypeEnum.Http,
            AppHealthStatus = AppHealthProbeConsts.StatusHealthy,
            AppHealthLatencyMs = 55,
            AppHealthMessage = "旧 HTTP 探活正常",
            AppHealthCheckedAt = now.AddMinutes(-1)
        });
        store.UpsertSnapshot(new ServiceMonitorSnapshot
        {
            ServiceId = winSvc.Id,
            ServiceName = winSvc.ServiceName,
            DeployMode = ServiceDeployModeEnum.WindowsService,
            HealthCheckType = HealthCheckTypeEnum.Tcp,
            AppHealthStatus = AppHealthProbeConsts.StatusHealthy,
            AppHealthLatencyMs = 15,
            AppHealthMessage = "旧 TCP 探活正常",
            AppHealthCheckedAt = now.AddMinutes(-1)
        });

        var fakeNssm = new DelegateNssmExecutor(_ => Task.FromResult(new NssmStatusResult { Status = ServiceStatusEnum.Running }));
        var fakeInspector = new DelegateProcessInspector(_ => new ServiceProcessSnapshot());
        using var sp = BuildServiceProvider(fakeNssm, fakeInspector);
        var poller = new ServiceMonitorPoller(
            sp.GetRequiredService<IServiceScopeFactory>(),
            store,
            NullLogger<ServiceMonitorPoller>.Instance);

        var snapshots = await poller.PollAllAsync();
        Assert.Equal(2, snapshots.Count);

        var webSnap = Assert.Single(snapshots, s => s.ServiceId == webSvc.Id);
        Assert.Equal(HealthCheckTypeEnum.Tcp, webSnap.HealthCheckType);
        Assert.Equal(AppHealthProbeConsts.StatusUnknown, webSnap.AppHealthStatus);
        Assert.Null(webSnap.AppHealthLatencyMs);
        Assert.Null(webSnap.AppHealthMessage);
        Assert.Null(webSnap.AppHealthCheckedAt);

        var winSnap = Assert.Single(snapshots, s => s.ServiceId == winSvc.Id);
        Assert.Equal(HealthCheckTypeEnum.Http, winSnap.HealthCheckType);
        Assert.Equal(AppHealthProbeConsts.StatusUnknown, winSnap.AppHealthStatus);
        Assert.Null(winSnap.AppHealthLatencyMs);
        Assert.Null(winSnap.AppHealthMessage);
        Assert.Null(winSnap.AppHealthCheckedAt);
    }

    [Fact]
    public async Task MenuPureDataSeed_IdempotentIncrementalUpgradeFromM1Database()
    {
        // 1. 模拟已有 M1 旧 SQLite 数据库（仅含“服务托管”/“服务管理”及 4 个 M1 按钮，以及 admin 角色）
        var keeperRootId = Guid.NewGuid();
        var servicesMenuId = Guid.NewGuid();

        var m1Menus = new List<MenuAggregateRoot>
        {
            new(keeperRootId, Guid.Empty)
            {
                MenuName = "服务托管",
                MenuType = MenuTypeEnum.Catalogue,
                Router = "/keeper",
                MenuIcon = "ri:server-line",
                OrderNum = 10,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true,
                IsCache = true
            },
            new(servicesMenuId, keeperRootId)
            {
                MenuName = "服务管理",
                PermissionCode = "keeper:service:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/keeper/services",
                Component = "keeper/services/index",
                RouterName = "KeeperServices",
                MenuIcon = "ri:apps-2-line",
                OrderNum = 1,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true,
                IsCache = true
            },
            new(Guid.NewGuid(), servicesMenuId)
            {
                MenuName = "服务新增",
                PermissionCode = "keeper:service:add",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 100,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true
            },
            new(Guid.NewGuid(), servicesMenuId)
            {
                MenuName = "服务修改",
                PermissionCode = "keeper:service:edit",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 99,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true
            },
            new(Guid.NewGuid(), servicesMenuId)
            {
                MenuName = "服务删除",
                PermissionCode = "keeper:service:remove",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 98,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true
            },
            new(Guid.NewGuid(), servicesMenuId)
            {
                MenuName = "服务控制",
                PermissionCode = "keeper:service:control",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 97,
                MenuSource = MenuSourceEnum.Pure,
                State = true,
                IsShow = true
            }
        };
        await _menuRepo.InsertManyAsync(m1Menus);

        var adminRole = new RoleAggregateRoot
        {
            RoleName = "管理员",
            RoleCode = UserConst.AdminRolesCode,
            OrderNum = 999,
            IsDeleted = false
        };
        await _db.Insertable(adminRole).ExecuteCommandAsync();

        // 2. 在旧 M1 库上执行 M2 MenuPureDataSeed
        var seeder = new MenuPureDataSeed(_menuRepo, new SimpleGuidGenerator());
        await seeder.SeedAsync(new DataSeedContext());

        var afterFirstSeed = await _db.Queryable<MenuAggregateRoot>()
            .Where(x => !x.IsDeleted && x.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();

        // 验证新增了“运行监控”菜单并挂在原有 /keeper 下
        var monitorMenu = Assert.Single(afterFirstSeed, m => m.Router == "/keeper/monitor");
        Assert.Equal(keeperRootId, monitorMenu.ParentId);
        Assert.Equal("运行监控", monitorMenu.MenuName);
        Assert.Equal("keeper/monitor/index", monitorMenu.Component);
        Assert.Equal("keeper:monitor:view", monitorMenu.PermissionCode);

        // 验证在原有“服务管理”下补齐了配置读写按钮权限
        var configReadBtn = Assert.Single(afterFirstSeed, m => m.PermissionCode == "keeper:config:read");
        var configEditBtn = Assert.Single(afterFirstSeed, m => m.PermissionCode == "keeper:config:edit");
        Assert.Equal(servicesMenuId, configReadBtn.ParentId);
        Assert.Equal(servicesMenuId, configEditBtn.ParentId);

        // 验证管理员角色已具备所有 Pure 菜单关联
        var adminLinks = await _db.Queryable<RoleMenuEntity>()
            .Where(rm => rm.RoleId == adminRole.Id)
            .ToListAsync();
        Assert.Equal(afterFirstSeed.Count, adminLinks.Count);

        // 3. 再次执行 SeedAsync 必须严格幂等（零重复插入）
        await seeder.SeedAsync(new DataSeedContext());

        var afterSecondSeed = await _db.Queryable<MenuAggregateRoot>()
            .Where(x => !x.IsDeleted && x.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();
        Assert.Equal(afterFirstSeed.Count, afterSecondSeed.Count);

        var adminLinksAfterSecond = await _db.Queryable<RoleMenuEntity>()
            .Where(rm => rm.RoleId == adminRole.Id)
            .ToListAsync();
        Assert.Equal(adminLinks.Count, adminLinksAfterSecond.Count);
    }

    private ServiceProvider BuildServiceProvider(
        INssmExecutor nssmExecutor,
        IServiceProcessInspector processInspector,
        params IServiceStatusChangeHandler[] handlers)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_serviceRepo);
        services.AddSingleton(nssmExecutor);
        services.AddSingleton(processInspector);
        foreach (var handler in handlers)
        {
            services.AddSingleton(handler);
        }

        return services.BuildServiceProvider();
    }

    private sealed class TestSqlSugarDbContext : ISqlSugarDbContext
    {
        public TestSqlSugarDbContext(ISqlSugarClient client) => SqlSugarClient = client;
        public ISqlSugarClient SqlSugarClient { get; }
        public void BackupDataBase() { }
    }

    private sealed class TestSugarDbContextProvider : ISugarDbContextProvider<ISqlSugarDbContext>
    {
        private readonly ISqlSugarDbContext _context;
        public TestSugarDbContextProvider(ISqlSugarDbContext context) => _context = context;
        public Task<ISqlSugarDbContext> GetDbContextAsync() => Task.FromResult(_context);
    }

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }

    private sealed class DelegateNssmExecutor : INssmExecutor
    {
        private readonly Func<string, Task<NssmStatusResult>> _statusFunc;

        public DelegateNssmExecutor(Func<string, Task<NssmStatusResult>> statusFunc) => _statusFunc = statusFunc;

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
            => _statusFunc(serviceName);
    }

    private sealed class DelegateProcessInspector : IServiceProcessInspector
    {
        private readonly Func<string, ServiceProcessSnapshot> _inspectFunc;
        public DelegateProcessInspector(Func<string, ServiceProcessSnapshot> inspectFunc) => _inspectFunc = inspectFunc;
        public ServiceProcessSnapshot Inspect(string serviceName) => _inspectFunc(serviceName);
    }

    private sealed class ThrowingStatusChangeHandler : IServiceStatusChangeHandler
    {
        public Task HandleAsync(ServiceStatusChangedEvent statusEvent, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("模拟处理器内部异常");
    }

    private sealed class RecordingStatusChangeHandler : IServiceStatusChangeHandler
    {
        private readonly List<ServiceStatusChangedEvent> _events;
        public RecordingStatusChangeHandler(List<ServiceStatusChangedEvent> events) => _events = events;

        public Task HandleAsync(ServiceStatusChangedEvent statusEvent, CancellationToken cancellationToken = default)
        {
            _events.Add(statusEvent);
            return Task.CompletedTask;
        }
    }
}
