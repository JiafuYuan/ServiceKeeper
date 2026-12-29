using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Yi.Abp.Domain.Managers;

namespace Yi.Abp.Web.BackgroundServices
{
    /// <summary>
    /// ServiceKeeper 告警通知异步分发守护服务：
    /// 消费 IAlertDispatcher 有界事件队列并逐渠道隔离投递，支持优雅停机。
    /// </summary>
    public class NotificationDispatchHostedService : BackgroundService
    {
        private readonly IAlertDispatcher _alertDispatcher;
        private readonly ILogger<NotificationDispatchHostedService> _logger;

        public NotificationDispatchHostedService(
            IAlertDispatcher alertDispatcher,
            ILogger<NotificationDispatchHostedService> logger)
        {
            _alertDispatcher = alertDispatcher;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await _alertDispatcher.RunConsumerLoopAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // 正常停机
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "告警异步分发守护服务异常退出。");
            }
        }
    }
}
