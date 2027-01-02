using System.IO.Compression;
using System.Reflection;
using System.Security.Claims;
using System.Text;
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
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class ServiceUpgradeAppServiceTests : IDisposable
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

    public ServiceUpgradeAppServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-upgrade-app-test-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_tempDir, "work");
        _backupsRoot = Path.Combine(_tempDir, "backups");
        _packagesRoot = Path.Combine(_tempDir, "packages");
        Directory.CreateDirectory(_workDir);
        Directory.CreateDirectory(_backupsRoot);
        Directory.CreateDirectory(_packagesRoot);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/upgrade_app_test.db",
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
        _db.CodeFirst.InitTables<ManagedServiceEntity, ServiceUpgradeLogEntity>();

        var dbContext = new SimpleDbContext(_db);
        var provider = new SimpleDbContextProvider(dbContext);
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

    private async Task<ManagedServiceEntity> SeedServiceAsync(string serviceName = "AppSvcTest")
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
            HealthCheckSeconds = 0,
            AutoRollbackOnFail = true,
            CurrentVersion = "v1.0.0",
            LastKnownStatus = ServiceStatusEnum.Running
        };
        await _serviceRepo.InsertAsync(entity);
        return entity;
    }

    private (ServiceUpgradeAppService AppService, ServiceUpgradeManagerTests.RecordingUnitOfWorkManager UowManager) BuildAppService(
        bool startShouldFail = false,
        Func<DateTime>? utcClock = null)
    {
        var uowManager = new ServiceUpgradeManagerTests.RecordingUnitOfWorkManager();
        var nssm = new StubNssmExecutor(startShouldFail);
        var inspector = new StubInspector();
        var processGuard = new ProcessGuard(
            nssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(20),
            isProcessAliveProbe: _ => false);
        var validator = new ZipPackageValidator(_pathGuard, _options);
        var backupManager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var manager = new ServiceUpgradeManager(
            _serviceRepo,
            _upgradeLogRepo,
            nssm,
            inspector,
            processGuard,
            validator,
            backupManager,
            new PreservePatternMatcher(),
            _pathGuard,
            Array.Empty<IServiceUpgradeEventHandler>(),
            _options,
            new SimpleGuidGenerator(),
            NullLogger<ServiceUpgradeManager>.Instance,
            healthCheckPollInterval: TimeSpan.FromMilliseconds(20),
            fileRetryDelay: TimeSpan.FromMilliseconds(10),
            unitOfWorkManager: uowManager,
            monitorStore: new ServiceMonitorStore());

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
            utcClock);

        return (appService, uowManager);
    }

    [Fact]
    public void ExecuteAndRollbackActions_DisableOuterUnitOfWork()
    {
        var executeAttr = typeof(ServiceUpgradeAppService)
            .GetMethod(nameof(ServiceUpgradeAppService.ExecuteAsync))!
            .GetCustomAttribute<UnitOfWorkAttribute>();
        var rollbackAttr = typeof(ServiceUpgradeAppService)
            .GetMethod(nameof(ServiceUpgradeAppService.RollbackAsync))!
            .GetCustomAttribute<UnitOfWorkAttribute>();

        Assert.NotNull(executeAttr);
        Assert.True(executeAttr!.IsDisabled);
        Assert.NotNull(rollbackAttr);
        Assert.True(rollbackAttr!.IsDisabled);
    }

    [Fact]
    public async Task ExecuteAsync_CorruptPackageRelativePath_PersistsFailedLogInShortUow()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("CorruptAppSvc");
        await File.WriteAllTextAsync(Path.Combine(_packagesRoot, "broken.zip"), "not-a-zip");

        var (appService, uowManager) = BuildAppService();

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(service.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = "broken.zip",
                TargetVersion = "v2.0.0"
            }));

        Assert.True(uowManager.BegunRecords.Count >= 4);
        Assert.All(uowManager.BegunRecords, r =>
        {
            Assert.False(r.Options.IsTransactional);
            Assert.True(r.RequiresNew);
            Assert.True(r.Completed);
            Assert.True(r.Disposed);
        });

        var logs = await appService.GetLogsAsync(new ServiceUpgradeLogGetListInput { ServiceId = service.Id });
        Assert.Equal(1, logs.TotalCount);
        Assert.Equal(UpgradeStatusEnum.Failed, logs.Items[0].Status);
        Assert.False(string.IsNullOrWhiteSpace(logs.Items[0].ErrorMessage));
    }

    [Theory]
    [InlineData("uploads/abc/pkg.zip")]
    [InlineData("UPLOADS/abc/pkg.zip")]
    [InlineData(@"uploads\abc\pkg.zip")]
    [InlineData("./uploads/abc/pkg.zip")]
    [InlineData("staging/token/pkg.zip")]
    [InlineData(@"STAGING\token\pkg.zip")]
    [InlineData("bootstrap/xxx.zip")]
    [InlineData("BOOTSTRAP/xxx.zip")]
    [InlineData(@"bootstrap\xxx.zip")]
    [InlineData("./bootstrap/xxx.zip")]
    public async Task ExecuteAsync_PackageRelativePath_RejectsUploadsStagingAndBootstrapPrefix(string forbiddenRelativePath)
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("PrefixGuardSvc");
        var (appService, _) = BuildAppService();

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(service.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = forbiddenRelativePath
            }));

        Assert.Contains("uploads / staging / bootstrap", ex.Message);
    }

    [Fact]
    public async Task ExecuteAsync_CannotBypassCrossServiceIsolationViaUploadsRelativePath()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var svcA = await SeedServiceAsync("CrossSvcA");
        var svcB = await SeedServiceAsync("CrossSvcB");
        var (appService, _) = BuildAppService();

        var uploaded = await appService.UploadPackageAsync(svcA.Id, CreateFormFile("v2.zip", BuildZipBytes(("App.exe", "v2"))));
        var svcAUploadDir = Path.Combine(_packagesRoot, "uploads", svcA.Id.ToString("N"));
        var savedFile = Path.GetFileName(Directory.EnumerateFiles(svcAUploadDir, "*.zip").Single());

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            appService.ExecuteAsync(svcB.Id, new ExecuteUpgradeInput
            {
                PackageRelativePath = $"uploads/{svcA.Id:N}/{savedFile}"
            }));

        // 验证 svcA 正常通过 PackageToken 升级成功后清理本次已消费的上传包文件
        var result = await appService.ExecuteAsync(svcA.Id, new ExecuteUpgradeInput
        {
            PackageToken = uploaded.PackageToken,
            TargetVersion = "v2.0.0"
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, result.Status);
        Assert.False(Directory.Exists(svcAUploadDir));
    }

    [Fact]
    public async Task UploadAndExecute_CleansExpiredUploadsByTtlAndKeepsManualPackages()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var service = await SeedServiceAsync("TtlCleanupSvc");

        var nowUtc = new DateTime(2026, 12, 29, 12, 0, 0, DateTimeKind.Utc);
        var expiredDir = Path.Combine(_packagesRoot, "uploads", Guid.NewGuid().ToString("N"));
        var freshDir = Path.Combine(_packagesRoot, "uploads", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(expiredDir);
        Directory.CreateDirectory(freshDir);

        var expiredFile = Path.Combine(expiredDir, "old.zip");
        var freshFile = Path.Combine(freshDir, "fresh.zip");
        await File.WriteAllBytesAsync(expiredFile, BuildZipBytes(("App.exe", "old")));
        await File.WriteAllBytesAsync(freshFile, BuildZipBytes(("App.exe", "fresh")));
        File.SetLastWriteTimeUtc(expiredFile, nowUtc.AddHours(-25));
        File.SetLastWriteTimeUtc(freshFile, nowUtc.AddHours(-2));

        var (appService, _) = BuildAppService(utcClock: () => nowUtc);

        // 触发上传时应自动清理超期（>24h）旧文件及空目录，保留未过期上传包
        await appService.UploadPackageAsync(service.Id, CreateFormFile("new.zip", BuildZipBytes(("App.exe", "v2"))));

        Assert.False(File.Exists(expiredFile));
        Assert.False(Directory.Exists(expiredDir));
        Assert.True(File.Exists(freshFile));

        // 通过 PackageRelativePath 使用手工放置在 packages/ 下的升级包，成功后不应删除手工包
        var manualPath = Path.Combine(_packagesRoot, "manual-release.zip");
        await File.WriteAllBytesAsync(manualPath, BuildZipBytes(("App.exe", "v2-manual")));
        var manualResult = await appService.ExecuteAsync(service.Id, new ExecuteUpgradeInput
        {
            PackageRelativePath = "manual-release.zip",
            TargetVersion = "v2.0.0"
        });
        Assert.Equal(UpgradeStatusEnum.Succeeded, manualResult.Status);
        Assert.True(File.Exists(manualPath));
    }

    private static byte[] BuildZipBytes(params (string Name, string Content)[] files)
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
        => new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", fileName);

    private sealed class StubNssmExecutor : INssmExecutor
    {
        private readonly bool _startShouldFail;
        private ServiceStatusEnum _status = ServiceStatusEnum.Running;

        public StubNssmExecutor(bool startShouldFail) => _startShouldFail = startShouldFail;

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });
        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });
        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            if (_startShouldFail)
            {
                return Task.FromResult(new NssmCommandResult { IsSuccess = false, ErrorMessage = "start failed" });
            }

            _status = ServiceStatusEnum.Running;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }
        public Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            _status = ServiceStatusEnum.Stopped;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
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

    private sealed class StubCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Parse("22222222-2222-2222-2222-222222222222");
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
