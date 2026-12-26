using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace ServiceKeeper.Tests;

/// <summary>
/// NssmExecutor 进程生命周期（Major-5）、安装失败回滚（Minor-1）与探测降级（Minor-2）回归测试。
/// 所有测试均使用无害系统只读命令或 Mock 委托，绝不注册或修改任何 Windows Service。
/// </summary>
public class NssmExecutorProcessTests
{
    private sealed class TestableNssmExecutor : NssmExecutor
    {
        private readonly Func<string, IReadOnlyList<string>, TimeSpan, CancellationToken, Task<NssmCommandResult>>? _overrideExecute;

        public TestableNssmExecutor(
            ServiceKeeperOptions options,
            Func<string, IReadOnlyList<string>, TimeSpan, CancellationToken, Task<NssmCommandResult>>? overrideExecute = null)
            : base(Options.Create(options), NullLogger<NssmExecutor>.Instance)
        {
            _overrideExecute = overrideExecute;
        }

        public Task<NssmCommandResult> RunProcessDirectAsync(
            string executablePath,
            IReadOnlyList<string> args,
            TimeSpan timeout,
            CancellationToken cancellationToken)
            => base.ExecuteProcessAsync(executablePath, args, timeout, cancellationToken);

        protected override Task<NssmCommandResult> ExecuteProcessAsync(
            string executablePath,
            IReadOnlyList<string> args,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            if (_overrideExecute != null)
            {
                return _overrideExecute(executablePath, args, timeout, cancellationToken);
            }

            return base.ExecuteProcessAsync(executablePath, args, timeout, cancellationToken);
        }
    }

