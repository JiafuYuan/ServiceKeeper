using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Yi.Abp.Domain.Shared.Options;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 备份与审计日志定时轮转清理守护服务：
    /// 启动延迟 60 秒后按 CleanupIntervalHours（1~168 小时）周期执行；单次异常捕获记日志绝不退出循环。
    /// </summary>
    public class RetentionCleanupHostedService : BackgroundService
    {
        public static readonly TimeSpan DefaultInitialStartupDelay = TimeSpan.FromSeconds(60);

        private readonly IRetentionCleanupManager _cleanupManager;
        private readonly ServiceKeeperOptions _options;
        private readonly ILogger<RetentionCleanupHostedService> _logger;
        private readonly TimeSpan _initialStartupDelay;

        [ActivatorUtilitiesConstructor]
        public RetentionCleanupHostedService(
            IRetentionCleanupManager cleanupManager,
            IOptions<ServiceKeeperOptions> options,
            ILogger<RetentionCleanupHostedService> logger)
            : this(cleanupManager, options.Value, logger, null)
        {
        }

        internal RetentionCleanupHostedService(
            IRetentionCleanupManager cleanupManager,
            ServiceKeeperOptions options,
            ILogger<RetentionCleanupHostedService> logger,
            TimeSpan? initialStartupDelay = null)
        {
            _cleanupManager = cleanupManager;
            _options = options;
            _logger = logger;
            _initialStartupDelay = initialStartupDelay ?? DefaultInitialStartupDelay;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var retention = _options.Retention ?? new RetentionOptions();
            if (!retention.Enabled)
            {
                _logger.LogInformation("ServiceKeeper 自动轮转清理策略已关闭（Retention.Enabled=false），定时任务未启动。");
                return;
            }

            var intervalHours = retention.GetEffectiveCleanupIntervalHours();
            _logger.LogInformation(
                "ServiceKeeper 备份与审计日志定时清理守护服务已启动：启动延迟 {DelaySeconds}s，执行间隔 {IntervalHours}h。",
                (int)_initialStartupDelay.TotalSeconds,
                intervalHours);

            try
            {
                if (_initialStartupDelay > TimeSpan.Zero)
                {
                    await Task.Delay(_initialStartupDelay, stoppingToken);
                }

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await _cleanupManager.RunCleanupAsync(stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "定时轮转清理任务执行捕获异常（将在下一周期继续运行）。");
                    }

                    await Task.Delay(TimeSpan.FromHours(intervalHours), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // 正常停机
            }
            finally
            {
                _logger.LogInformation("ServiceKeeper 备份与审计日志定时清理守护服务已优雅停止。");
            }
        }
    }
}
