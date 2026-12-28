namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// 托管 Windows 服务运行状态
    /// </summary>
    public enum ServiceStatusEnum
    {
        Unknown = 0,
        NotInstalled = 1,
        Stopped = 2,
        Starting = 3,
        Running = 4,
        Stopping = 5,
        Paused = 6,
        Error = 7
    }
}
