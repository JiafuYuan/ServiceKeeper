using System.Diagnostics;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// SMTP 传输请求参数（供 ISmtpClientTransport 抽象层执行与单元测试断言）
    /// </summary>
    public class SmtpSendRequest
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; } = 465;

        public SecureSocketOptions SecurityOptions { get; set; } = SecureSocketOptions.SslOnConnect;

        public string? Username { get; set; }

        public string? Password { get; set; }

        public MimeMessage Message { get; set; } = null!;

        public TimeSpan Timeout { get; set; } = NotificationHttpClientConsts.DefaultTimeout;
    }

    /// <summary>
    /// SMTP 底层传输抽象（默认采用 MailKit.Net.Smtp.SmtpClient，单元测试可替换 Mock 传输）
    /// </summary>
    public interface ISmtpClientTransport
    {
        Task SendAsync(SmtpSendRequest request, CancellationToken cancellationToken = default);
    }

    public class MailKitSmtpClientTransport : ISmtpClientTransport, ITransientDependency
    {
        public MailKitSmtpClientTransport()
        {
        }

        public async Task SendAsync(SmtpSendRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(request.Message);

            using var client = new SmtpClient
            {
                Timeout = (int)Math.Max(1000, request.Timeout.TotalMilliseconds)
            };

            try
            {
                await client.ConnectAsync(
                    request.Host,
                    request.Port,
                    request.SecurityOptions,
                    cancellationToken);

                if (!string.IsNullOrWhiteSpace(request.Username))
                {
                    await client.AuthenticateAsync(
                        request.Username,
                        request.Password ?? string.Empty,
                        cancellationToken);
                }

                await client.SendAsync(request.Message, cancellationToken);
            }
            finally
            {
                if (client.IsConnected)
                {
                    try
                    {
                        await client.DisconnectAsync(true, CancellationToken.None);
                    }
                    catch
                    {
                        // 忽略断开连接时的次生异常
                    }
                }
            }
        }
    }

    /// <summary>
    /// SMTP 邮件通知渠道实现（基于 MailKit + ISmtpClientTransport）
    /// </summary>
    public class SmtpNotificationChannel : INotificationChannel, ITransientDependency
    {
        private readonly ISmtpClientTransport _transport;
        private readonly INotificationSecretProtector _secretProtector;
        private readonly ILogger<SmtpNotificationChannel> _logger;

        public SmtpNotificationChannel(
            ISmtpClientTransport transport,
            INotificationSecretProtector secretProtector,
            ILogger<SmtpNotificationChannel> logger)
        {
            _transport = transport;
            _secretProtector = secretProtector;
            _logger = logger;
        }

        internal SmtpNotificationChannel(
            ISmtpClientTransport transport,
            ILogger<SmtpNotificationChannel> logger)
            : this(transport, PassThroughNotificationSecretProtector.Instance, logger)
        {
        }

        public bool CanHandle(NotificationChannelTypeEnum channelType)
            => channelType == NotificationChannelTypeEnum.Smtp;

        public async Task<NotificationSendResult> SendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken = default)
        {
            var sw = Stopwatch.StartNew();
            string? secretPassword = null;
            string? rawStoredPassword = null;

            try
            {
                var config = NotificationConfigSanitizer.ParseAndValidateSmtpConfig(channel.ConfigJson);
                rawStoredPassword = config.Password;
                if (!string.IsNullOrEmpty(config.Password))
                {
                    config.Password = _secretProtector.Unprotect(config.Password);
                }

                secretPassword = config.Password;

                var fromAddress = NotificationConfigSanitizer.ParseSingleMailbox(config.FromAddress, "发件人邮箱");
                var recipients = NotificationConfigSanitizer.ParseAndValidateRecipients(config.ToAddresses);

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress(
                    string.IsNullOrWhiteSpace(config.FromName) ? "ServiceKeeper" : config.FromName,
                    fromAddress.Address));

                foreach (var recipient in recipients)
                {
                    mimeMessage.To.Add(recipient);
                }

                mimeMessage.Subject = string.IsNullOrWhiteSpace(message.Title)
                    ? "[ServiceKeeper] 告警通知"
                    : message.Title;
                mimeMessage.Body = new TextPart("plain")
                {
                    Text = message.Content ?? string.Empty
                };

                var securityOptions = ResolveSecurityOptions(config.SecurityMode);
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutCts.CancelAfter(NotificationHttpClientConsts.DefaultTimeout);

                await _transport.SendAsync(new SmtpSendRequest
                {
                    Host = config.Host,
                    Port = config.Port,
                    SecurityOptions = securityOptions,
                    Username = config.Username,
                    Password = config.Password,
                    Message = mimeMessage,
                    Timeout = NotificationHttpClientConsts.DefaultTimeout
                }, timeoutCts.Token);

                sw.Stop();
                return new NotificationSendResult
                {
                    IsSuccess = true,
                    DurationMs = sw.ElapsedMilliseconds
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                sw.Stop();
                var safeError = NotificationConfigSanitizer.RedactErrorMessage(
                    $"SMTP 发送失败：{ex.Message}",
                    secretPassword,
                    rawStoredPassword);
                _logger.LogWarning("SMTP 渠道 {ChannelName} 发送失败：{Error}", channel.Name, safeError);

                return new NotificationSendResult
                {
                    IsSuccess = false,
                    ErrorMessage = safeError,
                    DurationMs = sw.ElapsedMilliseconds
                };
            }
        }

        internal static SecureSocketOptions ResolveSecurityOptions(string? securityMode)
        {
            return (securityMode ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "auto" => SecureSocketOptions.Auto,
                "starttls" => SecureSocketOptions.StartTls,
                "none" => SecureSocketOptions.None,
                _ => SecureSocketOptions.SslOnConnect
            };
        }
    }
}
