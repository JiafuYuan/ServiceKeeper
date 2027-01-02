using System.ComponentModel.DataAnnotations;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Models;

namespace Yi.Abp.Application.Contracts.Dtos.Keeper
{
    /// <summary>
    /// 托管服务展示 DTO
    /// </summary>
    public class ManagedServiceDto
    {
        public Guid Id { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public ServiceDeployModeEnum DeployMode { get; set; } = ServiceDeployModeEnum.WindowsService;

        public string DisplayName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string WorkDirectory { get; set; } = string.Empty;

        public string ExecutablePath { get; set; } = string.Empty;

        public string? Arguments { get; set; }

        public string StdoutLogPath { get; set; } = string.Empty;

        public string StderrLogPath { get; set; } = string.Empty;

        public string PreservePatternsJson { get; set; } = "[]";

        public List<string> PreservePatterns { get; set; } = new();

        public int StopTimeoutSeconds { get; set; }

        public int HealthCheckSeconds { get; set; }

        public bool AutoRollbackOnFail { get; set; }

        public bool MonitorEnabled { get; set; }

        public HealthCheckTypeEnum HealthCheckType { get; set; } = HealthCheckTypeEnum.None;

        public string? HealthCheckUrl { get; set; }

        public string? HealthCheckTcpHost { get; set; }

        public int? HealthCheckTcpPort { get; set; }

        public int HealthCheckTimeoutSeconds { get; set; } = 5;

        public int? HealthCheckExpectedStatusCode { get; set; }

        public int? MaxBackupsToKeep { get; set; }

        public string? EnvironmentVariablesJson { get; set; }

        public List<ServiceEnvVarItem> EnvironmentVariables { get; set; } = new();

        public ServiceStartModeEnum StartMode { get; set; } = ServiceStartModeEnum.Auto;

        public int RestartDelayMs { get; set; } = 5000;

        public int ThrottleSeconds { get; set; } = 15;

        public string ExitAction { get; set; } = "Restart";

        public string? CurrentVersion { get; set; }

        public ServiceStatusEnum LastKnownStatus { get; set; }

        public int? LastPid { get; set; }

        public DateTime? LastCheckTime { get; set; }

        public DateTime? LastStartTime { get; set; }

        public DateTime CreationTime { get; set; }

        public DateTime? LastModificationTime { get; set; }
    }

    /// <summary>
    /// 托管服务分页查询条件
    /// </summary>
    public class ManagedServiceGetListInput
    {
        public string? Keyword { get; set; }

        public ServiceStatusEnum? Status { get; set; }

        public ServiceDeployModeEnum? DeployMode { get; set; }

        public bool? MonitorEnabled { get; set; }

        public int SkipCount { get; set; } = 1;

        public int MaxResultCount { get; set; } = 20;
    }

    /// <summary>
    /// 托管服务新增/编辑入参
    /// </summary>
    public class ManagedServiceCreateUpdateInput
    {
        [Required(ErrorMessage = "服务名不能为空")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "服务名长度需为 2~64 位")]
        public string ServiceName { get; set; } = string.Empty;

        public ServiceDeployModeEnum DeployMode { get; set; } = ServiceDeployModeEnum.WindowsService;

