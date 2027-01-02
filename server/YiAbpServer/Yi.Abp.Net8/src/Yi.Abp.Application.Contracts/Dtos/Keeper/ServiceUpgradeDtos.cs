using System.ComponentModel.DataAnnotations;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Application.Contracts.Dtos.Keeper
{
    public class UploadedPackageDto
    {
        public string PackageToken { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public int EntryCount { get; set; }

        public List<string> TopLevelEntries { get; set; } = new();

        public bool SuggestedStripTopLevel { get; set; }
    }

    public class ExecuteUpgradeInput
    {
        /// <summary>
        /// 上传预检接口返回的受控 PackageToken（绑定当前 serviceId，优先使用）
        /// </summary>
        public string? PackageToken { get; set; }

        /// <summary>
        /// 可选：受控 packages 根目录内的相对路径（严禁绝对路径或路径穿越）
        /// </summary>
        public string? PackageRelativePath { get; set; }

        /// <summary>
        /// 目标版本号（可选，例如 v2.1.0）
        /// </summary>
        [StringLength(64)]
        public string? TargetVersion { get; set; }

        /// <summary>
        /// 是否剥离单层顶层目录
        /// </summary>
        public bool StripTopLevelDirectory { get; set; }

        /// <summary>
        /// 升级失败时是否自动回滚（不传时沿用服务默认配置）
        /// </summary>
        public bool? AutoRollbackOnFail { get; set; }

        /// <summary>
        /// 仅增量覆盖（true 时只覆盖/新增升级包内的文件，不删除目标目录中原有的其他文件；默认 false 为镜像替换）
        /// </summary>
        public bool IncrementalOverlay { get; set; } = false;
    }

    public class ExecuteRollbackInput
    {
        [Required(ErrorMessage = "备份标识 BackupId 不能为空")]
        [StringLength(64)]
        public string BackupId { get; set; } = string.Empty;

        /// <summary>
        /// 是否同时还原保留白名单配置文件（默认 false，保护现网配置）
        /// </summary>
        public bool RestorePreservedFiles { get; set; } = false;
    }

    public class ServiceBackupItemDto
    {
        public string BackupId { get; set; } = string.Empty;

        public string ServiceName { get; set; } = string.Empty;

        public string? DisplayName { get; set; }

        public string? Version { get; set; }

        public DateTime CreatedAt { get; set; }

        public int FileCount { get; set; }

        public long ArchiveSizeBytes { get; set; }

        public string? ArchiveSha256 { get; set; }

        public string RelativePath { get; set; } = string.Empty;

        public bool HasValidArchive { get; set; }
    }

    public class UpgradeStepDto
    {
        public string StepName { get; set; } = string.Empty;

        public string Stage { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public long DurationMs { get; set; }

        public bool IsCompleted { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;
    }

    public class SkippedPreserveFileDto
    {
        public string RelativePath { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string? NewFileRelativePath { get; set; }
    }

    public class ServiceUpgradeLogGetListInput
    {
        public Guid? ServiceId { get; set; }

        public UpgradeOperationTypeEnum? OperationType { get; set; }

        public UpgradeStatusEnum? Status { get; set; }

        public string? Keyword { get; set; }

        /// <summary>
        /// 页码（从 1 开始，兼容 PureAdmin 分页习惯）
        /// </summary>
        public int SkipCount { get; set; } = 1;

        public int MaxResultCount { get; set; } = 20;
    }

    public class ServiceUpgradeLogDto
    {
        public Guid Id { get; set; }

        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public UpgradeOperationTypeEnum OperationType { get; set; }

        public string? PackageFileName { get; set; }

        public long? PackageSizeBytes { get; set; }

        public string? PackageSha256 { get; set; }

        public string? TargetVersion { get; set; }

        public string? BackupPath { get; set; }

        public UpgradeStatusEnum Status { get; set; }

        public int SkippedFileCount { get; set; }

        public string? ErrorMessage { get; set; }

        public bool AutoRolledBack { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public long DurationMs { get; set; }

        public string? OperatorName { get; set; }
    }

    public class ServiceUpgradeLogDetailDto : ServiceUpgradeLogDto
    {
        public List<UpgradeStepDto> Steps { get; set; } = new();

        public List<SkippedPreserveFileDto> SkippedFiles { get; set; } = new();
    }

    public class UpgradeAsyncAcceptedDto
    {
        public Guid UpgradeLogId { get; set; }

        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public UpgradeOperationTypeEnum OperationType { get; set; }

        public UpgradeStatusEnum Status { get; set; } = UpgradeStatusEnum.Pending;

        public DateTime StartedAt { get; set; }
    }

    public class UpgradeProgressDto
    {
        public Guid UpgradeLogId { get; set; }

        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public ServiceDeployModeEnum DeployMode { get; set; } = ServiceDeployModeEnum.WindowsService;

        public HealthCheckTypeEnum HealthCheckType { get; set; } = HealthCheckTypeEnum.None;

        public UpgradeOperationTypeEnum OperationType { get; set; }

        public UpgradeStatusEnum Status { get; set; }

        public bool IsTerminal { get; set; }

        public int CurrentStageIndex { get; set; }

        public int TotalStages { get; set; } = 6;

        public int HealthCheckSeconds { get; set; }

        public int? HealthCheckRemainingSeconds { get; set; }

        public string? BackupPath { get; set; }

        public bool AutoRolledBack { get; set; }

        public string? ErrorMessage { get; set; }

        public long DurationMs { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public string? TargetVersion { get; set; }

        public string? PackageFileName { get; set; }

        public List<UpgradeStepDto> Steps { get; set; } = new();

        public List<SkippedPreserveFileDto> SkippedFiles { get; set; } = new();
    }
}
