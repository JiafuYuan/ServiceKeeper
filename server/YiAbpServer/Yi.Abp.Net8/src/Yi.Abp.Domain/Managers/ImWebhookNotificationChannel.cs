using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 飞书 / 钉钉 / 企业微信群机器人 Webhook 通知渠道实现
    /// </summary>
    public class ImWebhookNotificationChannel : INotificationChannel, ITransientDependency
    {
        private static readonly JsonSerializerOptions PayloadJsonOptions = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly INotificationSecretProtector _secretProtector;
        private readonly ILogger<ImWebhookNotificationChannel> _logger;
        private readonly Func<DateTimeOffset> _utcClock;

        public ImWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            INotificationSecretProtector secretProtector,
            ILogger<ImWebhookNotificationChannel> logger)
            : this(httpClientFactory, secretProtector, logger, utcClock: null)
        {
        }

        internal ImWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            ILogger<ImWebhookNotificationChannel> logger,
            Func<DateTimeOffset>? utcClock = null)
            : this(httpClientFactory, PassThroughNotificationSecretProtector.Instance, logger, utcClock)
        {
        }

        internal ImWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            INotificationSecretProtector secretProtector,
            ILogger<ImWebhookNotificationChannel> logger,
            Func<DateTimeOffset>? utcClock = null)
        {
            _httpClientFactory = httpClientFactory;
            _secretProtector = secretProtector;
            _logger = logger;
            _utcClock = utcClock ?? (() => DateTimeOffset.UtcNow);
        }

        public bool CanHandle(NotificationChannelTypeEnum channelType)
            => channelType is NotificationChannelTypeEnum.Feishu
                or NotificationChannelTypeEnum.DingTalk
                or NotificationChannelTypeEnum.WeCom;

        public async Task<NotificationSendResult> SendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken = default)
        {
            var sw = Stopwatch.StartNew();
            string? secret = null;
            string? rawStoredSecret = null;
            string? targetUrl = null;

            try
            {
                var config = NotificationConfigSanitizer.ParseAndValidateImWebhookConfig(channel.ConfigJson);
                rawStoredSecret = config.Secret;
                if (!string.IsNullOrEmpty(config.Secret))
                {
                    config.Secret = _secretProtector.Unprotect(config.Secret);
                }

                secret = config.Secret;

                var nowUtc = _utcClock();
                string payloadJson;

                switch (channel.ChannelType)
                {
                    case NotificationChannelTypeEnum.Feishu:
                        targetUrl = config.WebhookUrl;
                        payloadJson = BuildFeishuPayload(config, message, nowUtc);
                        break;

                    case NotificationChannelTypeEnum.DingTalk:
                        targetUrl = BuildDingTalkRequestUrl(config.WebhookUrl, config.Secret, nowUtc);
                        payloadJson = BuildDingTalkPayload(config, message);
                        break;

                    case NotificationChannelTypeEnum.WeCom:
                        targetUrl = config.WebhookUrl;
                        payloadJson = BuildWeComPayload(config, message);
                        break;

                    default:
                        throw new InvalidOperationException($"不支持的 IM Webhook 渠道类型：{channel.ChannelType}");
                }

                var client = _httpClientFactory.CreateClient(NotificationHttpClientConsts.ClientName);
                using var request = new HttpRequestMessage(HttpMethod.Post, targetUrl)
                {
                    Content = new StringContent(payloadJson, Encoding.UTF8, "application/json")
                };

                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                var boundedBody = await NotificationHttpHelper.ReadBoundedResponseAsync(
                    response.Content,
                    NotificationHttpHelper.DefaultMaxResponseBytes,
                    cancellationToken);
                var responseBody = boundedBody.Content;
                sw.Stop();

                if (!response.IsSuccessStatusCode)
                {
                    var snippet = TruncateAndRedact(responseBody, secret, rawStoredSecret, targetUrl);
                    if (boundedBody.IsTruncated)
                    {
                        snippet = $"{snippet} [响应体已截断]";
                    }

                    return new NotificationSendResult
                    {
                        IsSuccess = false,
                        ErrorMessage = $"{channel.ChannelType} Webhook 返回 HTTP {(int)response.StatusCode}：{snippet}",
                        DurationMs = sw.ElapsedMilliseconds
                    };
                }

                if (boundedBody.IsTruncated)
                {
                    return new NotificationSendResult
                    {
                        IsSuccess = false,
                        ErrorMessage = $"{channel.ChannelType} Webhook 响应体超过上限（{NotificationHttpHelper.DefaultMaxResponseBytes} 字节）已截断，无法确认投递成功。",
                        DurationMs = sw.ElapsedMilliseconds
                    };
                }

                var (isOk, bizError) = ValidatePlatformResponse(channel.ChannelType, responseBody);
                if (!isOk)
                {
                    return new NotificationSendResult
                    {
                        IsSuccess = false,
                        ErrorMessage = TruncateAndRedact(bizError, secret, rawStoredSecret, targetUrl),
                        DurationMs = sw.ElapsedMilliseconds
                    };
                }

                return new NotificationSendResult
                {
                    IsSuccess = true,
                    DurationMs = sw.ElapsedMilliseconds
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                sw.Stop();
                var safeError = NotificationConfigSanitizer.RedactErrorMessage(
                    $"{channel.ChannelType} Webhook 发送异常：{ex.Message}",
                    secret,
                    rawStoredSecret,
                    targetUrl);
                _logger.LogWarning("IM Webhook 渠道 {ChannelName}({ChannelType}) 发送失败：{Error}",
                    channel.Name, channel.ChannelType, safeError);

                return new NotificationSendResult
                {
                    IsSuccess = false,
                    ErrorMessage = safeError,
                    DurationMs = sw.ElapsedMilliseconds
                };
            }
        }

        internal static string ComputeFeishuSign(string timestampSeconds, string secret)
        {
            var stringToSign = $"{timestampSeconds}\n{secret}";
            var keyBytes = Encoding.UTF8.GetBytes(stringToSign);
            var hash = HMACSHA256.HashData(keyBytes, Array.Empty<byte>());
            return Convert.ToBase64String(hash);
        }

        internal static string ComputeDingTalkSign(string timestampMilliseconds, string secret)
        {
            var stringToSign = $"{timestampMilliseconds}\n{secret}";
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var dataBytes = Encoding.UTF8.GetBytes(stringToSign);
            var hash = HMACSHA256.HashData(keyBytes, dataBytes);
            return Uri.EscapeDataString(Convert.ToBase64String(hash));
        }

        internal static string BuildDingTalkRequestUrl(string webhookUrl, string? secret, DateTimeOffset utcNow)
        {
            if (string.IsNullOrWhiteSpace(secret))
            {
                return webhookUrl;
            }

            var timestamp = utcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);
            var sign = ComputeDingTalkSign(timestamp, secret);

            var fragmentIndex = webhookUrl.IndexOf('#');
            var basePart = fragmentIndex >= 0 ? webhookUrl[..fragmentIndex] : webhookUrl;
            var fragmentPart = fragmentIndex >= 0 ? webhookUrl[fragmentIndex..] : string.Empty;
            var separator = basePart.Contains('?') ? "&" : "?";

            return $"{basePart}{separator}timestamp={timestamp}&sign={sign}{fragmentPart}";
        }

        private static string BuildFeishuPayload(ImWebhookChannelConfig config, AlertMessage message, DateTimeOffset utcNow)
        {
            var textBody = config.AtAll
                ? $"<at user_id=\"all\">所有人</at>\n{message.Title}\n{message.Content}"
                : $"{message.Title}\n{message.Content}";

            var payload = new Dictionary<string, object?>
            {
                ["msg_type"] = "text",
                ["content"] = new Dictionary<string, string>
                {
                    ["text"] = textBody
                }
            };

            if (!string.IsNullOrWhiteSpace(config.Secret))
            {
                var timestamp = utcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
                payload["timestamp"] = timestamp;
                payload["sign"] = ComputeFeishuSign(timestamp, config.Secret);
            }

            return JsonSerializer.Serialize(payload, PayloadJsonOptions);
        }

        private static string BuildDingTalkPayload(ImWebhookChannelConfig config, AlertMessage message)
        {
            var markdownText = $"### {message.Title}\n\n{message.Content}";
            var payload = new Dictionary<string, object?>
            {
                ["msgtype"] = "markdown",
                ["markdown"] = new Dictionary<string, string>
                {
                    ["title"] = message.Title,
                    ["text"] = markdownText
                },
                ["at"] = new Dictionary<string, object>
                {
                    ["isAtAll"] = config.AtAll
                }
            };

            return JsonSerializer.Serialize(payload, PayloadJsonOptions);
        }

        private static string BuildWeComPayload(ImWebhookChannelConfig config, AlertMessage message)
        {
            if (config.AtAll)
            {
                var textPayload = new Dictionary<string, object?>
                {
                    ["msgtype"] = "text",
                    ["text"] = new Dictionary<string, object?>
                    {
                        ["content"] = $"{message.Title}\n{message.Content}",
                        ["mentioned_list"] = new[] { "@all" }
                    }
                };
                return JsonSerializer.Serialize(textPayload, PayloadJsonOptions);
            }

            var mdPayload = new Dictionary<string, object?>
            {
                ["msgtype"] = "markdown",
                ["markdown"] = new Dictionary<string, string>
                {
                    ["content"] = $"### {message.Title}\n{message.Content}"
                }
            };
            return JsonSerializer.Serialize(mdPayload, PayloadJsonOptions);
        }

        internal static (bool IsSuccess, string? ErrorMessage) ValidatePlatformResponse(
            NotificationChannelTypeEnum channelType,
            string? responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return (false, $"{channelType} Webhook 返回空响应体，无法确认投递成功。");
            }

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                {
                    return (false, $"{channelType} Webhook 返回非 JSON 对象响应：{responseBody}");
                }

                switch (channelType)
                {
                    case NotificationChannelTypeEnum.Feishu:
                    {
                        if (TryGetIntProperty(root, "code", out var code))
                        {
                            if (code == 0)
                            {
                                return (true, null);
                            }

                            var msg = TryGetStringProperty(root, "msg") ?? responseBody;
                            return (false, $"飞书返回失败（code={code}）：{msg}");
                        }

                        if (TryGetIntProperty(root, "StatusCode", out var statusCode))
                        {
                            if (statusCode == 0)
                            {
                                return (true, null);
                            }

                            var msg = TryGetStringProperty(root, "StatusMessage") ?? responseBody;
                            return (false, $"飞书返回失败（StatusCode={statusCode}）：{msg}");
                        }

                        return (false, $"飞书响应缺少 code/StatusCode 字段：{responseBody}");
                    }

                    case NotificationChannelTypeEnum.DingTalk:
                    case NotificationChannelTypeEnum.WeCom:
                    {
                        if (TryGetIntProperty(root, "errcode", out var errCode))
                        {
                            if (errCode == 0)
                            {
                                return (true, null);
                            }

                            var errMsg = TryGetStringProperty(root, "errmsg") ?? responseBody;
                            var platformName = channelType == NotificationChannelTypeEnum.DingTalk ? "钉钉" : "企业微信";
                            return (false, $"{platformName}返回失败（errcode={errCode}）：{errMsg}");
                        }

                        return (false, $"{channelType} 响应缺少 errcode 字段：{responseBody}");
                    }

                    default:
                        return (false, $"不支持的平台校验：{channelType}");
                }
            }
            catch (JsonException)
            {
                return (false, $"{channelType} Webhook 返回非 JSON 响应：{responseBody}");
            }
        }

        private static bool TryGetIntProperty(JsonElement obj, string propertyName, out int value)
        {
            foreach (var prop in obj.EnumerateObject())
            {
                if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetInt32(out value))
                    {
                        return true;
                    }

                    if (prop.Value.ValueKind == JsonValueKind.String &&
                        int.TryParse(prop.Value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                    {
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        private static string? TryGetStringProperty(JsonElement obj, string propertyName)
        {
            foreach (var prop in obj.EnumerateObject())
            {
                if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase) &&
                    prop.Value.ValueKind == JsonValueKind.String)
                {
                    return prop.Value.GetString();
                }
            }

            return null;
        }

        private static string TruncateAndRedact(string? text, params string?[] secrets)
        {
            var safe = NotificationConfigSanitizer.RedactErrorMessage(text, secrets);
            return safe.Length > 500 ? safe[..500] + "..." : safe;
        }
    }
}
