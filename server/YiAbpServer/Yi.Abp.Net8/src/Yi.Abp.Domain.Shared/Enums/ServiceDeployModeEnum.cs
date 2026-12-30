namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// 托管项部署模式
    /// </summary>
    public enum ServiceDeployModeEnum
    {
        /// <summary>
        /// Windows 服务模式（基于 NSSM 管理安装/启停/监控/完整 6 阶段升级）
        /// </summary>
        WindowsService = 0,

        /// <summary>
        /// Web / 目录文件发布模式（仅备份并替换指定目录文件，无需 NSSM 启停与进程监控）
        /// </summary>
        WebDirectory = 1
    }
}
