using System.Net;
using System.Net.Sockets;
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

public class AppHealthProbeTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;

    public AppHealthProbeTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-health-probe-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/health-probe.db",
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

    [Fact]
    public async Task ProbeAsync_None_ReturnsDisabledAndHealthyWithoutNetworkIo()
    {
        var httpFactory = new StubHttpClientFactory(_ => throw new InvalidOperationException("不应发起 HTTP 请求"));
        var tcpProbe = new StubTcpConnectProbe((_, _, _) => throw new InvalidOperationException("不应发起 TCP 连接"));
        var probe = new AppHealthProbe(httpFactory, tcpProbe, NullLogger<AppHealthProbe>.Instance);

        var svc = CreateService(HealthCheckTypeEnum.None);
        var result = await probe.ProbeAsync(svc);

        Assert.False(result.Enabled);
        Assert.True(result.IsHealthy);
        Assert.Equal(0, result.LatencyMs);
        Assert.Equal(AppHealthProbeConsts.StatusNotConfigured, result.ToStatusString());
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, null, true)]
    [InlineData(HttpStatusCode.NoContent, null, true)]
    [InlineData(HttpStatusCode.NoContent, 204, true)]
    [InlineData(HttpStatusCode.OK, 204, false)]
    [InlineData(HttpStatusCode.ServiceUnavailable, null, false)]
    [InlineData(HttpStatusCode.Found, null, false)]
    public async Task ProbeAsync_HttpStatusCodes_EvaluateExpectedHealth(
        HttpStatusCode responseStatus,
        int? expectedStatusCode,
        bool expectedHealthy)
    {
        var httpFactory = new StubHttpClientFactory(_ =>
            Task.FromResult(new HttpResponseMessage(responseStatus)));
        var tcpProbe = new StubTcpConnectProbe((_, _, _) => Task.CompletedTask);
        var probe = new AppHealthProbe(httpFactory, tcpProbe, NullLogger<AppHealthProbe>.Instance);

        var svc = CreateService(HealthCheckTypeEnum.Http);
        svc.HealthCheckUrl = "http://127.0.0.1:5000/health";
        svc.HealthCheckExpectedStatusCode = expectedStatusCode;

        var result = await probe.ProbeAsync(svc);

        Assert.True(result.Enabled);
        Assert.Equal(expectedHealthy, result.IsHealthy);
        Assert.Equal((int)responseStatus, result.StatusCode);
        Assert.Equal(
            expectedHealthy ? AppHealthProbeConsts.StatusHealthy : AppHealthProbeConsts.StatusUnhealthy,
            result.ToStatusString());
    }

    [Fact]
    public async Task ProbeAsync_HttpTimeout_ReturnsUnhealthyAndDoesNotThrow()
    {
        var httpFactory = new StubHttpClientFactory(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var probe = new AppHealthProbe(
            httpFactory,
            new StubTcpConnectProbe((_, _, _) => Task.CompletedTask),
            NullLogger<AppHealthProbe>.Instance);

        var svc = CreateService(HealthCheckTypeEnum.Http);
        svc.HealthCheckUrl = "http://127.0.0.1:5000/slow";
        svc.HealthCheckTimeoutSeconds = 1;

        var result = await probe.ProbeAsync(svc);

        Assert.True(result.Enabled);
        Assert.False(result.IsHealthy);
        Assert.Null(result.StatusCode);
        Assert.Contains("超时", result.Message);
    }

    [Fact]
    public async Task ProbeAsync_HttpError_RedactsCredentialsAndSensitiveQueryInUrl()
    {
        const string secretUrl = "https://admin:TopSecretPass99@127.0.0.1:5443/health?token=SecretTokenXYZ";
        var httpFactory = new StubHttpClientFactory((_, _) =>
            throw new HttpRequestException($"Connection refused for {secretUrl}"));
        var probe = new AppHealthProbe(
            httpFactory,
            new StubTcpConnectProbe((_, _, _) => Task.CompletedTask),
            NullLogger<AppHealthProbe>.Instance);

        var svc = CreateService(HealthCheckTypeEnum.Http);
        svc.HealthCheckUrl = secretUrl;

        var result = await probe.ProbeAsync(svc);

        Assert.True(result.Enabled);
        Assert.False(result.IsHealthy);
        Assert.DoesNotContain("TopSecretPass99", result.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("SecretTokenXYZ", result.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(secretUrl, result.Message, StringComparison.Ordinal);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProbeAsync_TcpRealLoopbackListener_OpenPortHealthyAndClosedPortUnhealthy()
    {
        var probe = new AppHealthProbe(
            new StubHttpClientFactory(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))),
            new TcpConnectProbe(),
            NullLogger<AppHealthProbe>.Instance);

        int boundPort;
        using (var listener = new TcpListener(IPAddress.Loopback, 0))
        {
            listener.Start();
            boundPort = ((IPEndPoint)listener.LocalEndpoint).Port;

            var svc = CreateService(HealthCheckTypeEnum.Tcp);
            svc.HealthCheckTcpHost = "127.0.0.1";
            svc.HealthCheckTcpPort = boundPort;
            svc.HealthCheckTimeoutSeconds = 3;

            var healthyResult = await probe.ProbeAsync(svc);
            Assert.True(healthyResult.Enabled);
            Assert.True(healthyResult.IsHealthy);
            Assert.True(healthyResult.LatencyMs >= 0);
            Assert.Contains(boundPort.ToString(), healthyResult.Message);

            listener.Stop();
        }

        // 端口关闭后应判定不健康（Windows 回环关闭端口可能返回 ConnectionRefused 或超时）
        var closedSvc = CreateService(HealthCheckTypeEnum.Tcp);
        closedSvc.HealthCheckTcpHost = "127.0.0.1";
        closedSvc.HealthCheckTcpPort = boundPort;
        closedSvc.HealthCheckTimeoutSeconds = 5;

        var unhealthyResult = await probe.ProbeAsync(closedSvc);
        Assert.True(unhealthyResult.Enabled);
        Assert.False(unhealthyResult.IsHealthy);
        Assert.True(
            unhealthyResult.Message.Contains("失败", StringComparison.Ordinal) ||
            unhealthyResult.Message.Contains("超时", StringComparison.Ordinal),
            $"预期错误信息包含失败或超时，实际：{unhealthyResult.Message}");
    }

    [Fact]
    public async Task ProbeAsync_TcpTimeout_ReturnsUnhealthy()
    {
        var slowTcp = new StubTcpConnectProbe(async (_, _, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
        });
        var probe = new AppHealthProbe(
            new StubHttpClientFactory(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))),
            slowTcp,
            NullLogger<AppHealthProbe>.Instance);

        var svc = CreateService(HealthCheckTypeEnum.Tcp);
        svc.HealthCheckTcpHost = "127.0.0.1";
        svc.HealthCheckTcpPort = 18080;
        svc.HealthCheckTimeoutSeconds = 1;

        var result = await probe.ProbeAsync(svc);
        Assert.True(result.Enabled);
        Assert.False(result.IsHealthy);
        Assert.Contains("超时", result.Message);
    }

    [Theory]
    [InlineData("ftp://127.0.0.1/health")]
    [InlineData("file:///C:/Windows/win.ini")]
    [InlineData("not-a-url")]
    [InlineData("http://127.0.0.1:5000/bad path")]
    [InlineData("http://127.0.0.1:5000/bad\npath")]
    [InlineData("")]
    public void ValidateAndNormalizeConfig_RejectsInvalidHttpUrl(string invalidUrl)
    {
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(
                HealthCheckTypeEnum.Http,
                invalidUrl,
                null,
                null,
                5,
                null));
    }

    [Fact]
    public void ValidateAndNormalizeConfig_ValidatesTcpDefaultsAndRanges()
    {
        var normalized = AppHealthProbe.ValidateAndNormalizeConfig(
            HealthCheckTypeEnum.Tcp,
            null,
            null,
            8080,
            5,
            null);

        Assert.Equal("127.0.0.1", normalized.HealthCheckTcpHost);
        Assert.Equal(8080, normalized.HealthCheckTcpPort);

        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Tcp, null, "127.0.0.1", null, 5, null));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Tcp, null, "127.0.0.1", 70000, 5, null));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Tcp, null, "bad host", 8080, 5, null));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Http, "http://127.0.0.1/h", null, null, 0, null));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Http, "http://127.0.0.1/h", null, null, 31, null));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Http, "http://127.0.0.1/h", null, null, 5, 99));
        Assert.Throws<UserFriendlyException>(() =>
            AppHealthProbe.ValidateAndNormalizeConfig(HealthCheckTypeEnum.Http, "http://127.0.0.1/h", null, null, 5, 600));
    }

    [Fact]
    public async Task MonitorPoller_AndProbeHealthAppService_IsolateFaultsAndUpdateSnapshots()
    {
        var faultingSvc = CreateService(HealthCheckTypeEnum.Http, "FaultingProbeSvc");
        faultingSvc.HealthCheckUrl = "http://127.0.0.1:5001/health";
        faultingSvc.MonitorEnabled = true;

        var healthyWebSvc = CreateService(HealthCheckTypeEnum.Http, "WebProbeSvc");
        healthyWebSvc.DeployMode = ServiceDeployModeEnum.WebDirectory;
        healthyWebSvc.HealthCheckUrl = "http://127.0.0.1:5002/health";
        healthyWebSvc.MonitorEnabled = true;

        await _serviceRepo.InsertAsync(faultingSvc);
        await _serviceRepo.InsertAsync(healthyWebSvc);

        var delegateProbe = new DelegateAppHealthProbe((svc, _) =>
        {
            if (svc.ServiceName == "FaultingProbeSvc")
            {
                throw new InvalidOperationException("模拟探针内部异常");
            }

            return Task.FromResult(new AppHealthProbeResult
            {
                Enabled = true,
                IsHealthy = true,
                LatencyMs = 12,
                StatusCode = 200,
                Message = "HTTP 200 正常",
                CheckedAt = DateTime.Now
            });
        });

        var store = new ServiceMonitorStore();
        store.MarkEngineStarted(10);

        var services = new ServiceCollection();
        services.AddScoped<ISqlSugarRepository<ManagedServiceEntity, Guid>>(_ => _serviceRepo);
        services.AddScoped<INssmExecutor>(_ => new RunningNssmExecutor());
        services.AddScoped<IServiceProcessInspector>(_ => new RunningProcessInspector());
        services.AddScoped<IAppHealthProbe>(_ => delegateProbe);
        using var sp = services.BuildServiceProvider();

        var poller = new ServiceMonitorPoller(
            sp.GetRequiredService<IServiceScopeFactory>(),
            store,
            NullLogger<ServiceMonitorPoller>.Instance);

        var snapshots = await poller.PollAllAsync();
        Assert.Equal(2, snapshots.Count);

        var faultSnap = snapshots.Single(x => x.ServiceId == faultingSvc.Id);
        Assert.Equal(AppHealthProbeConsts.StatusUnhealthy, faultSnap.AppHealthStatus);
        Assert.Contains("模拟探针内部异常", faultSnap.AppHealthMessage);

        var webSnap = snapshots.Single(x => x.ServiceId == healthyWebSvc.Id);
        Assert.Equal(AppHealthProbeConsts.StatusHealthy, webSnap.AppHealthStatus);
        Assert.Equal(12, webSnap.AppHealthLatencyMs);

        // 验证按需探活接口更新快照并返回 DTO
        var opts = Options.Create(new ServiceKeeperOptions());
        var retentionMgr = new RetentionCleanupManager(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new ServiceUpgradeLockRegistry(),
            new PathGuard(opts),
            opts,
            NullLogger<RetentionCleanupManager>.Instance);

        var monitorApp = new ServiceMonitorAppService(
            _serviceRepo,
            store,
            poller,
            new ServiceLogReader(new PathGuard(opts)),
            new RunningNssmExecutor(),
            delegateProbe,
            retentionMgr);

        var probeDto = await monitorApp.ProbeHealthAsync(healthyWebSvc.Id);
        Assert.True(probeDto.Enabled);
        Assert.True(probeDto.IsHealthy);
        Assert.Equal(AppHealthProbeConsts.StatusHealthy, probeDto.AppHealthStatus);
        Assert.Equal(200, probeDto.StatusCode);
    }

    private ManagedServiceEntity CreateService(HealthCheckTypeEnum type, string name = "ProbeDemoSvc")
    {
        return new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = name,
            DisplayName = name,
            WorkDirectory = _tempDir,
            ExecutablePath = "App.exe",
            StdoutLogPath = Path.Combine(_tempDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(_tempDir, "logs", "stderr.log"),
            HealthCheckType = type,
            HealthCheckTimeoutSeconds = 5
        };
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

        public StubHttpClientFactory(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler)
            : this((req, _) => handler(req))
        {
        }

        public StubHttpClientFactory(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }

        public HttpClient CreateClient(string name)
            => new(new DelegateMessageHandler(_handler));
    }

    private sealed class DelegateMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

        public DelegateMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            => _handler = handler;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => _handler(request, cancellationToken);
    }

    private sealed class StubTcpConnectProbe : ITcpConnectProbe
    {
        private readonly Func<string, int, CancellationToken, Task> _handler;

        public StubTcpConnectProbe(Func<string, int, CancellationToken, Task> handler) => _handler = handler;

        public Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
            => _handler(host, port, cancellationToken);
    }

    private sealed class DelegateAppHealthProbe : IAppHealthProbe
    {
        private readonly Func<ManagedServiceEntity, CancellationToken, Task<AppHealthProbeResult>> _handler;

        public DelegateAppHealthProbe(Func<ManagedServiceEntity, CancellationToken, Task<AppHealthProbeResult>> handler)
            => _handler = handler;

        public Task<AppHealthProbeResult> ProbeAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => _handler(service, cancellationToken);
    }

    private sealed class RunningNssmExecutor : INssmExecutor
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

    private sealed class RunningProcessInspector : IServiceProcessInspector
    {
        public ServiceProcessSnapshot Inspect(string serviceName) => new()
        {
            IsFound = true,
            ScmStatus = ServiceStatusEnum.Running,
            Pid = 1234,
            IsProcessAlive = true
        };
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
