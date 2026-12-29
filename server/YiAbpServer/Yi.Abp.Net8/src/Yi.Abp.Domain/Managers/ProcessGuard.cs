using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 停服确认与文件锁释放守卫结果
    /// </summary>
    public class ProcessGuardResult
    {
        public bool IsSuccess { get; set; }

        public long ElapsedMs { get; set; }

        public int PollCount { get; set; }

        public ServiceStatusEnum LastServiceStatus { get; set; } = ServiceStatusEnum.Unknown;

        public bool ProcessStillAlive { get; set; }

        public bool FileLockHeld { get; set; }

        public string? LockedFilePath { get; set; }

        public string? FailureReason { get; set; }

        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// 停服确认与文件锁释放守卫抽象
    /// </summary>
    public interface IProcessGuard
    {
        Task<ProcessGuardResult> WaitForServiceStoppedAndUnlockedAsync(
            ManagedServiceEntity service,
            int? previousPid,
            TimeSpan timeout,
            CancellationToken ct = default);
    }

    /// <summary>
    /// 停服确认与文件锁释放守卫：轮询确认 NSSM 服务状态已停止、原 PID 进程已退出、
    /// 且目标主程序文件句柄锁已彻底释放，防止 Windows 替换文件时出现占用失败。
    /// </summary>
    public class ProcessGuard : IProcessGuard, ITransientDependency
    {
        public static readonly TimeSpan DefaultPollInterval = TimeSpan.FromMilliseconds(500);

        private readonly INssmExecutor _nssmExecutor;
        private readonly IPathGuard _pathGuard;
        private readonly ILogger<ProcessGuard> _logger;
        private readonly TimeSpan _pollInterval;
        private readonly Func<int, bool> _isProcessAliveProbe;

        [ActivatorUtilitiesConstructor]
        public ProcessGuard(
            INssmExecutor nssmExecutor,
            IPathGuard pathGuard,
            ILogger<ProcessGuard> logger)
            : this(nssmExecutor, pathGuard, logger, DefaultPollInterval, null)
        {
        }

        internal ProcessGuard(
            INssmExecutor nssmExecutor,
            IPathGuard pathGuard,
            ILogger<ProcessGuard> logger,
            TimeSpan? pollInterval = null,
            Func<int, bool>? isProcessAliveProbe = null)
        {
            _nssmExecutor = nssmExecutor;
            _pathGuard = pathGuard;
            _logger = logger;
            _pollInterval = pollInterval.HasValue && pollInterval.Value > TimeSpan.Zero
                ? pollInterval.Value
                : DefaultPollInterval;
            _isProcessAliveProbe = isProcessAliveProbe ?? DefaultIsProcessAlive;
        }

        public async Task<ProcessGuardResult> WaitForServiceStoppedAndUnlockedAsync(
            ManagedServiceEntity service,
            int? previousPid,
            TimeSpan timeout,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(service);

            var effectiveTimeout = timeout < TimeSpan.Zero ? TimeSpan.Zero : timeout;
            var executableFullPath = TryResolveExecutableWithinWorkDir(service);
            var sw = Stopwatch.StartNew();
            var pollCount = 0;

            ServiceStatusEnum lastStatus = ServiceStatusEnum.Unknown;
            bool processAlive = false;
            bool fileLocked = false;
            string? lastLockDetail = null;

            while (true)
            {
                ct.ThrowIfCancellationRequested();
                pollCount++;

                // 1. 检查 NSSM / SCM 状态是否为 Stopped 或 NotInstalled
                var statusResult = await _nssmExecutor.GetStatusAsync(service.ServiceName, ct);
                lastStatus = statusResult.Status;
                var serviceStopped = lastStatus is ServiceStatusEnum.Stopped or ServiceStatusEnum.NotInstalled;

                // 2. 若存在先前 PID，确认进程已彻底退出
                processAlive = previousPid is > 0 && SafeCheckProcessAlive(previousPid.Value);

                // 3. 若主程序位于 WorkDirectory 内且文件存在，探测排他文件句柄是否释放
                fileLocked = false;
                lastLockDetail = null;
                if (!string.IsNullOrWhiteSpace(executableFullPath) && File.Exists(executableFullPath))
                {
                    if (!TryProbeExclusiveFileAccess(executableFullPath, out lastLockDetail))
                    {
                        fileLocked = true;
                    }
                }

                if (serviceStopped && !processAlive && !fileLocked)
                {
                    sw.Stop();
                    return new ProcessGuardResult
                    {
                        IsSuccess = true,
                        ElapsedMs = sw.ElapsedMilliseconds,
                        PollCount = pollCount,
                        LastServiceStatus = lastStatus,
                        ProcessStillAlive = false,
                        FileLockHeld = false,
                        LockedFilePath = executableFullPath,
                        Message = $"服务已确认停止且文件锁已释放（轮询 {pollCount} 次，耗时 {sw.ElapsedMilliseconds}ms）。"
                    };
                }

                if (sw.Elapsed >= effectiveTimeout)
                {
                    sw.Stop();
                    var reasons = new List<string>(3);
                    if (!serviceStopped)
                    {
                        reasons.Add($"服务未停止（当前状态：{lastStatus}）");
                    }

                    if (processAlive)
                    {
                        reasons.Add($"原进程 PID={previousPid} 仍处于存活状态");
                    }

                    if (fileLocked)
                    {
                        reasons.Add($"目标主程序文件锁仍被占用（{executableFullPath}：{lastLockDetail ?? "句柄未释放"}）");
                    }

                    var failureReason = $"等待停服及文件锁释放超时（{effectiveTimeout.TotalSeconds:F1}s，轮询 {pollCount} 次）：{string.Join("；", reasons)}";
                    _logger.LogWarning("ProcessGuard 超时：{ServiceName} - {Reason}", service.ServiceName, failureReason);

                    return new ProcessGuardResult
                    {
                        IsSuccess = false,
                        ElapsedMs = sw.ElapsedMilliseconds,
                        PollCount = pollCount,
                        LastServiceStatus = lastStatus,
                        ProcessStillAlive = processAlive,
                        FileLockHeld = fileLocked,
                        LockedFilePath = fileLocked ? executableFullPath : null,
                        FailureReason = failureReason,
                        Message = failureReason
                    };
                }

                var remaining = effectiveTimeout - sw.Elapsed;
                var delay = remaining < _pollInterval ? remaining : _pollInterval;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, ct);
                }
            }
        }

        private string? TryResolveExecutableWithinWorkDir(ManagedServiceEntity service)
        {
            if (string.IsNullOrWhiteSpace(service.WorkDirectory) ||
                string.IsNullOrWhiteSpace(service.ExecutablePath))
            {
                return null;
            }

            try
            {
                var normalizedWorkDir = _pathGuard.ValidateRootDirectory(service.WorkDirectory);
                var rawExe = service.ExecutablePath.Trim();

                if (Path.IsPathFullyQualified(rawExe))
                {
                    var fullExe = Path.GetFullPath(rawExe);
                    if (!_pathGuard.IsPathWithinRoot(fullExe, normalizedWorkDir, allowEqual: false))
                    {
                        // 外部宿主程序（如 dotnet.exe）位于 WorkDirectory 外，不对其做排他文件锁探测
                        return null;
                    }

                    var rel = Path.GetRelativePath(normalizedWorkDir, fullExe);
                    return _pathGuard.ResolveFilePath(normalizedWorkDir, rel).FullPath;
                }

                return _pathGuard.ResolveFilePath(normalizedWorkDir, rawExe).FullPath;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "解析主程序锁探测路径失败，将跳过排他文件锁探测：{ServiceName}", service.ServiceName);
                return null;
            }
        }

        private bool SafeCheckProcessAlive(int pid)
        {
            try
            {
                return _isProcessAliveProbe(pid);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "进程存活探针异常，按未退出保守处理：PID={Pid}", pid);
                return true;
            }
        }

        internal static bool DefaultIsProcessAlive(int pid)
        {
            if (pid <= 0)
            {
                return false;
            }

            Process process;
            try
            {
                process = Process.GetProcessById(pid);
            }
            catch (ArgumentException)
            {
                // 进程已不存在
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            catch (Win32Exception)
            {
                // 进程存在但无权打开句柄
                return true;
            }

            using (process)
            {
                try
                {
                    return !process.HasExited;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
                catch (Win32Exception)
                {
                    // 高权限进程仍在运行导致 HasExited 拒绝访问
                    return true;
                }
            }
        }

        private static bool TryProbeExclusiveFileAccess(string fullPath, out string? errorDetail)
        {
            errorDetail = null;
            try
            {
                using var stream = new FileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.ReadWrite,
                    FileShare.None);
                return true;
            }
            catch (FileNotFoundException)
            {
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                // 只读属性文件使用 Read + FileShare.None 二次确认，避免误判为进程占用
                try
                {
                    var attrs = File.GetAttributes(fullPath);
                    if ((attrs & FileAttributes.ReadOnly) != 0)
                    {
                        using var readStream = new FileStream(
                            fullPath,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.None);
                        return true;
                    }
                }
                catch (Exception innerEx)
                {
                    errorDetail = innerEx.Message;
                    return false;
                }

                errorDetail = ex.Message;
                return false;
            }
            catch (IOException ex)
            {
                errorDetail = ex.Message;
                return false;
            }
        }
    }
}
