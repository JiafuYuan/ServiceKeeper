using System.IO.Compression;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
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
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class BootstrapServiceCreationTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _packagesRoot;
    private readonly SqlSugarClient _db;
    private readonly TrackingNssmExecutor _nssm;
    private readonly ManagedServiceAppService _appService;

    public BootstrapServiceCreationTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-bootstrap-test-{Guid.NewGuid():N}");
        _packagesRoot = Path.Combine(_tempDir, "packages");
        Directory.CreateDirectory(_packagesRoot);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/bootstrap_test.db",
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
        var repo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);

        var options = Options.Create(new ServiceKeeperOptions
        {
            PackagesRootDir = _packagesRoot,
            UploadPackageTtlHours = 24
        });
        var pathGuard = new PathGuard(options);
        _nssm = new TrackingNssmExecutor();

        _appService = new ManagedServiceAppService(
            repo,
            _nssm,
            new SimpleGuidGenerator(),
            new StubCurrentUser(),
            options,
            pathGuard,
            new ServiceMonitorStore(),
            new NoOpAlertDispatcher(),
            new StartupProgramDetector(),
            new ZipPackageValidator(pathGuard, options));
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
    public async Task UploadBootstrapPackage_ReturnsBothCandidateSets_AndRejectsZipSlipWithCleanup()
    {
        var validZip = BuildZipBytes(
            ("app-bundle/BillingSvc.exe", "apphost"),
            ("app-bundle/BillingSvc.dll", "dll"),
            ("app-bundle/BillingSvc.runtimeconfig.json", "{}"),
            ("app-bundle/appsettings.json", "{\"Port\":5000}"));

        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("billing.zip", validZip));

        Assert.Equal(32, uploaded.PackageToken.Length);
        Assert.True(uploaded.SuggestedStripTopLevel);
        Assert.Single(uploaded.TopLevelEntries, "app-bundle");
        Assert.Equal("app-bundle/BillingSvc.exe", Assert.Single(uploaded.Candidates).ExecutablePath);
        Assert.Equal("BillingSvc.exe", Assert.Single(uploaded.CandidatesWhenStripped).ExecutablePath);

        // ZipSlip 必须被拦截且立即删除临时文件
        var bootstrapDir = Path.Combine(_packagesRoot, "bootstrap");
        var countBefore = Directory.GetFiles(bootstrapDir, "*.zip").Length;

        var zipSlipBytes = BuildZipBytes(("../evil.exe", "malicious"));
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _appService.UploadBootstrapPackageAsync(CreateFormFile("evil.zip", zipSlipBytes)));

        Assert.Equal(countBefore, Directory.GetFiles(bootstrapDir, "*.zip").Length);
    }

    [Fact]
    public async Task CreateFromPackage_ExtractsToNewDir_InsertsRecord_ConsumesPackage_AndNeverCallsNssmInstall()
    {
        var zipBytes = BuildZipBytes(
            ("release/OrderSvc.exe", "exe-content"),
            ("release/OrderSvc.dll", "dll-content"),
            ("release/OrderSvc.runtimeconfig.json", "{}"),
            ("release/appsettings.json", "{\"Env\":\"Prod\"}"));

        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("order.zip", zipBytes));
        var targetDir = Path.Combine(_tempDir, "services", "OrderSvc");

        var created = await _appService.CreateFromPackageAsync(new CreateServiceFromPackageInput
        {
            PackageToken = uploaded.PackageToken,
            StripTopLevelDirectory = true,
            ServiceName = "OrderSvc",
            DisplayName = "订单服务",
            WorkDirectory = targetDir,
            ExecutablePath = "OrderSvc.exe",
            CurrentVersion = "v1.0.0"
        });

        Assert.Equal("OrderSvc", created.ServiceName);
        Assert.Equal("v1.0.0", created.CurrentVersion);
        Assert.Equal(ServiceStatusEnum.NotInstalled, created.LastKnownStatus);
        Assert.Equal(0, _nssm.InstallCallCount);

        // 文件已剥离顶层目录并完整部署
        Assert.True(File.Exists(Path.Combine(targetDir, "OrderSvc.exe")));
        Assert.True(File.Exists(Path.Combine(targetDir, "appsettings.json")));

        // bootstrap 上传包已被消费清理，staging 目录无残留
        var bootstrapDir = Path.Combine(_packagesRoot, "bootstrap");
        Assert.Empty(Directory.GetFiles(bootstrapDir, $"{uploaded.PackageToken}_*.zip"));
        var stagingDir = Path.Combine(_packagesRoot, "staging");
        Assert.True(!Directory.Exists(stagingDir) || !Directory.EnumerateFileSystemEntries(stagingDir).Any());
    }

    [Fact]
    public async Task CreateFromPackage_RejectsNonEmptyDirectory_WithoutOverwritingExistingFiles()
    {
        var zipBytes = BuildZipBytes(("App.exe", "new-version"));
        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("app.zip", zipBytes));

        var existingDir = Path.Combine(_tempDir, "existing-non-empty");
        Directory.CreateDirectory(existingDir);
        var existingFile = Path.Combine(existingDir, "important.txt");
        await File.WriteAllTextAsync(existingFile, "DO-NOT-TOUCH");

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _appService.CreateFromPackageAsync(new CreateServiceFromPackageInput
            {
                PackageToken = uploaded.PackageToken,
                StripTopLevelDirectory = false,
                ServiceName = "NonEmptySvc",
                DisplayName = "NonEmpty",
                WorkDirectory = existingDir,
                ExecutablePath = "App.exe"
            }));

        Assert.Contains("非空", ex.Message);
        Assert.Equal("DO-NOT-TOUCH", await File.ReadAllTextAsync(existingFile));
        Assert.False(File.Exists(Path.Combine(existingDir, "App.exe")));
    }

    [Fact]
    public async Task CreateFromPackage_RejectsCaseInsensitiveDuplicateName_WithoutTouchingDisk()
    {
        await _appService.CreateAsync(new ManagedServiceCreateUpdateInput
        {
            ServiceName = "DupService",
            DisplayName = "Existing",
            WorkDirectory = Path.Combine(_tempDir, "existing-svc"),
            ExecutablePath = "App.exe"
        });

        var zipBytes = BuildZipBytes(("App.exe", "v1"));
        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("dup.zip", zipBytes));
        var newTargetDir = Path.Combine(_tempDir, "should-not-be-created");

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _appService.CreateFromPackageAsync(new CreateServiceFromPackageInput
            {
                PackageToken = uploaded.PackageToken,
                ServiceName = "dupservice",
                DisplayName = "Duplicate",
                WorkDirectory = newTargetDir,
                ExecutablePath = "App.exe"
            }));

        Assert.Contains("已存在", ex.Message);
        Assert.False(Directory.Exists(newTargetDir));
    }

    [Fact]
    public async Task CreateFromPackage_RejectsExternalLogPath_ByPathGuardB1()
    {
        var zipBytes = BuildZipBytes(("App.exe", "v1"));
        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("logguard.zip", zipBytes));
        var newTargetDir = Path.Combine(_tempDir, "new-dir-for-log-guard");

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _appService.CreateFromPackageAsync(new CreateServiceFromPackageInput
            {
                PackageToken = uploaded.PackageToken,
                ServiceName = "ExternalLogSvc",
                DisplayName = "ExtLog",
                WorkDirectory = newTargetDir,
                ExecutablePath = "App.exe",
                StdoutLogPath = @"C:\Windows\Temp\escape.log"
            }));

        Assert.False(Directory.Exists(newTargetDir));
    }

    [Fact]
    public async Task CreateFromPackage_SupportsWebDirectoryDeployMode()
    {
        var zipBytes = BuildZipBytes(
            ("dist/index.html", "<h1>Hello</h1>"),
            ("dist/assets/app.js", "console.log(1);"));
        var uploaded = await _appService.UploadBootstrapPackageAsync(CreateFormFile("web.zip", zipBytes));
        var webDir = Path.Combine(_tempDir, "web-portal");

        var created = await _appService.CreateFromPackageAsync(new CreateServiceFromPackageInput
        {
            PackageToken = uploaded.PackageToken,
            StripTopLevelDirectory = true,
            DeployMode = ServiceDeployModeEnum.WebDirectory,
            ServiceName = "PortalWeb",
            DisplayName = "前端门户",
            WorkDirectory = webDir,
            ExecutablePath = string.Empty
        });

        Assert.Equal(ServiceDeployModeEnum.WebDirectory, created.DeployMode);
        Assert.Equal(ServiceStatusEnum.Unknown, created.LastKnownStatus);
        Assert.False(created.MonitorEnabled);
        Assert.Equal(string.Empty, created.ExecutablePath);
        Assert.True(File.Exists(Path.Combine(webDir, "index.html")));
    }

    [Theory]
    [InlineData(@"\\server\share\app")]
    [InlineData(@"\\server\share\sub\app")]
    [InlineData(@"\\server\share\")]
    [InlineData(@"C:\Services\MyApp")]
    public void ValidateBootstrapWorkDirectorySafety_AllowsValidUncAndDriveSubdirectories(string validWorkDir)
    {
        var ex = Record.Exception(() => _appService.ValidateBootstrapWorkDirectorySafety(validWorkDir));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData(@"\\server\share\..\escape")]
    [InlineData(@"\\server\share\CON")]
    [InlineData(@"\\server\share\sub\NUL")]
    [InlineData(@"\\server\share\app:stream")]
    [InlineData(@"\\?\C:\Services\App")]
    public void ValidateBootstrapWorkDirectorySafety_RejectsUnsafeUncPaths(string unsafeWorkDir)
    {
        Assert.Throws<UserFriendlyException>(() =>
            _appService.ValidateBootstrapWorkDirectorySafety(unsafeWorkDir));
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

    private sealed class SimpleDbContext : ISqlSugarDbContext
    {
        public SimpleDbContext(ISqlSugarClient client) => SqlSugarClient = client;
        public ISqlSugarClient SqlSugarClient { get; }
        public void BackupDataBase() { }
    }

    private sealed class SimpleDbContextProvider : ISugarDbContextProvider<ISqlSugarDbContext>
    {
        private readonly ISqlSugarDbContext _context;
        public SimpleDbContextProvider(ISqlSugarDbContext context) => _context = context;
        public Task<ISqlSugarDbContext> GetDbContextAsync() => Task.FromResult(_context);
    }

    private sealed class SimpleGuidGenerator : IGuidGenerator
    {
        public Guid Create() => Guid.NewGuid();
    }

    private sealed class StubCurrentUser : ICurrentUser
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
        public string[] Roles => Array.Empty<string>();
        public Claim? FindClaim(string claimType) => null;
        public Claim[] FindClaims(string claimType) => Array.Empty<Claim>();
        public Claim[] GetAllClaims() => Array.Empty<Claim>();
        public bool IsInRole(string roleName) => false;
    }

    private sealed class TrackingNssmExecutor : INssmExecutor
    {
        public int InstallCallCount { get; private set; }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
        {
            InstallCallCount++;
            return Task.FromResult(new NssmCommandResult { IsSuccess = true });
        }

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
            => Task.FromResult(new NssmStatusResult { Status = ServiceStatusEnum.NotInstalled });
    }

    private sealed class NoOpAlertDispatcher : IAlertDispatcher
    {
        public Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RunConsumerLoopAsync(CancellationToken stoppingToken) => Task.CompletedTask;
        public Task DispatchEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<NotificationTestExecutionResult> SendTestAsync(Guid channelId, CancellationToken cancellationToken = default)
            => Task.FromResult(new NotificationTestExecutionResult { ChannelId = channelId, IsSuccess = true });
    }
}
