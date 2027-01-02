using System.IO.Compression;
using System.Reflection;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class UpgradeAppHealthIntegrationTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly string _backupsRoot;
    private readonly string _packagesRoot;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<ServiceUpgradeLogEntity, Guid> _logRepo;
    private readonly ServiceKeeperOptions _options;

    public UpgradeAppHealthIntegrationTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"sk-upgrade-health-test-{Guid.NewGuid():N}");
        _backupsRoot = Path.Combine(_tempRoot, "backups");
        _packagesRoot = Path.Combine(_tempRoot, "packages");
        Directory.CreateDirectory(_tempRoot);
        Directory.CreateDirectory(_backupsRoot);
        Directory.CreateDirectory(_packagesRoot);

        _options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            PackagesRootDir = _packagesRoot,
            DataRootDir = Path.Combine(_tempRoot, "data")
        };

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/upgrade-health.db",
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
        _db.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity>();

        var provider = new SimpleDbContextProvider(new SimpleDbContext(_db));
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _logRepo = new SqlSugarRepository<ServiceUpgradeLogEntity, Guid>(provider);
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
            FileSystemCleanupHelper.SafeDeleteDirectory(_tempRoot);
        }
    }

    [Fact]
    public async Task WindowsServiceUpgrade_NssmRunningButHttpProbeKeepsFailing_TriggersAutoRollback()
    {
        var workDir = CreateWorkDir("win-fail", new Dictionary<string, string>
        {
            ["app.dll"] = "v1-good"
        });
        var zipPath = CreateZip("win-fail-v2.zip", new Dictionary<string, string>
        {
            ["app.dll"] = "v2-broken"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WinHealthFailSvc",
            DisplayName = "Win Health Fail",
            DeployMode = ServiceDeployModeEnum.WindowsService,
            WorkDirectory = workDir,
            ExecutablePath = "app.dll",
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = true,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19001/health",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(svc);

        // 升级期间检查 app.dll：v2 总是返回 503，自动回滚回 v1 后返回 200
        var probe = new DelegateAppHealthProbe((s, _) =>
        {
            var currentContent = File.ReadAllText(Path.Combine(s.WorkDirectory, "app.dll"));
            var isV1 = currentContent == "v1-good";
            return Task.FromResult(new AppHealthProbeResult
            {
                Enabled = true,
                IsHealthy = isV1,
                LatencyMs = 5,
                StatusCode = isV1 ? 200 : 503,
                Message = isV1 ? "HTTP 200 正常" : "HTTP 状态码不符：返回 503，预期 2xx",
                CheckedAt = DateTime.Now
            });
        });

        var nssm = new FakeNssmExecutor();
        var manager = BuildUpgradeManager(nssm, probe);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = svc,
            PackageZipPath = zipPath,
            TargetVersion = "2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.RolledBack, log.Status);
        Assert.True(log.AutoRolledBack);
        Assert.Equal("v1-good", await File.ReadAllTextAsync(Path.Combine(workDir, "app.dll")));
    }

    [Fact]
    public async Task WindowsServiceUpgrade_WarmupFailsTwiceThenSucceeds_CompletesUpgradeSucceeded()
    {
        var workDir = CreateWorkDir("win-warmup", new Dictionary<string, string>
        {
            ["app.dll"] = "v1-old"
        });
        var zipPath = CreateZip("win-warmup-v2.zip", new Dictionary<string, string>
        {
            ["app.dll"] = "v2-ready"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WinWarmupSvc",
            DisplayName = "Win Warmup",
            DeployMode = ServiceDeployModeEnum.WindowsService,
            WorkDirectory = workDir,
            ExecutablePath = "app.dll",
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = true,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19002/health",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(svc);

        var attempt = 0;
        var probe = new DelegateAppHealthProbe((_, _) =>
        {
            attempt++;
            var healthy = attempt >= 3;
            return Task.FromResult(new AppHealthProbeResult
            {
                Enabled = true,
                IsHealthy = healthy,
                LatencyMs = 8,
                StatusCode = healthy ? 200 : 503,
                Message = healthy ? "HTTP 200 正常" : "预热中 503",
                CheckedAt = DateTime.Now
            });
        });

        var manager = BuildUpgradeManager(new FakeNssmExecutor(), probe);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = svc,
            PackageZipPath = zipPath,
            TargetVersion = "2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.Succeeded, log.Status);
        Assert.False(log.AutoRolledBack);
        Assert.True(attempt >= 3);
        Assert.Equal("v2-ready", await File.ReadAllTextAsync(Path.Combine(workDir, "app.dll")));
    }

    [Fact]
    public async Task WebDirectoryUpgrade_WithHttpProbeFailing_TriggersAutoRollbackWithoutCallingNssm()
    {
        var workDir = CreateWorkDir("web-fail", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v1-stable</h1>"
        });
        var zipPath = CreateZip("web-fail-v2.zip", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v2-broken</h1>"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WebHealthFailSvc",
            DisplayName = "Web Health Fail",
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            WorkDirectory = workDir,
            ExecutablePath = string.Empty,
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = true,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19003/index.html",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Unknown
        };
        await _serviceRepo.InsertAsync(svc);

        var probe = new DelegateAppHealthProbe((_, _) => Task.FromResult(new AppHealthProbeResult
        {
            Enabled = true,
            IsHealthy = false,
            LatencyMs = 4,
            StatusCode = 500,
            Message = "HTTP 500 站点异常",
            CheckedAt = DateTime.Now
        }));

        var nssm = new FakeNssmExecutor();
        var manager = BuildUpgradeManager(nssm, probe);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = svc,
            PackageZipPath = zipPath,
            TargetVersion = "2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.RolledBack, log.Status);
        Assert.True(log.AutoRolledBack);
        Assert.Equal("<h1>v1-stable</h1>", await File.ReadAllTextAsync(Path.Combine(workDir, "index.html")));
        Assert.Equal(0, nssm.StartCalls);
        Assert.Equal(0, nssm.StopCalls);

        var reloaded = await _serviceRepo.GetFirstAsync(x => x.Id == svc.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(ServiceStatusEnum.Unknown, reloaded!.LastKnownStatus);
    }

    [Fact]
    public async Task WindowsServiceUpgrade_ProbeSucceedsThenFailsAtWindowEnd_TriggersAutoRollback()
    {
        var workDir = CreateWorkDir("win-flap", new Dictionary<string, string>
        {
            ["app.dll"] = "v1-solid"
        });
        var zipPath = CreateZip("win-flap-v2.zip", new Dictionary<string, string>
        {
            ["app.dll"] = "v2-flappy"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WinFlappySvc",
            DisplayName = "Win Flappy",
            DeployMode = ServiceDeployModeEnum.WindowsService,
            WorkDirectory = workDir,
            ExecutablePath = "app.dll",
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = true,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19004/health",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(svc);

        var v2Attempts = 0;
        var probe = new DelegateAppHealthProbe((s, _) =>
        {
            var isV1 = File.ReadAllText(Path.Combine(s.WorkDirectory, "app.dll")) == "v1-solid";
            if (isV1)
            {
                return Task.FromResult(new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = true,
                    LatencyMs = 3,
                    StatusCode = 200,
                    Message = "HTTP 200 正常",
                    CheckedAt = DateTime.Now
                });
            }

            v2Attempts++;
            // 第 1 次成功，后续均失败，窗口到期时末次探活为失败 -> 必须触发回滚
            var ok = v2Attempts == 1;
            return Task.FromResult(new AppHealthProbeResult
            {
                Enabled = true,
                IsHealthy = ok,
                LatencyMs = 3,
                StatusCode = ok ? 200 : 500,
                Message = ok ? "HTTP 200" : "HTTP 500 崩溃",
                CheckedAt = DateTime.Now
            });
        });

        var manager = BuildUpgradeManager(new FakeNssmExecutor(), probe);
        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = svc,
            PackageZipPath = zipPath,
            TargetVersion = "2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.RolledBack, log.Status);
        Assert.True(log.AutoRolledBack);
        Assert.Equal("v1-solid", await File.ReadAllTextAsync(Path.Combine(workDir, "app.dll")));
    }

    [Fact]
    public async Task WebDirectoryUpgrade_HttpProbeFailsWithAutoRollbackDisabled_NeverCallsNssmAndKeepsStatusUnknown()
    {
        var workDir = CreateWorkDir("web-fail-norb", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v1</h1>"
        });
        var zipPath = CreateZip("web-fail-norb-v2.zip", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v2-bad</h1>"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WebNoRbFailSvc",
            DisplayName = "Web No Rollback Fail",
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            WorkDirectory = workDir,
            ExecutablePath = string.Empty,
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = false,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19011/index.html",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Unknown,
            LastPid = null
        };
        await _serviceRepo.InsertAsync(svc);

        var probe = new DelegateAppHealthProbe((_, _) => Task.FromResult(new AppHealthProbeResult
        {
            Enabled = true,
            IsHealthy = false,
            LatencyMs = 5,
            StatusCode = 502,
            Message = "HTTP 502 Bad Gateway",
            CheckedAt = DateTime.Now
        }));

        var nssm = new FakeNssmExecutor { StatusToReturn = ServiceStatusEnum.NotInstalled };
        var manager = BuildUpgradeManager(nssm, probe);

        var log = await manager.UpgradeAsync(new UpgradeExecutionRequest
        {
            Service = svc,
            PackageZipPath = zipPath,
            TargetVersion = "2.0.0"
        });

        Assert.Equal(UpgradeStatusEnum.Failed, log.Status);
        Assert.False(log.AutoRolledBack);
        Assert.Equal(0, nssm.GetStatusCalls);
        Assert.Equal(0, nssm.StartCalls);
        Assert.Equal(0, nssm.StopCalls);

        var reloaded = await _serviceRepo.GetFirstAsync(x => x.Id == svc.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(ServiceStatusEnum.Unknown, reloaded!.LastKnownStatus);
        Assert.Null(reloaded.LastPid);
    }

    [Fact]
    public async Task WebDirectoryRollback_HttpProbeFails_NeverCallsNssmAndKeepsStatusUnknown()
    {
        var workDir = CreateWorkDir("web-rb-fail", new Dictionary<string, string>
        {
            ["index.html"] = "<h1>v1-backup</h1>"
        });

        var svc = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "WebRbFailSvc",
            DisplayName = "Web Rollback Fail",
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            WorkDirectory = workDir,
            ExecutablePath = string.Empty,
            StdoutLogPath = Path.Combine(workDir, "logs", "stdout.log"),
            StderrLogPath = Path.Combine(workDir, "logs", "stderr.log"),
            CurrentVersion = "1.0.0",
            HealthCheckSeconds = 1,
            AutoRollbackOnFail = true,
            HealthCheckType = HealthCheckTypeEnum.Http,
            HealthCheckUrl = "http://127.0.0.1:19012/index.html",
            HealthCheckTimeoutSeconds = 2,
            LastKnownStatus = ServiceStatusEnum.Unknown,
            LastPid = null
        };
        await _serviceRepo.InsertAsync(svc);

        var pathGuard = new PathGuard(Options.Create(_options));
        var backupMgr = new ServiceBackupManager(pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var backupInfo = await backupMgr.CreateBackupAsync(svc);

        var probe = new DelegateAppHealthProbe((_, _) => Task.FromResult(new AppHealthProbeResult
        {
            Enabled = true,
            IsHealthy = false,
            LatencyMs = 6,
            StatusCode = 503,
            Message = "HTTP 503 Service Unavailable",
            CheckedAt = DateTime.Now
        }));

        var nssm = new FakeNssmExecutor { StatusToReturn = ServiceStatusEnum.NotInstalled };
        var manager = BuildUpgradeManager(nssm, probe);

        var log = await manager.RollbackAsync(new RollbackExecutionRequest
        {
            Service = svc,
            BackupId = backupInfo.BackupId,
            RestorePreservedFiles = false
        });

        Assert.Equal(UpgradeStatusEnum.Failed, log.Status);
        Assert.Equal(0, nssm.GetStatusCalls);
        Assert.Equal(0, nssm.StartCalls);
        Assert.Equal(0, nssm.StopCalls);

        var reloaded = await _serviceRepo.GetFirstAsync(x => x.Id == svc.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(ServiceStatusEnum.Unknown, reloaded!.LastKnownStatus);
        Assert.Null(reloaded.LastPid);
    }

    private ServiceUpgradeManager BuildUpgradeManager(FakeNssmExecutor nssm, IAppHealthProbe probe)
    {
        var opts = Options.Create(_options);
        var pathGuard = new PathGuard(opts);
        var inspector = new FakeProcessInspector();
        var processGuard = new ProcessGuard(nssm, pathGuard, NullLogger<ProcessGuard>.Instance);
        var validator = new ZipPackageValidator(pathGuard, opts);
        var backupMgr = new ServiceBackupManager(pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);

        return new ServiceUpgradeManager(
            _serviceRepo,
            _logRepo,
            nssm,
            inspector,
            processGuard,
            validator,
            backupMgr,
            new PreservePatternMatcher(),
            pathGuard,
            Array.Empty<IServiceUpgradeEventHandler>(),
            _options,
            new SimpleGuidGenerator(),
            NullLogger<ServiceUpgradeManager>.Instance,
            healthCheckPollInterval: TimeSpan.FromMilliseconds(50),
            fileRetryDelay: TimeSpan.Zero,
            appHealthProbe: probe);
    }

    private string CreateWorkDir(string name, Dictionary<string, string> files)
    {
        var dir = Path.Combine(_tempRoot, "apps", name);
        Directory.CreateDirectory(dir);
        foreach (var kv in files)
        {
            var full = Path.Combine(dir, kv.Key);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, kv.Value, Encoding.UTF8);
        }

        return dir;
    }

    private string CreateZip(string fileName, Dictionary<string, string> files)
    {
        var path = Path.Combine(_packagesRoot, fileName);
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);
        foreach (var kv in files)
        {
            var entry = zip.CreateEntry(kv.Key);
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(kv.Value);
        }

        return path;
    }

    private sealed class DelegateAppHealthProbe : IAppHealthProbe
    {
        private readonly Func<ManagedServiceEntity, CancellationToken, Task<AppHealthProbeResult>> _fn;
        public DelegateAppHealthProbe(Func<ManagedServiceEntity, CancellationToken, Task<AppHealthProbeResult>> fn) => _fn = fn;
        public Task<AppHealthProbeResult> ProbeAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => _fn(service, cancellationToken);
    }

    private sealed class FakeNssmExecutor : INssmExecutor
    {
        private ServiceStatusEnum _status = ServiceStatusEnum.Running;
        public ServiceStatusEnum? StatusToReturn { get; set; }
        public int StartCalls { get; private set; }
        public int StopCalls { get; private set; }
        public int GetStatusCalls { get; private set; }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            StartCalls++;
            _status = ServiceStatusEnum.Running;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            StopCalls++;
            _status = ServiceStatusEnum.Stopped;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            GetStatusCalls++;
            return Task.FromResult(new NssmStatusResult { Status = StatusToReturn ?? _status });
        }
    }

    private sealed class FakeProcessInspector : IServiceProcessInspector
    {
        public ServiceProcessSnapshot Inspect(string serviceName) => new()
        {
            IsFound = true,
            ScmStatus = ServiceStatusEnum.Running,
            Pid = 2026,
            IsProcessAlive = true
        };
    }

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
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
