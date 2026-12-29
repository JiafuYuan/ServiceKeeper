using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Xunit;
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

public class AlertDispatcherTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _workDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<NotificationChannelEntity, Guid> _channelRepo;
    private readonly ISqlSugarRepository<NotificationRecordEntity, Guid> _recordRepo;
    private readonly ISqlSugarRepository<MenuAggregateRoot> _menuRepo;
    private readonly ServiceLogReader _logReader;

    public AlertDispatcherTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-alert-dispatcher-test-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_tempDir, "svc-work");
        Directory.CreateDirectory(Path.Combine(_workDir, "logs"));

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/alert-dispatcher.db",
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
        _db.CodeFirst.InitTables(
            typeof(ManagedServiceEntity),
            typeof(NotificationChannelEntity),
            typeof(NotificationRecordEntity),
            typeof(MenuAggregateRoot),
            typeof(RoleAggregateRoot),
            typeof(RoleMenuEntity));

        var dbContext = new SimpleDbContext(_db);
        var provider = new SimpleDbContextProvider(dbContext);
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _channelRepo = new SqlSugarRepository<NotificationChannelEntity, Guid>(provider);
        _recordRepo = new SqlSugarRepository<NotificationRecordEntity, Guid>(provider);
        _menuRepo = new SqlSugarRepository<MenuAggregateRoot>(provider);

        var options = Options.Create(new ServiceKeeperOptions());
        _logReader = new ServiceLogReader(new PathGuard(options));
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

    private async Task<ManagedServiceEntity> SeedServiceAsync(string name = "BillingSvc")
    {
        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = name,
            DisplayName = $"{name} 展示名",
            WorkDirectory = _workDir,
            ExecutablePath = "app.exe",
            StdoutLogPath = Path.Combine(_workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_workDir, "logs", "stderr.log"),
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(svc);
        return svc;
    }

    private async Task<NotificationChannelEntity> SeedChannelAsync(
        string name,
        NotificationChannelTypeEnum channelType,
        int cooldownMinutes,
        params AlertEventTypeEnum[] events)
    {
        var ch = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = name,
            ChannelType = channelType,
            IsEnabled = true,
            CooldownMinutes = cooldownMinutes,
            ConfigJson = "{}",
            SubscribedEventsJson = JsonSerializer.Serialize(events.Select(e => e.ToString()).ToArray())
        };
        await _channelRepo.InsertAsync(ch);
        return ch;
    }

    private ServiceProvider BuildServiceProvider(
        ServiceUpgradeManagerTests.RecordingUnitOfWorkManager uowManager,
        params INotificationChannel[] channels)
    {
        var services = new ServiceCollection();
        services.AddScoped<ISugarDbContextProvider<ISqlSugarDbContext>>(_ =>
        {
            var scopedClient = _db.CopyNew();
            SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(scopedClient, 5000);
            return new SimpleDbContextProvider(new SimpleDbContext(scopedClient));
        });
        services.AddScoped<ISqlSugarRepository<ManagedServiceEntity, Guid>>(sp =>
            new SqlSugarRepository<ManagedServiceEntity, Guid>(
                sp.GetRequiredService<ISugarDbContextProvider<ISqlSugarDbContext>>()));
        services.AddScoped<ISqlSugarRepository<NotificationChannelEntity, Guid>>(sp =>
            new SqlSugarRepository<NotificationChannelEntity, Guid>(
                sp.GetRequiredService<ISugarDbContextProvider<ISqlSugarDbContext>>()));
        services.AddScoped<ISqlSugarRepository<NotificationRecordEntity, Guid>>(sp =>
            new SqlSugarRepository<NotificationRecordEntity, Guid>(
                sp.GetRequiredService<ISugarDbContextProvider<ISqlSugarDbContext>>()));
        services.AddSingleton<IServiceLogReader>(_logReader);
        services.AddSingleton<IGuidGenerator>(new SimpleGuidGenerator());
        services.AddSingleton<IUnitOfWorkManager>(uowManager);
        foreach (var ch in channels)
        {
            services.AddSingleton(ch);
        }

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task DispatchEvent_ExtractsRecent20ErrorLogLinesWithStderrFirstStdoutFallbackAndGracefulDegradation()
    {
        var svc = await SeedServiceAsync("LogTestSvc");
        await SeedChannelAsync(
            "全事件通道",
            NotificationChannelTypeEnum.Feishu,
            cooldownMinutes: 0,
            AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            AlertEventTypeEnum.RestartFailed,
            AlertEventTypeEnum.UpgradeSucceeded,
            AlertEventTypeEnum.UpgradeFailed,
            AlertEventTypeEnum.RollbackTriggered,
            AlertEventTypeEnum.ServiceRecovered);

        var mockChannel = new FakeNotificationChannel(NotificationChannelTypeEnum.Feishu);
        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        using var sp = BuildServiceProvider(uowManager, mockChannel);
        var dispatcher = new AlertDispatcher(
            sp.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AlertDispatcher>.Instance);

        // 1. stderr 存在 30 行 -> 仅截取最近 20 行（第 11..30 行）
        var stderrLines = Enumerable.Range(1, 30).Select(i => $"STDERR-LINE-{i:D2}").ToArray();
        await File.WriteAllLinesAsync(svc.StderrLogPath!, stderrLines, Encoding.UTF8);
        await File.WriteAllTextAsync(svc.StdoutLogPath!, "STDOUT-FALLBACK-CONTENT", Encoding.UTF8);

        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            DisplayName = svc.DisplayName,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Reason = "进程意外终止"
        });

        var msg1 = Assert.Single(mockChannel.ReceivedMessages);
        Assert.Contains("LogTestSvc", msg1.Content);
        Assert.Contains("LogTestSvc 展示名", msg1.Content);
        Assert.Contains("服务异常停止", msg1.Content);
        Assert.Contains("进程意外终止", msg1.Content);
        Assert.Contains("STDERR-LINE-11", msg1.RecentErrorLogs);
        Assert.Contains("STDERR-LINE-30", msg1.RecentErrorLogs);
        Assert.DoesNotContain("STDERR-LINE-10", msg1.RecentErrorLogs);
        Assert.DoesNotContain("STDOUT-FALLBACK-CONTENT", msg1.RecentErrorLogs);

        // 2. stderr 为空 -> 回退读取 stdout 最近 20 行
        await File.WriteAllTextAsync(svc.StderrLogPath!, string.Empty, Encoding.UTF8);
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.UpgradeSucceeded,
            Reason = "升级 v2.0 成功"
        });
        Assert.Equal(2, mockChannel.ReceivedMessages.Count);
        Assert.Contains("STDOUT-FALLBACK-CONTENT", mockChannel.ReceivedMessages.ElementAt(1).RecentErrorLogs);

        // 3. stderr 与 stdout 均不存在 -> 优雅降级为“（无可用错误日志）”，绝不阻断发送
        File.Delete(svc.StderrLogPath!);
        File.Delete(svc.StdoutLogPath!);
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.RollbackTriggered,
            Reason = "触发自动回滚"
        });
        Assert.Equal(3, mockChannel.ReceivedMessages.Count);
        Assert.Equal(AlertDispatcher.EmptyErrorLogFallback, mockChannel.ReceivedMessages.ElementAt(2).RecentErrorLogs);
    }

    [Fact]
    public async Task AntiStormCooldown_SuppressesWithinWindow_ClearsOnRecovered_AndSkipsOnTest()
    {
        var svc = await SeedServiceAsync("StormSvc");
        var channelEntity = await SeedChannelAsync(
            "防风暴飞书",
            NotificationChannelTypeEnum.Feishu,
            cooldownMinutes: 15,
            AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            AlertEventTypeEnum.RestartFailed,
            AlertEventTypeEnum.ServiceRecovered);

        var now = new DateTime(2026, 12, 29, 10, 0, 0);
        var mockChannel = new FakeNotificationChannel(NotificationChannelTypeEnum.Feishu);
        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        using var sp = BuildServiceProvider(uowManager, mockChannel);
        var dispatcher = new AlertDispatcher(
            sp.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AlertDispatcher>.Instance,
            clock: () => now);

        // 第 1 次异常停止 -> 实际外发
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Reason = "第1次崩溃"
        });
        Assert.Single(mockChannel.ReceivedMessages);

        // 5 分钟后第 2 次异常停止 -> 冷却期内被抑制（不外发），落库 IsSuppressed=true, IsSuccess=true
        now = now.AddMinutes(5);
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Reason = "第2次崩溃"
        });
        Assert.Single(mockChannel.ReceivedMessages);

        var recordsAfterSuppress = await _db.Queryable<NotificationRecordEntity>()
            .OrderBy(x => x.SentAt)
            .ToListAsync();
        Assert.Equal(2, recordsAfterSuppress.Count);
        Assert.False(recordsAfterSuppress[0].IsSuppressed);
        Assert.True(recordsAfterSuppress[1].IsSuppressed);
        Assert.True(recordsAfterSuppress[1].IsSuccess);

        // Test 通知绝不受冷却限制，并更新渠道 LastTestTime / LastTestSuccess
        var testRes = await dispatcher.SendTestAsync(channelEntity.Id);
        Assert.True(testRes.IsSuccess);
        Assert.Equal(2, mockChannel.ReceivedMessages.Count);
        var updatedCh = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == channelEntity.Id);
        Assert.Equal(true, updatedCh.LastTestSuccess);
        Assert.NotNull(updatedCh.LastTestTime);

        // 2 分钟后收到 ServiceRecovered -> 立即清除 ServiceStoppedUnexpectedly & RestartFailed 冷却
        now = now.AddMinutes(2);
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.ServiceRecovered,
            Reason = "服务恢复运行"
        });
        Assert.Equal(3, mockChannel.ReceivedMessages.Count);

        // 仅过 1 分钟再次异常停止 -> 因为冷却已被恢复事件清除，立即正常告警！
        now = now.AddMinutes(1);
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Reason = "恢复后再次崩溃"
        });
        Assert.Equal(4, mockChannel.ReceivedMessages.Count);
    }

    [Fact]
    public async Task CooldownDictionary_AutomaticallyPrunesEntriesOlderThan1440MinutesAndRetainsActiveEntries()
    {
        var channelEntity = await SeedChannelAsync(
            "冷却清理渠道",
            NotificationChannelTypeEnum.Feishu,
            cooldownMinutes: 120,
            AlertEventTypeEnum.UpgradeFailed,
            AlertEventTypeEnum.ServiceStoppedUnexpectedly);

        var now = new DateTime(2026, 12, 27, 8, 0, 0);
        var mockChannel = new FakeNotificationChannel(NotificationChannelTypeEnum.Feishu);
        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        using var sp = BuildServiceProvider(uowManager, mockChannel);
        var dispatcher = new AlertDispatcher(
            sp.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AlertDispatcher>.Instance,
            clock: () => now);

        // 1. 在 t0 写入一批过期候选键（含 UpgradeFailed 键，不会被 ServiceRecovered 清除）
        var expiredServiceIds = Enumerable.Range(0, 130).Select(_ => Guid.NewGuid()).ToList();
        foreach (var sid in expiredServiceIds)
        {
            await dispatcher.DispatchEventAsync(new AlertEventPayload
            {
                ServiceId = sid,
                ServiceName = $"OldSvc-{sid:N}",
                WorkDirectory = _workDir,
                EventType = AlertEventTypeEnum.UpgradeFailed,
                Reason = "历史升级失败"
            });
        }
        Assert.Equal(130, dispatcher.CooldownEntryCount);

        // 2. 在 t0 + 1400 分钟写入一条活跃键（距 t0+1500 仅 100 分钟，未过期且仍在 120 分钟冷却期内）
        now = now.AddMinutes(1400);
        var activeServiceId = Guid.NewGuid();
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = activeServiceId,
            ServiceName = "ActiveSvc",
            WorkDirectory = _workDir,
            EventType = AlertEventTypeEnum.UpgradeFailed,
            Reason = "近期升级失败"
        });
        Assert.Equal(131, dispatcher.CooldownEntryCount);

        // 3. 推进至 t0 + 1500 分钟（> 1440 分钟）：触发一次新事件分发，应自动清理全部 130 个过期键，仅保留活跃键与新键
        now = now.AddMinutes(100);
        var freshServiceId = Guid.NewGuid();
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = freshServiceId,
            ServiceName = "FreshSvc",
            WorkDirectory = _workDir,
            EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            Reason = "最新异常停止"
        });

        Assert.Equal(2, dispatcher.CooldownEntryCount);
        Assert.True(dispatcher.ContainsCooldownEntry(channelEntity.Id, activeServiceId, AlertEventTypeEnum.UpgradeFailed));
        Assert.True(dispatcher.ContainsCooldownEntry(channelEntity.Id, freshServiceId, AlertEventTypeEnum.ServiceStoppedUnexpectedly));
        Assert.All(expiredServiceIds, sid =>
            Assert.False(dispatcher.ContainsCooldownEntry(channelEntity.Id, sid, AlertEventTypeEnum.UpgradeFailed)));

        // 验证保留的活跃键在 120 分钟冷却期内仍正常抑制重复告警
        var sentCountBefore = mockChannel.ReceivedMessages.Count;
        await dispatcher.DispatchEventAsync(new AlertEventPayload
        {
            ServiceId = activeServiceId,
            ServiceName = "ActiveSvc",
            WorkDirectory = _workDir,
            EventType = AlertEventTypeEnum.UpgradeFailed,
            Reason = "冷却期内重复升级失败"
        });
        Assert.Equal(sentCountBefore, mockChannel.ReceivedMessages.Count);
    }

    [Fact]
    public async Task AsyncQueue_PublishReturnsImmediately_IsolatesSlowAndFailingChannel_AndPersistsInShortUow()
    {
        var svc = await SeedServiceAsync("AsyncSvc");
        await SeedChannelAsync("故障邮件通道", NotificationChannelTypeEnum.Smtp, 0, AlertEventTypeEnum.UpgradeFailed);
        await SeedChannelAsync("健康企微通道", NotificationChannelTypeEnum.WeCom, 0, AlertEventTypeEnum.UpgradeFailed);

        var failingSlowSmtp = new FakeNotificationChannel(
            NotificationChannelTypeEnum.Smtp,
            async (_, ct) =>
            {
                await Task.Delay(80, ct);
                throw new InvalidOperationException("SMTP 服务器连接超时");
            });

        var healthyDelivered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var healthyWeCom = new FakeNotificationChannel(
            NotificationChannelTypeEnum.WeCom,
            (_, _) =>
            {
                healthyDelivered.TrySetResult(true);
                return Task.FromResult(new NotificationSendResult { IsSuccess = true, DurationMs = 5 });
            });

        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        using var sp = BuildServiceProvider(uowManager, failingSlowSmtp, healthyWeCom);
        var dispatcher = new AlertDispatcher(
            sp.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AlertDispatcher>.Instance);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var consumerTask = Task.Run(() => dispatcher.RunConsumerLoopAsync(cts.Token));

        var sw = Stopwatch.StartNew();
        await dispatcher.PublishEventAsync(new AlertEventPayload
        {
            ServiceId = svc.Id,
            ServiceName = svc.ServiceName,
            EventType = AlertEventTypeEnum.UpgradeFailed,
            Reason = "升级健康检查失败"
        });
        sw.Stop();

        // PublishEventAsync 仅入队立即返回（远小于慢通道 80ms 阻塞时间）
        Assert.True(sw.ElapsedMilliseconds < 50, $"PublishEventAsync 耗时 {sw.ElapsedMilliseconds}ms，应非阻塞立即返回");

        await healthyDelivered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        // 等待落库完成
        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (DateTime.UtcNow < deadline && await _db.Queryable<NotificationRecordEntity>().CountAsync() < 2)
        {
            await Task.Delay(30);
        }

        cts.Cancel();
        await consumerTask;

        var records = await _db.Queryable<NotificationRecordEntity>().ToListAsync();
        Assert.Equal(2, records.Count);
        Assert.Contains(records, r => r.ChannelType == NotificationChannelTypeEnum.Smtp && !r.IsSuccess && r.ErrorMessage!.Contains("SMTP"));
        Assert.Contains(records, r => r.ChannelType == NotificationChannelTypeEnum.WeCom && r.IsSuccess);

        // 验证全部持久化均通过独立短非事务 UoW 完成
        Assert.NotEmpty(uowManager.BegunRecords);
        Assert.All(uowManager.BegunRecords, r =>
        {
            Assert.False(r.Options.IsTransactional);
            Assert.True(r.RequiresNew);
            Assert.True(r.Completed);
            Assert.True(r.Disposed);
        });
    }

    [Fact]
    public async Task ExpectedTransitionWindow_PreventsFalseStoppedAlert_AndUnexpectedStopTriggersStopThenRecovered()
    {
        var now = new DateTime(2026, 12, 29, 12, 0, 0);
        var monitorStore = new ServiceMonitorStore(() => now);
        var recordingDispatcher = new CapturingAlertDispatcher();
        var statusHandler = new AlertMonitorStatusChangeHandler(
            recordingDispatcher,
            monitorStore,
            NullLogger<AlertMonitorStatusChangeHandler>.Instance);

        var serviceId = Guid.NewGuid();

        // 1. 主动停服/升级标记维护窗口内：Running -> Stopped 绝不误报
        monitorStore.MarkExpectedTransition(serviceId, TimeSpan.FromSeconds(60));
        await statusHandler.HandleAsync(new ServiceStatusChangedEvent
        {
            ServiceId = serviceId,
            ServiceName = "MaintSvc",
            DisplayName = "维护服务",
            PreviousStatus = ServiceStatusEnum.Running,
            CurrentStatus = ServiceStatusEnum.Stopped,
            ChangedAt = now
        });
        Assert.Empty(recordingDispatcher.Events);

        // 主动重启恢复：因为未曾进入异常故障态，不发虚假恢复告警
        await statusHandler.HandleAsync(new ServiceStatusChangedEvent
        {
            ServiceId = serviceId,
            ServiceName = "MaintSvc",
            DisplayName = "维护服务",
            PreviousStatus = ServiceStatusEnum.Stopped,
            CurrentStatus = ServiceStatusEnum.Running,
            CurrentPid = 1234,
            ChangedAt = now.AddSeconds(10)
        });
        Assert.Empty(recordingDispatcher.Events);

        // 2. 维护窗口过期后发生真实崩溃：Running -> Stopped 必须发 ServiceStoppedUnexpectedly
        now = now.AddSeconds(120);
        Assert.False(monitorStore.IsExpectedTransition(serviceId));
        await statusHandler.HandleAsync(new ServiceStatusChangedEvent
        {
            ServiceId = serviceId,
            ServiceName = "MaintSvc",
            DisplayName = "维护服务",
            PreviousStatus = ServiceStatusEnum.Running,
            CurrentStatus = ServiceStatusEnum.Stopped,
            ChangedAt = now
        });
        Assert.Single(recordingDispatcher.Events);
        Assert.Equal(AlertEventTypeEnum.ServiceStoppedUnexpectedly, recordingDispatcher.Events[0].EventType);

        // 3. 异常后恢复运行 -> 发布 ServiceRecovered
        await statusHandler.HandleAsync(new ServiceStatusChangedEvent
        {
            ServiceId = serviceId,
            ServiceName = "MaintSvc",
            DisplayName = "维护服务",
            PreviousStatus = ServiceStatusEnum.Stopped,
            CurrentStatus = ServiceStatusEnum.Running,
            CurrentPid = 5678,
            ChangedAt = now.AddSeconds(30)
        });
        Assert.Equal(2, recordingDispatcher.Events.Count);
        Assert.Equal(AlertEventTypeEnum.ServiceRecovered, recordingDispatcher.Events[1].EventType);
    }

    [Fact]
    public async Task AlertUpgradeEventHandler_PublishesAllThreeUpgradeAndRollbackEvents()
    {
        var recording = new CapturingAlertDispatcher();
        var handler = new AlertUpgradeEventHandler(recording);
        var evt = new ServiceUpgradeEvent
        {
            ServiceId = Guid.NewGuid(),
            ServiceName = "ApiSvc",
            DisplayName = "接口服务",
            OperationType = UpgradeOperationTypeEnum.Upgrade,
            Status = UpgradeStatusEnum.Succeeded,
            TargetVersion = "v2.1.0",
            BackupPath = "backups/ApiSvc/2026-12-29_100000",
            OperatorName = "admin",
            DurationMs = 2500
        };

        await handler.OnUpgradeCompletedAsync(evt);
        await handler.OnUpgradeFailedAsync(evt);
        await handler.OnRollbackTriggeredAsync(evt);

        Assert.Equal(3, recording.Events.Count);
        Assert.Equal(AlertEventTypeEnum.UpgradeSucceeded, recording.Events[0].EventType);
        Assert.Equal(AlertEventTypeEnum.UpgradeFailed, recording.Events[1].EventType);
        Assert.Equal(AlertEventTypeEnum.RollbackTriggered, recording.Events[2].EventType);
    }

    [Fact]
    public async Task M3ToM4Upgrade_AutoCreatesNotificationTablesAndIdempotentlySeedsNotificationsMenu()
    {
        // 创建独立 M3 模拟旧库（仅有 M1-M3 表与菜单，无 Sk_NotificationChannel / Sk_NotificationRecord 与 /keeper/notifications）
        var legacyDir = Path.Combine(_tempDir, "legacy-m3");
        Directory.CreateDirectory(legacyDir);

        var cfg = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/legacy-m3.db",
            IsAutoCloseConnection = true,
            ConfigureExternalServices = new ConfigureExternalServices
            {
                EntityService = (propertyInfo, columnInfo) =>
                {
                    if (new NullabilityInfoContext().Create(propertyInfo).WriteState is NullabilityState.Nullable)
                    {
                        columnInfo.IsNullable = true;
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
        SqliteConnectionStringHelper.ConfigureSqliteConnectionConfig(cfg, 5000, legacyDir);
        using var legacyDb = new SqlSugarClient(cfg);
        legacyDb.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity, MenuAggregateRoot, RoleAggregateRoot, RoleMenuEntity>();

        Assert.False(legacyDb.DbMaintenance.IsAnyTable("Sk_NotificationChannel", false));
        Assert.False(legacyDb.DbMaintenance.IsAnyTable("Sk_NotificationRecord", false));

        var keeperRootId = Guid.NewGuid();
        var adminRole = new RoleAggregateRoot { RoleName = "管理员", RoleCode = UserConst.AdminRolesCode, OrderNum = 999 };
        await legacyDb.Insertable(adminRole).ExecuteCommandAsync();
        await legacyDb.Insertable(new MenuAggregateRoot(keeperRootId, Guid.Empty)
        {
            MenuName = "服务托管",
            MenuType = MenuTypeEnum.Catalogue,
            Router = "/keeper",
            MenuSource = MenuSourceEnum.Pure,
            State = true,
            IsShow = true
        }).ExecuteCommandAsync();

        // 模拟 M4 启动自动 CodeFirst 建表与 MenuPureDataSeed
        legacyDb.CodeFirst.InitTables<NotificationChannelEntity, NotificationRecordEntity>();
        Assert.True(legacyDb.DbMaintenance.IsAnyTable("Sk_NotificationChannel", false));
        Assert.True(legacyDb.DbMaintenance.IsAnyTable("Sk_NotificationRecord", false));

        var legacyRepo = new SqlSugarRepository<MenuAggregateRoot>(new SimpleDbContextProvider(new SimpleDbContext(legacyDb)));
        var seeder = new MenuPureDataSeed(legacyRepo, new SimpleGuidGenerator());
        await seeder.SeedAsync(new DataSeedContext());

        var menusAfterFirst = await legacyDb.Queryable<MenuAggregateRoot>()
            .Where(x => !x.IsDeleted && x.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();

        var notifyMenu = Assert.Single(menusAfterFirst, m => m.Router == "/keeper/notifications");
        Assert.Equal(keeperRootId, notifyMenu.ParentId);
        Assert.Equal("通知设置", notifyMenu.MenuName);
        Assert.Equal("keeper/notifications/index", notifyMenu.Component);
        Assert.Equal("keeper:notify:list", notifyMenu.PermissionCode);

        var editBtn = Assert.Single(menusAfterFirst, m => m.PermissionCode == "keeper:notify:edit");
        var testBtn = Assert.Single(menusAfterFirst, m => m.PermissionCode == "keeper:notify:test");
        Assert.Equal(notifyMenu.Id, editBtn.ParentId);
        Assert.Equal(notifyMenu.Id, testBtn.ParentId);

        var roleLinks1 = await legacyDb.Queryable<RoleMenuEntity>().Where(x => x.RoleId == adminRole.Id).ToListAsync();
        Assert.Equal(menusAfterFirst.Count, roleLinks1.Count);

        // 重复执行必须严格幂等（零冗余）
        await seeder.SeedAsync(new DataSeedContext());
        var menusAfterSecond = await legacyDb.Queryable<MenuAggregateRoot>()
            .Where(x => !x.IsDeleted && x.MenuSource == MenuSourceEnum.Pure)
            .ToListAsync();
        var roleLinks2 = await legacyDb.Queryable<RoleMenuEntity>().Where(x => x.RoleId == adminRole.Id).ToListAsync();
        Assert.Equal(menusAfterFirst.Count, menusAfterSecond.Count);
        Assert.Equal(roleLinks1.Count, roleLinks2.Count);
    }

    [Fact]
    public void AllM4ManagedServicesChannelsHandlersAndAppServices_HaveSinglePublicConstructorForAutofacDi()
    {
        var diTypes = new[]
        {
            typeof(MailKitSmtpClientTransport),
            typeof(SmtpNotificationChannel),
            typeof(ImWebhookNotificationChannel),
            typeof(CustomWebhookNotificationChannel),
            typeof(AlertDispatcher),
            typeof(AlertMonitorStatusChangeHandler),
            typeof(AlertUpgradeEventHandler),
            typeof(NotificationAppService),
            typeof(ManagedServiceAppService),
            typeof(ServiceMonitorStore)
        };

        foreach (var type in diTypes)
        {
            var publicCtors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            Assert.True(
                publicCtors.Length == 1,
                $"Autofac DI 约束违背：{type.FullName} 应仅有 1 个 public 构造函数，实际发现 {publicCtors.Length} 个。");
        }
    }

    // ==================== Test Doubles ====================

    private sealed class FakeNotificationChannel : INotificationChannel
    {
        private readonly NotificationChannelTypeEnum _type;
        private readonly Func<AlertMessage, CancellationToken, Task<NotificationSendResult>>? _customSend;
        public ConcurrentQueue<AlertMessage> ReceivedMessages { get; } = new();

        public FakeNotificationChannel(
            NotificationChannelTypeEnum type,
            Func<AlertMessage, CancellationToken, Task<NotificationSendResult>>? customSend = null)
        {
            _type = type;
            _customSend = customSend;
        }

        public bool CanHandle(NotificationChannelTypeEnum channelType) => channelType == _type;

        public async Task<NotificationSendResult> SendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken = default)
        {
            ReceivedMessages.Enqueue(message);
            if (_customSend != null)
            {
                return await _customSend(message, cancellationToken);
            }

            return new NotificationSendResult { IsSuccess = true, DurationMs = 3 };
        }
    }

    private sealed class CapturingAlertDispatcher : IAlertDispatcher
    {
        public List<AlertEventPayload> Events { get; } = new();

        public Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default)
        {
            Events.Add(payload);
            return Task.CompletedTask;
        }

        public Task RunConsumerLoopAsync(CancellationToken stoppingToken) => Task.CompletedTask;
        public Task DispatchEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<NotificationTestExecutionResult> SendTestAsync(Guid channelId, CancellationToken cancellationToken = default)
            => Task.FromResult(new NotificationTestExecutionResult { ChannelId = channelId, IsSuccess = true });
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

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }
}
