using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;

namespace ServiceKeeper.Tests;

public class ProcessGuardTests : IDisposable
{
    private readonly string _tempDir;
    private readonly PathGuard _pathGuard;

    public ProcessGuardTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-procguard-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _pathGuard = new PathGuard();
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            try
            {
                Directory.Delete(_tempDir, recursive: true);
            }
            catch
            {
            }
        }
    }

    [Fact]
    public async Task WaitForServiceStoppedAndUnlocked_WaitsForDelayedStopAndFileLockRelease()
    {
        var exePath = Path.Combine(_tempDir, "Worker.exe");
        await File.WriteAllTextAsync(exePath, "fake-exe-binary");

        var service = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "GuardTestSvc",
            DisplayName = "Guard Test Service",
            WorkDirectory = _tempDir,
            ExecutablePath = "Worker.exe"
        };

        // 模拟前 2 次轮询返回 Stopping，第 3 次返回 Stopped
        var statusPolls = 0;
        var fakeNssm = new SequenceStatusNssmExecutor(() =>
        {
            statusPolls++;
            return statusPolls <= 2 ? ServiceStatusEnum.Stopping : ServiceStatusEnum.Stopped;
        });

        // 模拟并发独占文件锁持续约 200ms 后释放
        var lockStream = new FileStream(exePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        var releaseTask = Task.Run(async () =>
        {
            await Task.Delay(200);
            lockStream.Dispose();
        });

        var pidAlivePolls = 0;
        var guard = new ProcessGuard(
            fakeNssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(30),
            isProcessAliveProbe: _ => ++pidAlivePolls <= 2);

        try
        {
            var result = await guard.WaitForServiceStoppedAndUnlockedAsync(
                service,
                previousPid: 43210,
                timeout: TimeSpan.FromSeconds(5));

            await releaseTask;

            Assert.True(result.IsSuccess, result.FailureReason);
            Assert.Equal(ServiceStatusEnum.Stopped, result.LastServiceStatus);
            Assert.False(result.ProcessStillAlive);
            Assert.False(result.FileLockHeld);
            Assert.True(result.PollCount >= 3);
        }
        finally
        {
            lockStream.Dispose();
        }
    }

    [Fact]
    public async Task WaitForServiceStoppedAndUnlocked_ReturnsClearTimeoutWhenFileRemainsLocked()
    {
        var exePath = Path.Combine(_tempDir, "LockedWorker.exe");
        await File.WriteAllTextAsync(exePath, "locked-binary");

        var service = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "LockedSvc",
            DisplayName = "Locked Service",
            WorkDirectory = _tempDir,
            ExecutablePath = "LockedWorker.exe"
        };

        var fakeNssm = new SequenceStatusNssmExecutor(() => ServiceStatusEnum.Stopped);
        var guard = new ProcessGuard(
            fakeNssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(25),
            isProcessAliveProbe: _ => false);

        using var lockStream = new FileStream(exePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        var result = await guard.WaitForServiceStoppedAndUnlockedAsync(
            service,
            previousPid: null,
            timeout: TimeSpan.FromMilliseconds(180));

        Assert.False(result.IsSuccess);
        Assert.True(result.FileLockHeld);
        Assert.False(result.ProcessStillAlive);
        Assert.Equal(ServiceStatusEnum.Stopped, result.LastServiceStatus);
        Assert.NotNull(result.FailureReason);
        Assert.Contains("文件锁", result.FailureReason);
    }

    [Fact]
    public async Task WaitForServiceStoppedAndUnlocked_ReturnsClearTimeoutWhenServiceNeverStops()
    {
        var service = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "StuckSvc",
            DisplayName = "Stuck Service",
            WorkDirectory = _tempDir,
            ExecutablePath = "Missing.exe"
        };

        var fakeNssm = new SequenceStatusNssmExecutor(() => ServiceStatusEnum.Running);
        var guard = new ProcessGuard(
            fakeNssm,
            _pathGuard,
            NullLogger<ProcessGuard>.Instance,
            pollInterval: TimeSpan.FromMilliseconds(25),
            isProcessAliveProbe: _ => true);

        var result = await guard.WaitForServiceStoppedAndUnlockedAsync(
            service,
            previousPid: 9999,
            timeout: TimeSpan.FromMilliseconds(150));

        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceStatusEnum.Running, result.LastServiceStatus);
        Assert.True(result.ProcessStillAlive);
        Assert.NotNull(result.FailureReason);
        Assert.Contains("服务未停止", result.FailureReason);
        Assert.Contains("9999", result.FailureReason);
    }

    private sealed class SequenceStatusNssmExecutor : INssmExecutor
    {
        private readonly Func<ServiceStatusEnum> _statusFactory;

        public SequenceStatusNssmExecutor(Func<ServiceStatusEnum> statusFactory)
        {
            _statusFactory = statusFactory;
        }

        public Task<NssmDetectResult> DetectNssmAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmDetectResult { IsAvailable = true });

        public Task<NssmCommandResult> InstallAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> ApplyRuntimeConfigAsync(ManagedServiceEntity service, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> StartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> StopAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> RestartAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmCommandResult> RemoveAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmCommandResult { IsSuccess = true });

        public Task<NssmStatusResult> GetStatusAsync(string serviceName, CancellationToken cancellationToken = default)
            => Task.FromResult(new NssmStatusResult { Status = _statusFactory() });
    }
}
