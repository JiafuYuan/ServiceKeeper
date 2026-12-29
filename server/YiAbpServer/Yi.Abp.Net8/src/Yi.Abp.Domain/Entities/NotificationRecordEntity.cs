using SqlSugar;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Entities
{
    /// <summary>
    /// ServiceKeeper 告警通知发送历史与抑制记录表
    /// </summary>
    [SugarTable("Sk_NotificationRecord")]
    [SugarIndex("idx_Sk_NotificationRecord_ChannelId", nameof(ChannelId), OrderByType.Asc)]
    [SugarIndex("idx_Sk_NotificationRecord_SentAt", nameof(SentAt), OrderByType.Desc)]
    public class NotificationRecordEntity : AggregateRoot<Guid>, IAuditedObject
    {
        public NotificationRecordEntity()
        {
        }

        public NotificationRecordEntity(Guid id) : base(id)
        {
        }

        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>
        /// 通知渠道 ID
        /// </summary>
        public Guid ChannelId { get; set; }

        /// <summary>
        /// 通知渠道名称（冗余保留，删除渠道后仍可追溯）
        /// </summary>
        [SugarColumn(Length = 128)]
        public string ChannelName { get; set; } = string.Empty;

        /// <summary>
        /// 通知渠道类型
        /// </summary>
        public NotificationChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 关联托管服务 ID（测试通知或全局事件可为空）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public Guid? ServiceId { get; set; }

        /// <summary>
        /// 关联托管服务名
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string? ServiceName { get; set; }

        /// <summary>
        /// 告警事件类型
        /// </summary>
        public AlertEventTypeEnum EventType { get; set; }

        /// <summary>
        /// 告警标题
        /// </summary>
        [SugarColumn(Length = 256)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 告警完整正文（含最近 20 行错误日志）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 是否发送成功（冷却抑制记录视为 true）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 是否因防告警风暴冷却期被抑制
        /// </summary>
        public bool IsSuppressed { get; set; }

        /// <summary>
        /// 失败错误信息（严禁泄露密钥或签名 URL）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 发送或抑制时间
        /// </summary>
        public DateTime SentAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 发送耗时（毫秒）
        /// </summary>
        public long DurationMs { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public Guid? CreatorId { get; set; }

        public DateTime? LastModificationTime { get; set; }

        public Guid? LastModifierId { get; set; }
    }
}
