using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 托管服务升级 / 回滚领域事件载荷（M3 记录结构化日志，M4 告警中心可直接挂载实现）
    /// </summary>
    public class ServiceUpgradeEvent
    {
        public Guid UpgradeLogId { get; set; }

        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public UpgradeOperationTypeEnum OperationType { get; set; }

        public UpgradeStatusEnum Status { get; set; }

        public string? TargetVersion { get; set; }

        public string? BackupPath { get; set; }

        public bool AutoRolledBack { get; set; }

        public string? ErrorMessage { get; set; }

        public string? OperatorName { get; set; }

        public long DurationMs { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 服务升级 / 回滚事件留口（允许多个实现并存，调用处必须做异常隔离）
    /// </summary>
    public interface IServiceUpgradeEventHandler
    {
        Task OnUpgradeCompletedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default);

        Task OnUpgradeFailedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default);

        Task OnRollbackTriggeredAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// M3 默认升级事件处理器：输出结构化日志
    /// </summary>
    public class LoggingServiceUpgradeEventHandler : IServiceUpgradeEventHandler, ITransientDependency
    {
        private readonly ILogger<LoggingServiceUpgradeEventHandler> _logger;

        public LoggingServiceUpgradeEventHandler(ILogger<LoggingServiceUpgradeEventHandler> logger)
        {
            _logger = logger;
        }

        public Task OnUpgradeCompletedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "托管服务升级完成：{ServiceName} ({DisplayName}) -> 版本 {TargetVersion}，备份：{BackupPath}，耗时：{DurationMs}ms，操作人：{OperatorName}",
                upgradeEvent.ServiceName,
                upgradeEvent.DisplayName,
                upgradeEvent.TargetVersion ?? "-",
                upgradeEvent.BackupPath ?? "-",
                upgradeEvent.DurationMs,
                upgradeEvent.OperatorName ?? "-");
            return Task.CompletedTask;
        }

        public Task OnUpgradeFailedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogError(
                "托管服务{OperationType}失败：{ServiceName} ({DisplayName})，状态：{Status}，原因：{ErrorMessage}，耗时：{DurationMs}ms，操作人：{OperatorName}",
                upgradeEvent.OperationType,
                upgradeEvent.ServiceName,
                upgradeEvent.DisplayName,
                upgradeEvent.Status,
                upgradeEvent.ErrorMessage ?? "-",
                upgradeEvent.DurationMs,
                upgradeEvent.OperatorName ?? "-");
            return Task.CompletedTask;
        }

        public Task OnRollbackTriggeredAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogWarning(
                "托管服务触发回滚：{ServiceName} ({DisplayName})，操作类型：{OperationType}，自动回滚：{AutoRolledBack}，备份源：{BackupPath}，状态：{Status}，耗时：{DurationMs}ms，操作人：{OperatorName}",
                upgradeEvent.ServiceName,
                upgradeEvent.DisplayName,
                upgradeEvent.OperationType,
                upgradeEvent.AutoRolledBack,
                upgradeEvent.BackupPath ?? "-",
                upgradeEvent.Status,
                upgradeEvent.DurationMs,
                upgradeEvent.OperatorName ?? "-");
            return Task.CompletedTask;
        }
    }
}
