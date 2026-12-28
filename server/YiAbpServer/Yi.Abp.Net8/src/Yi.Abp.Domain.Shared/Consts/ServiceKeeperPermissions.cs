namespace Yi.Abp.Domain.Shared.Consts
{
    /// <summary>
    /// ServiceKeeper RBAC 权限常量定义（含 M1 权限及 M2–M4 预留权限）
    /// </summary>
    public static class ServiceKeeperPermissions
    {
        // M1：托管服务管理
        public const string ServiceList = "keeper:service:list";
        public const string ServiceAdd = "keeper:service:add";
        public const string ServiceEdit = "keeper:service:edit";
        public const string ServiceRemove = "keeper:service:remove";
        public const string ServiceControl = "keeper:service:control";

        // M2：配置文件在线编辑与回滚
        public const string ConfigRead = "keeper:config:read";
        public const string ConfigList = "keeper:config:list";
        public const string ConfigEdit = "keeper:config:edit";
        public const string ConfigRollback = "keeper:config:rollback";

        // M3 预留：安全发布升级与回滚
        public const string UpgradeList = "keeper:upgrade:list";
        public const string UpgradeUpload = "keeper:upgrade:upload";
        public const string UpgradeExecute = "keeper:upgrade:execute";
        public const string UpgradeRollback = "keeper:upgrade:rollback";

        // M2 / M4：运行监控与日志审计
        public const string MonitorView = "keeper:monitor:view";
        public const string MonitorList = "keeper:monitor:list";
        public const string MonitorEdit = "keeper:monitor:edit";
        public const string MonitorExport = "keeper:monitor:export";

        // M4 预留：告警通知渠道配置
        public const string NotifyList = "keeper:notify:list";
        public const string NotifyAdd = "keeper:notify:add";
        public const string NotifyEdit = "keeper:notify:edit";
        public const string NotifyRemove = "keeper:notify:remove";
        public const string NotifyTest = "keeper:notify:test";
    }
}
