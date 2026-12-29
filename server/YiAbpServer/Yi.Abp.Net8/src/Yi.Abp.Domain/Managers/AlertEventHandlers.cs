using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 监控状态边沿变化告警处理器（接入 M2 ServiceMonitorPoller）：
    /// - Running/Starting -> Stopped/Error 且非预期维护窗口 => 标记异常故障态并发布 ServiceStoppedUnexpectedly
    /// - 曾进入异常故障态 -> Running => 清除异常故障态并发布 ServiceRecovered
    /// </summary>
    public class AlertMonitorStatusChangeHandler : IServiceStatusChangeHandler, ISingletonDependency
    {
        private readonly IAlertDispatcher _alertDispatcher;
        private readonly IServiceMonitorStore _monitorStore;
        private readonly ILogger<AlertMonitorStatusChangeHandler> _logger;
        private readonly ConcurrentDictionary<Guid, byte> _unexpectedFaultServices = new();

        public AlertMonitorStatusChangeHandler(
            IAlertDispatcher alertDispatcher,
            IServiceMonitorStore monitorStore,
            ILogger<AlertMonitorStatusChangeHandler> logger)
        {
            _alertDispatcher = alertDispatcher;
            _monitorStore = monitorStore;
            _logger = logger;
        }

        public async Task HandleAsync(ServiceStatusChangedEvent statusEvent, CancellationToken cancellationToken = default)
        {
            if (statusEvent == null)
            {
                return;
            }

            var isFromActive = statusEvent.PreviousStatus is ServiceStatusEnum.Running or ServiceStatusEnum.Starting;
            var isToStoppedOrError = statusEvent.CurrentStatus is ServiceStatusEnum.Stopped or ServiceStatusEnum.Error;

            if (isFromActive && isToStoppedOrError)
            {
                if (_monitorStore.IsExpectedTransition(statusEvent.ServiceId))
                {
                    _logger.LogDebug(
                        "服务 {ServiceName} 处于主动维护抑制窗口，跳过异常停止告警（{Prev} -> {Curr}）。",
                        statusEvent.ServiceName,
                        statusEvent.PreviousStatus,
                        statusEvent.CurrentStatus);
                    return;
                }

                _unexpectedFaultServices[statusEvent.ServiceId] = 1;

                var reason = $"服务运行状态由 {statusEvent.PreviousStatus} 异常变更为 {statusEvent.CurrentStatus}";
                if (!string.IsNullOrWhiteSpace(statusEvent.DetailMessage))
                {
                    reason = $"{reason}（详情：{statusEvent.DetailMessage}）";
                }

                await _alertDispatcher.PublishEventAsync(new AlertEventPayload
                {
                    ServiceId = statusEvent.ServiceId,
                    ServiceName = statusEvent.ServiceName,
                    DisplayName = statusEvent.DisplayName,
                    EventType = AlertEventTypeEnum.ServiceStoppedUnexpectedly,
                    Reason = reason,
                    OccurredAt = statusEvent.ChangedAt == default ? DateTime.Now : statusEvent.ChangedAt
                }, cancellationToken);
                return;
            }

            if (statusEvent.CurrentStatus == ServiceStatusEnum.Running &&
                _unexpectedFaultServices.TryRemove(statusEvent.ServiceId, out _))
            {
                var pidText = statusEvent.CurrentPid.HasValue ? $"，PID={statusEvent.CurrentPid}" : string.Empty;
                await _alertDispatcher.PublishEventAsync(new AlertEventPayload
                {
                    ServiceId = statusEvent.ServiceId,
                    ServiceName = statusEvent.ServiceName,
                    DisplayName = statusEvent.DisplayName,
                    EventType = AlertEventTypeEnum.ServiceRecovered,
                    Reason = $"服务已从异常状态恢复运行（{statusEvent.PreviousStatus} -> Running{pidText}）",
                    OccurredAt = statusEvent.ChangedAt == default ? DateTime.Now : statusEvent.ChangedAt
                }, cancellationToken);
            }
        }
    }

    /// <summary>
    /// 升级与回滚领域事件告警处理器（接入 M3 ServiceUpgradeManager）
    /// </summary>
    public class AlertUpgradeEventHandler : IServiceUpgradeEventHandler, ITransientDependency
    {
        private readonly IAlertDispatcher _alertDispatcher;

        public AlertUpgradeEventHandler(IAlertDispatcher alertDispatcher)
        {
            _alertDispatcher = alertDispatcher;
        }

        public Task OnUpgradeCompletedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            if (upgradeEvent == null)
            {
                return Task.CompletedTask;
            }

            var versionText = string.IsNullOrWhiteSpace(upgradeEvent.TargetVersion) ? "-" : upgradeEvent.TargetVersion;
            var operatorText = string.IsNullOrWhiteSpace(upgradeEvent.OperatorName) ? "-" : upgradeEvent.OperatorName;
            var reason = $"升级成功，目标版本：{versionText}，耗时：{upgradeEvent.DurationMs} ms，操作人：{operatorText}";
            if (!string.IsNullOrWhiteSpace(upgradeEvent.BackupPath))
            {
                reason += $"，备份路径：{upgradeEvent.BackupPath}";
            }

            return _alertDispatcher.PublishEventAsync(new AlertEventPayload
            {
                ServiceId = upgradeEvent.ServiceId,
                ServiceName = upgradeEvent.ServiceName,
                DisplayName = upgradeEvent.DisplayName,
                EventType = AlertEventTypeEnum.UpgradeSucceeded,
                Reason = reason,
                OccurredAt = upgradeEvent.Timestamp == default ? DateTime.Now : upgradeEvent.Timestamp
            }, cancellationToken);
        }

        public Task OnUpgradeFailedAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            if (upgradeEvent == null)
            {
                return Task.CompletedTask;
            }

            var opLabel = upgradeEvent.OperationType == UpgradeOperationTypeEnum.Rollback ? "回滚" : "升级";
            var operatorText = string.IsNullOrWhiteSpace(upgradeEvent.OperatorName) ? "-" : upgradeEvent.OperatorName;
            var errText = string.IsNullOrWhiteSpace(upgradeEvent.ErrorMessage) ? "未知错误" : upgradeEvent.ErrorMessage;
            var reason = $"{opLabel}失败（状态：{upgradeEvent.Status}），操作人：{operatorText}，耗时：{upgradeEvent.DurationMs} ms，原因：{errText}";

            return _alertDispatcher.PublishEventAsync(new AlertEventPayload
            {
                ServiceId = upgradeEvent.ServiceId,
                ServiceName = upgradeEvent.ServiceName,
                DisplayName = upgradeEvent.DisplayName,
                EventType = AlertEventTypeEnum.UpgradeFailed,
                Reason = reason,
                OccurredAt = upgradeEvent.Timestamp == default ? DateTime.Now : upgradeEvent.Timestamp
            }, cancellationToken);
        }

        public Task OnRollbackTriggeredAsync(ServiceUpgradeEvent upgradeEvent, CancellationToken cancellationToken = default)
        {
            if (upgradeEvent == null)
            {
                return Task.CompletedTask;
            }

            var modeLabel = upgradeEvent.AutoRolledBack ? "升级失败自动回滚" : "手动历史备份回滚";
            var operatorText = string.IsNullOrWhiteSpace(upgradeEvent.OperatorName) ? "-" : upgradeEvent.OperatorName;
            var backupText = string.IsNullOrWhiteSpace(upgradeEvent.BackupPath) ? "-" : upgradeEvent.BackupPath;
            var reason = $"触发{modeLabel}（状态：{upgradeEvent.Status}），备份源：{backupText}，耗时：{upgradeEvent.DurationMs} ms，操作人：{operatorText}";
            if (!string.IsNullOrWhiteSpace(upgradeEvent.ErrorMessage))
            {
                reason += $"，触发原因：{upgradeEvent.ErrorMessage}";
            }

            return _alertDispatcher.PublishEventAsync(new AlertEventPayload
            {
                ServiceId = upgradeEvent.ServiceId,
                ServiceName = upgradeEvent.ServiceName,
                DisplayName = upgradeEvent.DisplayName,
                EventType = AlertEventTypeEnum.RollbackTriggered,
                Reason = reason,
                OccurredAt = upgradeEvent.Timestamp == default ? DateTime.Now : upgradeEvent.Timestamp
            }, cancellationToken);
        }
    }
}
