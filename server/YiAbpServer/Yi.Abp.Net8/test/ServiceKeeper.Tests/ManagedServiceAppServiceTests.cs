using System.Reflection;
using System.Security.Claims;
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

/// <summary>
/// ManagedServiceAppService 基于真实临时 SQLite 文件的回归测试：
/// 覆盖 Major-3（路径/盘符根目录默认日志）、Major-4（大小写不敏感查重/唯一约束/墓碑清理事务/改名）、
/// Minor-3（已安装状态集合定义与 Error 状态可改名、Stopped/Paused 禁止删除）。
/// </summary>
public class ManagedServiceAppServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ServiceMonitorStore _monitorStore;
    private readonly ManagedServiceAppService _service;

    public ManagedServiceAppServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-appservice-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/test.db",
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

        var dbContext = new TestSqlSugarDbContext(_db);
        var provider = new TestSugarDbContextProvider(dbContext);
        var repository = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);

        var options = Options.Create(new ServiceKeeperOptions());
        _monitorStore = new ServiceMonitorStore();
        _service = new ManagedServiceAppService(
            repository,
            new NoOpNssmExecutor(),
            new SimpleGuidGenerator(),
            new TestCurrentUser(),
            options,
            new PathGuard(options),
            _monitorStore);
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
                    // 忽略瞬时句柄延迟释放
                }
            }
        }
    }

    private static ManagedServiceCreateUpdateInput BuildValidInput(
        string serviceName,
        string? workDir = null,
        string? exePath = null,
        string? stdoutLog = null,
        string? stderrLog = null)
    {
        return new ManagedServiceCreateUpdateInput
        {
            ServiceName = serviceName,
            DisplayName = $"{serviceName} Display",
            WorkDirectory = workDir ?? @"C:\Services\Demo",
            ExecutablePath = exePath ?? "DemoWorker.exe",
            StdoutLogPath = stdoutLog,
            StderrLogPath = stderrLog,
            StopTimeoutSeconds = 30,
            HealthCheckSeconds = 15
        };
    }

    [Fact]
    public async Task CreateAsync_RejectsCaseInsensitiveDuplicate_AndDbUniqueConstraintEnforcesIt()
    {
        var created = await _service.CreateAsync(BuildValidInput("DemoSvc"));
        Assert.Equal("DemoSvc", created.ServiceName);

        // 应用层大小写不敏感查重拦截
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.CreateAsync(BuildValidInput("demosvc")));

        // 数据库层唯一约束（uk_Sk_ManagedService_NormalizedServiceName）同样拦截直接写入
        var rawConflict = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "DEMOSVC",
            DisplayName = "Raw Conflict",
            WorkDirectory = @"C:\Services\Demo",
            ExecutablePath = "DemoWorker.exe",
            StdoutLogPath = @"C:\Services\Demo\logs\stdout.log",
            StderrLogPath = @"C:\Services\Demo\logs\stderr.log"
        };

        await Assert.ThrowsAnyAsync<Exception>(() =>
            _db.Insertable(rawConflict).ExecuteCommandAsync());
    }

    [Fact]
    public async Task CreateAsync_AfterSoftDelete_AllowsReCreatingWithDifferentCase()
    {
        var first = await _service.CreateAsync(BuildValidInput("DemoSvc"));
        await _service.DeleteAsync(first.Id);

        var recreated = await _service.CreateAsync(BuildValidInput("demosvc"));

        Assert.NotEqual(first.Id, recreated.Id);
        Assert.Equal("demosvc", recreated.ServiceName);

        var allRows = await _db.Queryable<ManagedServiceEntity>().ToListAsync();
        Assert.Single(allRows);
        Assert.Equal("demosvc", allRows[0].ServiceName);
        Assert.Equal("DEMOSVC", allRows[0].NormalizedServiceName);
        Assert.False(allRows[0].IsDeleted);
    }

    [Theory]
    [InlineData(ServiceStatusEnum.NotInstalled)]
    [InlineData(ServiceStatusEnum.Unknown)]
    [InlineData(ServiceStatusEnum.Error)]
    public async Task UpdateAsync_WhenNotInstalledOrError_AllowsCaseOnlyAndFullRename(ServiceStatusEnum status)
    {
        var created = await _service.CreateAsync(BuildValidInput("DemoSvc"));
        await _db.Updateable<ManagedServiceEntity>()
            .SetColumns(x => x.LastKnownStatus == status)
            .Where(x => x.Id == created.Id)
            .ExecuteCommandAsync();

        // 1. 仅变更大小写：更新同一记录，不产生双记录
        var caseUpdated = await _service.UpdateAsync(created.Id, BuildValidInput("demosvc"));
        Assert.Equal(created.Id, caseUpdated.Id);
        Assert.Equal("demosvc", caseUpdated.ServiceName);

        // 2. 改为新服务名（尤其验证 Error 状态不会被锁死改名）
        var renamed = await _service.UpdateAsync(created.Id, BuildValidInput("RenamedSvc"));
        Assert.Equal(created.Id, renamed.Id);
        Assert.Equal("RenamedSvc", renamed.ServiceName);

        var count = await _db.Queryable<ManagedServiceEntity>().CountAsync();
        Assert.Equal(1, count);
    }

    [Theory]
    [InlineData(ServiceStatusEnum.Stopped)]
    [InlineData(ServiceStatusEnum.Starting)]
    [InlineData(ServiceStatusEnum.Running)]
    [InlineData(ServiceStatusEnum.Stopping)]
    [InlineData(ServiceStatusEnum.Paused)]
    public async Task UpdateAsync_WhenInstalled_RejectsBothCaseOnlyAndDifferentNameRename(ServiceStatusEnum installedStatus)
    {
        var created = await _service.CreateAsync(BuildValidInput("DemoSvc"));
        await _db.Updateable<ManagedServiceEntity>()
            .SetColumns(x => x.LastKnownStatus == installedStatus)
            .Where(x => x.Id == created.Id)
            .ExecuteCommandAsync();

        // 仅改大小写也应清晰拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.UpdateAsync(created.Id, BuildValidInput("demosvc")));

        // 改不同服务名应拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.UpdateAsync(created.Id, BuildValidInput("OtherSvc")));

        // 服务名未变时允许更新展示名等其他配置
        var inputSameName = BuildValidInput("DemoSvc");
        inputSameName.DisplayName = "Updated Display";
        var updated = await _service.UpdateAsync(created.Id, inputSameName);
        Assert.Equal("Updated Display", updated.DisplayName);
    }

    [Fact]
    public async Task UpdateAsync_RejectsCaseInsensitiveConflictWithAnotherRecord_AndCleansSoftDeletedTombstone()
    {
        var svcA = await _service.CreateAsync(BuildValidInput("SvcAlpha"));
        var svcB = await _service.CreateAsync(BuildValidInput("SvcBeta"));

        // SvcBeta 试图改名为 svcalpha -> 冲突拦截
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.UpdateAsync(svcB.Id, BuildValidInput("svcalpha")));

        // 软删除 SvcAlpha 后，SvcBeta 改名为 svcalpha 应清理墓碑并在事务内成功
        await _service.DeleteAsync(svcA.Id);
        var updatedB = await _service.UpdateAsync(svcB.Id, BuildValidInput("svcalpha"));
        Assert.Equal("svcalpha", updatedB.ServiceName);

        var rows = await _db.Queryable<ManagedServiceEntity>().ToListAsync();
        Assert.Single(rows);
        Assert.Equal(svcB.Id, rows[0].Id);
    }

    [Theory]
    [InlineData(ServiceStatusEnum.Stopped)]
    [InlineData(ServiceStatusEnum.Starting)]
    [InlineData(ServiceStatusEnum.Running)]
    [InlineData(ServiceStatusEnum.Stopping)]
    [InlineData(ServiceStatusEnum.Paused)]
    public async Task DeleteAsync_RejectsAllInstalledStatusesToPreventOrphanServices(ServiceStatusEnum installedStatus)
    {
        var created = await _service.CreateAsync(BuildValidInput($"InstalledSvc_{installedStatus}"));
        await _db.Updateable<ManagedServiceEntity>()
            .SetColumns(x => x.LastKnownStatus == installedStatus)
            .Where(x => x.Id == created.Id)
            .ExecuteCommandAsync();

        await Assert.ThrowsAsync<UserFriendlyException>(() => _service.DeleteAsync(created.Id));
    }

    [Theory]
    [InlineData(ServiceStatusEnum.NotInstalled)]
    [InlineData(ServiceStatusEnum.Unknown)]
    [InlineData(ServiceStatusEnum.Error)]
    public async Task DeleteAsync_AllowsNonInstalledAndErrorStatuses(ServiceStatusEnum deletableStatus)
    {
        var created = await _service.CreateAsync(BuildValidInput($"DeletableSvc_{deletableStatus}"));
        await _db.Updateable<ManagedServiceEntity>()
            .SetColumns(x => x.LastKnownStatus == deletableStatus)
            .Where(x => x.Id == created.Id)
            .ExecuteCommandAsync();

        await _service.DeleteAsync(created.Id);

        var row = await _db.Queryable<ManagedServiceEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.True(row.IsDeleted);
    }

    [Fact]
    public async Task CreateAsync_DriveRootWorkDirectory_GeneratesValidRootedDefaultLogPaths()
    {
        var created = await _service.CreateAsync(BuildValidInput("RootSvc", workDir: @"C:\"));

        Assert.Equal(@"C:\logs\stdout.log", created.StdoutLogPath);
        Assert.Equal(@"C:\logs\stderr.log", created.StderrLogPath);
    }

    [Theory]
    [InlineData(@"relative\dir", "app.exe", null, null)]
    [InlineData(@".\app", "app.exe", null, null)]
    [InlineData(@"C:\Services\Bad""Dir", "app.exe", null, null)]
    [InlineData("C:\\Services\\Bad\tDir", "app.exe", null, null)]
    [InlineData(@"C:\Services\Ok", "app\"bad.exe", null, null)]
    [InlineData(@"C:\Services\Ok", "app.exe", "logs\\bad\"out.log", null)]
    [InlineData(@"C:\Services\Ok", "app.exe", null, "logs\\bad\nerr.log")]
    public async Task CreateAsync_RejectsInvalidPathsControlCharsAndQuotes(
        string workDir,
        string exePath,
        string? stdoutLog,
        string? stderrLog)
    {
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.CreateAsync(BuildValidInput("PathCheckSvc", workDir, exePath, stdoutLog, stderrLog)));
    }

    [Fact]
    public async Task CreateAndUpdate_RejectsExternalLogPathOutsideWorkDirAndAllowedRoots()
    {
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.CreateAsync(BuildValidInput("ExtLogSvc", stdoutLog: @"C:\Windows\win.ini")));

        var created = await _service.CreateAsync(BuildValidInput("ValidLogSvc"));
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _service.UpdateAsync(created.Id, BuildValidInput("ValidLogSvc", stderrLog: @"C:\Windows\win.ini")));
    }

    [Fact]
    public async Task DeleteAsync_ImmediatelyRemovesSnapshotFromMonitorStore()
    {
        var created = await _service.CreateAsync(BuildValidInput("DeleteSnapSvc"));
        _monitorStore.UpsertSnapshot(new ServiceMonitorSnapshot
        {
            ServiceId = created.Id,
            ServiceName = created.ServiceName,
            Status = ServiceStatusEnum.NotInstalled
        });

        Assert.NotNull(_monitorStore.GetSnapshot(created.Id));

        await _service.DeleteAsync(created.Id);

        Assert.Null(_monitorStore.GetSnapshot(created.Id));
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

    private sealed class TestCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Empty;
        public string? UserName => "tester";
        public string? Name => "Tester";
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

    private sealed class NoOpNssmExecutor : INssmExecutor
    {
        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = false });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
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
}
