namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// 托管服务应用级健康检查类型
    /// </summary>
    public enum HealthCheckTypeEnum
    {
        /// <summary>
        /// 不启用应用级健康检查（仅依赖 NSSM / SCM 进程状态）
        /// </summary>
        None = 0,

        /// <summary>
        /// HTTP / HTTPS GET 探活
        /// </summary>
        Http = 1,

        /// <summary>
        /// TCP 端口连通性探活
        /// </summary>
        Tcp = 2
    }
}
