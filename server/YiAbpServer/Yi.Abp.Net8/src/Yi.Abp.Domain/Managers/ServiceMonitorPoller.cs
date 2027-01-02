using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 托管服务巡检协调器（带 SemaphoreSlim 并发互斥防重叠，并支持单测直接驱动单轮巡检）
    /// </summary>
    public interface IServiceMonitorPoller
    {
        Task<IReadOnlyList<ServiceMonitorSnapshot>> PollAllAsync(CancellationToken cancellationToken = default);
    }

    public class ServiceMonitorPoller : IServiceMonitorPoller, ISingletonDependency
    {
        public static readonly TimeSpan DbPersistMinInterval = TimeSpan.FromSeconds(60);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IServiceMonitorStore _store;
        private readonly ILogger<ServiceMonitorPoller> _logger;
        private readonly SemaphoreSlim _pollLock = new(1, 1);
        private readonly ConcurrentDictionary<Guid, DateTime> _lastDbPersistTimes = new();

        public ServiceMonitorPoller(
            IServiceScopeFactory scopeFactory,
            IServiceMonitorStore store,
            ILogger<ServiceMonitorPoller> logger)
        {
            _scopeFactory = scopeFactory;
            _store = store;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ServiceMonitorSnapshot>> PollAllAsync(CancellationToken cancellationToken = default)
        {
            await _pollLock.WaitAsync(cancellationToken);
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var sp = scope.ServiceProvider;
                var uowManager = sp.GetService<IUnitOfWorkManager>();
                using var uow = uowManager?.Begin(
                    new AbpUnitOfWorkOptions { IsTransactional = false },
                    requiresNew: true);

                var effectiveSp = uow?.ServiceProvider ?? sp;
                var repository = effectiveSp.GetRequiredService<ISqlSugarRepository<ManagedServiceEntity, Guid>>();
                var nssmExecutor = effectiveSp.GetRequiredService<INssmExecutor>();
                var processInspector = effectiveSp.GetRequiredService<IServiceProcessInspector>();
                var appHealthProbe = effectiveSp.GetService<IAppHealthProbe>();
                var statusHandlers = effectiveSp.GetServices<IServiceStatusChangeHandler>().ToList();

                var allServices = await repository._DbQueryable
                    .Where(x => !x.IsDeleted)
                    .OrderByDescending(x => x.CreationTime)
                    .ToListAsync();

                var activeIds = allServices.Select(s => s.Id).ToHashSet();
                _store.PruneMissingServices(activeIds);
                PruneDbPersistTimes(activeIds);

                var heartbeatTime = DateTime.Now;
                var snapshots = new List<ServiceMonitorSnapshot>(allServices.Count);

                foreach (var service in allServices)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (service.DeployMode == ServiceDeployModeEnum.WebDirectory)
                    {
                        var existingWeb = _store.GetSnapshot(service.Id);
                        if (service.MonitorEnabled &&
                            service.HealthCheckType != HealthCheckTypeEnum.None &&
                            appHealthProbe != null)
                        {
                            var probeResult = await ProbeAppHealthSafeAsync(
                                appHealthProbe,
                                service,
                                cancellationToken);
                            var checkTime = DateTime.Now;
                            var webSnapshot = new ServiceMonitorSnapshot
                            {
                                ServiceId = service.Id,
                                ServiceName = service.ServiceName,
                                DisplayName = service.DisplayName,
                                DeployMode = service.DeployMode,
                                MonitorEnabled = true,
                                Status = existingWeb?.Status ?? service.LastKnownStatus,
                                PreviousStatus = existingWeb?.PreviousStatus,
                                Pid = null,
                                IsProcessAlive = false,
                                WorkingSetMb = null,
                                ProcessStartTime = null,
                                LastCheckTime = checkTime,
                                LastStatusChangedTime = existingWeb?.LastStatusChangedTime,
                                LastError = null,
                                MonitorHeartbeatTime = heartbeatTime,
                                HealthCheckType = service.HealthCheckType,
                                AppHealthStatus = probeResult.ToStatusString(),
                                AppHealthLatencyMs = probeResult.LatencyMs,
                                AppHealthMessage = probeResult.Message,
                                AppHealthCheckedAt = probeResult.CheckedAt
                            };
                            snapshots.Add(_store.UpsertSnapshot(webSnapshot));
                        }
                        else
                        {
                            var preserveHealth = service.HealthCheckType != HealthCheckTypeEnum.None &&
                                                 existingWeb != null &&
                                                 existingWeb.HealthCheckType == service.HealthCheckType;
                            var passiveWebSnapshot = new ServiceMonitorSnapshot
                            {
                                ServiceId = service.Id,
                                ServiceName = service.ServiceName,
                                DisplayName = service.DisplayName,
                                DeployMode = service.DeployMode,
                                MonitorEnabled = false,
                                Status = existingWeb?.Status ?? service.LastKnownStatus,
                                PreviousStatus = existingWeb?.PreviousStatus,
                                Pid = null,
                                IsProcessAlive = false,
                                WorkingSetMb = null,
                                ProcessStartTime = null,
                                LastCheckTime = existingWeb?.LastCheckTime ?? service.LastCheckTime,
                                LastStatusChangedTime = existingWeb?.LastStatusChangedTime,
                                LastError = null,
                                MonitorHeartbeatTime = heartbeatTime,
                                HealthCheckType = service.HealthCheckType,
                                AppHealthStatus = preserveHealth
                                    ? existingWeb!.AppHealthStatus
                                    : (service.HealthCheckType == HealthCheckTypeEnum.None
                                        ? AppHealthProbeConsts.StatusNotConfigured
                                        : AppHealthProbeConsts.StatusUnknown),
                                AppHealthLatencyMs = preserveHealth ? existingWeb!.AppHealthLatencyMs : null,
                                AppHealthMessage = preserveHealth ? existingWeb!.AppHealthMessage : null,
                                AppHealthCheckedAt = preserveHealth ? existingWeb!.AppHealthCheckedAt : null
                            };
                            snapshots.Add(_store.UpsertSnapshot(passiveWebSnapshot));
                        }

                        continue;
                    }

                    if (!service.MonitorEnabled)
                    {
                        var existingDisabled = _store.GetSnapshot(service.Id);
                        var preserveHealth = service.HealthCheckType != HealthCheckTypeEnum.None &&
                                             existingDisabled != null &&
                                             existingDisabled.HealthCheckType == service.HealthCheckType;
                        var passiveSnapshot = new ServiceMonitorSnapshot
                        {
                            ServiceId = service.Id,
                            ServiceName = service.ServiceName,
                            DisplayName = service.DisplayName,
                            DeployMode = service.DeployMode,
                            MonitorEnabled = false,
                            Status = existingDisabled?.Status ?? service.LastKnownStatus,
                            PreviousStatus = existingDisabled?.PreviousStatus,
                            Pid = null,
                            IsProcessAlive = false,
                            WorkingSetMb = null,
                            ProcessStartTime = null,
                            LastCheckTime = existingDisabled?.LastCheckTime ?? service.LastCheckTime,
                            LastStatusChangedTime = existingDisabled?.LastStatusChangedTime,
                            LastError = null,
                            MonitorHeartbeatTime = heartbeatTime,
                            HealthCheckType = service.HealthCheckType,
                            AppHealthStatus = preserveHealth
                                ? existingDisabled!.AppHealthStatus
                                : (service.HealthCheckType == HealthCheckTypeEnum.None
                                    ? AppHealthProbeConsts.StatusNotConfigured
                                    : AppHealthProbeConsts.StatusUnknown),
                            AppHealthLatencyMs = preserveHealth ? existingDisabled!.AppHealthLatencyMs : null,
                            AppHealthMessage = preserveHealth ? existingDisabled!.AppHealthMessage : null,
                            AppHealthCheckedAt = preserveHealth ? existingDisabled!.AppHealthCheckedAt : null
                        };
                        snapshots.Add(_store.UpsertSnapshot(passiveSnapshot));
                        continue;
                    }

                    var updatedSnapshot = await PollSingleServiceSafeAsync(
                        service,
                        repository,
                        nssmExecutor,
                        processInspector,
                        appHealthProbe,
                        statusHandlers,
                        heartbeatTime,
                        cancellationToken);

                    snapshots.Add(updatedSnapshot);
                }

                if (uow != null)
                {
                    await uow.CompleteAsync(cancellationToken);
                }

                _store.RecordHeartbeat(DateTime.Now, pollCompleted: true);
                return snapshots;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "托管服务监控巡检轮次执行异常。");
                _store.RecordHeartbeat(DateTime.Now, pollCompleted: false, error: ex.Message);
                throw;
            }
            finally
            {
                _pollLock.Release();
            }
        }

        private async Task<ServiceMonitorSnapshot> PollSingleServiceSafeAsync(
            ManagedServiceEntity service,
            ISqlSugarRepository<ManagedServiceEntity, Guid> repository,
            INssmExecutor nssmExecutor,
            IServiceProcessInspector processInspector,
            IAppHealthProbe? appHealthProbe,
            IReadOnlyList<IServiceStatusChangeHandler> statusHandlers,
            DateTime heartbeatTime,
            CancellationToken cancellationToken)
        {
            var existing = _store.GetSnapshot(service.Id);
            var previousStatus = existing?.Status ?? service.LastKnownStatus;
            var previousPid = existing?.Pid ?? service.LastPid;
            var checkTime = DateTime.Now;

            try
            {
                var nssmResult = await nssmExecutor.GetStatusAsync(service.ServiceName, cancellationToken);
                ServiceProcessSnapshot? processInfo = null;
                try
                {
                    processInfo = processInspector.Inspect(service.ServiceName);
                }
                catch (Exception inspectEx)
                {
                    _logger.LogDebug(inspectEx, "进程探针检测服务 {ServiceName} 异常", service.ServiceName);
                }

                var resolvedStatus = ResolveEffectiveStatus(nssmResult, processInfo);
                var isAliveState = resolvedStatus is ServiceStatusEnum.Running or ServiceStatusEnum.Starting or ServiceStatusEnum.Stopping or ServiceStatusEnum.Paused;

                int? resolvedPid = null;
                bool isProcessAlive = false;
                double? workingSetMb = null;
                DateTime? processStartTime = null;

                if (processInfo != null && processInfo.Pid.HasValue && processInfo.Pid.Value > 0 && isAliveState)
                {
                    resolvedPid = processInfo.Pid;
                    isProcessAlive = processInfo.IsProcessAlive;
                    workingSetMb = processInfo.WorkingSetMb;
                    processStartTime = processInfo.ProcessStartTime;
                }

                string? lastError = null;
                if (resolvedStatus == ServiceStatusEnum.Error)
                {
                    lastError = !string.IsNullOrWhiteSpace(nssmResult.Message)
                        ? nssmResult.Message
                        : processInfo?.ErrorMessage;
                }
                else if (processInfo?.IsAccessDenied == true)
                {
                    lastError = processInfo.ErrorMessage;
                }

                string appHealthStatus;
                long? appHealthLatencyMs = null;
                string? appHealthMessage = null;
                DateTime? appHealthCheckedAt = null;

                if (service.HealthCheckType == HealthCheckTypeEnum.None)
                {
                    appHealthStatus = AppHealthProbeConsts.StatusNotConfigured;
                }
                else if (resolvedStatus == ServiceStatusEnum.Running && appHealthProbe != null)
                {
                    var probeResult = await ProbeAppHealthSafeAsync(appHealthProbe, service, cancellationToken);
                    appHealthStatus = probeResult.ToStatusString();
                    appHealthLatencyMs = probeResult.LatencyMs;
                    appHealthMessage = probeResult.Message;
                    appHealthCheckedAt = probeResult.CheckedAt;
                }
                else
                {
                    appHealthStatus = AppHealthProbeConsts.StatusUnhealthy;
                    appHealthMessage = $"服务当前状态为 {resolvedStatus}，未执行应用级探活";
                }

                var statusChanged = previousStatus != resolvedStatus;
                var pidChanged = previousPid != resolvedPid;

                var snapshot = new ServiceMonitorSnapshot
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    DeployMode = service.DeployMode,
                    MonitorEnabled = true,
                    Status = resolvedStatus,
                    PreviousStatus = statusChanged ? previousStatus : existing?.PreviousStatus,
                    Pid = resolvedPid,
                    IsProcessAlive = isProcessAlive,
                    WorkingSetMb = workingSetMb,
                    ProcessStartTime = processStartTime,
                    LastCheckTime = checkTime,
                    LastStatusChangedTime = statusChanged ? checkTime : existing?.LastStatusChangedTime,
                    LastError = lastError,
                    MonitorHeartbeatTime = heartbeatTime,
                    HealthCheckType = service.HealthCheckType,
                    AppHealthStatus = appHealthStatus,
                    AppHealthLatencyMs = appHealthLatencyMs,
                    AppHealthMessage = appHealthMessage,
                    AppHealthCheckedAt = appHealthCheckedAt
                };

                var stored = _store.UpsertSnapshot(snapshot);

                if (statusChanged)
                {
                    var changedEvent = new ServiceStatusChangedEvent
                    {
                        ServiceId = service.Id,
                        ServiceName = service.ServiceName,
                        DisplayName = service.DisplayName,
                        PreviousStatus = previousStatus,
                        CurrentStatus = resolvedStatus,
                        PreviousPid = previousPid,
                        CurrentPid = resolvedPid,
                        ChangedAt = checkTime,
                        DetailMessage = lastError ?? nssmResult.Message
                    };

                    await DispatchStatusChangeHandlersAsync(statusHandlers, changedEvent, cancellationToken);
                }

                // 仅在状态/PID 变化或距上次落库 >= 60s 时回写 SQLite，避免高频写入
                await PersistServiceStatusIfNeededAsync(
                    repository,
                    service,
                    resolvedStatus,
                    resolvedPid,
                    statusChanged,
                    pidChanged,
                    checkTime);

                return stored;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "单服务巡检异常（已隔离，不影响其他服务）：{ServiceName}", service.ServiceName);

                var statusChanged = previousStatus != ServiceStatusEnum.Error;
                var pidChanged = previousPid != null;
                var errorSnapshot = new ServiceMonitorSnapshot
                {
                    ServiceId = service.Id,
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    DeployMode = service.DeployMode,
                    MonitorEnabled = true,
                    Status = ServiceStatusEnum.Error,
                    PreviousStatus = statusChanged ? previousStatus : existing?.PreviousStatus,
                    Pid = null,
                    IsProcessAlive = false,
                    WorkingSetMb = null,
                    ProcessStartTime = existing?.ProcessStartTime,
                    LastCheckTime = checkTime,
                    LastStatusChangedTime = statusChanged ? checkTime : existing?.LastStatusChangedTime,
                    LastError = ex.Message,
                    MonitorHeartbeatTime = heartbeatTime,
                    HealthCheckType = service.HealthCheckType,
                    AppHealthStatus = service.HealthCheckType == HealthCheckTypeEnum.None
                        ? AppHealthProbeConsts.StatusNotConfigured
                        : AppHealthProbeConsts.StatusUnhealthy,
                    AppHealthLatencyMs = null,
                    AppHealthMessage = service.HealthCheckType == HealthCheckTypeEnum.None ? null : ex.Message,
                    AppHealthCheckedAt = null
                };

                var storedError = _store.UpsertSnapshot(errorSnapshot);

                if (statusChanged)
                {
                    var errorEvent = new ServiceStatusChangedEvent
                    {
                        ServiceId = service.Id,
                        ServiceName = service.ServiceName,
                        DisplayName = service.DisplayName,
                        PreviousStatus = previousStatus,
                        CurrentStatus = ServiceStatusEnum.Error,
                        PreviousPid = previousPid,
                        CurrentPid = null,
                        ChangedAt = checkTime,
                        DetailMessage = ex.Message
                    };

                    await DispatchStatusChangeHandlersAsync(statusHandlers, errorEvent, cancellationToken);
                }

                // 巡检异常进入 Error 状态时，按相同变更/节流策略回写数据库，保持“服务管理”与“运行监控”一致
                await PersistServiceStatusIfNeededAsync(
                    repository,
                    service,
                    ServiceStatusEnum.Error,
                    resolvedPid: null,
                    statusChanged,
                    pidChanged,
                    checkTime);

                return storedError;
            }
        }

        private async Task PersistServiceStatusIfNeededAsync(
            ISqlSugarRepository<ManagedServiceEntity, Guid> repository,
            ManagedServiceEntity service,
            ServiceStatusEnum resolvedStatus,
            int? resolvedPid,
            bool statusChanged,
            bool pidChanged,
            DateTime checkTime)
        {
            var shouldPersist = statusChanged ||
                                pidChanged ||
                                !_lastDbPersistTimes.TryGetValue(service.Id, out var lastPersist) ||
                                (checkTime - lastPersist) >= DbPersistMinInterval;

            if (!shouldPersist)
            {
                return;
            }

            try
            {
                await repository._Db.Updateable<ManagedServiceEntity>()
                    .SetColumns(x => new ManagedServiceEntity
                    {
                        LastKnownStatus = resolvedStatus,
                        LastPid = resolvedPid,
                        LastCheckTime = checkTime
                    })
                    .Where(x => x.Id == service.Id && !x.IsDeleted)
                    .ExecuteCommandAsync();

                _lastDbPersistTimes[service.Id] = checkTime;
            }
            catch (Exception dbEx)
            {
                _logger.LogWarning(dbEx, "回写托管服务 {ServiceName} 监控状态到数据库失败。", service.ServiceName);
            }
        }

        private async Task DispatchStatusChangeHandlersAsync(
            IReadOnlyList<IServiceStatusChangeHandler> handlers,
            ServiceStatusChangedEvent changedEvent,
            CancellationToken cancellationToken)
        {
            foreach (var handler in handlers)
            {
                try
                {
                    await handler.HandleAsync(changedEvent, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "状态变化处理器 {HandlerType} 处理服务 {ServiceName} 变更事件时发生异常（已隔离）。",
                        handler.GetType().Name,
                        changedEvent.ServiceName);
                }
            }
        }

        private static ServiceStatusEnum ResolveEffectiveStatus(
            NssmStatusResult nssmResult,
            ServiceProcessSnapshot? processInfo)
        {
            var nssmStatus = nssmResult?.Status ?? ServiceStatusEnum.Unknown;
            if (nssmStatus is ServiceStatusEnum.Running
                or ServiceStatusEnum.Stopped
                or ServiceStatusEnum.Starting
                or ServiceStatusEnum.Stopping
                or ServiceStatusEnum.Paused
                or ServiceStatusEnum.NotInstalled)
            {
                return nssmStatus;
            }

            if (processInfo?.ScmStatus != null && processInfo.ScmStatus.Value != ServiceStatusEnum.Unknown)
            {
                return processInfo.ScmStatus.Value;
            }

            return nssmStatus;
        }

        private async Task<AppHealthProbeResult> ProbeAppHealthSafeAsync(
            IAppHealthProbe appHealthProbe,
            ManagedServiceEntity service,
            CancellationToken cancellationToken)
        {
            try
            {
                return await appHealthProbe.ProbeAsync(service, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                var redacted = NotificationConfigSanitizer.RedactErrorMessage(
                    $"应用级探活异常：{ex.Message}",
                    service.HealthCheckUrl);
                _logger.LogWarning(
                    "单服务应用级探活异常（已隔离，不影响其他服务）：{ServiceName}，原因：{Message}",
                    service.ServiceName,
                    redacted);
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = 0,
                    StatusCode = null,
                    Message = redacted,
                    CheckedAt = DateTime.Now
                };
            }
        }

        private void PruneDbPersistTimes(HashSet<Guid> activeIds)
        {
            foreach (var key in _lastDbPersistTimes.Keys)
            {
                if (!activeIds.Contains(key))
                {
                    _lastDbPersistTimes.TryRemove(key, out _);
                }
            }
        }
    }
}
