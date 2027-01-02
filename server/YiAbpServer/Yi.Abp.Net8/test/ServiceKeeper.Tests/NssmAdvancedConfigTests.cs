using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Volo.Abp.Users;
using Xunit;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Models;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class NssmAdvancedConfigTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;

    public NssmAdvancedConfigTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-nssm-adv-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/nssm-adv.db",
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
        _db.CodeFirst.InitTables<ManagedServiceEntity>();

        var provider = new SimpleDbContextProvider(new SimpleDbContext(_db));
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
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

    [Theory]
    [InlineData(ServiceStartModeEnum.Auto, "SERVICE_AUTO_START")]
    [InlineData(ServiceStartModeEnum.DelayedAuto, "SERVICE_DELAYED_AUTO_START")]
    [InlineData(ServiceStartModeEnum.Demand, "SERVICE_DEMAND_START")]
    [InlineData(ServiceStartModeEnum.Disabled, "SERVICE_DISABLED")]
    public void MapStartModeToNssmValue_MapsAllFourStartModes(ServiceStartModeEnum mode, string expected)
    {
        Assert.Equal(expected, NssmExecutor.MapStartModeToNssmValue(mode));
    }

    [Theory]
    [InlineData("Restart", "Restart")]
    [InlineData("restart", "Restart")]
    [InlineData("Ignore", "Ignore")]
    [InlineData("Exit", "Exit")]
    [InlineData("Suicide", "Suicide")]
    [InlineData(null, "Restart")]
    [InlineData("", "Restart")]
    public void ValidateRestartPolicy_AcceptsWhitelistAndDefaults(string? input, string expected)
    {
        var normalized = NssmExecutor.ValidateRestartPolicy(
            ServiceStartModeEnum.DelayedAuto,
            restartDelayMs: 5000,
            throttleSeconds: 15,
            exitAction: input);

        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("Reboot")]
    [InlineData("Restart & calc")]
    [InlineData("Kill")]
    public void ValidateRestartPolicy_RejectsNonWhitelistedExitAction(string invalidAction)
    {
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateRestartPolicy(ServiceStartModeEnum.Auto, 5000, 15, invalidAction));
    }

    [Fact]
    public void ValidateRestartPolicy_RejectsOutOfRangeDelayAndThrottle()
    {
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateRestartPolicy(ServiceStartModeEnum.Auto, -1, 15, "Restart"));
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateRestartPolicy(ServiceStartModeEnum.Auto, 300001, 15, "Restart"));
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateRestartPolicy(ServiceStartModeEnum.Auto, 5000, -1, "Restart"));
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateRestartPolicy(ServiceStartModeEnum.Auto, 5000, 3601, "Restart"));
    }

    [Fact]
    public void BuildInstallAndRuntimeConfigArgLists_ConvertsThrottleSecondsToMs_AndHandlesEnvVarsAndReset()
    {
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "AdvWorker",
            DisplayName = "Advanced Worker",
            Description = "With env vars and backoff",
            WorkDirectory = _tempDir,
            ExecutablePath = "Worker.exe",
            Arguments = "--port 5050",
            StartMode = ServiceStartModeEnum.DelayedAuto,
            RestartDelayMs = 8000,
            ThrottleSeconds = 25,
            ExitAction = "Ignore",
            EnvironmentVariablesJson = NssmExecutor.SerializeEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = "ASPNETCORE_ENVIRONMENT", Value = "Production" },
                new ServiceEnvVarItem { Key = "ASPNETCORE_URLS", Value = "http://*:5050" }
            })
        };

        var installCmds = NssmExecutor.BuildInstallCommandArgLists(entity);
        Assert.Contains(installCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "Start", "SERVICE_DELAYED_AUTO_START" }));
        Assert.Contains(installCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppExit", "Default", "Ignore" }));
        Assert.Contains(installCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppRestartDelay", "8000" }));
        // 关键：ThrottleSeconds=25 必须换算为毫秒 25000 传给 AppThrottle！
        Assert.Contains(installCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppThrottle", "25000" }));
        Assert.Contains(installCmds, c => c.SequenceEqual(new[]
        {
            "set", "AdvWorker", "AppEnvironmentExtra",
            "ASPNETCORE_ENVIRONMENT=Production",
            "ASPNETCORE_URLS=http://*:5050"
        }));

        var syncCmds = NssmExecutor.BuildRuntimeConfigCommandArgLists(entity);
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "Application", Path.Combine(_tempDir, "Worker.exe") }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppParameters", "--port 5050" }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "Start", "SERVICE_DELAYED_AUTO_START" }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppExit", "Default", "Ignore" }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppRestartDelay", "8000" }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[] { "set", "AdvWorker", "AppThrottle", "25000" }));
        Assert.Contains(syncCmds, c => c.SequenceEqual(new[]
        {
            "set", "AdvWorker", "AppEnvironmentExtra",
            "ASPNETCORE_ENVIRONMENT=Production",
            "ASPNETCORE_URLS=http://*:5050"
        }));

        // 清空参数与环境变量时，BuildRuntimeConfigCommandArgLists 必须生成 reset 命令
        entity.Arguments = null;
        entity.Description = null;
        entity.EnvironmentVariablesJson = null;

        var resetCmds = NssmExecutor.BuildRuntimeConfigCommandArgLists(entity);
        Assert.Contains(resetCmds, c => c.SequenceEqual(new[] { "reset", "AdvWorker", "AppParameters" }));
        Assert.Contains(resetCmds, c => c.SequenceEqual(new[] { "reset", "AdvWorker", "AppEnvironmentExtra" }));
        Assert.Contains(resetCmds, c => c.SequenceEqual(new[] { "reset", "AdvWorker", "Description" }));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1BAD")]
    [InlineData("KEY=VAL")]
    [InlineData("BAD KEY")]
    [InlineData("BAD\nKEY")]
    [InlineData("-DASHSTART")]
    public void ValidateEnvironmentVariables_RejectsInvalidKeys(string badKey)
    {
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = badKey, Value = "ok" }
            }));
    }

    [Theory]
    [InlineData("line1\nINJECTED=1")]
    [InlineData("line1\rINJECTED=1")]
    [InlineData("null\0byte")]
    [InlineData("tab\tcontrol")]
    public void ValidateEnvironmentVariables_RejectsControlCharsAndNewlineInjectionInValue(string badValue)
    {
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = "SAFE_KEY", Value = badValue }
            }));
    }

    [Fact]
    public void ValidateEnvironmentVariables_RejectsCaseInsensitiveDuplicates_TooManyEntries_AndOversizedValue()
    {
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = "ASPNETCORE_URLS", Value = "http://*:5000" },
                new ServiceEnvVarItem { Key = "aspnetcore_urls", Value = "http://*:5001" }
            }));

        var tooMany = Enumerable.Range(1, 101)
            .Select(i => new ServiceEnvVarItem { Key = $"VAR_{i}", Value = "v" })
            .ToList();
        Assert.Throws<UserFriendlyException>(() => NssmExecutor.ValidateEnvironmentVariables(tooMany));

        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidateEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = "HUGE", Value = new string('a', 4097) }
            }));
    }

    [Fact]
    public async Task ManagedServiceAppService_CreateUpdateAndSyncNssmConfig_EnforcesRulesAndPersistsFields()
    {
        var nssm = new RecordingNssmExecutor();
        var options = Options.Create(new ServiceKeeperOptions());
        var appService = new ManagedServiceAppService(
            _serviceRepo,
            nssm,
            new SimpleGuidGenerator(),
            new StubCurrentUser(),
            options,
            new PathGuard(options),
            new ServiceMonitorStore(),
            new NoOpAlertDispatcher());

        var created = await appService.CreateAsync(new ManagedServiceCreateUpdateInput
        {
            ServiceName = "SyncTestSvc",
            DeployMode = ServiceDeployModeEnum.WindowsService,
            DisplayName = "Sync Test Service",
            WorkDirectory = _tempDir,
            ExecutablePath = "App.exe",
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:5000/health",
            HealthCheckTimeoutSeconds = 8,
            HealthCheckExpectedStatusCode = 200,
            MaxBackupsToKeep = 5,
            StartMode = ServiceStartModeEnum.DelayedAuto,
            RestartDelayMs = 10000,
            ThrottleSeconds = 30,
            ExitAction = "Restart",
            EnvironmentVariables = new List<ServiceEnvVarItem>
            {
                new() { Key = "ASPNETCORE_ENVIRONMENT", Value = "Production" }
            }
        });

        Assert.Equal(HealthCheckTypeEnum.Http, created.HealthCheckType);
        Assert.Equal("http://127.0.0.1:5000/health", created.HealthCheckUrl);
        Assert.Equal(8, created.HealthCheckTimeoutSeconds);
        Assert.Equal(200, created.HealthCheckExpectedStatusCode);
        Assert.Equal(5, created.MaxBackupsToKeep);
        Assert.Equal(ServiceStartModeEnum.DelayedAuto, created.StartMode);
        Assert.Equal(10000, created.RestartDelayMs);
        Assert.Equal(30, created.ThrottleSeconds);
        Assert.Equal("Restart", created.ExitAction);
        Assert.Single(created.EnvironmentVariables);

        // 未安装状态下禁止同步 NSSM 配置
        await Assert.ThrowsAsync<UserFriendlyException>(() => appService.SyncNssmConfigAsync(created.Id));

        // 模拟已安装运行中后允许同步并返回重启生效提示
        var entity = await _serviceRepo.GetFirstAsync(x => x.Id == created.Id);
        entity!.LastKnownStatus = ServiceStatusEnum.Running;
        await _serviceRepo.UpdateAsync(entity);

        var syncRes = await appService.SyncNssmConfigAsync(created.Id);
        Assert.True(syncRes.IsSuccess);
        Assert.Equal(1, nssm.ApplyConfigCalls);
        Assert.Contains("重启", syncRes.Message);
    }

    private sealed class RecordingNssmExecutor : INssmExecutor
    {
        public int ApplyConfigCalls { get; private set; }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
        {
            ApplyConfigCalls++;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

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

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }

    private sealed class StubCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Empty;
        public string? UserName => "admin";
        public string? Name => "Admin";
        public string? SurName => null;
        public string? PhoneNumber => null;
        public bool PhoneNumberVerified => false;
        public string? Email => null;
        public bool EmailVerified => false;
        public Guid? TenantId => null;
        public string[] Roles => Array.Empty<string>();
        public System.Security.Claims.Claim? FindClaim(string claimType) => null;
        public System.Security.Claims.Claim[] FindClaims(string claimType) => Array.Empty<System.Security.Claims.Claim>();
        public System.Security.Claims.Claim[] GetAllClaims() => Array.Empty<System.Security.Claims.Claim>();
        public bool IsInRole(string roleName) => false;
    }

    private sealed class NoOpAlertDispatcher : IAlertDispatcher
    {
        public Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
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
}
