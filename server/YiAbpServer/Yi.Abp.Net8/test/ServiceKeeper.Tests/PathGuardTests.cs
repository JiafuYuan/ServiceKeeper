using System.Diagnostics;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace ServiceKeeper.Tests;

public class PathGuardTests : IDisposable
{
    private readonly string _baseTempDir;
    private readonly string _workDir;
    private readonly string _siblingDir;
    private readonly string _outsideDir;
    private readonly List<string> _junctionsToCleanup = new();
    private readonly PathGuard _guard = new();

    public PathGuardTests()
    {
        _baseTempDir = Path.Combine(Path.GetTempPath(), $"sk-pathguard-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_baseTempDir, "Svc");
        _siblingDir = Path.Combine(_baseTempDir, "Svc2");
        _outsideDir = Path.Combine(_baseTempDir, "OutsideSecret");

        Directory.CreateDirectory(Path.Combine(_workDir, "config", "sub"));
        Directory.CreateDirectory(_siblingDir);
        Directory.CreateDirectory(_outsideDir);

        File.WriteAllText(Path.Combine(_workDir, "appsettings.json"), "{\"ok\":true}");
        File.WriteAllText(Path.Combine(_workDir, "config", "sub", "db.json"), "{\"db\":1}");
        File.WriteAllText(Path.Combine(_siblingDir, "secret.json"), "{\"sibling\":true}");
        File.WriteAllText(Path.Combine(_outsideDir, "secret.txt"), "top-secret");
    }

    public void Dispose()
    {
        foreach (var junction in _junctionsToCleanup)
        {
            try
            {
                if (Directory.Exists(junction))
                {
                    // 仅移除目录联接本身，绝不递归删除目标目录内容
                    Directory.Delete(junction, recursive: false);
                }
            }
            catch
            {
                // 忽略清理异常
            }
        }

        if (Directory.Exists(_baseTempDir))
        {
            try
            {
                Directory.Delete(_baseTempDir, recursive: true);
            }
            catch
            {
                // 忽略瞬时句柄释放延迟
            }
        }
    }

    [Fact]
    public void ResolveFilePath_ValidRelativePaths_NormalizesToForwardSlashes()
    {
        var rootFile = _guard.ResolveFilePath(_workDir, "appsettings.json");
        Assert.Equal("appsettings.json", rootFile.RelativePath);
        Assert.Equal(Path.Combine(_workDir, "appsettings.json"), rootFile.FullPath);

        var nested = _guard.ResolveFilePath(_workDir, @"config\sub/db.json");
        Assert.Equal("config/sub/db.json", nested.RelativePath);
        Assert.Equal(Path.Combine(_workDir, "config", "sub", "db.json"), nested.FullPath);
    }

    [Fact]
    public void ResolveDirectoryPath_EmptyReturnsRoot_AndSubDirectoryWorks()
    {
        var root = _guard.ResolveDirectoryPath(_workDir, "");
        Assert.Equal(string.Empty, root.RelativePath);
        Assert.Equal(_workDir, root.FullPath);

        var sub = _guard.ResolveDirectoryPath(_workDir, @"config\sub");
        Assert.Equal("config/sub", sub.RelativePath);
        Assert.Equal(Path.Combine(_workDir, "config", "sub"), sub.FullPath);
    }

    [Fact]
    public void ResolveFilePath_EmptyRelativePath_Throws()
    {
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, ""));
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, "   "));
    }

    [Theory]
    [InlineData("..")]
    [InlineData("../OutsideSecret/secret.txt")]
    [InlineData(@"..\OutsideSecret\secret.txt")]
    [InlineData(@"config\..\..\OutsideSecret\secret.txt")]
    [InlineData(@"config/sub/../../../Svc2/secret.json")]
    [InlineData(@"config\../..\Svc2/secret.json")]
    public void ResolveFilePath_TraversalSegments_Rejected(string maliciousRelativePath)
    {
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, maliciousRelativePath));
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveDirectoryPath(_workDir, maliciousRelativePath));
    }

    [Theory]
    [InlineData(@"C:\Windows\win.ini")]
    [InlineData(@"D:/secret/config.json")]
    [InlineData(@"\Windows\win.ini")]
    [InlineData(@"/etc/passwd")]
    [InlineData(@"\\localhost\c$\Windows\win.ini")]
    [InlineData(@"C:appsettings.json")]
    [InlineData(@"appsettings.json:stream")]
    public void ResolveFilePath_AbsoluteAndDriveRelativePaths_Rejected(string maliciousPath)
    {
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, maliciousPath));
    }

    [Theory]
    [InlineData("app\"settings.json")]
    [InlineData("config/bad\0name.json")]
    [InlineData("config/bad\nname.json")]
    [InlineData("config/bad\tname.json")]
    public void ResolveFilePath_ControlCharsAndQuotes_Rejected(string maliciousPath)
    {
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, maliciousPath));
    }

    [Fact]
    public void IsPathWithinRoot_PreventsSiblingPrefixBypass_AndHandlesDriveRoot()
    {
        Assert.True(_guard.IsPathWithinRoot(Path.Combine(_workDir, "appsettings.json"), _workDir));
        Assert.True(_guard.IsPathWithinRoot(_workDir, _workDir, allowEqual: true));
        Assert.False(_guard.IsPathWithinRoot(_workDir, _workDir, allowEqual: false));

        // 关键前缀绕过检查：D:\Apps\Svc2 绝不能匹配 D:\Apps\Svc
        Assert.False(_guard.IsPathWithinRoot(_siblingDir, _workDir));
        Assert.False(_guard.IsPathWithinRoot(Path.Combine(_siblingDir, "secret.json"), _workDir));
        Assert.False(_guard.IsPathWithinRoot(@"D:\Apps\Svc2\appsettings.json", @"D:\Apps\Svc"));
        Assert.True(_guard.IsPathWithinRoot(@"D:\Apps\Svc\appsettings.json", @"D:\Apps\Svc"));

        // 盘符根目录（本身已有尾随 \）
        Assert.True(_guard.IsPathWithinRoot(@"C:\appsettings.json", @"C:\"));
        Assert.True(_guard.IsPathWithinRoot(@"C:\logs\stdout.log", @"C:\"));
        Assert.False(_guard.IsPathWithinRoot(@"D:\appsettings.json", @"C:\"));
    }

    [Fact]
    public void ResolveFilePath_WindowsDirectoryJunctionEscapingRoot_Blocked()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var junctionPath = Path.Combine(_workDir, "escaped_link");
        CreateWindowsJunction(junctionPath, _outsideDir);
        _junctionsToCleanup.Add(junctionPath);

        // 通过目录联接访问外部目录本身及其内部文件，必须立即拦截
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveDirectoryPath(_workDir, "escaped_link"));
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveFilePath(_workDir, "escaped_link/secret.txt"));
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveFilePath(_workDir, @"escaped_link\new_write.json"));
    }

    [Fact]
    public void ResolveFilePath_WindowsDirectoryJunctionInsideRoot_Allowed()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var internalTarget = Path.Combine(_workDir, "config", "sub");
        var internalJunction = Path.Combine(_workDir, "internal_link");
        CreateWindowsJunction(internalJunction, internalTarget);
        _junctionsToCleanup.Add(internalJunction);

        var result = _guard.ResolveFilePath(_workDir, "internal_link/db.json");
        Assert.Equal("internal_link/db.json", result.RelativePath);
    }

    [Fact]
    public void ResolveAndGuardLogPath_BlocksTraversalAndExternalJunction()
    {
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveAndGuardLogPath(_workDir, @"..\..\OutsideSecret\secret.txt", "stdout.log"));

        if (OperatingSystem.IsWindows())
        {
            var logJunction = Path.Combine(_workDir, "logs");
            CreateWindowsJunction(logJunction, _outsideDir);
            _junctionsToCleanup.Add(logJunction);

            Assert.Throws<UserFriendlyException>(() =>
                _guard.ResolveAndGuardLogPath(_workDir, null, "stdout.log"));
        }
    }

    [Theory]
    [InlineData("CON")]
    [InlineData("PRN")]
    [InlineData("AUX.txt")]
    [InlineData("sub/PRN.json")]
    [InlineData("sub/COM1.json")]
    [InlineData("com1.log")]
    [InlineData("LPT9")]
    [InlineData("appsettings.json.")]
    [InlineData("sub /a.json")]
    [InlineData("appsettings.json ")]
    [InlineData("appsettings.json:stream")]
    public void ResolveFilePath_RejectsWindowsReservedDeviceNamesTrailingDotSpaceAndAds(string maliciousPath)
    {
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveFilePath(_workDir, maliciousPath));
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveDirectoryPath(_workDir, maliciousPath));
        Assert.Throws<UserFriendlyException>(() => _guard.ResolveAndGuardLogPath(_workDir, maliciousPath, "stdout.log"));
    }

    [Fact]
    public void ResolveAndGuardLogPath_BlocksArbitraryHostFilesWhenAllowedLogRootsEmpty()
    {
        // 默认 AllowedLogRoots 为空：严禁读取 WorkDirectory 之外的宿主机任意文件
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveAndGuardLogPath(_workDir, @"C:\Windows\win.ini", "stdout.log"));

        var externalAppSettings = Path.Combine(_outsideDir, "appsettings.json");
        File.WriteAllText(externalAppSettings, "{\"secret\":true}");
        Assert.Throws<UserFriendlyException>(() =>
            _guard.ResolveAndGuardLogPath(_workDir, externalAppSettings, "stdout.log"));
    }

    [Fact]
    public void ResolveAndGuardLogPath_AllowedLogRootsPermitsNormalFile_AndBlocksAdsAndExternalJunction()
    {
        var allowedRoot = Path.Combine(_baseTempDir, "AllowedLogs");
        Directory.CreateDirectory(Path.Combine(allowedRoot, "app1"));
        var validExternalLog = Path.Combine(allowedRoot, "app1", "service.log");
        File.WriteAllText(validExternalLog, "ok");

        var guardWithWhitelist = new PathGuard(Options.Create(new ServiceKeeperOptions
        {
            AllowedLogRoots = new List<string> { allowedRoot }
        }));

        // 1. 合法的白名单内普通日志文件正常放行
        var resolved = guardWithWhitelist.ResolveAndGuardLogPath(_workDir, validExternalLog, "stdout.log");
        Assert.Equal(validExternalLog, resolved);

        // 2. 盘符后含 ':' 的 NTFS ADS 备用数据流必须被拦截（即使在白名单目录内）
        Assert.Throws<UserFriendlyException>(() =>
            guardWithWhitelist.ResolveAndGuardLogPath(_workDir, $"{validExternalLog}:stream", "stdout.log"));
        Assert.Throws<UserFriendlyException>(() =>
            guardWithWhitelist.ResolveAndGuardLogPath(_workDir, @"C:\Logs\app.log:stream", "stdout.log", new[] { @"C:\Logs" }));

        // 3. 白名单内含保留设备名或段尾点空格也必须被拦截
        Assert.Throws<UserFriendlyException>(() =>
            guardWithWhitelist.ResolveAndGuardLogPath(_workDir, Path.Combine(allowedRoot, "app1", "CON.log"), "stdout.log"));
        Assert.Throws<UserFriendlyException>(() =>
            guardWithWhitelist.ResolveAndGuardLogPath(_workDir, Path.Combine(allowedRoot, "app1", "service.log."), "stdout.log"));

        // 4. 构造外部目录联接 ExtLinkLogs -> OutsideDir，即使父目录 allowedRoot 在白名单内也必须被逐级拦截
        if (OperatingSystem.IsWindows())
        {
            File.WriteAllText(Path.Combine(_outsideDir, "secret.ini"), "top-secret-ini");
            var extLinkLogs = Path.Combine(allowedRoot, "ExtLinkLogs");
            CreateWindowsJunction(extLinkLogs, _outsideDir);
            _junctionsToCleanup.Add(extLinkLogs);

            var escapedPath = Path.Combine(extLinkLogs, "secret.ini");
            Assert.Throws<UserFriendlyException>(() =>
                guardWithWhitelist.ResolveAndGuardLogPath(_workDir, escapedPath, "stdout.log"));
        }
    }

    private static void CreateWindowsJunction(string junctionPath, string targetDir)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        psi.ArgumentList.Add("/c");
        psi.ArgumentList.Add("mklink");
        psi.ArgumentList.Add("/J");
        psi.ArgumentList.Add(junctionPath);
        psi.ArgumentList.Add(targetDir);

        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("无法启动 cmd.exe 创建 Junction");
        var stdout = proc.StandardOutput.ReadToEnd();
        var stderr = proc.StandardError.ReadToEnd();
        proc.WaitForExit(5000);

        Assert.True(proc.ExitCode == 0, $"mklink /J 创建失败: {stdout} {stderr}");
    }
}
