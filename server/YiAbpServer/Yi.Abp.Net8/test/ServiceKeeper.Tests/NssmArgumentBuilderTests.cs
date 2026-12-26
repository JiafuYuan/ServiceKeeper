using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class NssmArgumentBuilderTests
{
    [Theory]
    [InlineData("ab")]
    [InlineData("ServiceKeeper")]
    [InlineData("My.App_Worker-01")]
    [InlineData("a123456789012345678901234567890123456789012345678901234567890123")]
    public void ValidateServiceName_AllowsValidNames(string validName)
    {
        var ex = Record.Exception(() => NssmExecutor.ValidateServiceName(validName));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a")]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("..")]
    [InlineData(".abc")]
    [InlineData("a..b")]
    [InlineData("_abc")]
    [InlineData("-abc")]
    [InlineData("svc..01")]
    [InlineData("service name")]
    [InlineData("svc&calc")]
    [InlineData("svc;whoami")]
    [InlineData("svc|dir")]
    [InlineData("svc\"quote")]
    [InlineData("svc\ncalc")]
    [InlineData("../evil")]
    [InlineData("中文服务")]
    [InlineData("a1234567890123456789012345678901234567890123456789012345678901234")]
    public void ValidateServiceName_RejectsInvalidOrInjectionNames(string? invalidName)
    {
        Assert.Throws<UserFriendlyException>(() => NssmExecutor.ValidateServiceName(invalidName));
    }

    [Theory]
    [InlineData("relative\\dir")]
    [InlineData(".\\app")]
    [InlineData("..\\app")]
    [InlineData("app")]
    [InlineData("\\rooted-no-drive")]
    [InlineData("C:drive-relative")]
    [InlineData("C:\\Services\\App\"Quote")]
    [InlineData("C:\\Services\\App\tTab")]
    [InlineData("C:\\Services\\App\nNewLine")]
    [InlineData("C:\\Services\\App\0Null")]
    [InlineData("C:\\Services\\App|Pipe")]
    public void ValidateWorkDirectory_RejectsRelativeControlCharsAndQuotes(string invalidWorkDir)
    {
        Assert.Throws<UserFriendlyException>(() => NssmExecutor.ValidateWorkDirectory(invalidWorkDir));
    }

    [Theory]
    [InlineData("app\"bad.exe")]
    [InlineData("app\tbad.exe")]
    [InlineData("app\nbad.exe")]
    [InlineData("app\0bad.exe")]
    [InlineData("C:relative.exe")]
    [InlineData("\\rooted-no-drive.exe")]
    public void ValidatePathField_RejectsControlCharsQuotesAndDriveRelativePaths(string invalidPath)
    {
        var workDir = @"C:\Services\Demo";
        Assert.Throws<UserFriendlyException>(() =>
            NssmExecutor.ValidatePathField(invalidPath, "主程序路径", required: true, workDir));
    }

    [Fact]
    public void ResolveLogPath_AndBuildInstallArgs_HandleDriveRootWithoutDriveRelativePath()
    {
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "RootDriveSvc",
            DisplayName = "Root Drive Service",
            WorkDirectory = @"C:\",
            ExecutablePath = "worker.exe",
            StdoutLogPath = string.Empty,
            StderrLogPath = string.Empty
        };

        var stdout = NssmExecutor.ResolveLogPath(null, @"C:\", "stdout.log");
        var stderr = NssmExecutor.ResolveLogPath(null, @"C:\", "stderr.log");
        var commands = NssmExecutor.BuildInstallCommandArgLists(entity);

        Assert.Equal(@"C:\logs\stdout.log", stdout);
        Assert.Equal(@"C:\logs\stderr.log", stderr);
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "RootDriveSvc", "AppDirectory", @"C:\" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "RootDriveSvc", "AppStdout", @"C:\logs\stdout.log" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "RootDriveSvc", "AppStderr", @"C:\logs\stderr.log" }));
    }

    [Fact]
    public void BuildInstallCommandArgLists_GeneratesCompleteDiscreteArgumentLists()
    {
        var workDir = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "sk-demo-svc"));
        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "Demo.Worker-01",
            DisplayName = "Demo Worker Service",
            Description = "ServiceKeeper managed demo worker",
            WorkDirectory = workDir,
            ExecutablePath = "DemoWorker.exe",
            Arguments = "--urls http://127.0.0.1:5050 --env Production & echo literal",
            StdoutLogPath = string.Empty,
            StderrLogPath = string.Empty
        };

        var commands = NssmExecutor.BuildInstallCommandArgLists(entity);

        // 第一条必须是 install <name> <resolvedExe>
        Assert.Equal(
            new[] { "install", "Demo.Worker-01", Path.Combine(workDir, "DemoWorker.exe") },
            commands[0]);

        // 参数作为单个独立 ArgumentList 元素传递，不会被 shell 解析
        Assert.Contains(commands, c =>
            c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppParameters", "--urls http://127.0.0.1:5050 --env Production & echo literal" }));

        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "DisplayName", "Demo Worker Service" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "Description", "ServiceKeeper managed demo worker" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppDirectory", workDir }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppStdout", Path.Combine(workDir, "logs", "stdout.log") }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppStderr", Path.Combine(workDir, "logs", "stderr.log") }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppStdoutCreationDisposition", "4" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppStderrCreationDisposition", "4" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppRotateFiles", "1" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppRotateOnline", "1" }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "Demo.Worker-01", "AppRotateBytes", "10485760" }));
    }

    [Fact]
    public void BuildInstallCommandArgLists_OmitsOptionalParamsAndPreservesAbsolutePaths()
    {
        var workDir = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "sk-abs-svc"));
        var absExe = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "bin", "worker.exe"));
        var absStdout = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "custom-logs", "out.log"));
        var absStderr = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "custom-logs", "err.log"));

        var entity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "AbsWorker",
            DisplayName = "Abs Worker",
            Description = null,
            WorkDirectory = workDir,
            ExecutablePath = absExe,
            Arguments = null,
            StdoutLogPath = absStdout,
            StderrLogPath = absStderr
        };

        var commands = NssmExecutor.BuildInstallCommandArgLists(entity);

        Assert.Equal(new[] { "install", "AbsWorker", absExe }, commands[0]);
        Assert.DoesNotContain(commands, c => c.Count >= 3 && c[2] == "AppParameters");
        Assert.DoesNotContain(commands, c => c.Count >= 3 && c[2] == "Description");
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "AbsWorker", "AppStdout", absStdout }));
        Assert.Contains(commands, c => c.SequenceEqual(new[] { "set", "AbsWorker", "AppStderr", absStderr }));
    }

    [Fact]
    public void BuildControlArgs_ValidatesAndBuildsDiscreteLists()
    {
        Assert.Equal(new[] { "start", "MySvc" }, NssmExecutor.BuildStartArgs("MySvc"));
        Assert.Equal(new[] { "stop", "MySvc" }, NssmExecutor.BuildStopArgs("MySvc"));
        Assert.Equal(new[] { "restart", "MySvc" }, NssmExecutor.BuildRestartArgs("MySvc"));
        Assert.Equal(new[] { "remove", "MySvc", "confirm" }, NssmExecutor.BuildRemoveArgs("MySvc"));
        Assert.Equal(new[] { "status", "MySvc" }, NssmExecutor.BuildStatusArgs("MySvc"));

        Assert.Throws<UserFriendlyException>(() => NssmExecutor.BuildRemoveArgs("bad;name"));
    }
}
