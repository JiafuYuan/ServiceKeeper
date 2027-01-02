using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MailKit.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;

namespace ServiceKeeper.Tests;

public class NotificationChannelsTests
{
    private static AlertMessage CreateSampleMessage(string? recentLogs = null)
    {
        return AlertDispatcher.BuildAlertMessage(
            serviceId: Guid.Parse("11111111-2222-3333-4444-555555555555"),
            serviceName: "OrderWorker",
            displayName: "订单处理服务",
            eventType: AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            customTitle: null,
            reason: "服务进程异常退出（ExitCode=137）",
            occurredAt: new DateTime(2026, 12, 29, 10, 30, 0),
            recentErrorLogs: recentLogs ?? "ERROR: OutOfMemoryException\nLine2: C:\\Services\\Order\\app.exe \"quoted\"");
    }

    // ==================== 1. SMTP ====================

    [Fact]
    public async Task SmtpChannel_AssemblesMimeMessageWithMultipleRecipientsAndSendsViaTransport()
    {
        var transport = new RecordingSmtpTransport();
        var channel = new SmtpNotificationChannel(transport, NullLogger<SmtpNotificationChannel>.Instance);
        Assert.True(channel.CanHandle(NotificationChannelTypeEnum.Smtp));
        Assert.False(channel.CanHandle(NotificationChannelTypeEnum.Feishu));

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "运维邮件",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 587,
                securityMode = "StartTls",
                username = "alerts@example.com",
                password = "SuperSecretSmtpPassword!@#",
                fromAddress = "alerts@example.com",
                fromName = "ServiceKeeper Ops",
                toAddresses = "ops1@example.com; ops2@example.com, ops3@example.com"
            })
        };

        var msg = CreateSampleMessage();
        var result = await channel.SendAsync(entity, msg);

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);

        var sent = Assert.Single(transport.CapturedRequests);
        Assert.Equal("smtp.example.com", sent.Host);
        Assert.Equal(587, sent.Port);
        Assert.Equal(SecureSocketOptions.StartTls, sent.SecurityOptions);
        Assert.Equal("alerts@example.com", sent.Username);
        Assert.Equal("SuperSecretSmtpPassword!@#", sent.Password);
        Assert.Equal(msg.Title, sent.Message.Subject);
        Assert.Equal(
            msg.Content.Replace("\r\n", "\n"),
            (sent.Message.TextBody ?? string.Empty).Replace("\r\n", "\n"));
        Assert.Equal(3, sent.Message.To.Count);
        Assert.Contains("ops1@example.com", sent.Message.To.ToString());
        Assert.Contains("ops2@example.com", sent.Message.To.ToString());
        Assert.Contains("ops3@example.com", sent.Message.To.ToString());
    }

    [Fact]
    public async Task SmtpChannel_SupportsToAddressesJsonArrayAndRejectsInvalidEmail()
    {
        var transport = new RecordingSmtpTransport();
        var channel = new SmtpNotificationChannel(transport, NullLogger<SmtpNotificationChannel>.Instance);

        var validArrayEntity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "数组收件人",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                securityMode = "SslOnConnect",
                fromAddress = "sender@example.com",
                toAddresses = new[] { "a@example.com", "b@example.com" }
            })
        };

        var okResult = await channel.SendAsync(validArrayEntity, CreateSampleMessage());
        Assert.True(okResult.IsSuccess);
        Assert.Equal(2, transport.CapturedRequests[0].Message.To.Count);

        var badEmailEntity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "非法邮箱",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                fromAddress = "sender@example.com",
                toAddresses = "not-an-email"
            })
        };

        var failResult = await channel.SendAsync(badEmailEntity, CreateSampleMessage());
        Assert.False(failResult.IsSuccess);
        Assert.Contains("格式不合法", failResult.ErrorMessage);
    }

    [Fact]
    public async Task SmtpChannel_IsolatesTransportExceptionAndRedactsPassword()
    {
        const string secretPass = "UltraSensitivePassword999";
        var transport = new RecordingSmtpTransport
        {
            ExceptionToThrow = new InvalidOperationException($"Auth failed for password={secretPass}")
        };
        var channel = new SmtpNotificationChannel(transport, NullLogger<SmtpNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "失败邮件测试",
            ChannelType = NotificationChannelTypeEnum.Smtp,
            ConfigJson = JsonSerializer.Serialize(new
            {
                host = "smtp.example.com",
                port = 465,
                username = "u@example.com",
                password = secretPass,
                fromAddress = "u@example.com",
                toAddresses = "ops@example.com"
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
        Assert.DoesNotContain(secretPass, result.ErrorMessage!);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, result.ErrorMessage!);
    }

    // ==================== 2. Feishu ====================

    [Fact]
    public async Task FeishuChannel_ComputesExactHmacSha256SignatureAndValidatesResponseCode()
    {
        var fixedTime = new DateTimeOffset(2026, 12, 29, 2, 0, 0, TimeSpan.Zero);
        var expectedTs = fixedTime.ToUnixTimeSeconds().ToString();
        const string secret = "feishu-secret-abc";
        var expectedSign = Convert.ToBase64String(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes($"{expectedTs}\n{secret}"), Array.Empty<byte>()));

        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"code":0,"msg":"success","data":{}}""", Encoding.UTF8, "application/json")
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance,
            utcClock: () => fixedTime);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "飞书告警群",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/test-hook",
                secret,
                atAll = true
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());
        Assert.True(result.IsSuccess);

        var req = Assert.Single(handler.CapturedRequests);
        Assert.Equal("https://open.feishu.cn/open-apis/bot/v2/hook/test-hook", req.Url);
        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal(expectedTs, doc.RootElement.GetProperty("timestamp").GetString());
        Assert.Equal(expectedSign, doc.RootElement.GetProperty("sign").GetString());
        Assert.Equal("text", doc.RootElement.GetProperty("msg_type").GetString());
        Assert.Contains("<at user_id=\"all\">", doc.RootElement.GetProperty("content").GetProperty("text").GetString());
    }

    [Fact]
    public async Task FeishuChannel_NonZeroCodeFailsAndNeverLeaksSecret()
    {
        const string secret = "feishu-top-secret-888";
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent($$"""{"code":19021,"msg":"sign match fail {{secret}}"}""", Encoding.UTF8, "application/json")
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "飞书失败测试",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/test-hook",
                secret
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());
        Assert.False(result.IsSuccess);
        Assert.Contains("19021", result.ErrorMessage);
        Assert.DoesNotContain(secret, result.ErrorMessage!);
    }

    // ==================== 3. DingTalk ====================

    [Fact]
    public async Task DingTalkChannel_AppendsHmacSha256QuerySignaturePreservingExistingQueryAndValidatesErrCode()
    {
        var fixedTime = new DateTimeOffset(2026, 12, 29, 2, 0, 0, TimeSpan.Zero);
        var expectedTsMs = fixedTime.ToUnixTimeMilliseconds().ToString();
        const string secret = "SEC1234567890abcdef";
        var expectedSign = Uri.EscapeDataString(Convert.ToBase64String(
            HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(secret),
                Encoding.UTF8.GetBytes($"{expectedTsMs}\n{secret}"))));

        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"errcode":0,"errmsg":"ok"}""", Encoding.UTF8, "application/json")
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance,
            utcClock: () => fixedTime);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "钉钉群",
            ChannelType = NotificationChannelTypeEnum.DingTalk,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://oapi.dingtalk.com/robot/send?access_token=tok123",
                secret,
                atAll = true
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());
        Assert.True(result.IsSuccess);

        var req = Assert.Single(handler.CapturedRequests);
        Assert.Equal(
            $"https://oapi.dingtalk.com/robot/send?access_token=tok123&timestamp={expectedTsMs}&sign={expectedSign}",
            req.Url);

        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal("markdown", doc.RootElement.GetProperty("msgtype").GetString());
        Assert.True(doc.RootElement.GetProperty("at").GetProperty("isAtAll").GetBoolean());
    }

    [Fact]
    public async Task DingTalkChannel_NonZeroErrCodeFailsAndRedactsSignedUrlAndSecret()
    {
        const string secret = "SEC-my-dingtalk-secret";
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"errcode":310000,"errmsg":"sign not match"}""", Encoding.UTF8, "application/json")
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "钉钉失败",
            ChannelType = NotificationChannelTypeEnum.DingTalk,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://oapi.dingtalk.com/robot/send?access_token=tok123",
                secret
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());
        Assert.False(result.IsSuccess);
        Assert.Contains("310000", result.ErrorMessage);
        Assert.DoesNotContain(secret, result.ErrorMessage!);
        Assert.DoesNotContain("tok123", result.ErrorMessage!);
    }

    // ==================== 4. WeCom ====================

    [Fact]
    public async Task WeComChannel_SendsMarkdownOrAtAllTextAndValidatesErrCode()
    {
        var callCount = 0;
        var handler = new StubHttpMessageHandler(_ =>
        {
            callCount++;
            var body = callCount == 1
                ? """{"errcode":0,"errmsg":"ok"}"""
                : """{"errcode":93000,"errmsg":"invalid webhook url"}""";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
        });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance);

        // 1. AtAll = true -> text + mentioned_list: ["@all"]
        var atAllEntity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "企微全员",
            ChannelType = NotificationChannelTypeEnum.WeCom,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://qyapi.weixin.qq.com/cgi-bin/webhook/send?key=wecom-key-1",
                atAll = true
            })
        };
        var r1 = await channel.SendAsync(atAllEntity, CreateSampleMessage());
        Assert.True(r1.IsSuccess);

        using (var doc1 = JsonDocument.Parse(handler.CapturedRequests[0].Body!))
        {
            Assert.Equal("text", doc1.RootElement.GetProperty("msgtype").GetString());
            var mentioned = doc1.RootElement.GetProperty("text").GetProperty("mentioned_list")[0].GetString();
            Assert.Equal("@all", mentioned);
        }

        // 2. AtAll = false + errcode != 0 -> markdown + failure
        var mdEntity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "企微Markdown",
            ChannelType = NotificationChannelTypeEnum.WeCom,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://qyapi.weixin.qq.com/cgi-bin/webhook/send?key=wecom-key-2",
                atAll = false
            })
        };
        var r2 = await channel.SendAsync(mdEntity, CreateSampleMessage());
        Assert.False(r2.IsSuccess);
        Assert.Contains("93000", r2.ErrorMessage);
        using (var doc2 = JsonDocument.Parse(handler.CapturedRequests[1].Body!))
        {
            Assert.Equal("markdown", doc2.RootElement.GetProperty("msgtype").GetString());
        }
    }

    // ==================== 5. CustomWebhook ====================

    [Fact]
    public async Task CustomWebhookChannel_AppliesCustomHeadersAndSafelyJsonEscapesTemplateValues()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.Accepted)
            {
                Content = new StringContent("accepted", Encoding.UTF8, "text/plain")
            });

        var channel = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<CustomWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "自定义事件总线",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.internal.local/v1/alerts",
                httpMethod = "PUT",
                contentType = "application/json",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = "Bearer secret-token-xyz",
                    ["X-Source"] = "ServiceKeeper"
                },
                bodyTemplate = """{"svc":"{{serviceName}}","display":"{{displayName}}","event":"{{eventType}}","title":"{{title}}","reason":"{{reason}}","at":"{{occurredAt}}","logs":"{{recentErrorLogs}}"}"""
            })
        };

        var maliciousLog = "Error: \"injected\": true,\nPath: C:\\Temp\\bad\tline";
        var msg = CreateSampleMessage(maliciousLog);

        var result = await channel.SendAsync(entity, msg);
        Assert.True(result.IsSuccess);

        var req = Assert.Single(handler.CapturedRequests);
        Assert.Equal(HttpMethod.Put, req.Method);
        Assert.Equal("Bearer secret-token-xyz", req.Headers["Authorization"]);
        Assert.Equal("ServiceKeeper", req.Headers["X-Source"]);

        // 验证注入的引号、反斜杠、换行、制表符经 JSON 安全转义后仍为 100% 合法 JSON，且值完全还原
        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal("OrderWorker", doc.RootElement.GetProperty("svc").GetString());
        Assert.Equal("订单处理服务", doc.RootElement.GetProperty("display").GetString());
        Assert.Equal("ServiceStoppedUnexpectedly", doc.RootElement.GetProperty("event").GetString());
        Assert.Equal(maliciousLog, doc.RootElement.GetProperty("logs").GetString());
    }

    [Theory]
    [InlineData("file:///C:/Windows/win.ini")]
    [InlineData("ftp://example.com/hook")]
    [InlineData("javascript:alert(1)")]
    [InlineData("https://example.com/hook\r\nX-Injected: 1")]
    [InlineData("relative/path")]
    public void WebhookUrlValidator_RejectsIllegalSchemesAndControlChars(string invalidUrl)
    {
        Assert.Throws<UserFriendlyException>(() =>
            NotificationConfigSanitizer.ValidateWebhookUrl(invalidUrl));
    }

    [Theory]
    [InlineData("X-Bad\r\nHeader", "ok")]
    [InlineData("X-Test", "val\r\nX-Injected: evil")]
    [InlineData("X-Null", "val\0null")]
    [InlineData("Invalid Header With Space", "ok")]
    public void CustomWebhookHeaders_RejectCrlfAndControlCharInjection(string headerName, string headerValue)
    {
        var configJson = JsonSerializer.Serialize(new
        {
            webhookUrl = "https://hooks.example.com/alert",
            httpMethod = "POST",
            headers = new Dictionary<string, string>
            {
                [headerName] = headerValue
            }
        });

        Assert.Throws<UserFriendlyException>(() =>
            NotificationConfigSanitizer.MergeAndValidateConfigJson(
                NotificationChannelTypeEnum.CustomWebhook,
                configJson));
    }

    [Fact]
    public void CustomWebhookMethod_RejectsNonPostOrPut()
    {
        var configJson = JsonSerializer.Serialize(new
        {
            webhookUrl = "https://hooks.example.com/alert",
            httpMethod = "DELETE"
        });

        Assert.Throws<UserFriendlyException>(() =>
            NotificationConfigSanitizer.MergeAndValidateConfigJson(
                NotificationChannelTypeEnum.CustomWebhook,
                configJson));
    }

    // ==================== 6. Bounded Response (Major-2) ====================

    [Fact]
    public async Task ImWebhookChannel_Bounds5MbStreamingResponseReadAndAvoidsFullBuffering()
    {
        const int fiveMb = 5 * 1024 * 1024;
        var countingStream = new CountingLargeStream(fiveMb, (byte)'A');
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(countingStream)
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "超大响应飞书测试",
            ChannelType = NotificationChannelTypeEnum.Feishu,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://open.feishu.cn/open-apis/bot/v2/hook/large-body"
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());

        Assert.False(result.IsSuccess);
        Assert.Contains("截断", result.ErrorMessage);
        Assert.True(countingStream.TotalBytesRead > 0);
        Assert.True(
            countingStream.TotalBytesRead <= NotificationHttpHelper.DefaultMaxResponseBytes + 8192,
            $"IM Webhook 底层流实际读取 {countingStream.TotalBytesRead} 字节，超出有界上限。");
    }

    [Fact]
    public async Task CustomWebhookChannel_Bounds5MbStreamingResponseReadAndAvoidsFullBuffering()
    {
        const int fiveMb = 5 * 1024 * 1024;
        var countingStream = new CountingLargeStream(fiveMb, (byte)'E');
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StreamContent(countingStream)
            });

        var channel = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<CustomWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "超大响应自定义Webhook测试",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = "https://hooks.internal.local/v1/huge-error",
                httpMethod = "POST"
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());

        Assert.False(result.IsSuccess);
        Assert.Contains("HTTP 500", result.ErrorMessage);
        Assert.True(countingStream.TotalBytesRead > 0);
        Assert.True(
            countingStream.TotalBytesRead <= NotificationHttpHelper.DefaultMaxResponseBytes + 8192,
            $"Custom Webhook 底层流实际读取 {countingStream.TotalBytesRead} 字节，超出有界上限。");
    }

    [Fact]
    public async Task ReadBoundedResponseAsync_SafelyHandlesTruncatedMultiByteUtf8Tail()
    {
        // 每个 '中' 为 3 字节 UTF-8；10 字节将在第 4 个字符的第 1 字节处截断
        var payload = Encoding.UTF8.GetBytes("中中中中中");
        using var content = new StreamContent(new MemoryStream(payload));

        var bounded = await NotificationHttpHelper.ReadBoundedResponseAsync(content, maxBytes: 10);

        Assert.True(bounded.IsTruncated);
        Assert.Equal(10, bounded.BytesRead);
        Assert.Equal("中中中", bounded.Content);
    }

    // ==================== 7. Single-Pass Template & Redaction (Minor-1 & Minor-2) ====================

    [Fact]
    public void CustomWebhookChannel_RenderBody_SinglePassDoesNotDoubleExpandPlaceholders()
    {
        var config = new CustomWebhookChannelConfig
        {
            WebhookUrl = "https://hooks.example.com/alert",
            HttpMethod = "POST",
            ContentType = "application/json",
            BodyTemplate = """{"reason":"{{reason}}","logs":"{{recentErrorLogs}}","content":"{{content}}"}"""
        };

        var msg = AlertDispatcher.BuildAlertMessage(
            serviceId: Guid.NewGuid(),
            serviceName: "OrderWorker",
            displayName: "订单服务",
            eventType: AlertEventTypeEnum.ServiceStoppedUnexpectedly,
            customTitle: "Alert",
            reason: "Reason with {{recentErrorLogs}}",
            occurredAt: new DateTime(2026, 12, 29, 10, 30, 0),
            recentErrorLogs: "stderr contains {{content}}");

        var rendered = CustomWebhookNotificationChannel.RenderBody(config, msg);

        using var doc = JsonDocument.Parse(rendered);
        Assert.Equal("Reason with {{recentErrorLogs}}", doc.RootElement.GetProperty("reason").GetString());
        Assert.Equal("stderr contains {{content}}", doc.RootElement.GetProperty("logs").GetString());
        Assert.Contains("stderr contains {{content}}", doc.RootElement.GetProperty("content").GetString());
    }

    [Fact]
    public async Task CustomWebhookChannel_RedactsWebhookUrlAndSensitiveHeadersOnErrorAndException()
    {
        const string webhookUrl = "https://opsuser:BasicPass999@hooks.internal.local/v1/alerts?api_key=QueryKey777&client_secret=ClientSec888";
        const string authValue = "Bearer SuperSecretHeaderToken123";
        const string apiKeyHeader = "HeaderApiKey456";

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "脱敏验证自定义Webhook",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl,
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = authValue,
                    ["X-Api-Key"] = apiKeyHeader
                }
            })
        };

        // 1. HTTP 500 响应体回显完整 URL、Basic Auth、查询参数与敏感 Header
        var httpErrorHandler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(
                    $"Failed calling {webhookUrl} with {authValue} and {apiKeyHeader} and https://u2:p2@other.local/x?app_secret=OtherSec",
                    Encoding.UTF8,
                    "text/plain")
            });
        var ch1 = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(httpErrorHandler),
            NullLogger<CustomWebhookNotificationChannel>.Instance);

        var r1 = await ch1.SendAsync(entity, CreateSampleMessage());
        Assert.False(r1.IsSuccess);
        Assert.DoesNotContain("BasicPass999", r1.ErrorMessage!);
        Assert.DoesNotContain("QueryKey777", r1.ErrorMessage!);
        Assert.DoesNotContain("ClientSec888", r1.ErrorMessage!);
        Assert.DoesNotContain(authValue, r1.ErrorMessage!);
        Assert.DoesNotContain(apiKeyHeader, r1.ErrorMessage!);
        Assert.DoesNotContain("u2:p2", r1.ErrorMessage!);
        Assert.DoesNotContain("OtherSec", r1.ErrorMessage!);

        // 2. 底层抛出异常消息包含 URL 与敏感 Header
        var throwingHandler = new StubHttpMessageHandler(_ =>
            throw new HttpRequestException($"Connection failed to {webhookUrl} using {authValue} / {apiKeyHeader}"));
        var ch2 = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(throwingHandler),
            NullLogger<CustomWebhookNotificationChannel>.Instance);

        var r2 = await ch2.SendAsync(entity, CreateSampleMessage());
        Assert.False(r2.IsSuccess);
        Assert.DoesNotContain("BasicPass999", r2.ErrorMessage!);
        Assert.DoesNotContain("QueryKey777", r2.ErrorMessage!);
        Assert.DoesNotContain("ClientSec888", r2.ErrorMessage!);
        Assert.DoesNotContain(authValue, r2.ErrorMessage!);
        Assert.DoesNotContain(apiKeyHeader, r2.ErrorMessage!);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, r2.ErrorMessage!);
    }

    // ==================== 8. Truncated Non-2xx Marker Preservation (M4 Minor-New-1) ====================

    [Fact]
    public async Task ImWebhookChannel_Http500With70KbBody_PreservesTruncatedMarkerAtEndAndRedactsSecrets()
    {
        const string secret = "SEC-im-500-secret-xyz";
        const string accessToken = "im-access-token-999";
        var prefix = $"Gateway error calling https://oapi.dingtalk.com/robot/send?access_token={accessToken}&secret={secret} detail=";
        var body70Kb = prefix + new string('X', 70 * 1024);

        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(body70Kb, Encoding.UTF8, "text/plain")
            });

        var channel = new ImWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<ImWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "钉钉70KB错误响应测试",
            ChannelType = NotificationChannelTypeEnum.DingTalk,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = $"https://oapi.dingtalk.com/robot/send?access_token={accessToken}",
                secret
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
        Assert.Contains("HTTP 500", result.ErrorMessage!);
        Assert.EndsWith(" [响应体已截断]", result.ErrorMessage!, StringComparison.Ordinal);
        Assert.DoesNotContain(secret, result.ErrorMessage!);
        Assert.DoesNotContain(accessToken, result.ErrorMessage!);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, result.ErrorMessage!);
    }

    [Fact]
    public async Task CustomWebhookChannel_Http500With70KbBody_PreservesTruncatedMarkerAtEndAndRedactsSecrets()
    {
        const string apiKeyParam = "custom-query-key-777";
        const string authHeader = "Bearer CustomHugeErrorToken888";
        var prefix = $"Upstream 500 on https://hooks.internal.local/v1/alert?api_key={apiKeyParam} auth={authHeader} payload=";
        var body70Kb = prefix + new string('Y', 70 * 1024);

        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(body70Kb, Encoding.UTF8, "text/plain")
            });

        var channel = new CustomWebhookNotificationChannel(
            new StubHttpClientFactory(handler),
            NullLogger<CustomWebhookNotificationChannel>.Instance);

        var entity = new NotificationChannelEntity(Guid.NewGuid())
        {
            Name = "自定义Webhook70KB错误响应测试",
            ChannelType = NotificationChannelTypeEnum.CustomWebhook,
            ConfigJson = JsonSerializer.Serialize(new
            {
                webhookUrl = $"https://hooks.internal.local/v1/alert?api_key={apiKeyParam}",
                httpMethod = "POST",
                headers = new Dictionary<string, string>
                {
                    ["Authorization"] = authHeader
                }
            })
        };

        var result = await channel.SendAsync(entity, CreateSampleMessage());

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
        Assert.Contains("HTTP 500", result.ErrorMessage!);
        Assert.EndsWith(" [响应体已截断]", result.ErrorMessage!, StringComparison.Ordinal);
        Assert.DoesNotContain(apiKeyParam, result.ErrorMessage!);
        Assert.DoesNotContain(authHeader, result.ErrorMessage!);
        Assert.Contains(NotificationConfigSanitizer.SecretMask, result.ErrorMessage!);
    }

    // ==================== Test Doubles ====================

    private sealed class RecordingSmtpTransport : ISmtpClientTransport
    {
        public List<SmtpSendRequest> CapturedRequests { get; } = new();
        public Exception? ExceptionToThrow { get; set; }

        public Task SendAsync(SmtpSendRequest request, CancellationToken cancellationToken = default)
        {
            CapturedRequests.Add(request);
            if (ExceptionToThrow != null)
            {
                throw ExceptionToThrow;
            }

            return Task.CompletedTask;
        }
    }

    private sealed record CapturedHttpRequest(
        HttpMethod Method,
        string Url,
        Dictionary<string, string> Headers,
        string? Body);

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public List<CapturedHttpRequest> CapturedRequests { get; } = new();

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var body = request.Content != null
                ? await request.Content.ReadAsStringAsync(cancellationToken)
                : null;

            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var h in request.Headers)
            {
                headers[h.Key] = string.Join(",", h.Value);
            }

            CapturedRequests.Add(new CapturedHttpRequest(
                request.Method,
                request.RequestUri?.AbsoluteUri ?? string.Empty,
                headers,
                body));

            return _responder(request);
        }
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpMessageHandler _handler;

        public StubHttpClientFactory(HttpMessageHandler handler) => _handler = handler;

        public HttpClient CreateClient(string name) => new(_handler, disposeHandler: false);
    }

    private sealed class CountingLargeStream : Stream
    {
        private readonly long _totalLength;
        private readonly byte _fillByte;
        private long _position;

        public long TotalBytesRead { get; private set; }

        public CountingLargeStream(long totalLength, byte fillByte)
        {
            _totalLength = totalLength;
            _fillByte = fillByte;
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => _totalLength;
        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var remaining = _totalLength - _position;
            if (remaining <= 0)
            {
                return 0;
            }

            var toCopy = (int)Math.Min(count, remaining);
            Array.Fill(buffer, _fillByte, offset, toCopy);
            _position += toCopy;
            TotalBytesRead += toCopy;
            return toCopy;
        }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var remaining = _totalLength - _position;
            if (remaining <= 0)
            {
                return ValueTask.FromResult(0);
            }

            var toCopy = (int)Math.Min(buffer.Length, remaining);
            buffer.Span[..toCopy].Fill(_fillByte);
            _position += toCopy;
            TotalBytesRead += toCopy;
            return ValueTask.FromResult(toCopy);
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Read(buffer, offset, count));
        }

        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