    [Fact]
    public async Task ExecuteProcessAsync_ClosesStandardInputImmediately_ProcessWaitingOnStdinExitsPromptly()
    {
        var executor = new TestableNssmExecutor(new ServiceKeeperOptions());
        var sw = Stopwatch.StartNew();

        // findstr .* 在标准输入未关闭时会一直等待；StandardInput 立即关闭后应瞬间收到 EOF 退出
        var result = await executor.RunProcessDirectAsync(
            "findstr.exe",
            new[] { ".*" },
            TimeSpan.FromSeconds(5),
            CancellationToken.None);

        sw.Stop();
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(3), $"Expected prompt exit on closed stdin, elapsed={sw.Elapsed}");
        Assert.NotEqual(-1, result.ExitCode);
    }

    [Fact]
    public async Task ExecuteProcessAsync_OnTimeout_KillsProcessAndDrainsStreamsWithoutUnobservedException()
    {
        var unobserved = new ConcurrentBag<Exception>();
        void OnUnobserved(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            unobserved.Add(e.Exception);
            e.SetObserved();
        }

        TaskScheduler.UnobservedTaskException += OnUnobserved;
        try
        {
            var executor = new TestableNssmExecutor(new ServiceKeeperOptions());
            var sw = Stopwatch.StartNew();

            var result = await executor.RunProcessDirectAsync(
                "ping.exe",
                new[] { "-n", "30", "127.0.0.1" },
                TimeSpan.FromMilliseconds(250),
                CancellationToken.None);

            sw.Stop();
            Assert.False(result.IsSuccess);
            Assert.Equal(-1, result.ExitCode);
            Assert.Contains("超时", result.ErrorMessage);
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5), $"Timeout cleanup took too long: {sw.Elapsed}");

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Assert.Empty(unobserved);
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= OnUnobserved;
        }
    }

    [Fact]
    public async Task ExecuteProcessAsync_OnExternalCancellation_KillsProcessAndThrowsWithoutUnobservedException()
    {
        var unobserved = new ConcurrentBag<Exception>();
        void OnUnobserved(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            unobserved.Add(e.Exception);
            e.SetObserved();
        }

        TaskScheduler.UnobservedTaskException += OnUnobserved;
        try
        {
            var executor = new TestableNssmExecutor(new ServiceKeeperOptions());
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
            var sw = Stopwatch.StartNew();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                executor.RunProcessDirectAsync(
                    "ping.exe",
                    new[] { "-n", "30", "127.0.0.1" },
                    TimeSpan.FromSeconds(30),
                    cts.Token));

            sw.Stop();
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5), $"Cancellation cleanup took too long: {sw.Elapsed}");

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Assert.Empty(unobserved);
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= OnUnobserved;
        }
    }

    [Fact]
    public async Task InstallAsync_WhenSetStepFails_ExecutesBestEffortRemoveConfirmRollback()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"sk-nssm-rollback-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var fakeNssm = Path.Combine(tempDir, "nssm.exe");
        await File.WriteAllTextAsync(fakeNssm, "stub");

        try
        {
            var invokedCommands = new List<IReadOnlyList<string>>();
            var executor = new TestableNssmExecutor(
                new ServiceKeeperOptions { NssmPath = fakeNssm },
                (_, args, _, _) =>
                {
                    invokedCommands.Add(args.ToArray());
                    // 第 0 步 install 成功，第 2 步（DisplayName 等 set 步骤）模拟失败
                    if (args.Count >= 3 && args[0] == "set" && args[2] == "DisplayName")
                    {
                        return Task.FromResult(new NssmCommandResult
                        {
                            IsSuccess = false,
                            ExitCode = 5,
                            CommandDisplay = $"\"{fakeNssm}\" {string.Join(' ', args)}",
                            StandardError = "Set DisplayName failed",
                            ErrorMessage = "Set DisplayName failed"
                        });
                    }

                    return Task.FromResult(new NssmCommandResult
                    {
                        IsSuccess = true,
                        ExitCode = 0,
                        CommandDisplay = $"\"{fakeNssm}\" {string.Join(' ', args)}"
                    });
                });

            var entity = new ManagedServiceEntity(Guid.NewGuid())
            {
                ServiceName = "RollbackDemoSvc",
                DisplayName = "Rollback Demo",
                WorkDirectory = tempDir,
                ExecutablePath = "demo.exe"
            };

            var result = await executor.InstallAsync(entity);

            Assert.False(result.IsSuccess);
            Assert.Equal(5, result.ExitCode);
            Assert.Contains("Set DisplayName failed", result.ErrorMessage);
            Assert.Contains(invokedCommands, cmd => cmd.SequenceEqual(new[] { "remove", "RollbackDemoSvc", "confirm" }));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task InstallAsync_WhenStepZeroInstallFails_DoesNotExecuteRollback()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"sk-nssm-step0-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var fakeNssm = Path.Combine(tempDir, "nssm.exe");
        await File.WriteAllTextAsync(fakeNssm, "stub");

        try
        {
            var invokedCommands = new List<IReadOnlyList<string>>();
            var executor = new TestableNssmExecutor(
                new ServiceKeeperOptions { NssmPath = fakeNssm },
                (_, args, _, _) =>
                {
                    invokedCommands.Add(args.ToArray());
                    return Task.FromResult(new NssmCommandResult
                    {
                        IsSuccess = false,
                        ExitCode = 1,
                        CommandDisplay = $"\"{fakeNssm}\" {string.Join(' ', args)}",
                        ErrorMessage = "Install failed at step 0"
                    });
                });

            var entity = new ManagedServiceEntity(Guid.NewGuid())
            {
                ServiceName = "StepZeroFailSvc",
                DisplayName = "Step Zero Fail",
                WorkDirectory = tempDir,
                ExecutablePath = "demo.exe"
            };

            var result = await executor.InstallAsync(entity);

            Assert.False(result.IsSuccess);
            Assert.Single(invokedCommands);
            Assert.Equal("install", invokedCommands[0][0]);
            Assert.DoesNotContain(invokedCommands, cmd => cmd[0] == "remove");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task DetectNssmAsync_WhenPeVersionEmptyAndFallbackStartFails_ReturnsUnavailable()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"sk-nssm-detect-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var invalidExe = Path.Combine(tempDir, "nssm.exe");
        // 非法 PE 文件：无版本元数据，且尝试启动进程必然失败（ExitCode == -1）
        await File.WriteAllTextAsync(invalidExe, "not-a-valid-pe-binary");

        try
        {
            var executor = new NssmExecutor(
                Options.Create(new ServiceKeeperOptions { NssmPath = invalidExe }),
                NullLogger<NssmExecutor>.Instance);

            var result = await executor.DetectNssmAsync();

            Assert.False(result.IsAvailable);
            Assert.Equal(invalidExe, result.ResolvedPath);
            Assert.Null(result.Version);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task DetectNssmAsync_WhenFallbackProcessReturnsExitCodeMinusOne_ReturnsUnavailable()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"sk-nssm-detect-mock-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var dummyExe = Path.Combine(tempDir, "nssm.exe");
        await File.WriteAllTextAsync(dummyExe, "dummy-no-pe-version");

        try
        {
            var executor = new TestableNssmExecutor(
                new ServiceKeeperOptions { NssmPath = dummyExe },
                (_, _, _, _) => Task.FromResult(new NssmCommandResult
                {
                    IsSuccess = false,
                    ExitCode = -1,
                    ErrorMessage = "Cannot start process"
                }));

            var result = await executor.DetectNssmAsync();

            Assert.False(result.IsAvailable);
            Assert.Contains("无法启动执行", result.Message);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
