using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Application.Contracts.Dtos.Keeper
{
    public class MonitorEngineStatusDto
    {
        public bool IsEngineRunning { get; set; }

        public int IntervalSeconds { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? LastHeartbeatTime { get; set; }

        public DateTime? LastPollCompletedTime { get; set; }

        public long TotalPollCycles { get; set; }

        public string? LastEngineError { get; set; }
    }

    public class ServiceMonitorSnapshotDto
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string WorkDirectory { get; set; } = string.Empty;

        public string? CurrentVersion { get; set; }

        public bool MonitorEnabled { get; set; }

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
    }

    public class MonitorOverviewDto
    {
        public int TotalCount { get; set; }

        public int RunningCount { get; set; }

        public int StoppedCount { get; set; }

        public int NotInstalledCount { get; set; }

        public int ErrorCount { get; set; }

        public int OtherCount { get; set; }

        public MonitorEngineStatusDto Engine { get; set; } = new();

        public NssmInfoDto Nssm { get; set; } = new();

        public List<ServiceMonitorSnapshotDto> Services { get; set; } = new();
    }

    public class ServiceLogReadDto
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string Stream { get; set; } = "stdout";

        public string FilePath { get; set; } = string.Empty;

        public bool FileExists { get; set; }

        public string Content { get; set; } = string.Empty;

        public List<string> Lines { get; set; } = new();

        public long FileLength { get; set; }

        public long NextOffset { get; set; }

        public bool Truncated { get; set; }

        public bool HasMore { get; set; }

        public string Encoding { get; set; } = "UTF-8";

        public DateTime? LastModifiedTime { get; set; }
    }
}
