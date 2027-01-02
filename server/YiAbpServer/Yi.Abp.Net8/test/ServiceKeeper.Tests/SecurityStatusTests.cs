using System.Reflection;
using System.Security.Claims;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Users;
using Xunit;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Entities.ValueObjects;
using Yi.Framework.Rbac.Domain.Shared.Options;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

/// <summary>
/// 功能 10：admin 默认初始密码安全提醒接口单元测试
/// </summary>
public class SecurityStatusTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepo;
    private readonly ISqlSugarRepository<UserAggregateRoot> _userRepo;

    public SecurityStatusTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-security-status-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/security-status.db",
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
        _db.CodeFirst.InitTables<ManagedServiceEntity, UserAggregateRoot>();

        var dbContext = new SimpleDbContext(_db);
        var provider = new SimpleDbContextProvider(dbContext);
        _serviceRepo = new SqlSugarRepository<ManagedServiceEntity, Guid>(provider);
        _userRepo = new SqlSugarRepository<UserAggregateRoot>(provider);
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
    public async Task GetSecurityStatusAsync_DefaultAdminPasswordReturnsTrue_AndChangedPasswordReturnsFalse()
    {
        var adminUser = new UserAggregateRoot
        {
            UserName = "admin",
            Name = "管理员",
            Nick = "管理员",
            EncryPassword = new EncryPasswordValueObject("123456"),
            State = true
        };
        adminUser.BuildPassword();
        await _userRepo.InsertAsync(adminUser);

        var appService = CreateMonitorAppService(
            currentUser: new StubCurrentUser("admin", ["admin"]),
            rbacOptions: new RbacOptions { AdminPassword = "123456" });

        // 1. 默认密码 123456 -> IsUsingDefaultAdminPassword = true
        var statusBefore = await appService.GetSecurityStatusAsync();
        Assert.True(statusBefore.IsUsingDefaultAdminPassword);
        Assert.Equal("admin", statusBefore.CheckedUserName);
        Assert.False(string.IsNullOrWhiteSpace(statusBefore.Message));
        Assert.DoesNotContain("123456", statusBefore.Message!);
        Assert.DoesNotContain(adminUser.EncryPassword.Password, statusBefore.Message!);

        // 2. 修改管理员密码后 -> IsUsingDefaultAdminPassword = false
        adminUser.BuildPassword("Str0ng!Admin#2026");
        await _userRepo.UpdateAsync(adminUser);

        var statusAfter = await appService.GetSecurityStatusAsync();
        Assert.False(statusAfter.IsUsingDefaultAdminPassword);
        Assert.Equal("admin", statusAfter.CheckedUserName);
        Assert.Null(statusAfter.Message);
    }

    [Fact]
    public async Task GetSecurityStatusAsync_NonAdminUserReturnsFalse_AndEmptyConfigFallsBackTo123456()
    {
        var adminUser = new UserAggregateRoot
        {
            UserName = "admin",
            Name = "管理员",
            Nick = "管理员",
            EncryPassword = new EncryPasswordValueObject("123456"),
            State = true
        };
        adminUser.BuildPassword();
        await _userRepo.InsertAsync(adminUser);

        // 普通非管理员用户不触发 admin 告警
        var nonAdminService = CreateMonitorAppService(
            currentUser: new StubCurrentUser("operator", ["common"]),
            rbacOptions: new RbacOptions { AdminPassword = "123456" });
        var nonAdminStatus = await nonAdminService.GetSecurityStatusAsync();
        Assert.False(nonAdminStatus.IsUsingDefaultAdminPassword);
        Assert.Equal("operator", nonAdminStatus.CheckedUserName);
        Assert.Null(nonAdminStatus.Message);

        // RbacOptions:AdminPassword 为空时安全回退 "123456"
        var fallbackService = CreateMonitorAppService(
            currentUser: new StubCurrentUser("ops-admin", ["admin"]),
            rbacOptions: new RbacOptions { AdminPassword = "" });
        var fallbackStatus = await fallbackService.GetSecurityStatusAsync();
        Assert.True(fallbackStatus.IsUsingDefaultAdminPassword);
        Assert.Equal("admin", fallbackStatus.CheckedUserName);
    }

    private ServiceMonitorAppService CreateMonitorAppService(ICurrentUser currentUser, RbacOptions rbacOptions)
    {
        return new ServiceMonitorAppService(
            _serviceRepo,
            new ServiceMonitorStore(),
            new StubMonitorPoller(),
            new ServiceLogReader(new PathGuard(Options.Create(new ServiceKeeperOptions()))),
            new StubNssmExecutor(),
            new StubAppHealthProbe(),
            new StubRetentionCleanupManager(),
            _userRepo,
            Options.Create(rbacOptions),
            currentUser);
    }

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

    private sealed class StubCurrentUser : ICurrentUser
    {
        public StubCurrentUser(string userName, string[] roles)
        {
            UserName = userName;
            Roles = roles;
        }

        public bool IsAuthenticated => true;
        public Guid? Id => Guid.Parse("11111111-1111-1111-1111-111111111111");
        public string? UserName { get; }
        public string? Name => UserName;
        public string? SurName => null;
        public string? PhoneNumber => null;
        public bool PhoneNumberVerified => false;
        public string? Email => null;
        public bool EmailVerified => false;
        public Guid? TenantId => null;
        public string[] Roles { get; }
        public Claim? FindClaim(string claimType) => null;
        public Claim[] FindClaims(string claimType) => Array.Empty<Claim>();
        public Claim[] GetAllClaims() => Array.Empty<Claim>();
        public bool IsInRole(string roleName) => Roles.Any(r => string.Equals(r, roleName, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class StubMonitorPoller : IServiceMonitorPoller
    {
        public Task<IReadOnlyList<ServiceMonitorSnapshot>> PollAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ServiceMonitorSnapshot>>(Array.Empty<ServiceMonitorSnapshot>());
    }

    private sealed class StubNssmExecutor : INssmExecutor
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
            => Task.FromResult(new NssmStatusResult { Status = Yi.Abp.Domain.Shared.Enums.ServiceStatusEnum.Running });
    }

    private sealed class StubAppHealthProbe : IAppHealthProbe
    {
        public Task<AppHealthProbeResult> ProbeAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new AppHealthProbeResult { Enabled = false, IsHealthy = true });
    }

    private sealed class StubRetentionCleanupManager : IRetentionCleanupManager
    {
        public RetentionPolicySnapshot GetEffectivePolicy() => new();
        public RetentionCleanupSummary? GetLastSummary() => null;
        public Task<RetentionCleanupSummary> RunCleanupAsync(CancellationToken cancellationToken = default, bool failIfBusy = false)
            => Task.FromResult(new RetentionCleanupSummary { IsSuccess = true });
    }
}
