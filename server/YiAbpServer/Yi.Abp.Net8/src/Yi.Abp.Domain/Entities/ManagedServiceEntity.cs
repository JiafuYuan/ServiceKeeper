using SqlSugar;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Entities
{
    /// <summary>
    /// ServiceKeeper 托管 Windows 服务主表
    /// </summary>
    [SugarTable("Sk_ManagedService")]
    [SugarIndex("uk_Sk_ManagedService_ServiceName", nameof(ServiceName), OrderByType.Asc, true)]
    [SugarIndex("uk_Sk_ManagedService_NormalizedServiceName", nameof(NormalizedServiceName), OrderByType.Asc, true)]
    public class ManagedServiceEntity : AggregateRoot<Guid>, ISoftDelete, IAuditedObject
    {
        public const string DefaultPreservePatternsJson =
            "[\"appsettings.json\",\"appsettings.*.json\",\"logs/**\",\"data/**\"]";

        private string _serviceName = string.Empty;
        private string _normalizedServiceName = string.Empty;

        public ManagedServiceEntity()
        {
        }

        public ManagedServiceEntity(Guid id) : base(id)
        {
        }

        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>
        /// Windows 服务名（唯一，格式 ^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$ 且不含 ..）
        /// </summary>
        [SugarColumn(Length = 64)]
        public string ServiceName
        {
            get => _serviceName;
            set
            {
                _serviceName = value ?? string.Empty;
                _normalizedServiceName = NormalizeServiceName(_serviceName);
            }
        }

        /// <summary>
        /// 规范化服务名（大写），用于在数据库层强制大小写不敏感唯一约束（对齐 Windows SCM）
        /// </summary>
        [SugarColumn(Length = 64, DefaultValue = "")]
        public string NormalizedServiceName
        {
            get => !string.IsNullOrEmpty(_normalizedServiceName)
                ? _normalizedServiceName
                : NormalizeServiceName(_serviceName);
            set
            {
                var normalized = NormalizeServiceName(value);
                if (!string.IsNullOrEmpty(normalized))
                {
                    _normalizedServiceName = normalized;
                }
                else if (!string.IsNullOrEmpty(_serviceName))
                {
                    _normalizedServiceName = NormalizeServiceName(_serviceName);
                }
                else
                {
                    _normalizedServiceName = string.Empty;
                }
            }
        }

        public static string NormalizeServiceName(string? serviceName)
            => string.IsNullOrWhiteSpace(serviceName)
                ? string.Empty
                : serviceName.Trim().ToUpperInvariant();

        /// <summary>
        /// 部署模式（WindowsService = NSSM 托管服务；WebDirectory = 纯目录/Web 文件发布）
        /// </summary>
        [SugarColumn(DefaultValue = "0")]
        public ServiceDeployModeEnum DeployMode { get; set; } = ServiceDeployModeEnum.WindowsService;

        /// <summary>
        /// 展示名称
        /// </summary>
        [SugarColumn(Length = 128)]
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// 服务描述
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string? Description { get; set; }

        /// <summary>
        /// 工作目录（对应 NSSM AppDirectory）
        /// </summary>
        [SugarColumn(Length = 512)]
        public string WorkDirectory { get; set; } = string.Empty;

        /// <summary>
        /// 主程序路径（支持绝对路径或相对 WorkDirectory 的路径）
        /// </summary>
        [SugarColumn(Length = 512)]
        public string ExecutablePath { get; set; } = string.Empty;

        /// <summary>
        /// 启动参数（对应 NSSM AppParameters）
        /// </summary>
        [SugarColumn(Length = 1000, IsNullable = true)]
        public string? Arguments { get; set; }

        /// <summary>
        /// 标准输出日志路径（默认 &lt;WorkDirectory&gt;\logs\stdout.log）
        /// </summary>
        [SugarColumn(Length = 512)]
        public string StdoutLogPath { get; set; } = string.Empty;

        /// <summary>
        /// 标准错误日志路径（默认 &lt;WorkDirectory&gt;\logs\stderr.log）
        /// </summary>
        [SugarColumn(Length = 512)]
        public string StderrLogPath { get; set; } = string.Empty;

        /// <summary>
        /// 升级保留白名单 JSON 数组
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string PreservePatternsJson { get; set; } = DefaultPreservePatternsJson;

        /// <summary>
        /// 停服超时时间（秒）
        /// </summary>
        public int StopTimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// 健康观察时间（秒）
        /// </summary>
        public int HealthCheckSeconds { get; set; } = 15;

        /// <summary>
        /// 升级失败时自动回滚
        /// </summary>
        public bool AutoRollbackOnFail { get; set; } = true;

        /// <summary>
        /// 是否开启状态巡检监控
        /// </summary>
        public bool MonitorEnabled { get; set; } = true;

        /// <summary>
        /// 应用级健康检查类型（None / Http / Tcp）
        /// </summary>
        [SugarColumn(DefaultValue = "0")]
        public HealthCheckTypeEnum HealthCheckType { get; set; } = HealthCheckTypeEnum.None;

        /// <summary>
        /// HTTP/HTTPS 探活目标地址
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string? HealthCheckUrl { get; set; }

        /// <summary>
        /// TCP 探活目标主机（默认 127.0.0.1）
        /// </summary>
        [SugarColumn(Length = 128, IsNullable = true)]
        public string? HealthCheckTcpHost { get; set; }

        /// <summary>
        /// TCP 探活目标端口（1~65535）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? HealthCheckTcpPort { get; set; }

        /// <summary>
        /// 单次应用级探活超时时间（秒，范围 1~30，默认 5）
        /// </summary>
        [SugarColumn(DefaultValue = "5")]
        public int HealthCheckTimeoutSeconds { get; set; } = 5;

        /// <summary>
        /// HTTP 探活预期状态码（为空表示任意 2xx 均健康，有值需在 100~599）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? HealthCheckExpectedStatusCode { get; set; }

        /// <summary>
        /// 单服务保留的最大备份份数覆盖（范围 1~1000，为空时继承全局 Retention.MaxBackupsPerService）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? MaxBackupsToKeep { get; set; }

        /// <summary>
        /// NSSM 环境变量 JSON（List&lt;ServiceEnvVarItem&gt;）
        /// </summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string? EnvironmentVariablesJson { get; set; }

        /// <summary>
        /// NSSM Windows 服务启动类型（Auto / DelayedAuto / Demand / Disabled）
        /// </summary>
        [SugarColumn(DefaultValue = "0")]
        public ServiceStartModeEnum StartMode { get; set; } = ServiceStartModeEnum.Auto;

        /// <summary>
        /// NSSM 崩溃重启退避延迟（毫秒，对应 AppRestartDelay，范围 0~300000，默认 5000）
        /// </summary>
        [SugarColumn(DefaultValue = "5000")]
        public int RestartDelayMs { get; set; } = 5000;

        /// <summary>
        /// NSSM 异常节流时间（秒，传给 AppThrottle 时换算为毫秒 ThrottleSeconds * 1000，范围 0~3600，默认 15）
        /// </summary>
        [SugarColumn(DefaultValue = "15")]
        public int ThrottleSeconds { get; set; } = 15;

        /// <summary>
        /// NSSM 进程默认退出动作（白名单：Restart / Ignore / Exit / Suicide，默认 Restart）
        /// </summary>
        [SugarColumn(Length = 32, IsNullable = true)]
        public string? ExitAction { get; set; } = "Restart";

        /// <summary>
        /// 当前版本号
        /// </summary>
        [SugarColumn(Length = 64, IsNullable = true)]
        public string? CurrentVersion { get; set; }

        /// <summary>
        /// 最近一次已知运行状态
        /// </summary>
        public ServiceStatusEnum LastKnownStatus { get; set; } = ServiceStatusEnum.Unknown;

        /// <summary>
        /// 最近一次已知进程 PID
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? LastPid { get; set; }

        /// <summary>
        /// 最后状态巡检时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastCheckTime { get; set; }

        /// <summary>
        /// 最后启动时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastStartTime { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public Guid? CreatorId { get; set; }

        public DateTime? LastModificationTime { get; set; }

        public Guid? LastModifierId { get; set; }
    }
}
