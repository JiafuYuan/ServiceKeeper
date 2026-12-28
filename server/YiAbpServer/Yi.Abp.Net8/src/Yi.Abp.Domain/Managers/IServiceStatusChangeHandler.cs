using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 托管服务运行状态边沿变化事件（M2 记录结构化日志，M4 无缝挂载告警分发）
    /// </summary>
    public class ServiceStatusChangedEvent
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public ServiceStatusEnum PreviousStatus { get; set; }

        public ServiceStatusEnum CurrentStatus { get; set; }

        public int? PreviousPid { get; set; }

        public int? CurrentPid { get; set; }

        public DateTime ChangedAt { get; set; }

        public string? DetailMessage { get; set; }
    }

    /// <summary>
    /// 服务状态变化处理器接口（允许多个实现并存，调用方做单处理器异常隔离）
    /// </summary>
    public interface IServiceStatusChangeHandler
    {
        Task HandleAsync(ServiceStatusChangedEvent statusEvent, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// M2 默认状态变化处理器：输出结构化运行状态变更日志
    /// </summary>
    public class LoggingServiceStatusChangeHandler : IServiceStatusChangeHandler, ITransientDependency
    {
        private readonly ILogger<LoggingServiceStatusChangeHandler> _logger;

        public LoggingServiceStatusChangeHandler(ILogger<LoggingServiceStatusChangeHandler> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(ServiceStatusChangedEvent statusEvent, CancellationToken cancellationToken = default)
        {
            if (statusEvent.CurrentStatus is ServiceStatusEnum.Stopped or ServiceStatusEnum.Error or ServiceStatusEnum.NotInstalled)
            {
                _logger.LogWarning(
                    "托管服务状态边沿变更：{ServiceName} ({DisplayName}) 状态由 {PreviousStatus} 变为 {CurrentStatus}，PID: {PreviousPid} -> {CurrentPid}，详情：{Detail}",
                    statusEvent.ServiceName,
                    statusEvent.DisplayName,
                    statusEvent.PreviousStatus,
                    statusEvent.CurrentStatus,
                    statusEvent.PreviousPid,
                    statusEvent.CurrentPid,
                    statusEvent.DetailMessage ?? "-");
            }
            else
            {
                _logger.LogInformation(
                    "托管服务状态边沿变更：{ServiceName} ({DisplayName}) 状态由 {PreviousStatus} 变为 {CurrentStatus}，PID: {PreviousPid} -> {CurrentPid}",
                    statusEvent.ServiceName,
                    statusEvent.DisplayName,
                    statusEvent.PreviousStatus,
                    statusEvent.CurrentStatus,
                    statusEvent.PreviousPid,
                    statusEvent.CurrentPid);
            }

            return Task.CompletedTask;
        }
    }
}
