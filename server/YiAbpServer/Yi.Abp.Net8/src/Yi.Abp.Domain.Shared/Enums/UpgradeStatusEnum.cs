namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// 托管服务升级 / 回滚执行状态
    /// </summary>
    public enum UpgradeStatusEnum
    {
        Pending = 0,
        Stopping = 1,
        BackingUp = 2,
        Deploying = 3,
        Starting = 4,
        HealthChecking = 5,
        Succeeded = 6,
        Failed = 7,
        RolledBack = 8
    }
}
