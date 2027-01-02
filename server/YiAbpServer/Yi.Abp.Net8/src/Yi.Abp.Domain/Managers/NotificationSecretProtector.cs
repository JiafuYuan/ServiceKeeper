using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 通知渠道敏感凭据静态加密/解密抽象（基于 ASP.NET Core DataProtection + Windows DPAPI）
    /// </summary>
    public interface INotificationSecretProtector
    {
        public const string ProtectedPrefix = "enc:v1:";

        /// <summary>
        /// 对非空明文始终执行一次静态加密并封装 enc:v1: 前缀（即使明文本身以 enc:v1: 开头也不跳过）；
        /// 调用方如需保留已落库密文，应先通过 IsProtected 判定或直接复用原密文。
        /// </summary>
        string Protect(string plainText);

        /// <summary>
        /// 解密带 enc:v1: 前缀的密文；无前缀的历史明文按兼容模式原样返回。
        /// </summary>
        string Unprotect(string storedValue);

        /// <summary>
        /// 判断存储值是否带有 enc:v1: 密文前缀。
        /// </summary>
        bool IsProtected(string? storedValue);
    }

    /// <summary>
    /// 基于 ASP.NET Core DataProtection 持久化密钥环的通知凭据加密实现
    /// </summary>
    public class DataProtectionNotificationSecretProtector : INotificationSecretProtector, ISingletonDependency
    {
        public const string Purpose = "ServiceKeeper.NotificationChannel.Secrets.v1";

        public const string UnprotectFailureMessage =
            "通知渠道密钥无法在本机解密（可能跨机迁移了数据库或密钥环丢失），请在通知设置中重新填写并保存密钥。";

        private readonly IDataProtector _protector;

        public DataProtectionNotificationSecretProtector(IDataProtectionProvider dataProtectionProvider)
        {
            ArgumentNullException.ThrowIfNull(dataProtectionProvider);
            _protector = dataProtectionProvider.CreateProtector(Purpose);
        }

        public bool IsProtected(string? storedValue)
        {
            return !string.IsNullOrEmpty(storedValue) &&
                   storedValue.StartsWith(INotificationSecretProtector.ProtectedPrefix, StringComparison.Ordinal);
        }

        public string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return string.Empty;
            }

            var protectedPayload = _protector.Protect(plainText);
            return string.Concat(INotificationSecretProtector.ProtectedPrefix, protectedPayload);
        }

        public string Unprotect(string storedValue)
        {
            if (string.IsNullOrEmpty(storedValue))
            {
                return string.Empty;
            }

            if (!IsProtected(storedValue))
            {
                // 兼容旧库历史明文凭据
                return storedValue;
            }

            var payload = storedValue[INotificationSecretProtector.ProtectedPrefix.Length..];
            if (string.IsNullOrWhiteSpace(payload))
            {
                throw new UserFriendlyException(UnprotectFailureMessage);
            }

            try
            {
                return _protector.Unprotect(payload);
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
            {
                throw new UserFriendlyException(UnprotectFailureMessage);
            }
        }
    }

    /// <summary>
    /// 仅供无加密上下文的内部单测辅助使用，绝不注册进 DI 容器
    /// </summary>
    internal sealed class PassThroughNotificationSecretProtector : INotificationSecretProtector
    {
        public static readonly PassThroughNotificationSecretProtector Instance = new();

        private PassThroughNotificationSecretProtector()
        {
        }

        public bool IsProtected(string? storedValue)
            => !string.IsNullOrEmpty(storedValue) &&
               storedValue.StartsWith(INotificationSecretProtector.ProtectedPrefix, StringComparison.Ordinal);

        public string Protect(string plainText) => plainText ?? string.Empty;

        public string Unprotect(string storedValue) => storedValue ?? string.Empty;
    }
}
