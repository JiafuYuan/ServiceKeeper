using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Uow;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 告警事件异步分发与防告警风暴调度引擎抽象
    /// </summary>
    public interface IAlertDispatcher
    {
        /// <summary>
        /// 异步非阻塞入队（立即返回，绝不阻塞监控巡检/升级/启停主流程）
        /// </summary>
        Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default);

        /// <summary>
        /// 后台消费者主循环（由 NotificationDispatchHostedService 驱动）
        /// </summary>
        Task RunConsumerLoopAsync(CancellationToken stoppingToken);

        /// <summary>
        /// 处理单条告警事件（加载日志、匹配渠道、冷却防风暴、隔离发送并短 UoW 落库）
        /// </summary>
        Task DispatchEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default);

        /// <summary>
        /// 同步发送单渠道测试通知（跳过冷却，短 UoW 落库并更新渠道最近测试状态）
        /// </summary>
        Task<NotificationTestExecutionResult> SendTestAsync(Guid channelId, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 告警调度器：有界异步队列（1000 / DropOldest）+ 边沿冷却防风暴 + 单渠道异常隔离 + 短 UoW 持久化
    /// </summary>
    public class AlertDispatcher : IAlertDispatcher, ISingletonDependency
    {
        public const int QueueCapacity = 1000;
        public const int RecentErrorLogLines = 20;
        public const int MaxCooldownMinutes = 1440;
        public const int CooldownCleanupThreshold = 128;
        internal static readonly TimeSpan CooldownCleanupInterval = TimeSpan.FromMinutes(30);
        public const string EmptyErrorLogFallback = "（无可用错误日志）";

        private readonly record struct AlertCooldownKey(Guid ChannelId, Guid ServiceId, AlertEventTypeEnum EventType);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AlertDispatcher> _logger;
        private readonly Func<DateTime> _clock;
        private readonly Channel<AlertEventPayload> _eventChannel;
        private readonly ConcurrentDictionary<AlertCooldownKey, DateTime> _lastSentAt = new();
        private long _lastCooldownCleanupTicks;

        public AlertDispatcher(
            IServiceScopeFactory scopeFactory,
            ILogger<AlertDispatcher> logger)
            : this(scopeFactory, logger, clock: null)
        {
        }

        internal AlertDispatcher(
            IServiceScopeFactory scopeFactory,
            ILogger<AlertDispatcher> logger,
            Func<DateTime>? clock = null)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _clock = clock ?? (() => DateTime.Now);
            _eventChannel = Channel.CreateBounded<AlertEventPayload>(new BoundedChannelOptions(QueueCapacity)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            });
        }

        public Task PublishEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default)
        {
            if (payload == null)
            {
                return Task.CompletedTask;
            }

            if (payload.OccurredAt == default)
            {
                payload.OccurredAt = _clock();
            }

            if (!_eventChannel.Writer.TryWrite(payload))
            {
                _logger.LogWarning(
                    "告警事件入队失败（队列可能已关闭）：Event={EventType}, Service={ServiceName}",
                    payload.EventType,
                    payload.ServiceName);
            }

            return Task.CompletedTask;
        }

        public async Task RunConsumerLoopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ServiceKeeper 告警异步分发消费者已启动（队列容量：{Capacity}）。", QueueCapacity);

            try
            {
                await foreach (var payload in _eventChannel.Reader.ReadAllAsync(stoppingToken))
                {
                    try
                    {
                        await DispatchEventAsync(payload, stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "告警事件分发处理异常（已隔离，不影响后续告警）：Event={EventType}, Service={ServiceName}",
                            payload.EventType,
                            payload.ServiceName);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // 正常停机退出
            }
            finally
            {
                _logger.LogInformation("ServiceKeeper 告警异步分发消费者已优雅停止。");
            }
        }

        public async Task DispatchEventAsync(AlertEventPayload payload, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(payload);

            var occurredAt = payload.OccurredAt == default ? _clock() : payload.OccurredAt;

            // 收到服务恢复事件时，立即清除该服务在所有渠道上的异常停止与重启失败冷却记录
            if (payload.EventType == AlertEventTypeEnum.ServiceRecovered && payload.ServiceId.HasValue)
            {
                ClearFailureCooldownsForService(payload.ServiceId.Value);
            }

            List<NotificationChannelEntity> enabledChannels;
            ManagedServiceEntity? serviceEntity = null;

            using (var readScope = _scopeFactory.CreateScope())
            {
                enabledChannels = await ExecuteInShortUowAsync(
                    readScope.ServiceProvider,
                    async sp =>
                    {
                        var channelRepo = sp.GetRequiredService<ISqlSugarRepository<NotificationChannelEntity, Guid>>();
                        return await channelRepo._DbQueryable
                            .Where(x => !x.IsDeleted && x.IsEnabled)
                            .OrderByDescending(x => x.CreationTime)
                            .ToListAsync();
                    });

                if (payload.ServiceId.HasValue &&
                    (string.IsNullOrWhiteSpace(payload.WorkDirectory) ||
                     string.IsNullOrWhiteSpace(payload.ServiceName) ||
                     string.IsNullOrWhiteSpace(payload.DisplayName)))
                {
                    serviceEntity = await ExecuteInShortUowAsync(
                        readScope.ServiceProvider,
                        async sp =>
                        {
                            var serviceRepo = sp.GetService<ISqlSugarRepository<ManagedServiceEntity, Guid>>();
                            if (serviceRepo == null)
                            {
                                return null;
                            }

                            return await serviceRepo.GetFirstAsync(x => x.Id == payload.ServiceId.Value);
                        });
                }
            }

            var matchedChannels = enabledChannels
                .Where(c => IsEventSubscribed(c.SubscribedEventsJson, payload.EventType))
                .ToList();

            if (matchedChannels.Count == 0)
            {
                return;
            }

            var serviceName = !string.IsNullOrWhiteSpace(payload.ServiceName)
                ? payload.ServiceName
                : (serviceEntity?.ServiceName ?? "未知服务");
            var displayName = !string.IsNullOrWhiteSpace(payload.DisplayName)
                ? payload.DisplayName
                : (serviceEntity?.DisplayName ?? serviceName);
            var workDir = !string.IsNullOrWhiteSpace(payload.WorkDirectory)
                ? payload.WorkDirectory
                : serviceEntity?.WorkDirectory;
            var stdoutPath = !string.IsNullOrWhiteSpace(payload.StdoutLogPath)
                ? payload.StdoutLogPath
                : serviceEntity?.StdoutLogPath;
            var stderrPath = !string.IsNullOrWhiteSpace(payload.StderrLogPath)
                ? payload.StderrLogPath
                : serviceEntity?.StderrLogPath;

            var recentErrorLogs = await ReadRecentErrorLogsSafeAsync(
                workDir,
                stderrPath,
                stdoutPath,
                cancellationToken);

            var alertMessage = BuildAlertMessage(
                payload.ServiceId,
                serviceName,
                displayName,
                payload.EventType,
                payload.Title,
                payload.Reason,
                occurredAt,
                recentErrorLogs);

            foreach (var channel in matchedChannels)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await DispatchToSingleChannelSafeAsync(channel, alertMessage, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "单渠道告警投递隔离捕获未预期异常：Channel={ChannelName}({ChannelId})",
                        channel.Name,
                        channel.Id);
                }
            }
        }

        public async Task<NotificationTestExecutionResult> SendTestAsync(
            Guid channelId,
            CancellationToken cancellationToken = default)
        {
            NotificationChannelEntity? channel;
            using (var readScope = _scopeFactory.CreateScope())
            {
                channel = await ExecuteInShortUowAsync(
                    readScope.ServiceProvider,
                    async sp =>
                    {
                        var repo = sp.GetRequiredService<ISqlSugarRepository<NotificationChannelEntity, Guid>>();
                        return await repo.GetFirstAsync(x => x.Id == channelId && !x.IsDeleted);
                    });
            }

            if (channel == null)
            {
                throw new UserFriendlyException("未找到指定的通知渠道配置。");
            }

            var now = _clock();
            var message = BuildAlertMessage(
                serviceId: null,
                serviceName: "ServiceKeeper",
                displayName: "ServiceKeeper 告警测试",
                eventType: AlertEventTypeEnum.Test,
                customTitle: $"【ServiceKeeper】通知渠道测试 - {channel.Name}",
                reason: $"管理员发起测试通知（渠道：{channel.Name}，类型：{channel.ChannelType}）",
                occurredAt: now,
                recentErrorLogs: "（测试通知无关联服务错误日志）");

            var sendResult = await ExecuteChannelSendAsync(channel, message, cancellationToken);
            var sentAt = _clock();

            Guid recordId;
            using (var writeScope = _scopeFactory.CreateScope())
            {
                recordId = await ExecuteInShortUowAsync(
                    writeScope.ServiceProvider,
                    async sp =>
                    {
                        var guidGenerator = sp.GetService<IGuidGenerator>();
                        var newId = guidGenerator?.Create() ?? Guid.NewGuid();

                        var recordRepo = sp.GetRequiredService<ISqlSugarRepository<NotificationRecordEntity, Guid>>();
                        var record = new NotificationRecordEntity(newId)
                        {
                            ChannelId = channel.Id,
                            ChannelName = channel.Name,
                            ChannelType = channel.ChannelType,
                            ServiceId = null,
                            ServiceName = null,
                            EventType = AlertEventTypeEnum.Test,
                            Title = TruncateTitle(message.Title),
                            Content = message.Content,
                            IsSuccess = sendResult.IsSuccess,
                            IsSuppressed = false,
                            ErrorMessage = sendResult.ErrorMessage,
                            SentAt = sentAt,
                            DurationMs = sendResult.DurationMs,
                            CreationTime = sentAt
                        };
                        await recordRepo.InsertAsync(record);

                        // 定向列更新最近测试时间与结果，避免覆盖并发编辑的渠道配置
                        var channelRepo = sp.GetRequiredService<ISqlSugarRepository<NotificationChannelEntity, Guid>>();
                        var db = await channelRepo.GetDbContextAsync();
                        await db.Updateable<NotificationChannelEntity>()
                            .SetColumns(x => x.LastTestTime == sentAt)
                            .SetColumns(x => x.LastTestSuccess == sendResult.IsSuccess)
                            .Where(x => x.Id == channel.Id && !x.IsDeleted)
                            .ExecuteCommandAsync();

                        return newId;
                    });
            }

            return new NotificationTestExecutionResult
            {
                RecordId = recordId,
                ChannelId = channel.Id,
                ChannelName = channel.Name,
                ChannelType = channel.ChannelType,
                IsSuccess = sendResult.IsSuccess,
                ErrorMessage = sendResult.ErrorMessage,
                SentAt = sentAt,
                DurationMs = sendResult.DurationMs
            };
        }

        internal int CooldownEntryCount => _lastSentAt.Count;

        internal bool ContainsCooldownEntry(Guid channelId, Guid serviceId, AlertEventTypeEnum eventType)
            => _lastSentAt.ContainsKey(new AlertCooldownKey(channelId, serviceId, eventType));

        internal int PruneExpiredCooldownsIfNeeded(DateTime now)
        {
            if (_lastSentAt.IsEmpty)
            {
                return 0;
            }

            var count = _lastSentAt.Count;
            var lastTicks = Interlocked.Read(ref _lastCooldownCleanupTicks);
            var intervalElapsed = lastTicks == 0 ||
                                  (now.Ticks - lastTicks) >= CooldownCleanupInterval.Ticks ||
                                  now.Ticks < lastTicks;

            if (count < CooldownCleanupThreshold && !intervalElapsed)
            {
                return 0;
            }

            if (count < CooldownCleanupThreshold)
            {
                if (Interlocked.CompareExchange(ref _lastCooldownCleanupTicks, now.Ticks, lastTicks) != lastTicks)
                {
                    return 0;
                }
            }
            else
            {
                Interlocked.Exchange(ref _lastCooldownCleanupTicks, now.Ticks);
            }

            var cutoff = now - TimeSpan.FromMinutes(MaxCooldownMinutes);
            var removed = 0;
            foreach (var kv in _lastSentAt)
            {
                if (kv.Value < cutoff && _lastSentAt.TryRemove(kv))
                {
                    removed++;
                }
            }

            return removed;
        }

        internal void ClearFailureCooldownsForService(Guid serviceId)
        {
            foreach (var key in _lastSentAt.Keys)
            {
                if (key.ServiceId == serviceId &&
                    key.EventType is AlertEventTypeEnum.ServiceStoppedUnexpectedly or AlertEventTypeEnum.RestartFailed)
                {
                    _lastSentAt.TryRemove(key, out _);
                }
            }
        }

        private async Task DispatchToSingleChannelSafeAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken)
        {
            var now = _clock();
            PruneExpiredCooldownsIfNeeded(now);
            var cooldownKey = new AlertCooldownKey(channel.Id, message.ServiceId ?? Guid.Empty, message.EventType);

            if (IsCooldownEligibleEvent(message.EventType) && channel.CooldownMinutes > 0)
            {
                if (_lastSentAt.TryGetValue(cooldownKey, out var lastSent) &&
                    (now - lastSent) < TimeSpan.FromMinutes(channel.CooldownMinutes))
                {
                    await PersistRecordSafeAsync(
                        channel,
                        message,
                        isSuccess: true,
                        isSuppressed: true,
                        errorMessage: $"防告警风暴冷却期内（{channel.CooldownMinutes} 分钟）已抑制重复推送",
                        sentAt: now,
                        durationMs: 0);
                    return;
                }
            }

            var sendResult = await ExecuteChannelSendAsync(channel, message, cancellationToken);
            var sentAt = _clock();

            if (sendResult.IsSuccess && IsCooldownEligibleEvent(message.EventType) && channel.CooldownMinutes > 0)
            {
                _lastSentAt[cooldownKey] = sentAt;
                PruneExpiredCooldownsIfNeeded(sentAt);
            }

            await PersistRecordSafeAsync(
                channel,
                message,
                isSuccess: sendResult.IsSuccess,
                isSuppressed: false,
                errorMessage: sendResult.ErrorMessage,
                sentAt: sentAt,
                durationMs: sendResult.DurationMs);
        }

        private async Task<NotificationSendResult> ExecuteChannelSendAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var implementations = scope.ServiceProvider.GetServices<INotificationChannel>();
                var handler = implementations.FirstOrDefault(x => x.CanHandle(channel.ChannelType));
                if (handler == null)
                {
                    return new NotificationSendResult
                    {
                        IsSuccess = false,
                        ErrorMessage = $"未注册支持渠道类型 {channel.ChannelType} 的发送实现。",
                        DurationMs = 0
                    };
                }

                return await handler.SendAsync(channel, message, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return new NotificationSendResult
                {
                    IsSuccess = false,
                    ErrorMessage = NotificationConfigSanitizer.RedactErrorMessage($"渠道发送异常：{ex.Message}"),
                    DurationMs = 0
                };
            }
        }

        private async Task PersistRecordSafeAsync(
            NotificationChannelEntity channel,
            AlertMessage message,
            bool isSuccess,
            bool isSuppressed,
            string? errorMessage,
            DateTime sentAt,
            long durationMs)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                await ExecuteInShortUowAsync(
                    scope.ServiceProvider,
                    async sp =>
                    {
                        var guidGenerator = sp.GetService<IGuidGenerator>();
                        var recordRepo = sp.GetRequiredService<ISqlSugarRepository<NotificationRecordEntity, Guid>>();
                        var record = new NotificationRecordEntity(guidGenerator?.Create() ?? Guid.NewGuid())
                        {
                            ChannelId = channel.Id,
                            ChannelName = channel.Name,
                            ChannelType = channel.ChannelType,
                            ServiceId = message.ServiceId,
                            ServiceName = string.IsNullOrWhiteSpace(message.ServiceName) ? null : TruncateServiceName(message.ServiceName),
                            EventType = message.EventType,
                            Title = TruncateTitle(message.Title),
                            Content = message.Content,
                            IsSuccess = isSuccess,
                            IsSuppressed = isSuppressed,
                            ErrorMessage = errorMessage,
                            SentAt = sentAt,
                            DurationMs = durationMs,
                            CreationTime = sentAt
                        };

                        await recordRepo.InsertAsync(record);
                        return true;
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "持久化告警发送记录失败：Channel={ChannelName}, Event={EventType}",
                    channel.Name,
                    message.EventType);
            }
        }

        private async Task<string> ReadRecentErrorLogsSafeAsync(
            string? workDirectory,
            string? stderrLogPath,
            string? stdoutLogPath,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(workDirectory))
            {
                return EmptyErrorLogFallback;
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logReader = scope.ServiceProvider.GetService<IServiceLogReader>();
                if (logReader == null)
                {
                    return EmptyErrorLogFallback;
                }

                try
                {
                    var stderrResult = await logReader.ReadLogAsync(
                        workDirectory,
                        stderrLogPath,
                        "stderr",
                        tailLines: RecentErrorLogLines,
                        offset: null,
                        cancellationToken: cancellationToken);

                    if (stderrResult.FileExists && !string.IsNullOrWhiteSpace(stderrResult.Content))
                    {
                        return stderrResult.Content;
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "读取服务 stderr 日志失败，尝试回退 stdout。WorkDir={WorkDir}", workDirectory);
                }

                try
                {
                    var stdoutResult = await logReader.ReadLogAsync(
                        workDirectory,
                        stdoutLogPath,
                        "stdout",
                        tailLines: RecentErrorLogLines,
                        offset: null,
                        cancellationToken: cancellationToken);

                    if (stdoutResult.FileExists && !string.IsNullOrWhiteSpace(stdoutResult.Content))
                    {
                        return stdoutResult.Content;
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "回退读取服务 stdout 日志失败，降级为空日志。WorkDir={WorkDir}", workDirectory);
                }

                return EmptyErrorLogFallback;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "获取服务最近错误日志异常，已优雅降级。");
                return EmptyErrorLogFallback;
            }
        }

        internal static bool IsCooldownEligibleEvent(AlertEventTypeEnum eventType)
        {
            return eventType is AlertEventTypeEnum.ServiceStoppedUnexpectedly
                or AlertEventTypeEnum.RestartFailed
                or AlertEventTypeEnum.UpgradeFailed;
        }

        public static List<AlertEventTypeEnum> ParseSubscribedEvents(string? subscribedEventsJson)
        {
            if (string.IsNullOrWhiteSpace(subscribedEventsJson))
            {
                return new List<AlertEventTypeEnum>();
            }

            try
            {
                using var doc = JsonDocument.Parse(subscribedEventsJson);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                {
                    return new List<AlertEventTypeEnum>();
                }

                var result = new List<AlertEventTypeEnum>();
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String &&
                        Enum.TryParse<AlertEventTypeEnum>(item.GetString(), ignoreCase: true, out var parsedStr) &&
                        Enum.IsDefined(typeof(AlertEventTypeEnum), parsedStr))
                    {
                        result.Add(parsedStr);
                    }
                    else if (item.ValueKind == JsonValueKind.Number &&
                             item.TryGetInt32(out var num) &&
                             Enum.IsDefined(typeof(AlertEventTypeEnum), num))
                    {
                        result.Add((AlertEventTypeEnum)num);
                    }
                }

                return result.Distinct().ToList();
            }
            catch
            {
                return new List<AlertEventTypeEnum>();
            }
        }

        internal static bool IsEventSubscribed(string? subscribedEventsJson, AlertEventTypeEnum eventType)
        {
            if (eventType == AlertEventTypeEnum.Test)
            {
                return true;
            }

            return ParseSubscribedEvents(subscribedEventsJson).Contains(eventType);
        }

        public static string GetEventDisplayLabel(AlertEventTypeEnum eventType)
        {
            return eventType switch
            {
                AlertEventTypeEnum.ServiceStoppedUnexpectedly => "服务异常停止",
                AlertEventTypeEnum.RestartFailed => "服务重启失败",
                AlertEventTypeEnum.UpgradeSucceeded => "服务升级成功",
                AlertEventTypeEnum.UpgradeFailed => "服务升级/回滚失败",
                AlertEventTypeEnum.RollbackTriggered => "触发服务回滚",
                AlertEventTypeEnum.ServiceRecovered => "服务恢复运行",
                AlertEventTypeEnum.Test => "渠道测试通知",
                _ => eventType.ToString()
            };
        }

        internal static AlertMessage BuildAlertMessage(
            Guid? serviceId,
            string serviceName,
            string displayName,
            AlertEventTypeEnum eventType,
            string? customTitle,
            string? reason,
            DateTime occurredAt,
            string recentErrorLogs)
        {
            var eventLabel = GetEventDisplayLabel(eventType);
            var safeDisplayName = string.IsNullOrWhiteSpace(displayName) ? serviceName : displayName;
            var title = !string.IsNullOrWhiteSpace(customTitle)
                ? customTitle.Trim()
                : $"【ServiceKeeper】{eventLabel} - {serviceName}";
            var safeReason = string.IsNullOrWhiteSpace(reason) ? eventLabel : reason.Trim();
            var safeLogs = string.IsNullOrWhiteSpace(recentErrorLogs) ? EmptyErrorLogFallback : recentErrorLogs;

            var sb = new StringBuilder();
            sb.AppendLine($"服务名称：{serviceName}（{safeDisplayName}）");
            sb.AppendLine($"事件类型：{eventLabel}（{eventType}）");
            sb.AppendLine($"发生时间：{occurredAt:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"原因/摘要：{safeReason}");
            sb.AppendLine("最近 20 行错误日志：");
            sb.Append(safeLogs);

            return new AlertMessage
            {
                ServiceId = serviceId,
                ServiceName = serviceName,
                DisplayName = safeDisplayName,
                EventType = eventType,
                EventLabel = eventLabel,
                Title = title,
                Reason = safeReason,
                OccurredAt = occurredAt,
                RecentErrorLogs = safeLogs,
                Content = sb.ToString()
            };
        }

        private static async Task<T> ExecuteInShortUowAsync<T>(
            IServiceProvider serviceProvider,
            Func<IServiceProvider, Task<T>> action)
        {
            var uowManager = serviceProvider.GetService<IUnitOfWorkManager>();
            if (uowManager == null)
            {
                return await action(serviceProvider);
            }

            using var uow = uowManager.Begin(
                new AbpUnitOfWorkOptions { IsTransactional = false },
                requiresNew: true);
            var effectiveSp = uow.ServiceProvider ?? serviceProvider;
            var result = await action(effectiveSp);
            await uow.CompleteAsync(CancellationToken.None);
            return result;
        }

        private static string TruncateTitle(string title)
            => title.Length <= 256 ? title : title[..256];

        private static string TruncateServiceName(string serviceName)
            => serviceName.Length <= 64 ? serviceName : serviceName[..64];
    }
}
