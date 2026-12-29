using SqlSugar;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Entities
{
    /// <summary>
    /// ServiceKeeper 告警通知渠道配置表
    /// </summary>
    [SugarTable("Sk_NotificationChannel")]
    public class NotificationChannelEntity : AggregateRoot<Guid>, ISoftDelete, IAuditedObject
    {
        public NotificationChannelEntity()
        {
        }

        public NotificationChannelEntity(Guid id) : base(id)
        {
        }

        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [SugarColumn(Length = 128)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 通知渠道类型
        /// </summary>
        public NotificationChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 各渠道参数 JSON（含密钥，对外输出必须脱敏）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string ConfigJson { get; set; } = "{}";

        /// <summary>
        /// 订阅的告警事件列表 JSON（AlertEventTypeEnum[]）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string SubscribedEventsJson { get; set; } = "[]";

        /// <summary>
        /// 防告警风暴冷却时间（分钟，0 表示不冷却，范围 0..1440）
        /// </summary>
        public int CooldownMinutes { get; set; } = 15;

        /// <summary>
        /// 最近一次测试发送时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastTestTime { get; set; }

        /// <summary>
        /// 最近一次测试发送是否成功
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public bool? LastTestSuccess { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public Guid? CreatorId { get; set; }

        public DateTime? LastModificationTime { get; set; }

        public Guid? LastModifierId { get; set; }
    }
}
