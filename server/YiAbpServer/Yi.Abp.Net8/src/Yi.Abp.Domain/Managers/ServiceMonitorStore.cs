using System.Collections.Concurrent;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 单个托管服务的实时监控快照
    /// </summary>
    public class ServiceMonitorSnapshot
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public bool MonitorEnabled { get; set; } = true;

        public ServiceStatusEnum Status { get; set; } = ServiceStatusEnum.Unknown;

        public ServiceStatusEnum? PreviousStatus { get; set; }

        public int? Pid { get; set; }

        public bool IsProcessAlive { get; set; }

        public double? WorkingSetMb { get; set; }

        public DateTime? ProcessStartTime { get; set; }

        public DateTime? LastCheckTime { get; set; }

        public DateTime? LastStatusChangedTime { get; set; }

        public string? LastError { get; set; }

        public DateTime? MonitorHeartbeatTime { get; set; }

        public ServiceMonitorSnapshot Clone()
        {
            return new ServiceMonitorSnapshot
            {
                ServiceId = ServiceId,
                ServiceName = ServiceName,
                DisplayName = DisplayName,
                MonitorEnabled = MonitorEnabled,
                Status = Status,
                PreviousStatus = PreviousStatus,
                Pid = Pid,
                IsProcessAlive = IsProcessAlive,
                WorkingSetMb = WorkingSetMb,
                ProcessStartTime = ProcessStartTime,
                LastCheckTime = LastCheckTime,
                LastStatusChangedTime = LastStatusChangedTime,
                LastError = LastError,
                MonitorHeartbeatTime = MonitorHeartbeatTime
            };
        }
    }

    /// <summary>
    /// 后台监控引擎全局状态
    /// </summary>
    public class MonitorEngineState
    {
        public bool IsEngineRunning { get; set; }

        public int IntervalSeconds { get; set; } = 10;

        public DateTime? StartedAt { get; set; }

        public DateTime? LastHeartbeatTime { get; set; }

        public DateTime? LastPollCompletedTime { get; set; }

        public long TotalPollCycles { get; set; }

        public string? LastEngineError { get; set; }

        public MonitorEngineState Clone()
        {
            return new MonitorEngineState
            {
                IsEngineRunning = IsEngineRunning,
                IntervalSeconds = IntervalSeconds,
                StartedAt = StartedAt,
                LastHeartbeatTime = LastHeartbeatTime,
                LastPollCompletedTime = LastPollCompletedTime,
                TotalPollCycles = TotalPollCycles,
                LastEngineError = LastEngineError
            };
        }
    }

    /// <summary>
    /// 线程安全的运行监控内存快照存储
    /// </summary>
    public interface IServiceMonitorStore
    {
        ServiceMonitorSnapshot? GetSnapshot(Guid serviceId);

        IReadOnlyList<ServiceMonitorSnapshot> GetAllSnapshots();

        ServiceMonitorSnapshot UpsertSnapshot(ServiceMonitorSnapshot snapshot);

        void RemoveSnapshot(Guid serviceId);

        void PruneMissingServices(IEnumerable<Guid> activeServiceIds);

        MonitorEngineState GetEngineState();

        void MarkEngineStarted(int intervalSeconds);

        void MarkEngineStopped();

        void RecordHeartbeat(DateTime timestamp, bool pollCompleted = false, string? error = null);
    }

    public class ServiceMonitorStore : IServiceMonitorStore, ISingletonDependency
    {
        private readonly ConcurrentDictionary<Guid, ServiceMonitorSnapshot> _snapshots = new();
        private readonly object _engineStateLock = new();
        private readonly MonitorEngineState _engineState = new();

        public ServiceMonitorSnapshot? GetSnapshot(Guid serviceId)
        {
            return _snapshots.TryGetValue(serviceId, out var snapshot)
                ? snapshot.Clone()
                : null;
        }

        public IReadOnlyList<ServiceMonitorSnapshot> GetAllSnapshots()
        {
            return _snapshots.Values
                .Select(s => s.Clone())
                .OrderBy(s => s.ServiceName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public ServiceMonitorSnapshot UpsertSnapshot(ServiceMonitorSnapshot snapshot)
        {
            var copy = snapshot.Clone();
            _snapshots[copy.ServiceId] = copy;
            return copy.Clone();
        }

        public void RemoveSnapshot(Guid serviceId)
        {
            _snapshots.TryRemove(serviceId, out _);
        }

        public void PruneMissingServices(IEnumerable<Guid> activeServiceIds)
        {
            var activeSet = activeServiceIds.ToHashSet();
            foreach (var key in _snapshots.Keys)
            {
                if (!activeSet.Contains(key))
                {
                    _snapshots.TryRemove(key, out _);
                }
            }
        }

        public MonitorEngineState GetEngineState()
        {
            lock (_engineStateLock)
            {
                return _engineState.Clone();
            }
        }

        public void MarkEngineStarted(int intervalSeconds)
        {
            var now = DateTime.Now;
            lock (_engineStateLock)
            {
                _engineState.IsEngineRunning = true;
                _engineState.IntervalSeconds = intervalSeconds;
                _engineState.StartedAt = now;
                _engineState.LastHeartbeatTime = now;
                _engineState.LastEngineError = null;
            }
        }

        public void MarkEngineStopped()
        {
            lock (_engineStateLock)
            {
                _engineState.IsEngineRunning = false;
            }
        }

        public void RecordHeartbeat(DateTime timestamp, bool pollCompleted = false, string? error = null)
        {
            lock (_engineStateLock)
            {
                _engineState.LastHeartbeatTime = timestamp;
                if (pollCompleted)
                {
                    _engineState.LastPollCompletedTime = timestamp;
                    _engineState.TotalPollCycles++;
                    _engineState.LastEngineError = null;
                }
                else if (!string.IsNullOrWhiteSpace(error))
                {
                    _engineState.LastEngineError = error;
                }
            }
        }
    }
}
