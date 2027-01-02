using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Uow;
using Volo.Abp.Users;
using Yi.Abp.Application.Contracts.Dtos.Keeper;
using Yi.Abp.Application.Contracts.IServices;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Consts;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.Rbac.Domain.Authorization;
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Shared.Consts;
using Yi.Framework.Rbac.Domain.Shared.Options;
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
        public const string DefaultAdminPasswordFallback = "123456";
        public const string DefaultAdminPasswordWarningMessage =
            "检测到管理员账号仍在使用默认初始密码，存在安全风险，请立即修改密码。";

        private readonly ISqlSugarRepository<ManagedServiceEntity, Guid> _serviceRepository;
        private readonly IServiceMonitorStore _monitorStore;
        private readonly IServiceMonitorPoller _monitorPoller;
        private readonly IServiceLogReader _logReader;
        private readonly INssmExecutor _nssmExecutor;
        private readonly IAppHealthProbe _appHealthProbe;
        private readonly IRetentionCleanupManager _retentionCleanupManager;
        private readonly IUnitOfWorkManager? _unitOfWorkManager;
        private readonly ISqlSugarRepository<UserAggregateRoot>? _userRepository;
        private readonly RbacOptions _rbacOptions;
        private readonly ICurrentUser? _currentUser;

        public ServiceMonitorAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            IServiceMonitorStore monitorStore,
            IServiceMonitorPoller monitorPoller,
            IServiceLogReader logReader,
            INssmExecutor nssmExecutor,
            IAppHealthProbe appHealthProbe,
            IRetentionCleanupManager retentionCleanupManager,
            IUnitOfWorkManager unitOfWorkManager,
            ISqlSugarRepository<UserAggregateRoot> userRepository,
            IOptions<RbacOptions> rbacOptions,
            ICurrentUser currentUser)
        {
            _serviceRepository = serviceRepository;
            _monitorStore = monitorStore;
            _monitorPoller = monitorPoller;
            _logReader = logReader;
            _nssmExecutor = nssmExecutor;
            _appHealthProbe = appHealthProbe;
            _retentionCleanupManager = retentionCleanupManager;
            _unitOfWorkManager = unitOfWorkManager;
            _userRepository = userRepository;
            _rbacOptions = rbacOptions?.Value ?? new RbacOptions();
            _currentUser = currentUser;
        }

        internal ServiceMonitorAppService(
            ISqlSugarRepository<ManagedServiceEntity, Guid> serviceRepository,
            IServiceMonitorStore monitorStore,
            IServiceMonitorPoller monitorPoller,
            IServiceLogReader logReader,
            INssmExecutor nssmExecutor,
            IAppHealthProbe appHealthProbe,
            IRetentionCleanupManager retentionCleanupManager,
            ISqlSugarRepository<UserAggregateRoot>? userRepository = null,
            IOptions<RbacOptions>? rbacOptions = null,
            ICurrentUser? currentUser = null)
        {
            _serviceRepository = serviceRepository;
            _monitorStore = monitorStore;
            _monitorPoller = monitorPoller;
            _logReader = logReader;
            _nssmExecutor = nssmExecutor;
            _appHealthProbe = appHealthProbe;
            _retentionCleanupManager = retentionCleanupManager;
            _unitOfWorkManager = null;
            _userRepository = userRepository;
            _rbacOptions = rbacOptions?.Value ?? new RbacOptions();
            _currentUser = currentUser;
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

        [HttpPost("{serviceId:guid}/probe-health")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<AppHealthProbeResultDto> ProbeHealthAsync([FromRoute] Guid serviceId)
        {
            var service = await GetRequiredServiceInShortUowAsync(serviceId);
            var probe = await _appHealthProbe.ProbeAsync(service);
            var statusText = probe.ToStatusString();

            var existing = _monitorStore.GetSnapshot(service.Id);
            var engineState = _monitorStore.GetEngineState();
            var updatedSnapshot = existing != null
                ? existing.Clone()
                : new ServiceMonitorSnapshot
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    DeployMode = service.DeployMode,
                    MonitorEnabled = service.MonitorEnabled,
                    Status = service.LastKnownStatus,
                    Pid = service.LastPid,
                    IsProcessAlive = service.LastKnownStatus == ServiceStatusEnum.Running && service.LastPid is > 0,
                    LastCheckTime = service.LastCheckTime,
                    MonitorHeartbeatTime = engineState.LastHeartbeatTime
                };

            updatedSnapshot.DeployMode = service.DeployMode;
            updatedSnapshot.HealthCheckType = service.HealthCheckType;
            updatedSnapshot.AppHealthStatus = statusText;
            updatedSnapshot.AppHealthLatencyMs = probe.Enabled ? probe.LatencyMs : null;
            updatedSnapshot.AppHealthMessage = probe.Message;
            updatedSnapshot.AppHealthCheckedAt = probe.CheckedAt;
            _monitorStore.UpsertSnapshot(updatedSnapshot);

            return new AppHealthProbeResultDto
            {
                ServiceId = service.Id,
                ServiceName = service.ServiceName,
                HealthCheckType = service.HealthCheckType,
                Enabled = probe.Enabled,
                IsHealthy = probe.IsHealthy,
                AppHealthStatus = statusText,
                LatencyMs = probe.LatencyMs,
                StatusCode = probe.StatusCode,
                Message = probe.Message,
                CheckedAt = probe.CheckedAt
            };
        }

        [HttpGet("retention-summary")]
        [Permission(ServiceKeeperPermissions.MonitorView)]
        public Task<RetentionSummaryDto> GetRetentionSummaryAsync()
        {
            var policy = _retentionCleanupManager.GetEffectivePolicy();
            var lastRun = _retentionCleanupManager.GetLastSummary();

            return Task.FromResult(new RetentionSummaryDto
            {
                Policy = new RetentionPolicyDto
                {
                    Enabled = policy.Enabled,
                    CleanupIntervalHours = policy.CleanupIntervalHours,
                    MaxBackupsPerService = policy.MaxBackupsPerService,
                    MinBackupsToKeep = policy.MinBackupsToKeep,
                    BackupRetentionDays = policy.BackupRetentionDays,
                    UpgradeLogRetentionDays = policy.UpgradeLogRetentionDays,
                    NotificationRecordRetentionDays = policy.NotificationRecordRetentionDays
                },
                LastRun = lastRun == null ? null : MapRetentionRunDto(lastRun)
            });
        }

        [HttpPost("run-retention-cleanup")]
        [Permission(ServiceKeeperPermissions.ServiceEdit)]
        [UnitOfWork(IsDisabled = true)]
        public async Task<RetentionCleanupRunDto> RunRetentionCleanupAsync(CancellationToken cancellationToken = default)
        {
            var summary = await _retentionCleanupManager.RunCleanupAsync(cancellationToken, failIfBusy: true);
            return MapRetentionRunDto(summary);
        }

        [HttpGet("security-status")]
        public async Task<SecurityStatusDto> GetSecurityStatusAsync()
        {
            var currentUserName = _currentUser?.UserName?.Trim();
            var isAdminUser = string.Equals(currentUserName, UserConst.Admin, StringComparison.OrdinalIgnoreCase)
                              || (_currentUser?.IsInRole(UserConst.AdminRolesCode) ?? false)
                              || (_currentUser?.Roles?.Any(r =>
                                  string.Equals(r, UserConst.AdminRolesCode, StringComparison.OrdinalIgnoreCase)) ?? false);

            if (!isAdminUser || _userRepository == null)
            {
                return new SecurityStatusDto
                {
                    IsUsingDefaultAdminPassword = false,
                    CheckedUserName = currentUserName ?? string.Empty,
                    Message = null
                };
            }

            var defaultPassword = string.IsNullOrEmpty(_rbacOptions.AdminPassword)
                ? DefaultAdminPasswordFallback
                : _rbacOptions.AdminPassword;

            var adminUser = await _userRepository._DbQueryable
                .Where(x => !x.IsDeleted && x.UserName == UserConst.Admin)
                .FirstAsync();

            if (adminUser == null || string.IsNullOrEmpty(adminUser.EncryPassword?.Salt))
            {
                return new SecurityStatusDto
                {
                    IsUsingDefaultAdminPassword = false,
                    CheckedUserName = UserConst.Admin,
                    Message = null
                };
            }

            var isUsingDefault = adminUser.JudgePassword(defaultPassword);
            return new SecurityStatusDto
            {
                IsUsingDefaultAdminPassword = isUsingDefault,
                CheckedUserName = adminUser.UserName,
                Message = isUsingDefault ? DefaultAdminPasswordWarningMessage : null
            };
        }

        private async Task<ManagedServiceEntity> GetRequiredServiceInShortUowAsync(Guid serviceId)
        {
            if (_unitOfWorkManager == null)
            {
                return await GetRequiredServiceAsync(serviceId);
            }

            using var uow = _unitOfWorkManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            var db = await _serviceRepository.GetDbContextAsync();
            var entity = await db.Queryable<ManagedServiceEntity>()
                .Where(x => x.Id == serviceId && !x.IsDeleted)
                .FirstAsync();
            await uow.CompleteAsync(CancellationToken.None);

            if (entity == null)
            {
                throw new UserFriendlyException("未找到指定的托管服务记录。");
            }

            return entity;
        }

        private static RetentionCleanupRunDto MapRetentionRunDto(RetentionCleanupSummary summary)
        {
            return new RetentionCleanupRunDto
            {
                ExecutedAt = summary.ExecutedAt,
                DurationMs = summary.DurationMs,
                IsSuccess = summary.IsSuccess,
                DeletedBackupCount = summary.DeletedBackupCount,
                FreedBytes = summary.FreedBytes,
                SkippedLockedServiceCount = summary.SkippedLockedServiceCount,
                DeletedUpgradeLogCount = summary.DeletedUpgradeLogCount,
                DeletedNotificationRecordCount = summary.DeletedNotificationRecordCount,
                ErrorMessage = summary.ErrorMessage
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

            var isHealthConfigured = entity.HealthCheckType != HealthCheckTypeEnum.None;
            var hasMatchingHealth = isHealthConfigured && snapshot != null && snapshot.HealthCheckType == entity.HealthCheckType;
            var effectiveAppHealthStatus = !isHealthConfigured
                ? AppHealthProbeConsts.StatusNotConfigured
                : (hasMatchingHealth
                    ? snapshot!.AppHealthStatus
                    : AppHealthProbeConsts.StatusUnknown);

            return new ServiceMonitorSnapshotDto
            {
                ServiceId = entity.Id,
                ServiceName = entity.ServiceName,
                DisplayName = entity.DisplayName,
                DeployMode = entity.DeployMode,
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
                MonitorHeartbeatTime = snapshot?.MonitorHeartbeatTime ?? engineHeartbeat,
                HealthCheckType = entity.HealthCheckType,
                AppHealthStatus = effectiveAppHealthStatus,
                AppHealthLatencyMs = hasMatchingHealth ? snapshot!.AppHealthLatencyMs : null,
                AppHealthMessage = hasMatchingHealth ? snapshot!.AppHealthMessage : null,
                AppHealthCheckedAt = hasMatchingHealth ? snapshot!.AppHealthCheckedAt : null
            };
        }
    }
}
