using System.Diagnostics;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class StartupProgramDetectorTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly StartupProgramDetector _detector = new();

    public StartupProgramDetectorTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"sk-detector-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempRoot);
    }

    public void Dispose()
    {
        FileSystemCleanupHelper.SafeDeleteDirectory(_tempRoot);
    }

    [Fact]
    public void DetectInDirectory_PrefersDotNetAppHost_ThenDotNetDll_ThenNativeExe_AndExcludesNoise()
    {
        var appDir = Path.Combine(_tempRoot, "mixed");
        Directory.CreateDirectory(appDir);
        Directory.CreateDirectory(Path.Combine(appDir, "sub"));

        // 1. .NET AppHost
        File.WriteAllText(Path.Combine(appDir, "OrderApi.exe"), "apphost");
        File.WriteAllText(Path.Combine(appDir, "OrderApi.dll"), "dll");
        File.WriteAllText(Path.Combine(appDir, "OrderApi.runtimeconfig.json"), "{}");

        // 2. .NET Framework-Dependent DLL (no matching exe)
        File.WriteAllText(Path.Combine(appDir, "sub", "Worker Host.dll"), "dll");
        File.WriteAllText(Path.Combine(appDir, "sub", "Worker Host.runtimeconfig.json"), "{}");

        // 3. Native EXE
        File.WriteAllText(Path.Combine(appDir, "LegacyTool.exe"), "exe");

        // 4. Noise executables (must be excluded)
        File.WriteAllText(Path.Combine(appDir, "createdump.exe"), "noise");
        File.WriteAllText(Path.Combine(appDir, "nssm.exe"), "noise");
        File.WriteAllText(Path.Combine(appDir, "uninstall.exe"), "noise");
        File.WriteAllText(Path.Combine(appDir, "UninstallHelper.exe"), "noise");
        File.WriteAllText(Path.Combine(appDir, "unins000.exe"), "noise");

        var result = _detector.DetectInDirectory(appDir);

        Assert.True(result.DirectoryExists);
        Assert.False(result.IsTruncated);
        Assert.Equal(3, result.Candidates.Count);

        // First: DotNetAppHost (Recommended)
        Assert.Equal(StartupProgramDetector.KindDotNetAppHost, result.Candidates[0].Kind);
        Assert.Equal("OrderApi.exe", result.Candidates[0].ExecutablePath);
        Assert.Equal(string.Empty, result.Candidates[0].Arguments);
        Assert.True(result.Candidates[0].IsRecommended);

        // Second: DotNetDll (with space quoted)
        Assert.Equal(StartupProgramDetector.KindDotNetDll, result.Candidates[1].Kind);
        Assert.Equal("dotnet.exe", result.Candidates[1].ExecutablePath);
        Assert.Equal("\"sub/Worker Host.dll\"", result.Candidates[1].Arguments);
        Assert.False(result.Candidates[1].IsRecommended);

        // Third: NativeExe
        Assert.Equal(StartupProgramDetector.KindNativeExe, result.Candidates[2].Kind);
        Assert.Equal("LegacyTool.exe", result.Candidates[2].ExecutablePath);
        Assert.Equal(string.Empty, result.Candidates[2].Arguments);
        Assert.False(result.Candidates[2].IsRecommended);
    }

    [Fact]
    public void DetectInDirectory_WhenMissing_ReturnsDirectoryExistsFalse()
    {
        var missingDir = Path.Combine(_tempRoot, "does-not-exist");
        var result = _detector.DetectInDirectory(missingDir);

        Assert.False(result.DirectoryExists);
        Assert.Empty(result.Candidates);
    }

    [Theory]
    [InlineData(@"relative\path")]
    [InlineData(@"\\?\C:\Services\App")]
    [InlineData(@"\\.\C:\Services\App")]
    [InlineData("C:\\Services\\Bad\"Quote")]
    [InlineData("C:\\Services\\Bad\nCtrl")]
    public void DetectInDirectory_RejectsInvalidOrUnsafeWorkDirectory(string invalidPath)
    {
        Assert.Throws<UserFriendlyException>(() => _detector.DetectInDirectory(invalidPath));
    }

    [Fact]
    public void DetectInDirectory_SkipsNtfsJunctions_AndBlocksReparsePointRoot()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var externalDir = Path.Combine(_tempRoot, "external");
        var workDir = Path.Combine(_tempRoot, "work");
        Directory.CreateDirectory(externalDir);
        Directory.CreateDirectory(workDir);

        File.WriteAllText(Path.Combine(externalDir, "SecretExternal.exe"), "external");
        File.WriteAllText(Path.Combine(workDir, "LocalApp.exe"), "local");

        var childJunction = Path.Combine(workDir, "linked");
        var rootJunction = Path.Combine(_tempRoot, "root-junction");
        CreateJunction(childJunction, externalDir);
        CreateJunction(rootJunction, workDir);

        // Child junction must be skipped (SecretExternal.exe must NOT appear)
        var result = _detector.DetectInDirectory(workDir);
        Assert.True(result.DirectoryExists);
        var only = Assert.Single(result.Candidates);
        Assert.Equal("LocalApp.exe", only.ExecutablePath);

        // Target directory itself being a ReparsePoint must be blocked
        Assert.Throws<UserFriendlyException>(() => _detector.DetectInDirectory(rootJunction));
    }

    [Fact]
    public void DetectInDirectory_BlocksNtfsJunctionOnAncestorDirectory()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var realTarget = Path.Combine(_tempRoot, "real-target");
        var realSub = Path.Combine(realTarget, "sub");
        Directory.CreateDirectory(realSub);
        File.WriteAllText(Path.Combine(realSub, "SecretHost.exe"), "secret");

        var juncParent = Path.Combine(_tempRoot, "junc-parent");
        CreateJunction(juncParent, realTarget);

        try
        {
            var viaJunctionSub = Path.Combine(juncParent, "sub");
            var ex = Assert.Throws<UserFriendlyException>(() => _detector.DetectInDirectory(viaJunctionSub));
            Assert.Contains("符号链接或目录联接", ex.Message);
        }
        finally
        {
            if (Directory.Exists(juncParent))
            {
                Directory.Delete(juncParent, recursive: false);
            }
        }
    }

    [Fact]
    public void DetectInDirectory_RespectsMaxDepth2_AndMaxFileLimit2000()
    {
        var depthDir = Path.Combine(_tempRoot, "depth");
        var level2 = Path.Combine(depthDir, "l1", "l2");
        var level3 = Path.Combine(level2, "l3");
        Directory.CreateDirectory(level3);

        File.WriteAllText(Path.Combine(level2, "Level2.exe"), "ok");
        File.WriteAllText(Path.Combine(level3, "Level3TooDeep.exe"), "too-deep");

        var depthResult = _detector.DetectInDirectory(depthDir);
        var only = Assert.Single(depthResult.Candidates);
        Assert.Equal("l1/l2/Level2.exe", only.ExecutablePath);

        // Max file limit 2000
        var hugeDir = Path.Combine(_tempRoot, "huge");
        Directory.CreateDirectory(hugeDir);
        for (var i = 0; i < 2050; i++)
        {
            File.WriteAllText(Path.Combine(hugeDir, $"f_{i:D4}.txt"), "x");
        }

        var hugeResult = _detector.DetectInDirectory(hugeDir);
        Assert.True(hugeResult.IsTruncated);
        Assert.Equal(StartupProgramDetector.MaxScannedFiles, hugeResult.ScannedFileCount);
    }

    [Fact]
    public void DetectInEntries_AnalyzesZipEntriesBeforeAndAfterStrippingTopLevel()
    {
        var rawEntries = new[]
        {
            "publish/MyService.exe",
            "publish/MyService.dll",
            "publish/MyService.runtimeconfig.json",
            "publish/nssm.exe",
            "publish/tools/Helper.exe"
        };

        var beforeStrip = _detector.DetectInEntries(rawEntries);
        Assert.Equal(2, beforeStrip.Count);
        Assert.Equal("publish/MyService.exe", beforeStrip[0].ExecutablePath);
        Assert.True(beforeStrip[0].IsRecommended);
        Assert.Equal("publish/tools/Helper.exe", beforeStrip[1].ExecutablePath);

        var strippedEntries = rawEntries.Select(p => p[(p.IndexOf('/') + 1)..]);
        var afterStrip = _detector.DetectInEntries(strippedEntries);
        Assert.Equal(2, afterStrip.Count);
        Assert.Equal("MyService.exe", afterStrip[0].ExecutablePath);
        Assert.True(afterStrip[0].IsRecommended);
        Assert.Equal("tools/Helper.exe", afterStrip[1].ExecutablePath);
    }

    private static void CreateJunction(string linkPath, string targetPath)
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
        psi.ArgumentList.Add(linkPath);
        psi.ArgumentList.Add(targetPath);

        using var proc = Process.Start(psi)!;
        proc.WaitForExit(5000);
        Assert.Equal(0, proc.ExitCode);
    }
}
