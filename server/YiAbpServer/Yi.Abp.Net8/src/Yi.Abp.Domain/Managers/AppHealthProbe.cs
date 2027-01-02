using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    public static class AppHealthProbeConsts
    {
        public const string ClientName = "ServiceKeeperHealthProbe";
        public const long MaxResponseContentBufferSize = 65536;
        public const int DefaultTimeoutSeconds = 5;
        public const int MinTimeoutSeconds = 1;
        public const int MaxTimeoutSeconds = 30;
        public const string DefaultTcpHost = "127.0.0.1";

        public const string StatusNotConfigured = "NotConfigured";
        public const string StatusUnknown = "Unknown";
        public const string StatusHealthy = "Healthy";
        public const string StatusUnhealthy = "Unhealthy";
    }

    public sealed class AppHealthProbeResult
    {
        public bool Enabled { get; set; }

        public bool IsHealthy { get; set; }

        public long LatencyMs { get; set; }

        public int? StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime CheckedAt { get; set; } = DateTime.Now;

        public string ToStatusString()
        {
            if (!Enabled)
            {
                return AppHealthProbeConsts.StatusNotConfigured;
            }

            return IsHealthy
                ? AppHealthProbeConsts.StatusHealthy
                : AppHealthProbeConsts.StatusUnhealthy;
        }
    }

    public sealed record NormalizedHealthCheckConfig(
        HealthCheckTypeEnum HealthCheckType,
        string? HealthCheckUrl,
        string? HealthCheckTcpHost,
        int? HealthCheckTcpPort,
        int HealthCheckTimeoutSeconds,
        int? HealthCheckExpectedStatusCode);

    /// <summary>
    /// 可测试 TCP 端口连通性探针抽象
    /// </summary>
    public interface ITcpConnectProbe
    {
        Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 默认 TCP 端口探针实现（使用 TcpClient.ConnectAsync 并在 finally 彻底释放防 Socket 泄漏）
    /// </summary>
    public class TcpConnectProbe : ITcpConnectProbe, ITransientDependency
    {
        public TcpConnectProbe()
        {
        }

        public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
        {
            using var client = new TcpClient();
            try
            {
                await client.ConnectAsync(host, port, cancellationToken);
            }
            finally
            {
                try
                {
                    client.Close();
                }
                catch
                {
                    // 忽略释放阶段的次生异常
                }
            }
        }
    }

    /// <summary>
    /// 托管服务应用级健康检查探活器抽象（支持 HTTP/HTTPS 与 TCP 端口连通性探活）
    /// </summary>
    public interface IAppHealthProbe
    {
        Task<AppHealthProbeResult> ProbeAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default);
    }

    public class AppHealthProbe : IAppHealthProbe, ITransientDependency
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITcpConnectProbe _tcpConnectProbe;
        private readonly ILogger<AppHealthProbe> _logger;

        [ActivatorUtilitiesConstructor]
        public AppHealthProbe(
            IHttpClientFactory httpClientFactory,
            ITcpConnectProbe tcpConnectProbe,
            ILogger<AppHealthProbe> logger)
        {
            _httpClientFactory = httpClientFactory;
            _tcpConnectProbe = tcpConnectProbe;
            _logger = logger;
        }

        /// <summary>
        /// 统一校验并规范化托管服务的应用级健康检查配置
        /// </summary>
        public static NormalizedHealthCheckConfig ValidateAndNormalizeConfig(
            HealthCheckTypeEnum healthCheckType,
            string? healthCheckUrl,
            string? healthCheckTcpHost,
            int? healthCheckTcpPort,
            int healthCheckTimeoutSeconds,
            int? healthCheckExpectedStatusCode)
        {
            if (!Enum.IsDefined(typeof(HealthCheckTypeEnum), healthCheckType))
            {
                throw new UserFriendlyException("不支持的应用级健康检查类型，仅支持 None / Http / Tcp。");
            }

            var timeout = healthCheckTimeoutSeconds;
            if (timeout < AppHealthProbeConsts.MinTimeoutSeconds || timeout > AppHealthProbeConsts.MaxTimeoutSeconds)
            {
                throw new UserFriendlyException(
                    $"健康检查单次超时时间必须在 {AppHealthProbeConsts.MinTimeoutSeconds}~{AppHealthProbeConsts.MaxTimeoutSeconds} 秒之间。");
            }

            switch (healthCheckType)
            {
                case HealthCheckTypeEnum.None:
                    return new NormalizedHealthCheckConfig(
                        HealthCheckTypeEnum.None,
                        null,
                        null,
                        null,
                        timeout,
                        null);

                case HealthCheckTypeEnum.Http:
                {
                    var normalizedUrl = ValidateHttpUrl(healthCheckUrl);
                    if (healthCheckExpectedStatusCode.HasValue &&
                        (healthCheckExpectedStatusCode.Value < 100 || healthCheckExpectedStatusCode.Value > 599))
                    {
                        throw new UserFriendlyException("HTTP 预期状态码必须在 100~599 之间。");
                    }

                    return new NormalizedHealthCheckConfig(
                        HealthCheckTypeEnum.Http,
                        normalizedUrl,
                        null,
                        null,
                        timeout,
                        healthCheckExpectedStatusCode);
                }

                case HealthCheckTypeEnum.Tcp:
                {
                    var host = string.IsNullOrWhiteSpace(healthCheckTcpHost)
                        ? AppHealthProbeConsts.DefaultTcpHost
                        : healthCheckTcpHost.Trim();

                    if (host.Length > 128)
                    {
                        throw new UserFriendlyException("TCP 探活主机长度不能超过 128 个字符。");
                    }

                    if (host.Any(char.IsControl) || host.Any(char.IsWhiteSpace))
                    {
                        throw new UserFriendlyException("TCP 探活主机不能包含控制字符或空白字符。");
                    }

                    if (!healthCheckTcpPort.HasValue || healthCheckTcpPort.Value < 1 || healthCheckTcpPort.Value > 65535)
                    {
                        throw new UserFriendlyException("TCP 探活端口必填，且必须在 1~65535 之间。");
                    }

                    return new NormalizedHealthCheckConfig(
                        HealthCheckTypeEnum.Tcp,
                        null,
                        host,
                        healthCheckTcpPort.Value,
                        timeout,
                        null);
                }

                default:
                    throw new UserFriendlyException("不支持的应用级健康检查类型。");
            }
        }

        public static string ValidateHttpUrl(string? rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 不能为空。");
            }

            if (rawUrl.Any(char.IsControl))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 不能包含控制字符。");
            }

            var trimmed = rawUrl.Trim();
            if (trimmed.Any(char.IsWhiteSpace))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 不能包含空白字符。");
            }

            if (trimmed.Length > 500)
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 长度不能超过 500 个字符。");
            }

            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 必须为合法的绝对 URI。");
            }

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 仅允许 http:// 或 https:// 协议。");
            }

            if (string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new UserFriendlyException("HTTP 健康检查 URL 缺少有效的主机名。");
            }

            return trimmed;
        }

        public async Task<AppHealthProbeResult> ProbeAsync(
            ManagedServiceEntity service,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(service);

            if (service.HealthCheckType == HealthCheckTypeEnum.None)
            {
                return new AppHealthProbeResult
                {
                    Enabled = false,
                    IsHealthy = true,
                    LatencyMs = 0,
                    StatusCode = null,
                    Message = "未启用应用级健康检查",
                    CheckedAt = DateTime.Now
                };
            }

            var timeoutSeconds = Math.Clamp(
                service.HealthCheckTimeoutSeconds <= 0
                    ? AppHealthProbeConsts.DefaultTimeoutSeconds
                    : service.HealthCheckTimeoutSeconds,
                AppHealthProbeConsts.MinTimeoutSeconds,
                AppHealthProbeConsts.MaxTimeoutSeconds);

            return service.HealthCheckType switch
            {
                HealthCheckTypeEnum.Http => await ProbeHttpAsync(service, timeoutSeconds, cancellationToken),
                HealthCheckTypeEnum.Tcp => await ProbeTcpAsync(service, timeoutSeconds, cancellationToken),
                _ => new AppHealthProbeResult
                {
                    Enabled = false,
                    IsHealthy = true,
                    LatencyMs = 0,
                    StatusCode = null,
                    Message = "未启用应用级健康检查",
                    CheckedAt = DateTime.Now
                }
            };
        }

        private async Task<AppHealthProbeResult> ProbeHttpAsync(
            ManagedServiceEntity service,
            int timeoutSeconds,
            CancellationToken cancellationToken)
        {
            var rawUrl = service.HealthCheckUrl;
            Uri uri;
            try
            {
                var validatedUrl = ValidateHttpUrl(rawUrl);
                uri = new Uri(validatedUrl, UriKind.Absolute);
            }
            catch (UserFriendlyException ex)
            {
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = 0,
                    StatusCode = null,
                    Message = NotificationConfigSanitizer.RedactErrorMessage(ex.Message, rawUrl),
                    CheckedAt = DateTime.Now
                };
            }

            var sw = Stopwatch.StartNew();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            try
            {
                var client = _httpClientFactory.CreateClient(AppHealthProbeConsts.ClientName);
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                using var response = await client.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    timeoutCts.Token);

                sw.Stop();
                var statusCode = (int)response.StatusCode;
                var expected = service.HealthCheckExpectedStatusCode;
                var isHealthy = expected.HasValue
                    ? statusCode == expected.Value
                    : statusCode is >= 200 and <= 299;

                var expectedDesc = expected.HasValue ? expected.Value.ToString() : "2xx";
                var msg = isHealthy
                    ? $"HTTP {statusCode} 正常（耗时 {sw.ElapsedMilliseconds}ms）"
                    : $"HTTP 状态码不符：返回 {statusCode}，预期 {expectedDesc}（耗时 {sw.ElapsedMilliseconds}ms）";

                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = isHealthy,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = statusCode,
                    Message = msg,
                    CheckedAt = DateTime.Now
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                sw.Stop();
                var rawMsg = $"HTTP 探活超时（超过 {timeoutSeconds}s，耗时 {sw.ElapsedMilliseconds}ms）";
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = null,
                    Message = NotificationConfigSanitizer.RedactErrorMessage(rawMsg, rawUrl, uri.UserInfo),
                    CheckedAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                var redacted = NotificationConfigSanitizer.RedactErrorMessage(
                    $"HTTP 探活失败：{ex.Message}",
                    rawUrl,
                    uri.UserInfo);
                _logger.LogDebug("服务 {ServiceName} HTTP 探活失败：{Message}", service.ServiceName, redacted);
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = null,
                    Message = redacted,
                    CheckedAt = DateTime.Now
                };
            }
        }

        private async Task<AppHealthProbeResult> ProbeTcpAsync(
            ManagedServiceEntity service,
            int timeoutSeconds,
            CancellationToken cancellationToken)
        {
            var host = string.IsNullOrWhiteSpace(service.HealthCheckTcpHost)
                ? AppHealthProbeConsts.DefaultTcpHost
                : service.HealthCheckTcpHost.Trim();

            if (host.Any(char.IsControl) || host.Any(char.IsWhiteSpace) ||
                !service.HealthCheckTcpPort.HasValue ||
                service.HealthCheckTcpPort.Value < 1 ||
                service.HealthCheckTcpPort.Value > 65535)
            {
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = 0,
                    StatusCode = null,
                    Message = "TCP 探活目标主机或端口配置不合法。",
                    CheckedAt = DateTime.Now
                };
            }

            var port = service.HealthCheckTcpPort.Value;
            var sw = Stopwatch.StartNew();
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            try
            {
                await _tcpConnectProbe.ConnectAsync(host, port, timeoutCts.Token);
                sw.Stop();
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = true,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = null,
                    Message = $"TCP {host}:{port} 连通正常（耗时 {sw.ElapsedMilliseconds}ms）",
                    CheckedAt = DateTime.Now
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                sw.Stop();
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = null,
                    Message = $"TCP {host}:{port} 连接超时（超过 {timeoutSeconds}s，耗时 {sw.ElapsedMilliseconds}ms）",
                    CheckedAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                var safeMsg = NotificationConfigSanitizer.RedactErrorMessage($"TCP {host}:{port} 连接失败：{ex.Message}");
                _logger.LogDebug("服务 {ServiceName} TCP 探活失败：{Message}", service.ServiceName, safeMsg);
                return new AppHealthProbeResult
                {
                    Enabled = true,
                    IsHealthy = false,
                    LatencyMs = sw.ElapsedMilliseconds,
                    StatusCode = null,
                    Message = safeMsg,
                    CheckedAt = DateTime.Now
                };
            }
        }
    }
}
