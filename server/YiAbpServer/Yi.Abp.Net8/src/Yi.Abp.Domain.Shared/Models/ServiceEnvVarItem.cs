namespace Yi.Abp.Domain.Shared.Models
{
    /// <summary>
    /// 托管服务 NSSM 环境变量键值对（序列化存储于 Sk_ManagedService.EnvironmentVariablesJson）
    /// </summary>
    public class ServiceEnvVarItem
    {
        public string Key { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
}
