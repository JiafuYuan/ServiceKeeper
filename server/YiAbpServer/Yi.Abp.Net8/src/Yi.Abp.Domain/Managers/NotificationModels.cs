using System.Text.Json;
using System.Text.Json.Serialization;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    public static class NotificationHttpClientConsts
    {
        public const string ClientName = "ServiceKeeperNotification";
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(15);
        public const long MaxResponseContentBufferSize = 262144;
    }

    /// <summary>
    /// 告警事件投递载荷（由各业务模块发布至 IAlertDispatcher 异步队列）
    /// </summary>
    public class AlertEventPayload
    {
        public Guid? ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string? DisplayName { get; set; }

        public AlertEventTypeEnum EventType { get; set; }

        public string? Title { get; set; }

        public string? Reason { get; set; }

        public DateTime OccurredAt { get; set; } = DateTime.Now;

        public string? WorkDirectory { get; set; }

        public string? StdoutLogPath { get; set; }

        public string? StderrLogPath { get; set; }
    }

    /// <summary>
    /// 渲染完成的标准告警消息（传递给各 INotificationChannel 实现）
    /// </summary>
    public class AlertMessage
    {
        public Guid? ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public AlertEventTypeEnum EventType { get; set; }

        public string EventLabel { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public DateTime OccurredAt { get; set; } = DateTime.Now;

        public string RecentErrorLogs { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// 单次通知投递结果
    /// </summary>
    public class NotificationSendResult
    {
        public bool IsSuccess { get; set; }

        public string? ErrorMessage { get; set; }

        public long DurationMs { get; set; }
    }

    /// <summary>
    /// 测试通知执行结果（返回至应用服务层）
    /// </summary>
    public class NotificationTestExecutionResult
    {
        public Guid RecordId { get; set; }

        public Guid ChannelId { get; set; }

        public string ChannelName { get; set; } = string.Empty;

        public NotificationChannelTypeEnum ChannelType { get; set; }

        public bool IsSuccess { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime SentAt { get; set; }

        public long DurationMs { get; set; }
    }

    /// <summary>
    /// 统一通知通道接口（允许多个实现并存，由 AlertDispatcher 按 ChannelType 路由）
    /// </summary>
    public interface INotificationChannel
    {
        bool CanHandle(NotificationChannelTypeEnum channelType);

        Task<NotificationSendResult> SendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// SMTP 渠道配置模型
    /// </summary>
    public class SmtpChannelConfig
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; } = 465;

        public string SecurityMode { get; set; } = "SslOnConnect";

        public string? Username { get; set; }

        public string? Password { get; set; }

        public string FromAddress { get; set; } = string.Empty;

        public string? FromName { get; set; }

        [JsonConverter(typeof(FlexibleEmailListJsonConverter))]
        public string ToAddresses { get; set; } = string.Empty;
    }

    /// <summary>
    /// 飞书 / 钉钉 / 企业微信 Webhook 渠道配置模型
    /// </summary>
    public class ImWebhookChannelConfig
    {
        public string WebhookUrl { get; set; } = string.Empty;

        public string? Secret { get; set; }

        public bool AtAll { get; set; }
    }

    /// <summary>
    /// 通用自定义 Webhook 渠道配置模型
    /// </summary>
    public class CustomWebhookChannelConfig
    {
        public string WebhookUrl { get; set; } = string.Empty;

        public string HttpMethod { get; set; } = "POST";

        public Dictionary<string, string>? Headers { get; set; }

        public string ContentType { get; set; } = "application/json";

        public string? BodyTemplate { get; set; }
    }

    /// <summary>
    /// 兼容 ToAddresses 既可传逗号/分号分隔字符串，也可传字符串数组 JSON
    /// </summary>
    public sealed class FlexibleEmailListJsonConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return string.Empty;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetString() ?? string.Empty;
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var items = new List<string>();
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndArray)
                    {
                        break;
                    }

                    if (reader.TokenType == JsonTokenType.String)
                    {
                        var val = reader.GetString();
                        if (!string.IsNullOrWhiteSpace(val))
                        {
                            items.Add(val.Trim());
                        }
                    }
                    else
                    {
                        throw new JsonException("ToAddresses 数组元素必须为字符串。");
                    }
                }

                return string.Join(", ", items);
            }

            throw new JsonException("ToAddresses 必须为邮箱字符串或邮箱字符串数组。");
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value ?? string.Empty);
        }
    }
}
