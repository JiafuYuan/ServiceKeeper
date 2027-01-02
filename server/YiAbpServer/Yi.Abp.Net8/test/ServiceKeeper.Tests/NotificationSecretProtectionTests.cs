using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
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
using Yi.Abp.SqlSugarCore.Migrations;
using Yi.Framework.SqlSugarCore;
using Yi.Framework.SqlSugarCore.Abstractions;
using Yi.Framework.SqlSugarCore.Repositories;

namespace ServiceKeeper.Tests;

/// <summary>
/// 功能 7：通知凭据静态加密（ASP.NET Core DataProtection + Windows DPAPI）、
/// 展示脱敏、发送解密、跨机恢复与启动幂等迁移测试
/// </summary>
public class NotificationSecretProtectionTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _keyRingDirA;
    private readonly string _keyRingDirB;
    private readonly SqlSugarClient _db;
    private readonly ISqlSugarRepository<NotificationChannelEntity, Guid> _channelRepo;
    private readonly ISqlSugarRepository<NotificationRecordEntity, Guid> _recordRepo;
    private readonly ServiceProvider _dpProviderA;
    private readonly ServiceProvider _dpProviderB;
    private readonly INotificationSecretProtector _protectorA;
    private readonly INotificationSecretProtector _protectorB;
    private readonly NotificationAppService _appService;

    public NotificationSecretProtectionTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-secret-protect-test-{Guid.NewGuid():N}");
        _keyRingDirA = Path.Combine(_tempDir, "keys-a");
        _keyRingDirB = Path.Combine(_tempDir, "keys-b");
        Directory.CreateDirectory(_keyRingDirA);
        Directory.CreateDirectory(_keyRingDirB);

        _dpProviderA = BuildPersistentDataProtectionProvider(_keyRingDirA);
        _dpProviderB = BuildPersistentDataProtectionProvider(_keyRingDirB);
        _protectorA = new DataProtectionNotificationSecretProtector(
            _dpProviderA.GetRequiredService<IDataProtectionProvider>());
        _protectorB = new DataProtectionNotificationSecretProtector(
            _dpProviderB.GetRequiredService<IDataProtectionProvider>());

        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "DataSource=data/secret-protection.db",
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

        _appService = new NotificationAppService(
            _channelRepo,
            _recordRepo,
            new StubAlertDispatcher(),
            _protectorA,
            new SimpleGuidGenerator(),
            new StubCurrentUser());
    }

    public void Dispose()
    {
        try
        {
            _dpProviderA.Dispose();
            _dpProviderB.Dispose();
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
    public void PersistentDataProtectionWithDpapi_RoundTrip_IdempotentProtect_LegacyPlaintextAndReload()
    {
        const string secret = "Smtp!P@ss#2026_中文密钥";

        // 空串原样返回
        Assert.Equal(string.Empty, _protectorA.Protect(string.Empty));
        Assert.Equal(string.Empty, _protectorA.Unprotect(string.Empty));
        Assert.False(_protectorA.IsProtected(null));
        Assert.False(_protectorA.IsProtected(""));
        Assert.False(_protectorA.IsProtected(secret));

        // 加密输出 enc:v1: 前缀且幂等
        var encrypted = _protectorA.Protect(secret);
        Assert.StartsWith(INotificationSecretProtector.ProtectedPrefix, encrypted, StringComparison.Ordinal);
        Assert.DoesNotContain(secret, encrypted, StringComparison.Ordinal);
        Assert.True(_protectorA.IsProtected(encrypted));
        Assert.Equal(encrypted, _protectorA.Protect(encrypted));

        // 同一密钥环目录重新构建 Provider 后（模拟重启进程）可正常解密
        Assert.True(Directory.GetFiles(_keyRingDirA, "key-*.xml").Length > 0);
        using var reloadedProvider = BuildPersistentDataProtectionProvider(_keyRingDirA);
        var reloadedProtector = new DataProtectionNotificationSecretProtector(
            reloadedProvider.GetRequiredService<IDataProtectionProvider>());
        Assert.Equal(secret, reloadedProtector.Unprotect(encrypted));

        // 旧库无前缀明文兼容直接返回
        Assert.Equal("legacy-plain-secret", reloadedProtector.Unprotect("legacy-plain-secret"));
    }

    [Fact]
    public async Task CreateAndReadChannels_PersistsEncryptedSecretsAtRest_AndMasksInDto()
    {
        const string smtpPass = "SmtpSuperSecret!999";
        const string feishuSecret = "FeishuHmacSecret!888";
        const string authHeader = "Bearer CustomAuthToken!777";
        const string apiKeyHeader = "CustomApiKey!666";

        var smtp = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "加密SMTP",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                username = "ops@example.com",
                password = smtpPass,
                fromAddress = "ops@example.com",
                toAddresses = "admin@example.com"
            })
        });

        var feishu = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "加密飞书",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/enc-test",
                secret = feishuSecret,
                atAll = false
            })
        });

        var custom = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "加密自定义Webhook",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.internal.local/v1/notify",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = authHeader,
                    ["X-Api-Key"] = apiKeyHeader,
                    ["X-Env"] = "prod"
                }
            })
        });

        // 1. 直查数据库：无任何明文密钥，均以 enc:v1: 存储，非敏感 Header 仍为明文
        var smtpRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == smtp.Id);
        Assert.DoesNotContain(smtpPass, smtpRow.ConfigJson);
        var smtpStored = Deserialize<SmtpChannelConfig>(smtpRow.ConfigJson);
        Assert.True(_protectorA.IsProtected(smtpStored.Password));
        Assert.Equal(smtpPass, _protectorA.Unprotect(smtpStored.Password!));

        var feishuRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == feishu.Id);
        Assert.DoesNotContain(feishuSecret, feishuRow.ConfigJson);
        var feishuStored = Deserialize<ImWebhookChannelConfig>(feishuRow.ConfigJson);
        Assert.True(_protectorA.IsProtected(feishuStored.Secret));
        Assert.Equal(feishuSecret, _protectorA.Unprotect(feishuStored.Secret!));

        var customRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == custom.Id);
        Assert.DoesNotContain(authHeader, customRow.ConfigJson);
        Assert.DoesNotContain(apiKeyHeader, customRow.ConfigJson);
        var customStored = Deserialize<CustomWebhookChannelConfig>(customRow.ConfigJson);
        Assert.True(_protectorA.IsProtected(customStored.Headers!["Authorization"]));
        Assert.True(_protectorA.IsProtected(customStored.Headers["X-Api-Key"]));
        Assert.Equal(authHeader, _protectorA.Unprotect(customStored.Headers["Authorization"]));
        Assert.Equal(apiKeyHeader, _protectorA.Unprotect(customStored.Headers["X-Api-Key"]));
        Assert.Equal("prod", customStored.Headers["X-Env"]);

        // 2. GET /channels 与 GET /channels/{id} 回显全部脱敏为 ******（不泄露密文也不泄露明文）
        var listDtos = await _appService.GetChannelsAsync();
        Assert.Equal(3, listDtos.Count);
        foreach (var dto in listDtos)
        {
            Assert.DoesNotContain(INotificationSecretProtector.ProtectedPrefix, dto.ConfigJson);
            Assert.DoesNotContain(smtpPass, dto.ConfigJson);
            Assert.DoesNotContain(feishuSecret, dto.ConfigJson);
            Assert.DoesNotContain(authHeader, dto.ConfigJson);
            Assert.DoesNotContain(apiKeyHeader, dto.ConfigJson);
            Assert.Contains(NotificationConfigSanitizer.SecretMask, dto.ConfigJson);
        }

        var singleCustom = await _appService.GetChannelAsync(custom.Id);
        var singleCustomCfg = Deserialize<CustomWebhookChannelConfig>(singleCustom.ConfigJson);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, singleCustomCfg.Headers!["Authorization"]);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, singleCustomCfg.Headers["X-Api-Key"]);
        Assert.Equal("prod", singleCustomCfg.Headers["X-Env"]);
    }

    [Fact]
    public async Task UpdateChannel_PreservesRotatesSwitchesAndRecoversFromUndecryptableCiphertext()
    {
        // 1. 创建 SMTP 渠道
        var created = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP恢复测试",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                username = "u@example.com",
                password = "orig-password-1",
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        });

        var origRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var origCipher = Deserialize<SmtpChannelConfig>(origRow.ConfigJson).Password!;

        // 2. 同类型更新传 ****** 与 "" 均保留原加密密钥
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP恢复测试-保留掩码",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 587,
                username = "u@example.com",
                password = NotificationConfigSanitizer.SecretMask,
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var keptRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.Equal(origCipher, Deserialize<SmtpChannelConfig>(keptRow.ConfigJson).Password);

        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP恢复测试-保留空串",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 587,
                username = "u@example.com",
                password = "",
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var keptEmptyRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.Equal(origCipher, Deserialize<SmtpChannelConfig>(keptEmptyRow.ConfigJson).Password);

        // 3. 传新值重加密更新
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP恢复测试-轮换新密",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 587,
                username = "u@example.com",
                password = "rotated-password-2",
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        });
        var rotatedRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var rotatedCipher = Deserialize<SmtpChannelConfig>(rotatedRow.ConfigJson).Password!;
        Assert.NotEqual(origCipher, rotatedCipher);
        Assert.Equal("rotated-password-2", _protectorA.Unprotect(rotatedCipher));

        // 4. 模拟跨机迁移导致数据库内保存了由另一独立密钥环 B 加密的不可解密密文
        var foreignCipher = _protectorB.Protect("foreign-machine-password");
        var foreignConfigJson = JsonSerializer.Serialize(new
        {
            host = "smtp.example.com",
            port = 587,
            username = "u@example.com",
            password = foreignCipher,
            fromAddress = "u@example.com",
            toAddresses = "ops@example.com"
        });
        await _db.Updateable<NotificationChannelEntity>()
            .SetColumns(x => x.ConfigJson == foreignConfigJson)
            .Where(x => x.Id == created.Id)
            .ExecuteCommandAsync();

        // 4a. GET 详情与列表无需解密即可正常打开编辑页，且回显 ******
        var detailBeforeRecovery = await _appService.GetChannelAsync(created.Id);
        Assert.Equal(NotificationConfigSanitizer.SecretMask, Deserialize<SmtpChannelConfig>(detailBeforeRecovery.ConfigJson).Password);

        // 4b. 若用户未重新填写（传 ******）则给出清晰引导异常，不吐 500
        var preserveErr = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
            {
                Name = "SMTP未重填",
                ChannelType = NotificationChannelTypeEnum.Smtp,
                ConfigJson = JsonSerializer.Serialize(new
                {
                    host = "smtp.example.com",
                    port = 587,
                    username = "u@example.com",
                    password = NotificationConfigSanitizer.SecretMask,
                    fromAddress = "u@example.com",
                    toAddresses = "ops@example.com"
                })
            }));
        Assert.Contains("重新填写并保存密钥", preserveErr.Message);

        // 4c. 用户重新填写全新明文密码 -> 绝不因旧坏密文阻断，成功恢复加密落库！
        var recoveredDto = await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP已重新填密恢复",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 587,
                username = "u@example.com",
                password = "recovered-password-3",
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        });
        Assert.Equal(NotificationConfigSanitizer.SecretMask, Deserialize<SmtpChannelConfig>(recoveredDto.ConfigJson).Password);
        var recoveredRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        var recoveredCipher = Deserialize<SmtpChannelConfig>(recoveredRow.ConfigJson).Password!;
        Assert.True(_protectorA.IsProtected(recoveredCipher));
        Assert.Equal("recovered-password-3", _protectorA.Unprotect(recoveredCipher));

        // 5. 切换渠道类型至 Feishu -> 不残留任何旧 SMTP 密钥
        await _appService.UpdateChannelAsync(created.Id, new NotificationChannelCreateUpdateInput
        {
            Name = "已切换为飞书",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/switched",
                secret = "new-feishu-sec",
                atAll = true
            })
        });
        var switchedRow = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == created.Id);
        Assert.DoesNotContain("password", switchedRow.ConfigJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(recoveredCipher, switchedRow.ConfigJson);
        Assert.DoesNotContain("new-feishu-sec", switchedRow.ConfigJson);
        var switchedCfg = Deserialize<ImWebhookChannelConfig>(switchedRow.ConfigJson);
        Assert.Equal("new-feishu-sec", _protectorA.Unprotect(switchedCfg.Secret!));
    }

    [Fact]
    public async Task LegacyPlaintextMigration_EncryptsOnceAndIsStrictlyIdempotentOnSecondRun()
    {
        var smtpId = Guid.NewGuid();
        var feishuId = Guid.NewGuid();
        var customId = Guid.NewGuid();
        var alreadyEncryptedId = Guid.NewGuid();

        var preEncryptedSecret = _protectorA.Protect("already-protected-secret");

        await _db.Insertable(new List<NotificationChannelEntity>
        {
            new(smtpId)
            {
                Name = "旧库明文SMTP",
                ChannelType = NotificationChannelTypeEnum.Smtp,
                ConfigJson = JsonSerializer.Serialize(new
                {
                    host = "smtp.legacy.local",
                    port = 465,
                    username = "legacy@example.com",
                    password = "legacy-smtp-plain-pass",
                    fromAddress = "legacy@example.com",
                    toAddresses = "ops@example.com"
                })
            },
            new(feishuId)
            {
                Name = "旧库明文飞书",
                ChannelType = NotificationChannelTypeEnum.Feishu,
                ConfigJson = JsonSerializer.Serialize(new
                {
                    webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/legacy",
                    secret = "legacy-feishu-plain-sec",
                    atAll = false
                })
            },
            new(customId)
            {
                Name = "旧库明文自定义Webhook",
                ChannelType = NotificationChannelTypeEnum.CustomWebhook,
                ConfigJson = JsonSerializer.Serialize(new
                {
                    webhookUrl = "https://hooks.legacy.local/alert",
                    httpMethod = "POST",
                    headers = new Dictionary<string, string>
                    {
                        ["Authorization"] = "Bearer legacy-token",
                        ["X-Custom-Key"] = "legacy-key",
                        ["X-Env"] = "legacy-env"
                    }
                })
            },
            new(alreadyEncryptedId)
            {
                Name = "已加密钉钉",
                ChannelType = NotificationChannelTypeEnum.DingTalk,
                ConfigJson = JsonSerializer.Serialize(new
                {
                    webhookUrl = "https://oapi.dingtalk.com/robot/send?access_token=abc",
                    secret = preEncryptedSecret,
                    atAll = false
                })
            }
        }).ExecuteCommandAsync();

        var migration = new NotificationSecretEncryptionMigration(
            _protectorA,
            NullLogger<NotificationSecretEncryptionMigration>.Instance);

        // 首次运行：迁移 3 条历史明文记录，跳过已加密记录
        var firstResult = await migration.MigratePlaintextSecretsAsync(_db);
        Assert.True(firstResult.TableExists);
        Assert.Equal(4, firstResult.ScannedCount);
        Assert.Equal(3, firstResult.MigratedCount);
        Assert.Equal(0, firstResult.SkippedInvalidCount);

        var smtpAfter1 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == smtpId);
        var feishuAfter1 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == feishuId);
        var customAfter1 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == customId);
        var alreadyAfter1 = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == alreadyEncryptedId);

        Assert.DoesNotContain("legacy-smtp-plain-pass", smtpAfter1.ConfigJson);
        Assert.Equal("legacy-smtp-plain-pass", _protectorA.Unprotect(Deserialize<SmtpChannelConfig>(smtpAfter1.ConfigJson).Password!));

        Assert.DoesNotContain("legacy-feishu-plain-sec", feishuAfter1.ConfigJson);
        Assert.Equal("legacy-feishu-plain-sec", _protectorA.Unprotect(Deserialize<ImWebhookChannelConfig>(feishuAfter1.ConfigJson).Secret!));

        Assert.DoesNotContain("legacy-token", customAfter1.ConfigJson);
        Assert.DoesNotContain("legacy-key", customAfter1.ConfigJson);
        var customCfgAfter1 = Deserialize<CustomWebhookChannelConfig>(customAfter1.ConfigJson);
        Assert.Equal("Bearer legacy-token", _protectorA.Unprotect(customCfgAfter1.Headers!["Authorization"]));
        Assert.Equal("legacy-key", _protectorA.Unprotect(customCfgAfter1.Headers["X-Custom-Key"]));
        Assert.Equal("legacy-env", customCfgAfter1.Headers["X-Env"]);

        Assert.Equal(preEncryptedSecret, Deserialize<ImWebhookChannelConfig>(alreadyAfter1.ConfigJson).Secret);

        // 二次运行：完全幂等，零写入且密文字符串逐字节不变
        var secondResult = await migration.MigratePlaintextSecretsAsync(_db);
        Assert.Equal(4, secondResult.ScannedCount);
        Assert.Equal(0, secondResult.MigratedCount);
        Assert.Equal(0, secondResult.SkippedInvalidCount);

        Assert.Equal(smtpAfter1.ConfigJson, (await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == smtpId)).ConfigJson);
        Assert.Equal(feishuAfter1.ConfigJson, (await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == feishuId)).ConfigJson);
        Assert.Equal(customAfter1.ConfigJson, (await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == customId)).ConfigJson);
    }

    [Fact]
    public void CrossMachineOrCorruptedKeyRing_ThrowsUserFriendlyExceptionGracefully()
    {
        var cipherFromMachineA = _protectorA.Protect("machine-a-secret");

        var wrongKeyEx = Assert.Throws<UserFriendlyException>(() => _protectorB.Unprotect(cipherFromMachineA));
        Assert.Equal(DataProtectionNotificationSecretProtector.UnprotectFailureMessage, wrongKeyEx.Message);

        var corruptedEx = Assert.Throws<UserFriendlyException>(() =>
            _protectorA.Unprotect($"{INotificationSecretProtector.ProtectedPrefix}not-a-valid-payload!!!"));
        Assert.Equal(DataProtectionNotificationSecretProtector.UnprotectFailureMessage, corruptedEx.Message);

        var emptyPayloadEx = Assert.Throws<UserFriendlyException>(() =>
            _protectorA.Unprotect(INotificationSecretProtector.ProtectedPrefix));
        Assert.Equal(DataProtectionNotificationSecretProtector.UnprotectFailureMessage, emptyPayloadEx.Message);
    }

    [Fact]
    public async Task NotificationChannels_DecryptSecretsBeforeSendingAndRedactPlaintextOnFailure()
    {
        var sampleMsg = AlertDispatcher.BuildAlertMessage(
            Guid.NewGuid(),
            "OrderSvc",
            "订单服务",
            AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            null,
            "进程异常退出",
            new DateTime(2026, 12, 30, 10, 0, 0),
            "ERROR boom");

        // 1. SMTP 解密发送
        var smtpCreated = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "SMTP发送解密",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                username = "ops@example.com",
                password = "PlainSmtpSendPass!42",
                fromAddress = "ops@example.com",
                toAddresses = "admin@example.com"
            })
        });
        var smtpEntity = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == smtpCreated.Id);
        var transport = new RecordingSmtpTransport();
        var smtpChannel = new SmtpNotificationChannel(transport, _protectorA, NullLogger<SmtpNotificationChannel>.Instance);
        var smtpResult = await smtpChannel.SendAsync(smtpEntity, sampleMsg);
        Assert.True(smtpResult.IsSuccess);
        Assert.Equal("PlainSmtpSendPass!42", Assert.Single(transport.CapturedRequests).Password);

        // 2. CustomWebhook 解密敏感 Header 发送并在错误时脱敏明文
        var customCreated = await _appService.CreateChannelAsync(new NotificationChannelCreateUpdateInput
        {
            Name = "Webhook发送解密",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.internal.local/v1/send",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = "Bearer PlainWebhookToken!99",
                    ["X-Env"] = "prod"
                }
            })
        });
        var customEntity = await _db.Queryable<NotificationChannelEntity>().FirstAsync(x => x.Id == customCreated.Id);
        string? capturedAuthHeader = null;
        var handler = new StubHttpMessageHandler(req =>
        {
            capturedAuthHeader = req.Headers.TryGetValues("Authorization", out var vals) ? string.Join(",", vals) : null;
            return new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Upstream rejected Bearer PlainWebhookToken!99", Encoding.UTF8, "text/plain")
            };
        });
        var customChannel = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            _protectorA,
            NullLogger<CustomWebhookNotificationChannel>.Instance);
        var customResult = await customChannel.SendAsync(customEntity, sampleMsg);
        Assert.Equal("Bearer PlainWebhookToken!99", capturedAuthHeader);
        Assert.False(customResult.IsSuccess);
        Assert.DoesNotContain("PlainWebhookToken!99", customResult.ErrorMessage!);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, customResult.ErrorMessage!);
    }

    private static ServiceProvider BuildPersistentDataProtectionProvider(string keysDirectory)
    {
        var services = new ServiceCollection();
        var builder = services.AddDataProtection()
            .SetApplicationName("ServiceKeeper")
            .PersistKeysToFileSystem(new DirectoryInfo(keysDirectory));
        if (OperatingSystem.IsWindows())
        {
            builder.ProtectKeysWithDpapi(protectToLocalMachine: true);
        }

        return services.BuildServiceProvider();
    }

    private static T Deserialize<T>(string json)
        => JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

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

    private sealed class RecordingSmtpTransport : ISmtpClientTransport
    {
        public List<SmtpSendRequest> CapturedRequests { get; } = new();

        public Task SendAsync(SmtpSendRequest request, CancellationToken cancellationToken = default)
        {
            CapturedRequests.Add(request);
            return Task.CompletedTask;
        }
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            => _responder = responder;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_responder(request));
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpMessageHandler _handler;
        public StubHttpClientFactory(HttpMessageHandler handler) => _handler = handler;
        public HttpClient CreateClient(string name) => new(_handler, disposeHandler: false);
    }
}