        [Required(ErrorMessage = "展示名称不能为空")]
        [StringLength(128)]
        public string DisplayName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "工作目录不能为空")]
        [StringLength(512)]
        public string WorkDirectory { get; set; } = string.Empty;

        [StringLength(512)]
        public string ExecutablePath { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Arguments { get; set; }

        [StringLength(512)]
        public string? StdoutLogPath { get; set; }

        [StringLength(512)]
        public string? StderrLogPath { get; set; }

        public List<string>? PreservePatterns { get; set; }

        public string? PreservePatternsJson { get; set; }

        [Range(1, 600, ErrorMessage = "停服超时范围 1~600 秒")]
        public int StopTimeoutSeconds { get; set; } = 30;

        [Range(1, 300, ErrorMessage = "健康观察时间范围 1~300 秒")]
        public int HealthCheckSeconds { get; set; } = 15;

        public bool AutoRollbackOnFail { get; set; } = true;

        public bool MonitorEnabled { get; set; } = true;

        public HealthCheckTypeEnum HealthCheckType { get; set; } = HealthCheckTypeEnum.None;

        [StringLength(500)]
        public string? HealthCheckUrl { get; set; }

        [StringLength(128)]
        public string? HealthCheckTcpHost { get; set; }

        [Range(1, 65535, ErrorMessage = "TCP 探活端口范围 1~65535")]
        public int? HealthCheckTcpPort { get; set; }

        [Range(1, 30, ErrorMessage = "应用级探活超时范围 1~30 秒")]
        public int HealthCheckTimeoutSeconds { get; set; } = 5;

        [Range(100, 599, ErrorMessage = "HTTP 预期状态码范围 100~599")]
        public int? HealthCheckExpectedStatusCode { get; set; }

        [Range(1, 1000, ErrorMessage = "单服务保留备份上限范围 1~1000")]
        public int? MaxBackupsToKeep { get; set; }

        public List<ServiceEnvVarItem>? EnvironmentVariables { get; set; }

        public string? EnvironmentVariablesJson { get; set; }

        public ServiceStartModeEnum StartMode { get; set; } = ServiceStartModeEnum.Auto;

        [Range(0, 300000, ErrorMessage = "崩溃重启退避延迟范围 0~300000 毫秒")]
        public int RestartDelayMs { get; set; } = 5000;

        [Range(0, 3600, ErrorMessage = "异常节流秒数范围 0~3600 秒")]
        public int ThrottleSeconds { get; set; } = 15;

        [StringLength(32)]
        public string? ExitAction { get; set; } = "Restart";

        [StringLength(64)]
        public string? CurrentVersion { get; set; }
    }

    /// <summary>
    /// 更新托管服务升级保留白名单入参
    /// </summary>
    public class UpdatePreservePatternsInput
    {
        public List<string> PreservePatterns { get; set; } = new();
    }

    /// <summary>
    /// NSSM 环境信息 DTO
    /// </summary>
    public class NssmInfoDto
    {
        public bool IsAvailable { get; set; }

        public string? ResolvedPath { get; set; }

        public string? Version { get; set; }

        public string Source { get; set; } = "NotFound";

        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// 服务控制操作响应 DTO
    /// </summary>
    public class ServiceControlResultDto
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public bool IsSuccess { get; set; }

        public int ExitCode { get; set; }

        public ServiceStatusEnum CurrentStatus { get; set; }

        public string Message { get; set; } = string.Empty;

        public string StandardOutput { get; set; } = string.Empty;

        public string StandardError { get; set; } = string.Empty;
    }

    /// <summary>
    /// 自动识别的启动程序候选 DTO
    /// </summary>
    public class StartupProgramCandidateDto
    {
        public string Kind { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string RelativePath { get; set; } = string.Empty;

        public string ExecutablePath { get; set; } = string.Empty;

        public string Arguments { get; set; } = string.Empty;

        public bool IsRecommended { get; set; }

        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// 目录启动程序扫描结果 DTO
    /// </summary>
    public class StartupProgramDetectionDto
    {
        public string WorkDirectory { get; set; } = string.Empty;

        public bool DirectoryExists { get; set; }

        public bool IsTruncated { get; set; }

        public int ScannedFileCount { get; set; }

        public List<StartupProgramCandidateDto> Candidates { get; set; } = new();
    }

    /// <summary>
    /// 上传压缩包一键建服预检结果 DTO
    /// </summary>
    public class BootstrapUploadedPackageDto
    {
        public string PackageToken { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public int EntryCount { get; set; }

        public List<string> TopLevelEntries { get; set; } = new();

        public bool SuggestedStripTopLevel { get; set; }

        public List<StartupProgramCandidateDto> Candidates { get; set; } = new();

        public List<StartupProgramCandidateDto> CandidatesWhenStripped { get; set; } = new();
    }

    /// <summary>
    /// 从预检压缩包一键解压并建服入参
    /// </summary>
    public class CreateServiceFromPackageInput : ManagedServiceCreateUpdateInput
    {
        [Required(ErrorMessage = "压缩包令牌 PackageToken 不能为空")]
        [StringLength(64)]
        public string PackageToken { get; set; } = string.Empty;

        public bool StripTopLevelDirectory { get; set; }
    }
}
