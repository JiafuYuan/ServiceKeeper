using SqlSugar;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Entities
{
    /// <summary>
    /// 升级 / 回滚单步执行记录（序列化存储在 Sk_UpgradeLog.StepsLogJson 中）
    /// </summary>
    public class UpgradeStepRecord
    {
        public string StepName { get; set; } = string.Empty;

        public string Stage { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// 升级 / 回滚过程中保留白名单文件处理明细（序列化存储在 Sk_UpgradeLog.SkippedFilesJson 中）
    /// </summary>
    public class SkippedPreserveFileRecord
    {
        public const string ActionPreservedAndSavedAsNew = "PreservedAndSavedAsNew";
        public const string ActionPreservedSkipped = "PreservedSkipped";
        public const string ActionCreatedMissingPreserved = "CreatedMissingPreserved";

        public string RelativePath { get; set; } = string.Empty;

        public string Action { get; set; } = ActionPreservedAndSavedAsNew;

        public string? NewFileRelativePath { get; set; }
    }

    /// <summary>
    /// ServiceKeeper 托管服务升级与回滚审计流水表
    /// </summary>
    [SugarTable("Sk_UpgradeLog")]
    [SugarIndex("idx_Sk_UpgradeLog_ServiceId", nameof(ServiceId), OrderByType.Asc)]
    [SugarIndex("idx_Sk_UpgradeLog_StartedAt", nameof(StartedAt), OrderByType.Desc)]
    public class ServiceUpgradeLogEntity : AggregateRoot<Guid>, IAuditedObject
    {
        public ServiceUpgradeLogEntity()
        {
        }

        public ServiceUpgradeLogEntity(Guid id) : base(id)
        {
        }

        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>
        /// 关联托管服务 ID
        /// </summary>
        public Guid ServiceId { get; set; }

        /// <summary>
        /// 服务名（冗余保留，服务删除后审计流水仍可追溯）
        /// </summary>
        [SugarColumn(Length = 64)]
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// 操作类型：升级 / 回滚
        /// </summary>
        public UpgradeOperationTypeEnum OperationType { get; set; } = UpgradeOperationTypeEnum.Upgrade;

        /// <summary>
        /// 升级包文件名
        /// </summary>
        [SugarColumn(Length = 260, IsNullable = true)]
        public string? PackageFileName { get; set; }

        /// <summary>
        /// 升级包大小（字节）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? PackageSizeBytes { get; set; }

        /// <summary>
        /// 升级包 SHA256
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string? PackageSha256 { get; set; }

        /// <summary>
        /// 目标版本号
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string? TargetVersion { get; set; }

        /// <summary>
        /// 本次生成的备份目录或回滚源目录（如 backups/&lt;ServiceName&gt;/&lt;yyyy-MM-dd_HHmmss&gt;/）
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string? BackupPath { get; set; }

        /// <summary>
        /// 升级/回滚状态
        /// </summary>
        public UpgradeStatusEnum Status { get; set; } = UpgradeStatusEnum.Pending;

        /// <summary>
        /// 分阶段步骤日志 JSON（List&lt;UpgradeStepRecord&gt;）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string StepsLogJson { get; set; } = "[]";

        /// <summary>
        /// 保留白名单处理清单 JSON（List&lt;SkippedPreserveFileRecord&gt;）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string SkippedFilesJson { get; set; } = "[]";

        /// <summary>
        /// 失败错误信息
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 是否因升级失败触发自动回滚并成功恢复
        /// </summary>
        public bool AutoRolledBack { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 结束时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? FinishedAt { get; set; }

        /// <summary>
        /// 总耗时（毫秒）
        /// </summary>
        public long DurationMs { get; set; }

        /// <summary>
        /// 操作人用户名
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string? OperatorName { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public Guid? CreatorId { get; set; }

        public DateTime? LastModificationTime { get; set; }

        public Guid? LastModifierId { get; set; }
    }
}
