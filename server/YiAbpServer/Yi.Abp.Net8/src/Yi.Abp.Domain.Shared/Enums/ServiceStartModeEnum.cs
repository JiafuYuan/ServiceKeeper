namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// NSSM 托管 Windows 服务启动类型
    /// </summary>
    public enum ServiceStartModeEnum
    {
        /// <summary>
        /// 自动启动（SERVICE_AUTO_START）
        /// </summary>
        Auto = 0,

        /// <summary>
        /// 延迟自动启动（SERVICE_DELAYED_AUTO_START）
        /// </summary>
        DelayedAuto = 1,

        /// <summary>
        /// 手动启动（SERVICE_DEMAND_START）
        /// </summary>
        Demand = 2,

        /// <summary>
        /// 已禁用（SERVICE_DISABLED）
        /// </summary>
        Disabled = 3
    }
}
