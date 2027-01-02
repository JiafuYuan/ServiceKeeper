using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Uow;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.Domain.Managers
{
    public class AsyncUpgradeWorkItem
    {
        public Guid UpgradeLogId { get; set; }

        public UpgradeExecutionRequest Request { get; set; } = null!;

        public bool IsUploadedPackage { get; set; }

        public string? PackagesRoot { get; set; }
    }

    public class AsyncRollbackWorkItem
    {
        public Guid UpgradeLogId { get; set; }

        public RollbackExecutionRequest Request { get; set; } = null!;
    }

    /// <summary>
    /// 异步升级/回滚后台任务执行器抽象（接收已持有服务并发锁的任务并在独立 DI Scope 与超时令牌中执行）。
    /// </summary>
    public interface IUpgradeBackgroundRunner
    {
        void EnqueueUpgrade(AsyncUpgradeWorkItem item);

        void EnqueueRollback(AsyncRollbackWorkItem item);

        Task WaitForAllAsync(CancellationToken cancellationToken = default);
    }

    public class UpgradeBackgroundRunner : IUpgradeBackgroundRunner, IHostedService, IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IServiceUpgradeLockRegistry _lockRegistry;
        private readonly ILogger<UpgradeBackgroundRunner> _logger;
        private readonly ConcurrentDictionary<Guid, Task> _activeTasks = new();
        private readonly CancellationTokenSource _shutdownCts = new();
        private int _stopping;
        private int _disposed;

        internal int ActiveTaskCount => _activeTasks.Count;

        public UpgradeBackgroundRunner(
            IServiceScopeFactory scopeFactory,
            IServiceUpgradeLockRegistry lockRegistry,
            ILogger<UpgradeBackgroundRunner> logger)
        {
            _scopeFactory = scopeFactory;
            _lockRegistry = lockRegistry;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            Interlocked.Exchange(ref _stopping, 1);

            var running = _activeTasks.Values.ToArray();
            if (running.Length == 0)
            {
                return;
            }

            _logger.LogInformation("UpgradeBackgroundRunner 正在等待 {Count} 个后台升级/回滚任务优雅收尾...", running.Length);

            try
            {
                var allDone = Task.WhenAll(running);
                using var graceCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                graceCts.CancelAfter(TimeSpan.FromSeconds(15));
                await allDone.WaitAsync(graceCts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("UpgradeBackgroundRunner 优雅停机等待超时，正在向剩余后台任务发出取消信号。");
                try
                {
                    _shutdownCts.Cancel();
                }
                catch
                {
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "UpgradeBackgroundRunner 停机等待期间发生异常。");
            }
        }

        public void EnqueueUpgrade(AsyncUpgradeWorkItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            ArgumentNullException.ThrowIfNull(item.Request);
            ArgumentNullException.ThrowIfNull(item.Request.Service);

            EnsureAcceptingWork("升级");

            var serviceId = item.Request.Service.Id;
            var taskId = item.UpgradeLogId;
            var registeredGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var task = Task.Run(async () =>
            {
                CancellationTokenSource? executionCts = null;
                try
                {
                    var timeout = ComputeExecutionTimeout(item.Request.Service);
                    executionCts = CancellationTokenSource.CreateLinkedTokenSource(_shutdownCts.Token);
                    executionCts.CancelAfter(timeout);

                    using var scope = _scopeFactory.CreateScope();
                    var upgradeManager = scope.ServiceProvider.GetRequiredService<IServiceUpgradeManager>();

                    item.Request.ExistingLogId = item.UpgradeLogId;
                    item.Request.LockAlreadyAcquired = true;

                    var result = await upgradeManager.UpgradeAsync(item.Request, executionCts.Token);

                    if (item.IsUploadedPackage && result.Status == UpgradeStatusEnum.Succeeded)
                    {
                        CleanupUploadedPackageBestEffort(item.Request.PackageZipPath, item.PackagesRoot);
                    }
                }
                catch (Exception ex)
                {
                    TryLogError(
                        ex,
                        "后台异步升级任务执行异常：ServiceId={ServiceId}, UpgradeLogId={UpgradeLogId}",
                        serviceId,
                        item.UpgradeLogId);

                    await EnsureLogMarkedFailedIfNotTerminalAsync(item.UpgradeLogId, ex.Message, item.Request.OperatorId);
                }
                finally
                {
                    try
                    {
                        executionCts?.Dispose();
                    }
                    catch
                    {
                    }

                    try
                    {
                        _lockRegistry.Release(serviceId);
                    }
                    catch
                    {
                    }

                    await registeredGate.Task.ConfigureAwait(false);
                    _activeTasks.TryRemove(taskId, out _);
                }
            });

            try
            {
                _activeTasks[taskId] = task;
            }
            finally
            {
                registeredGate.TrySetResult();
            }
        }

        public void EnqueueRollback(AsyncRollbackWorkItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            ArgumentNullException.ThrowIfNull(item.Request);
            ArgumentNullException.ThrowIfNull(item.Request.Service);

            EnsureAcceptingWork("回滚");

            var serviceId = item.Request.Service.Id;
            var taskId = item.UpgradeLogId;
            var registeredGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var task = Task.Run(async () =>
            {
                CancellationTokenSource? executionCts = null;
                try
                {
                    var timeout = ComputeExecutionTimeout(item.Request.Service);
                    executionCts = CancellationTokenSource.CreateLinkedTokenSource(_shutdownCts.Token);
                    executionCts.CancelAfter(timeout);

                    using var scope = _scopeFactory.CreateScope();
                    var upgradeManager = scope.ServiceProvider.GetRequiredService<IServiceUpgradeManager>();

                    item.Request.ExistingLogId = item.UpgradeLogId;
                    item.Request.LockAlreadyAcquired = true;

                    await upgradeManager.RollbackAsync(item.Request, executionCts.Token);
                }
                catch (Exception ex)
                {
                    TryLogError(
                        ex,
                        "后台异步回滚任务执行异常：ServiceId={ServiceId}, UpgradeLogId={UpgradeLogId}",
                        serviceId,
                        item.UpgradeLogId);

                    await EnsureLogMarkedFailedIfNotTerminalAsync(item.UpgradeLogId, ex.Message, item.Request.OperatorId);
                }
                finally
                {
                    try
                    {
                        executionCts?.Dispose();
                    }
                    catch
                    {
                    }

                    try
                    {
                        _lockRegistry.Release(serviceId);
                    }
                    catch
                    {
                    }

                    await registeredGate.Task.ConfigureAwait(false);
                    _activeTasks.TryRemove(taskId, out _);
                }
            });

            try
            {
                _activeTasks[taskId] = task;
            }
            finally
            {
                registeredGate.TrySetResult();
            }
        }

        public async Task WaitForAllAsync(CancellationToken cancellationToken = default)
        {
            while (true)
            {
                var tasks = _activeTasks.Values.ToArray();
                if (tasks.Length == 0)
                {
                    return;
                }

                await Task.WhenAll(tasks).WaitAsync(cancellationToken);
            }
        }

        public void Dispose()
        {
            Interlocked.Exchange(ref _stopping, 1);
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                try
                {
                    _shutdownCts.Cancel();
                }
                catch
                {
                }

                _shutdownCts.Dispose();
            }
        }

        private void EnsureAcceptingWork(string operationLabel)
        {
            if (Volatile.Read(ref _disposed) != 0 ||
                Volatile.Read(ref _stopping) != 0 ||
                _shutdownCts.IsCancellationRequested)
            {
                throw new UserFriendlyException(
                    $"服务正在停机，无法启动新的{operationLabel}任务，请稍后重试。");
            }
        }

        private void TryLogError(Exception ex, string message, params object[] args)
        {
            try
            {
                _logger.LogError(ex, message, args);
            }
            catch
            {
            }
        }

        private async Task EnsureLogMarkedFailedIfNotTerminalAsync(Guid logId, string errorMessage, Guid? operatorId)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logRepo = scope.ServiceProvider.GetRequiredService<ISqlSugarRepository<ServiceUpgradeLogEntity, Guid>>();
                var uowManager = scope.ServiceProvider.GetService<IUnitOfWorkManager>();

                async Task UpdateIfNonTerminalAsync()
                {
                    var db = await logRepo.GetDbContextAsync();
                    var existing = await db.Queryable<ServiceUpgradeLogEntity>()
                        .Where(x => x.Id == logId)
                        .FirstAsync();

                    if (existing == null ||
                        existing.Status is UpgradeStatusEnum.Succeeded
                            or UpgradeStatusEnum.Failed
                            or UpgradeStatusEnum.RolledBack)
                    {
                        return;
                    }

                    var now = DateTime.Now;
                    var durationMs = Math.Max(0L, (long)(now - existing.StartedAt).TotalMilliseconds);
                    await db.Updateable<ServiceUpgradeLogEntity>()
                        .SetColumns(x => x.Status == UpgradeStatusEnum.Failed)
                        .SetColumns(x => x.ErrorMessage == errorMessage)
                        .SetColumns(x => x.FinishedAt == now)
                        .SetColumns(x => x.DurationMs == durationMs)
                        .SetColumns(x => x.LastModificationTime == now)
                        .SetColumns(x => x.LastModifierId == operatorId)
                        .Where(x => x.Id == logId)
                        .ExecuteCommandAsync();
                }

                if (uowManager != null)
                {
                    using var uow = uowManager.Begin(
                        new AbpUnitOfWorkOptions { IsTransactional = false },
                        requiresNew: true);
                    await UpdateIfNonTerminalAsync();
                    await uow.CompleteAsync(CancellationToken.None);
                }
                else
                {
                    await UpdateIfNonTerminalAsync();
                }
            }
            catch (Exception ex)
            {
                TryLogError(ex, "后台任务兜底标记升级日志失败状态异常：UpgradeLogId={UpgradeLogId}", logId);
            }
        }

        private static TimeSpan ComputeExecutionTimeout(ManagedServiceEntity service)
        {
            var seconds = Math.Max(180, (service.StopTimeoutSeconds + service.HealthCheckSeconds) * 2 + 180);
            return TimeSpan.FromSeconds(seconds);
        }

        private static void CleanupUploadedPackageBestEffort(string packageZipPath, string? packagesRoot)
        {
            FileSystemCleanupHelper.SafeDeleteFile(packageZipPath);

            if (string.IsNullOrWhiteSpace(packagesRoot))
            {
                return;
            }

            try
            {
                var dir = Path.GetDirectoryName(packageZipPath);
                var uploadsRoot = Path.GetFullPath(Path.Combine(packagesRoot, "uploads"));
                if (!string.IsNullOrWhiteSpace(dir))
                {
                    var fullDir = Path.GetFullPath(dir);
                    if (fullDir.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
                        Directory.Exists(fullDir) &&
                        !FileSystemCleanupHelper.IsReparsePoint(fullDir) &&
                        !Directory.EnumerateFileSystemEntries(fullDir).Any())
                    {
                        FileSystemCleanupHelper.ClearReadOnlyAttribute(fullDir);
                        Directory.Delete(fullDir, recursive: false);
                    }
                }
            }
            catch
            {
            }
        }
    }
}
