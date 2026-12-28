using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Web.BackgroundServices
{
    /// <summary>
    /// ServiceKeeper 后台运行监控守护服务：
    /// 启动延迟 2 秒后按配置周期（最小 3 秒）驱动 IServiceMonitorPoller 巡检所有启用监控的托管服务，
    /// 单轮异常隔离不终止循环，支持优雅取消停机。
    /// </summary>
    public class ServiceMonitorHostedService : BackgroundService
    {
        private static readonly TimeSpan InitialStartupDelay = TimeSpan.FromSeconds(2);

        private readonly IServiceMonitorPoller _poller;
        private readonly IServiceMonitorStore _store;
        private readonly ServiceKeeperOptions _options;
        private readonly ILogger<ServiceMonitorHostedService> _logger;

        public ServiceMonitorHostedService(
            IServiceMonitorPoller poller,
            IServiceMonitorStore store,
            IOptions<ServiceKeeperOptions> options,
            ILogger<ServiceMonitorHostedService> logger)
        {
            _poller = poller;
            _store = store;
            _options = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var intervalSeconds = Math.Max(3, _options.MonitorIntervalSeconds);
            _store.MarkEngineStarted(intervalSeconds);
            _logger.LogInformation(
                "ServiceKeeper 后台监控引擎已启动，巡检周期：{IntervalSeconds} 秒。",
                intervalSeconds);

            try
            {
                await Task.Delay(InitialStartupDelay, stoppingToken);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await _poller.PollAllAsync(stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "后台监控巡检循环捕获异常（将在下一周期继续巡检）。");
                        _store.RecordHeartbeat(DateTime.Now, pollCompleted: false, error: ex.Message);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // 正常停机取消
            }
            finally
            {
                _store.MarkEngineStopped();
                _logger.LogInformation("ServiceKeeper 后台监控引擎已优雅停止。");
            }
        }
    }
}
