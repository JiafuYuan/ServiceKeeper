using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using SqlSugar;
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
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

public class NotificationSanitizerTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<NotificationChannelEntity, Guid> _channelRepo;
    private readonly ISqlSugarRepository<NotificationRecordEntity, Guid> _recordRepo;
    private readonly INotificationSecretProtector _secretProtector;
    private readonly NotificationAppService _appService;

    public NotificationSanitizerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-notify-sanitizer-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/notify-sanitizer.db",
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
        _db.CodeFirst.InitTables<NotificationChannelEntity, NotificationRecordEntity>();

        var dbContext = new SimpleDbContext(_db);
        var provider = new SimpleDbContextProvider(dbContext);
        _channelRepo = new SqlSugarRepository<NotificationChannelEntity, Guid>(provider);
        _recordRepo = new SqlSugarRepository<NotificationRecordEntity, Guid>(provider);

        _secretProtector = new DataProtectionNotificationSecretProtector(new EphemeralDataProtectionProvider());
        _appService = new NotificationAppService(
            _channelRepo,
            _recordRepo,
            new StubAlertDispatcher(),
            _secretProtector,
            new SimpleGuidGenerator(),
            new StubCurrentUser());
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
    public async Task SmtpChannel_MasksPasswordOnRead_PreservesOnMaskOrEmpty_UpdatesOnNewValue()
    {
        var created = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP 渠道",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            CooldownMinutes = 15,
            SubscribedEvents = [AlertEventTypeEnum.ServiceStoppedUnexpectedly],
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                username = "bot@example.com",
                password = "initial-smtp-secret",
                fromAddress = "bot@example.com",
                toAddresses = "ops@example.com"
            })
        });

        // 返回 DTO 必须脱敏为 ******
        var dtoCfg = JsonSerializer.Deserialize<SmtpChannelConfig>(created.ConfigJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal(NotificationConfigSanitizer.SecretMask, dtoCfg.Password);

        // 数据库内保存加密密文（不含明文），解密后还原真实密码
        var rawRow1 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.DoesNotContain("initial-smtp-secret", rawRow1.ConfigJson);
        var storedCfg1 = JsonSerializer.Deserialize<SmtpChannelConfig>(rawRow1.ConfigJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.True(_secretProtector.IsProtected(storedCfg1.Password));
        Assert.Equal("initial-smtp-secret", _secretProtector.Unprotect(storedCfg1.Password!));

        // 编辑时传 ****** -> 保留原密钥
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP 渠道(已改名)",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            CooldownMinutes = 10,
            SubscribedEvents = [AlertEventTypeEnum.ServiceStoppedUnexpectedly, AlertEventTypeEnum.ServiceRecovered],
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                username = "bot@example.com",
                password = NotificationConfigSanitizer.SecretMask,
                fromAddress = "bot@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var rawRow2 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var storedCfg2 = JsonSerializer.Deserialize<SmtpChannelConfig>(rawRow2.ConfigJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal("initial-smtp-secret", _secretProtector.Unprotect(storedCfg2.Password!));

        // 编辑时传空串 -> 同样保留原密钥
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP 渠道(空密码更新)",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            CooldownMinutes = 10,
            SubscribedEvents = [AlertEventTypeEnum.ServiceStoppedUnexpectedly],
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                username = "bot@example.com",
                password = "",
                fromAddress = "bot@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var rawRow3 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var storedCfg3 = JsonSerializer.Deserialize<SmtpChannelConfig>(rawRow3.ConfigJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal("initial-smtp-secret", _secretProtector.Unprotect(storedCfg3.Password!));

        // 编辑时传新密码 -> 正确更新为新密码（加密落库）
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP 渠道(新密钥)",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            CooldownMinutes = 10,
            SubscribedEvents = [AlertEventTypeEnum.ServiceStoppedUnexpectedly],
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                username = "bot@example.com",
                password = "rotated-smtp-secret-v2",
                fromAddress = "bot@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var rawRow4 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.DoesNotContain("rotated-smtp-secret-v2", rawRow4.ConfigJson);
        Assert.DoesNotContain("initial-smtp-secret", rawRow4.ConfigJson);
        var storedCfg4 = JsonSerializer.Deserialize<SmtpChannelConfig>(rawRow4.ConfigJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.True(_secretProtector.IsProtected(storedCfg4.Password));
        Assert.Equal("rotated-smtp-secret-v2", _secretProtector.Unprotect(storedCfg4.Password!));
    }

    [Fact]
    public async Task ImWebhookAndCustomWebhook_SanitizeAndPreserveSecretsCorrectly()
    {
        // 1. 飞书 Secret 脱敏与保留
        var feishu = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "飞书群",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/abc",
                secret = "feishu-orig-secret",
                atAll = false
            })
        });

        Assert.DoesNotContain("feishu-orig-secret", feishu.ConfigJson);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, feishu.ConfigJson);

        await _appService.UpdateChannelAsync(feishu.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "飞书群2",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/abc",
                secret = NotificationConfigSanitizer.SecretMask,
                atAll = true
            })
        });

        var feishuDb = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == feishu.Id);
        Assert.DoesNotContain("feishu-orig-secret", feishuDb.ConfigJson);
        var feishuDbCfg = JsonSerializer.Deserialize<ImWebhookChannelConfig>(
            feishuDb.ConfigJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.True(_secretProtector.IsProtected(feishuDbCfg.Secret));
        Assert.Equal("feishu-orig-secret", _secretProtector.Unprotect(feishuDbCfg.Secret!));

        // 2. 自定义 Webhook 敏感 Headers（大小写不敏感）脱敏、保留与更新
        var custom = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "自定义回调",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.example.com/notify",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = "Bearer orig-auth-token",
                    ["X-Api-Key"] = "orig-api-key",
                    ["X-Custom-Secret"] = "orig-secret-val",
                    ["X-Service-Env"] = "production"
                }
            })
        });

        var customDtoCfg = JsonSerializer.Deserialize<CustomWebhookChannelConfig>(
            custom.ConfigJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal(NotificationConfigSanitizer.SecretMask, customDtoCfg.Headers!["Authorization"]);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, customDtoCfg.Headers!["X-Api-Key"]);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, customDtoCfg.Headers!["X-Custom-Secret"]);
        Assert.Equal("production", customDtoCfg.Headers!["X-Service-Env"]);

        // 更新时 Authorization 传 ******，X-Api-Key 传空串，X-Custom-Secret 传新值
        await _appService.UpdateChannelAsync(custom.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "自定义回调",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.example.com/notify",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = NotificationConfigSanitizer.SecretMask,
                    ["X-Api-Key"] = "",
                    ["X-Custom-Secret"] = "new-secret-v2",
                    ["X-Service-Env"] = "staging"
                }
            })
        });

        var customDb = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == custom.Id);
        var customDbCfg = JsonSerializer.Deserialize<CustomWebhookChannelConfig>(
            customDb.ConfigJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.True(_secretProtector.IsProtected(customDbCfg.Headers!["Authorization"]));
        Assert.True(_secretProtector.IsProtected(customDbCfg.Headers["X-Api-Key"]));
        Assert.True(_secretProtector.IsProtected(customDbCfg.Headers["X-Custom-Secret"]));
        Assert.Equal("Bearer orig-auth-token", _secretProtector.Unprotect(customDbCfg.Headers["Authorization"]));
        Assert.Equal("orig-api-key", _secretProtector.Unprotect(customDbCfg.Headers["X-Api-Key"]));
        Assert.Equal("new-secret-v2", _secretProtector.Unprotect(customDbCfg.Headers["X-Custom-Secret"]));
        Assert.Equal("staging", customDbCfg.Headers["X-Service-Env"]);
    }

    [Fact]
    public void TestChannelAction_DisablesOuterUnitOfWork()
    {
        var attr = typeof(NotificationAppService)
            .GetMethod(nameof(NotificationAppService.TestChannelAsync))!
            .GetCustomAttribute<UnitOfWorkAttribute>();

        Assert.NotNull(attr);
        Assert.True(attr!.IsDisabled);
    }

    [Fact]
    public async Task GetRecordsAsync_FiltersByChannelEventSuccessSuppressedAndKeyword()
    {
        var ch1 = Guid.NewGuid();
        var ch2 = Guid.NewGuid();

        await _recordRepo.InsertManyAsync(new List<NotificationRecordEntity>
        {
            new(Guid.NewGuid())
            {
                ChannelId = ch1,
                ChannelName = "飞书主群",
                ChannelType = NotificationChannelTypeEnum.Feishu,
                ServiceName = "OrderSvc",
                EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
                Title = "订单服务异常停止",
                Content = "body1",
                IsSuccess = true,
                IsSuppressed = false,
                SentAt = DateTime.Now.AddMinutes(-5)
            },
            new(Guid.NewGuid())
            {
                ChannelId = ch1,
                ChannelName = "飞书主群",
                ChannelType = NotificationChannelTypeEnum.Feishu,
                ServiceName = "OrderSvc",
                EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
                Title = "订单服务异常停止",
                Content = "body2",
                IsSuccess = true,
                IsSuppressed = true,
                SentAt = DateTime.Now.AddMinutes(-2)
            },
            new(Guid.NewGuid())
            {
                ChannelId = ch2,
                ChannelName = "邮件告警",
                ChannelType = NotificationChannelTypeEnum.Smtp,
                ServiceName = "PaySvc",
                EventType = AlertEventTypeEnum.UpgradeFailed,
                Title = "支付服务升级失败",
                Content = "body3",
                IsSuccess = false,
                IsSuppressed = false,
                ErrorMessage = "SMTP timeout",
                SentAt = DateTime.Now.AddMinutes(-1)
            }
        });

        var suppressedOnly = await _appService.GetRecordsAsync(new NotificationRecordGetListInput { IsSuppressed = true });
        Assert.Equal(1, suppressedOnly.TotalCount);
        Assert.True(suppressedOnly.Items[0].IsSuppressed);

        var failedOnly = await _appService.GetRecordsAsync(new NotificationRecordGetListInput { IsSuccess = false });
        Assert.Equal(1, failedOnly.TotalCount);
        Assert.Equal("PaySvc", failedOnly.Items[0].ServiceName);

        var byKeyword = await _appService.GetRecordsAsync(new NotificationRecordGetListInput { Keyword = "SMTP timeout" });
        Assert.Equal(1, byKeyword.TotalCount);
        Assert.Equal(ch2, byKeyword.Items[0].ChannelId);
    }

    [Fact]
    public void RedactErrorMessage_MasksUrlBasicAuthAndExtendedSensitiveQueryParams()
    {
        const string raw =
            "POST https://alice:P@ssw0rd!@hooks.example.com/v1/notify?sign=s1&access_token=at1&token=t1&key=k1&secret=sec1&api_key=ak1&apikey=ak2&app_secret=as1&client_secret=cs1&password=pw1&auth=au1&API_KEY=AK3&Client_Secret=CS2&keep=safe_val failed";

        var redacted = NotificationConfigSanitizer.RedactErrorMessage(raw);

        Assert.Contains("https://******@hooks.example.com/v1/notify", redacted);
        Assert.DoesNotContain("alice", redacted);
        Assert.DoesNotContain("P@ssw0rd!", redacted);
        Assert.Contains("sign=******", redacted);
        Assert.Contains("access_token=******", redacted);
        Assert.Contains("token=******", redacted);
        Assert.Contains("key=******", redacted);
        Assert.Contains("secret=******", redacted);
        Assert.Contains("api_key=******", redacted);
        Assert.Contains("apikey=******", redacted);
        Assert.Contains("app_secret=******", redacted);
        Assert.Contains("client_secret=******", redacted);
        Assert.Contains("password=******", redacted);
        Assert.Contains("auth=******", redacted);
        Assert.Contains("API_KEY=******", redacted);
        Assert.Contains("Client_Secret=******", redacted);
        Assert.Contains("keep=safe_val", redacted);
    }

    [Fact]
    public async Task CustomWebhook_CreateOrSwitchChannelType_ClearsLiteralMaskSensitiveHeaders()
    {
        // 1. 新建 CustomWebhook 时传入字面量 "******" 敏感 Header -> 不落库，非敏感 Header 保留
        var created = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "新建屏蔽掩码Webhook",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.example.com/new",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = NotificationConfigSanitizer.SecretMask,
                    ["X-Api-Key"] = "  ******  ",
                    ["X-Env"] = "prod",
                    ["X-Literal-Tag"] = NotificationConfigSanitizer.SecretMask
                }
            })
        });

        var createdRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var createdCfg = JsonSerializer.Deserialize<CustomWebhookChannelConfig>(
            createdRow.ConfigJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.NotNull(createdCfg.Headers);
        Assert.False(createdCfg.Headers!.ContainsKey("Authorization"));
        Assert.False(createdCfg.Headers!.ContainsKey("X-Api-Key"));
        Assert.Equal("prod", createdCfg.Headers["X-Env"]);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, createdCfg.Headers["X-Literal-Tag"]);

        // 2. 由 Feishu 切换渠道类型至 CustomWebhook 时传入字面量 "******" 敏感 Header -> 同样清理不落库
        var feishu = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "切换类型测试渠道",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/switch",
                secret = "feishu-sec"
            })
        });

        await _appService.UpdateChannelAsync(feishu.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "已切换为自定义Webhook",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.example.com/switched",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = NotificationConfigSanitizer.SecretMask,
                    ["X-Auth-Token"] = NotificationConfigSanitizer.SecretMask,
                    ["X-Env"] = "staging"
                }
            })
        });

        var switchedRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == feishu.Id);
        var switchedCfg = JsonSerializer.Deserialize<CustomWebhookChannelConfig>(
            switchedRow.ConfigJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.NotNull(switchedCfg.Headers);
        Assert.False(switchedCfg.Headers!.ContainsKey("Authorization"));
        Assert.False(switchedCfg.Headers!.ContainsKey("X-Auth-Token"));
        Assert.Equal("staging", switchedCfg.Headers["X-Env"]);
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
        public Guid? Id => Guid.Parse("11111111-1111-1111-1111-111111111111");
        public string? UserName => "admin";
        public string? Name => "Admin";
        public string? SurName => null;
        public string? PhoneNumber => null;
        public bool PhoneNumberVerified => false;
        public string? Email => null;
        public bool EmailVerified => false;
        public Guid? TenantId => null;
        public string[] Roles => ["admin"];
        public Claim? FindClaim(string claimType) => null;
        public Claim[] FindClaims(string claimType) => Array.Empty<Claim>();
        public Claim[] GetAllClaims() => Array.Empty<Claim>();
        public bool IsInRole(string roleName) => string.Equals(roleName, "admin", StringComparison.OrdinalIgnoreCase);
    }

    private sealed class StubAlertDispatcher : IAlertDispatcher
    {
        public Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RunConsumerLoopAsync(CancellationToken stoppingToken) => Task.CompletedTask;
        public Task DispatchEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<NotificationTestExecutionResult> SendTestAsync(Guid channelId, CancellationToken cancellationToken = default)
            => Task.FromResult(new NotificationTestExecutionResult { ChannelId = channelId, IsSuccess = true, SentAt = DateTime.Now });
    }
}
