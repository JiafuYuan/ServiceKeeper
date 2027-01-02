using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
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

        private static readonly Regex TemplatePlaceholderRegex = new(
            @"\{\{(serviceName|displayName|eventType|title|reason|occurredAt|recentErrorLogs|content)\}\}",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly INotificationSecretProtector _secretProtector;
        private readonly ILogger<CustomWebhookNotificationChannel> _logger;

        public CustomWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            INotificationSecretProtector secretProtector,
            ILogger<CustomWebhookNotificationChannel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _secretProtector = secretProtector;
            _logger = logger;
        }

        internal CustomWebhookNotificationChannel(
            IHttpClientFactory httpClientFactory,
            ILogger<CustomWebhookNotificationChannel> logger)
            : this(httpClientFactory, PassThroughNotificationSecretProtector.Instance, logger)
        {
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
                if (!string.IsNullOrEmpty(config.WebhookUrl))
                {
                    secretsToRedact.Add(config.WebhookUrl);
                }

                Dictionary<string, string>? resolvedHeaders = null;
                if (config.Headers != null)
                {
                    resolvedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                    foreach (var kv in config.Headers)
                    {
                        var resolvedValue = kv.Value;
                        if (NotificationConfigSanitizer.IsSensitiveHeaderName(kv.Key) && !string.IsNullOrEmpty(kv.Value))
                        {
                            secretsToRedact.Add(kv.Value);
                            resolvedValue = _secretProtector.Unprotect(kv.Value);
                            if (!string.IsNullOrEmpty(resolvedValue))
                            {
                                secretsToRedact.Add(resolvedValue);
                            }
                        }

                        resolvedHeaders[kv.Key] = resolvedValue;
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

                if (resolvedHeaders != null)
                {
                    foreach (var kv in resolvedHeaders)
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

                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                var boundedBody = await NotificationHttpHelper.ReadBoundedResponseAsync(
                    response.Content,
                    NotificationHttpHelper.DefaultMaxResponseBytes,
                    cancellationToken);
                sw.Stop();

                if (!response.IsSuccessStatusCode)
                {
                    var snippet = NotificationConfigSanitizer.RedactErrorMessage(boundedBody.Content, secretsToRedact.ToArray());
                    if (snippet.Length > 500)
                    {
                        snippet = snippet[..500] + "...";
                    }

                    if (boundedBody.IsTruncated)
                    {
                        snippet = $"{snippet} [响应体已截断]";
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

            return TemplatePlaceholderRegex.Replace(config.BodyTemplate, match =>
                match.Groups[1].Value switch
                {
                    "serviceName" => FormatValue(message.ServiceName),
                    "displayName" => FormatValue(message.DisplayName),
                    "eventType" => FormatValue(message.EventType.ToString()),
                    "title" => FormatValue(message.Title),
                    "reason" => FormatValue(message.Reason),
                    "occurredAt" => FormatValue(message.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss")),
                    "recentErrorLogs" => FormatValue(message.RecentErrorLogs),
                    "content" => FormatValue(message.Content),
                    _ => match.Value
                });
        }

        internal static string EscapeForJsonString(string value)
        {
            var serialized = JsonSerializer.Serialize(value ?? string.Empty, JsonOptions);
            return serialized.Length >= 2 ? serialized[1..^1] : string.Empty;
        }
    }
}
