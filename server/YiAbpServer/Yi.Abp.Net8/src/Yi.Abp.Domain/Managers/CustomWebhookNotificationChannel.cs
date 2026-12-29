using System.Diagnostics;
using System.Net.Http.Headers;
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
    /// 通用自定义 Webhook 通知渠道实现（支持 POST/PUT、自定义请求头安全校验与 JSON 安全转义模板渲染）
    /// </summary>
    public class CustomWebhookNotificationChannel : INotificationChannel, ITransientDependency
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<CustomWebhookNotificationChannel> _logger;

        public CustomWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            ILogger<CustomWebhookNotificationChannel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public bool CanHandle(NotificationChannelTypeEnum channelType)
            => channelType == NotificationChannelTypeEnum.CustomWebhook;

        public async Task<NotificationSendResult> SendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken = default)
        {
            var sw = Stopwatch.StartNew();
            var secretsToRedact = new List<string?>();

            try
            {
                var config = NotificationConfigSanitizer.ParseAndValidateCustomWebhookConfig(channel.ConfigJson);
                if (config.Headers != null)
                {
                    foreach (var kv in config.Headers)
                    {
                        if (NotificationConfigSanitizer.IsSensitiveHeaderName(kv.Key) && !string.IsNullOrEmpty(kv.Value))
                        {
                            secretsToRedact.Add(kv.Value);
                        }
                    }
                }

                var method = string.Equals(config.HttpMethod, "PUT", StringComparison.OrdinalIgnoreCase)
                    ? HttpMethod.Put
                    : HttpMethod.Post;

                var body = RenderBody(config, message);
                var client = _httpClientFactory.CreateClient(NotificationHttpClientConsts.ClientName);

                using var request = new HttpRequestMessage(method, config.WebhookUrl);
                var content = new StringContent(body, Encoding.UTF8);
                content.Headers.ContentType = MediaTypeHeaderValue.Parse(config.ContentType);
                request.Content = content;

                if (config.Headers != null)
                {
                    foreach (var kv in config.Headers)
                    {
                        if (string.Equals(kv.Key, "Content-Type", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (!request.Headers.TryAddWithoutValidation(kv.Key, kv.Value))
                        {
                            content.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                        }
                    }
                }

                using var response = await client.SendAsync(request, cancellationToken);
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                sw.Stop();

                if (!response.IsSuccessStatusCode)
                {
                    var snippet = NotificationConfigSanitizer.RedactErrorMessage(responseBody, secretsToRedact.ToArray());
                    if (snippet.Length > 500)
                    {
                        snippet = snippet[..500] + "...";
                    }

                    return new NotificationSendResult
                    {
                        IsSuccess = false,
                        ErrorMessage = $"自定义 Webhook 返回 HTTP {(int)response.StatusCode}：{snippet}",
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
                    $"自定义 Webhook 发送失败：{ex.Message}",
                    secretsToRedact.ToArray());
                _logger.LogWarning("自定义 Webhook 渠道 {ChannelName} 发送失败：{Error}", channel.Name, safeError);

                return new NotificationSendResult
                {
                    IsSuccess = false,
                    ErrorMessage = safeError,
                    DurationMs = sw.ElapsedMilliseconds
                };
            }
        }

        internal static string RenderBody(CustomWebhookChannelConfig config, AlertMessage message)
        {
            if (string.IsNullOrWhiteSpace(config.BodyTemplate))
            {
                var standardPayload = new
                {
                    serviceId = message.ServiceId,
                    serviceName = message.ServiceName,
                    displayName = message.DisplayName,
                    eventType = message.EventType.ToString(),
                    eventLabel = message.EventLabel,
                    title = message.Title,
                    reason = message.Reason,
                    occurredAt = message.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    recentErrorLogs = message.RecentErrorLogs,
                    content = message.Content
                };
                return JsonSerializer.Serialize(standardPayload, JsonOptions);
            }

            var isJsonContent = !string.IsNullOrWhiteSpace(config.ContentType) &&
                                config.ContentType.Contains("json", StringComparison.OrdinalIgnoreCase);

            string FormatValue(string? raw)
            {
                var safeRaw = raw ?? string.Empty;
                return isJsonContent ? EscapeForJsonString(safeRaw) : safeRaw;
            }

            return config.BodyTemplate
                .Replace("{{serviceName}}", FormatValue(message.ServiceName), StringComparison.Ordinal)
                .Replace("{{displayName}}", FormatValue(message.DisplayName), StringComparison.Ordinal)
                .Replace("{{eventType}}", FormatValue(message.EventType.ToString()), StringComparison.Ordinal)
                .Replace("{{title}}", FormatValue(message.Title), StringComparison.Ordinal)
                .Replace("{{reason}}", FormatValue(message.Reason), StringComparison.Ordinal)
                .Replace("{{occurredAt}}", FormatValue(message.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss")), StringComparison.Ordinal)
                .Replace("{{recentErrorLogs}}", FormatValue(message.RecentErrorLogs), StringComparison.Ordinal)
                .Replace("{{content}}", FormatValue(message.Content), StringComparison.Ordinal);
        }

        internal static string EscapeForJsonString(string value)
        {
            var serialized = JsonSerializer.Serialize(value ?? string.Empty, JsonOptions);
            return serialized.Length >= 2 ? serialized[1..^1] : string.Empty;
        }
    }
}
