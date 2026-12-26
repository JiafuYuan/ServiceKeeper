using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace ServiceKeeper.Tests;

public class NssmPathProbingTests
{
    [Fact]
    public void ResolveNssmPath_FollowsConfiguredThenToolsThenAppNssmThenRepoFallbackThenSystemPath()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "sk-probe-root"));
        var baseDir = Path.Combine(root, "level1", "level2", "app");

        var configuredPath = Path.Combine(baseDir, "custom", "nssm.exe");
        var toolsPath = Path.Combine(baseDir, "tools", "nssm.exe");
        var appNssmPath = Path.Combine(baseDir, "nssm", "nssm.exe");
        var repoFallbackPath = Path.Combine(root, "nssm", "nssm.exe");
        var pathDir = Path.Combine(root, "sys-bin");
        var systemPathExe = Path.Combine(pathDir, "nssm.exe");

        var allFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            configuredPath,
            toolsPath,
            appNssmPath,
            repoFallbackPath,
            systemPathExe
        };

        // 1. 显式配置优先级最高（支持相对路径）
        var r1 = NssmExecutor.ResolveNssmPath(@"custom\nssm.exe", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("Configured", r1.Source);
        Assert.Equal(configuredPath, r1.ResolvedPath);

        // 2. <BaseDir>\tools\nssm.exe
        allFiles.Remove(configuredPath);
        var r2 = NssmExecutor.ResolveNssmPath(@"custom\nssm.exe", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("AppTools", r2.Source);
        Assert.Equal(toolsPath, r2.ResolvedPath);

        // 3. <BaseDir>\nssm\nssm.exe
        allFiles.Remove(toolsPath);
        var r3 = NssmExecutor.ResolveNssmPath("", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("AppNssm", r3.Source);
        Assert.Equal(appNssmPath, r3.ResolvedPath);

        // 4. 向上回退查找到仓库根目录 nssm\nssm.exe
        allFiles.Remove(appNssmPath);
        var r4 = NssmExecutor.ResolveNssmPath("", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("RepoFallback", r4.Source);
        Assert.Equal(repoFallbackPath, r4.ResolvedPath);

        // 5. 系统 PATH
        allFiles.Remove(repoFallbackPath);
        var r5 = NssmExecutor.ResolveNssmPath("", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("SystemPath", r5.Source);
        Assert.Equal(systemPathExe, r5.ResolvedPath);

        // 6. 均不存在返回 NotFound
        allFiles.Remove(systemPathExe);
        var r6 = NssmExecutor.ResolveNssmPath("", baseDir, pathDir, allFiles.Contains);
        Assert.Equal("NotFound", r6.Source);
        Assert.Null(r6.ResolvedPath);
    }

    [Fact]
    public async Task DetectNssmAsync_RealReadOnlyProbe_FindsBundledRepoNssm()
    {
        // 纯只读探测仓库自带的 nssm/nssm.exe，绝不安装或修改任何 Windows Service
        var executor = new NssmExecutor(
            Options.Create(new ServiceKeeperOptions()),
            NullLogger<NssmExecutor>.Instance);

        var result = await executor.DetectNssmAsync();

        Assert.True(result.IsAvailable, result.Message);
        Assert.False(string.IsNullOrWhiteSpace(result.ResolvedPath));
        Assert.True(File.Exists(result.ResolvedPath));
        Assert.EndsWith("nssm.exe", result.ResolvedPath!, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("2.24", result.Version ?? string.Empty);
    }
}
