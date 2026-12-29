using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Application.Contracts.Dtos.Keeper
{
    /// <summary>
    /// 告警通知渠道 DTO（ConfigJson 中的敏感密钥已统一脱敏为 ******）
    /// </summary>
    public class NotificationChannelDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public NotificationChannelTypeEnum ChannelType { get; set; }

        public bool IsEnabled { get; set; }

        public string ConfigJson { get; set; } = "{}";

        public List<AlertEventTypeEnum> SubscribedEvents { get; set; } = new();

        public int CooldownMinutes { get; set; } = 15;

        public DateTime? LastTestTime { get; set; }

        public bool? LastTestSuccess { get; set; }

        public DateTime CreationTime { get; set; }

        public DateTime? LastModificationTime { get; set; }
    }

    /// <summary>
    /// 新增或更新告警通知渠道入参
    /// </summary>
    public class NotificationChannelCreateUpdateInput
    {
        public string Name { get; set; } = string.Empty;

        public NotificationChannelTypeEnum ChannelType { get; set; }

        public bool IsEnabled { get; set; } = true;

        public string ConfigJson { get; set; } = "{}";

        public List<AlertEventTypeEnum>? SubscribedEvents { get; set; }

        public string? SubscribedEventsJson { get; set; }

        public int CooldownMinutes { get; set; } = 15;
    }

    /// <summary>
    /// 单渠道测试通知发送结果 DTO
    /// </summary>
    public class NotificationTestResultDto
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
    /// 告警发送历史记录 DTO
    /// </summary>
    public class NotificationRecordDto
    {
        public Guid Id { get; set; }

        public Guid ChannelId { get; set; }

        public string ChannelName { get; set; } = string.Empty;

        public NotificationChannelTypeEnum ChannelType { get; set; }

        public Guid? ServiceId { get; set; }

        public string? ServiceName { get; set; }

        public AlertEventTypeEnum EventType { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public bool IsSuccess { get; set; }

        public bool IsSuppressed { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime SentAt { get; set; }

        public long DurationMs { get; set; }
    }

    /// <summary>
    /// 告警发送历史分页查询入参
    /// </summary>
    public class NotificationRecordGetListInput
    {
        public Guid? ChannelId { get; set; }

        public AlertEventTypeEnum? EventType { get; set; }

        public bool? IsSuccess { get; set; }

        public bool? IsSuppressed { get; set; }

        public string? Keyword { get; set; }

        public int SkipCount { get; set; } = 1;

        public int MaxResultCount { get; set; } = 20;
    }
}
