using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Application.Services
{
    /// <summary>
    /// ServiceKeeper 后台运行监控与实时日志读取应用服务
    /// </summary>
    [Authorize]
    [Route("api/app/service-monitor")]
    public class ServiceMonitorAppService : ApplicationService, IServiceMonitorAppService
    {
        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly IServiceMonitorStore _monitorStore;
        private readonly IServiceMonitorPoller _monitorPoller;
        private readonly IServiceLogReader _logReader;
        private readonly INssmExecutor _nssmExecutor;

        public ServiceMonitorAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            IServiceMonitorStore monitorStore,
            IServiceMonitorPoller monitorPoller,
            IServiceLogReader logReader,
            INssmExecutor nssmExecutor)
        {
            _serviceRepository = serviceRepository;
            _monitorStore = monitorStore;
            _monitorPoller = monitorPoller;
            _logReader = logReader;
            _nssmExecutor = nssmExecutor;
        }

        [HttpGet("overview")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        public async Task<MonitorOverviewDto> GetOverviewAsync()
        {
            var services = await _serviceRepository._DbQueryable
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync();

            var nssmDetect = await _nssmExecutor.DetectNssmAsync();
            var engineState = _monitorStore.GetEngineState();
            var snapshotMap = _monitorStore.GetAllSnapshots().ToDictionary(x => x.ServiceId);

            var snapshotDtos = services
                .Select(svc => MergeSnapshot(svc, snapshotMap.GetValueOrDefault(svc.Id), engineState.LastHeartbeatTime))
                .ToList();

            var runningCount = snapshotDtos.Count(x => x.Status == ServiceStatusEnum.Running);
            var stoppedCount = snapshotDtos.Count(x => x.Status == ServiceStatusEnum.Stopped);
            var notInstalledCount = snapshotDtos.Count(x => x.Status == ServiceStatusEnum.NotInstalled);
            var errorCount = snapshotDtos.Count(x => x.Status == ServiceStatusEnum.Error);
            var otherCount = snapshotDtos.Count - runningCount - stoppedCount - notInstalledCount - errorCount;

            return new MonitorOverviewDto
            {
                TotalCount = snapshotDtos.Count,
                RunningCount = runningCount,
                StoppedCount = stoppedCount,
                NotInstalledCount = notInstalledCount,
                ErrorCount = errorCount,
                OtherCount = otherCount,
                Engine = new MonitorEngineStatusDto
                {
                    IsEngineRunning = engineState.IsEngineRunning,
                    IntervalSeconds = engineState.IntervalSeconds,
                    StartedAt = engineState.StartedAt,
                    LastHeartbeatTime = engineState.LastHeartbeatTime,
                    LastPollCompletedTime = engineState.LastPollCompletedTime,
                    TotalPollCycles = engineState.TotalPollCycles,
                    LastEngineError = engineState.LastEngineError
                },
                Nssm = new NssmInfoDto
                {
                    IsAvailable = nssmDetect.IsAvailable,
                    ResolvedPath = nssmDetect.ResolvedPath,
                    Version = nssmDetect.Version,
                    Source = nssmDetect.Source,
                    Message = nssmDetect.Message
                },
                Services = snapshotDtos
            };
        }

        [HttpGet("{serviceId:guid}/snapshot")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        public async Task<ServiceMonitorSnapshotDto> GetSnapshotAsync([FromRoute] Guid serviceId)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var snapshot = _monitorStore.GetSnapshot(serviceId);
            var engineState = _monitorStore.GetEngineState();
            return MergeSnapshot(service, snapshot, engineState.LastHeartbeatTime);
        }

        [HttpPost("poll-now")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        public async Task<MonitorOverviewDto> PollNowAsync()
        {
            await _monitorPoller.PollAllAsync();
            return await GetOverviewAsync();
        }

        [HttpGet("{serviceId:guid}/logs")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        public async Task<ServiceLogReadDto> GetLogsAsync(
            [FromRoute] Guid serviceId,
            [FromQuery] string stream = "stdout",
            [FromQuery] int tailLines = ServiceLogReader.DefaultTailLines,
            [FromQuery] long? offset = null)
        {
            var service = await GetRequiredServiceAsync(serviceId);
            var normalizedStream = string.IsNullOrWhiteSpace(stream) ? "stdout" : stream.Trim().ToLowerInvariant();
            if (normalizedStream is not ("stdout" or "stderr"))
            {
                throw new UserFriendlyException("日志流类型仅支持 stdout 或 stderr。");
            }

            var configuredPath = normalizedStream == "stderr"
                ? service.StderrLogPath
                : service.StdoutLogPath;

            var result = await _logReader.ReadLogAsync(
                service.WorkDirectory,
                configuredPath,
                normalizedStream,
                tailLines,
                offset);

            return new ServiceLogReadDto
            {
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                Stream = result.Stream,
                FilePath = result.FilePath,
                FileExists = result.FileExists,
                Content = result.Content,
                Lines = result.Lines,
                FileLength = result.FileLength,
                NextOffset = result.NextOffset,
                Truncated = result.Truncated,
                HasMore = result.HasMore,
                Encoding = result.Encoding,
                LastModifiedTime = result.LastModifiedTime
            };
        }

        private async Task<ManagedServiceEntity> GetRequiredServiceAsync(Guid serviceId)
        {
            var entity = await _serviceRepository.GetFirstAsync(x => x.Id == serviceId && !x.IsDeleted);
            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的托管服务记录。");
            }

            return entity;
        }

        internal static ServiceMonitorSnapshotDto MergeSnapshot(
            ManagedServiceEntity entity,
            ServiceMonitorSnapshot? snapshot,
            DateTime? engineHeartbeat)
        {
            var useEntityStatus = snapshot == null ||
                                  (entity.LastCheckTime.HasValue &&
                                   (!snapshot.LastCheckTime.HasValue ||
                                    entity.LastCheckTime.Value > snapshot.LastCheckTime.Value));

            var effectiveStatus = useEntityStatus ? entity.LastKnownStatus : snapshot!.Status;
            var effectiveCheckTime = useEntityStatus ? entity.LastCheckTime : snapshot!.LastCheckTime;

            int? effectivePid;
            bool effectiveIsAlive;

            if (!entity.MonitorEnabled)
            {
                effectivePid = null;
                effectiveIsAlive = false;
            }
            else if (useEntityStatus)
            {
                if (effectiveStatus == ServiceStatusEnum.Running)
                {
                    var candidatePid = entity.LastPid is > 0
                        ? entity.LastPid
                        : (snapshot?.Status == ServiceStatusEnum.Running && snapshot.Pid is > 0 ? snapshot.Pid : null);
                    effectivePid = candidatePid;
                    effectiveIsAlive = effectivePid.HasValue;
                }
                else
                {
                    effectivePid = null;
                    effectiveIsAlive = false;
                }
            }
            else
            {
                var isActiveState = effectiveStatus is ServiceStatusEnum.Running
                    or ServiceStatusEnum.Starting
                    or ServiceStatusEnum.Stopping
                    or ServiceStatusEnum.Paused;

                effectivePid = isActiveState && snapshot!.Pid is > 0 ? snapshot.Pid : null;
                effectiveIsAlive = effectivePid.HasValue && snapshot!.IsProcessAlive;
            }

            return new ServiceMonitorSnapshotDto
            {
                ServiceId = entity.Id,
                ServiceName = entity.ServiceName,
                DisplayName = entity.DisplayName,
                WorkDirectory = entity.WorkDirectory,
                CurrentVersion = entity.CurrentVersion,
                MonitorEnabled = entity.MonitorEnabled,
                Status = effectiveStatus,
                PreviousStatus = snapshot?.PreviousStatus,
                Pid = effectivePid,
                IsProcessAlive = effectiveIsAlive,
                WorkingSetMb = !useEntityStatus && entity.MonitorEnabled ? snapshot!.WorkingSetMb : null,
                ProcessStartTime = !useEntityStatus && entity.MonitorEnabled ? snapshot!.ProcessStartTime : null,
                LastCheckTime = effectiveCheckTime,
                LastStatusChangedTime = snapshot?.LastStatusChangedTime,
                LastError = useEntityStatus || !entity.MonitorEnabled ? null : snapshot!.LastError,
                MonitorHeartbeatTime = snapshot?.MonitorHeartbeatTime ?? engineHeartbeat
            };
        }
    }
}
