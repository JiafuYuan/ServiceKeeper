using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;

namespace Yi.Abp.Application.Contracts.IServices
{
    /// <summary>
    /// 托管服务运行监控、实时快照与日志拉取应用服务接口
    /// </summary>
    public interface IServiceMonitorAppService : IApplicationService
    {
        Task<MonitorOverviewDto> GetOverviewAsync();

        Task<ServiceMonitorSnapshotDto> GetSnapshotAsync(Guid serviceId);

        Task<MonitorOverviewDto> PollNowAsync();

        Task<ServiceLogReadDto> GetLogsAsync(
            Guid serviceId,
            string stream = "stdout",
            int tailLines = 200,
            long? offset = null);

        Task<AppHealthProbeResultDto> ProbeHealthAsync(Guid serviceId);

        Task<RetentionSummaryDto> GetRetentionSummaryAsync();

        Task<RetentionCleanupRunDto> RunRetentionCleanupAsync(CancellationToken cancellationToken = default);

        Task<SecurityStatusDto> GetSecurityStatusAsync();
    }
}
