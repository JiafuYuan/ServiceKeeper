namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// ServiceKeeper 告警事件类型
    /// </summary>
    public enum AlertEventTypeEnum
    {
        /// <summary>
        /// 服务异常停止
        /// </summary>
        ServiceStoppedUnexpectedly = 1,

        /// <summary>
        /// 服务重启失败
        /// </summary>
        RestartFailed = 2,

        /// <summary>
        /// 服务升级成功
        /// </summary>
        UpgradeSucceeded = 3,

        /// <summary>
        /// 服务升级或回滚失败
        /// </summary>
        UpgradeFailed = 4,

        /// <summary>
        /// 触发自动或手动回滚
        /// </summary>
        RollbackTriggered = 5,

        /// <summary>
        /// 服务异常后恢复运行
        /// </summary>
        ServiceRecovered = 6,

        /// <summary>
        /// 管理员测试通知
        /// </summary>
        Test = 99
    }
}
