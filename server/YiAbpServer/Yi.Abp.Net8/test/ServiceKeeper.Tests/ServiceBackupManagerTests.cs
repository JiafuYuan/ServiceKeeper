using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace ServiceKeeper.Tests;

public class ServiceBackupManagerTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _workDir;
    private readonly string _backupsRoot;
    private readonly string _externalDir;
    private readonly List<string> _createdJunctions = new();
    private readonly PathGuard _pathGuard;
    private readonly ServiceKeeperOptions _options;

    public ServiceBackupManagerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-backup-test-{Guid.NewGuid():N}");
        _workDir = Path.Combine(_tempDir, "work");
        _backupsRoot = Path.Combine(_tempDir, "backups");
        _externalDir = Path.Combine(_tempDir, "external-secret");

        Directory.CreateDirectory(_workDir);
        Directory.CreateDirectory(_backupsRoot);
        Directory.CreateDirectory(_externalDir);

        _pathGuard = new PathGuard();
        _options = new ServiceKeeperOptions
        {
            BackupsRootDir = _backupsRoot,
            PackagesRootDir = Path.Combine(_tempDir, "packages")
        };
    }

    public void Dispose()
    {
        // 先安全删除 NTFS Junction（recursive: false），防止误删外部目标
        foreach (var junction in _createdJunctions)
        {
            try
            {
                if (Directory.Exists(junction))
                {
                    Directory.Delete(junction, recursive: false);
                }
            }
            catch
            {
            }
        }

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

    private ManagedServiceEntity BuildService(string name = "BackupSvc", string? version = "v1.0.0")
        => new(Guid.NewGuid())
        {
            ServiceName = name,
            DisplayName = $"{name} Display",
            WorkDirectory = _workDir,
            ExecutablePath = "App.exe",
            CurrentVersion = version
        };

    [Fact]
    public async Task CreateBackupAsync_PacksWorkDirectoryAndWritesManifest()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "exe-v1");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"v\":1}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "leftover.sktmp"), "ignore-me");
        Directory.CreateDirectory(Path.Combine(_workDir, "logs"));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "logs", "stdout.log"), "running");

        var fixedTime = new DateTime(2026, 12, 28, 14, 30, 45);
        var manager = new ServiceBackupManager(
            _pathGuard,
            _options,
            NullLogger<ServiceBackupManager>.Instance,
            clock: () => fixedTime);

        var backup = await manager.CreateBackupAsync(BuildService());

        Assert.Equal("2026-12-28_143045", backup.BackupId);
        Assert.Equal("backups/BackupSvc/2026-12-28_143045/", backup.RelativePath);
        Assert.Equal(3, backup.FileCount);
        Assert.True(backup.HasValidArchive);
        Assert.True(File.Exists(backup.ArchiveFullPath));

        var manifestPath = Path.Combine(backup.FullDirectoryPath, "manifest.json");
        Assert.True(File.Exists(manifestPath));
        var manifest = JsonSerializer.Deserialize<ServiceBackupManifest>(await File.ReadAllTextAsync(manifestPath));
        Assert.NotNull(manifest);
        Assert.Equal("2026-12-28_143045", manifest!.BackupId);
        Assert.Equal("v1.0.0", manifest.Version);
        Assert.Equal(backup.ArchiveSha256, manifest.ArchiveSha256);

        using var archive = ZipFile.OpenRead(backup.ArchiveFullPath);
        var entryNames = archive.Entries.Select(e => e.FullName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.Contains("App.exe", entryNames);
        Assert.Contains("appsettings.json", entryNames);
        Assert.Contains("logs/stdout.log", entryNames);
        Assert.DoesNotContain("leftover.sktmp", entryNames);
    }

    [Fact]
    public async Task CreateBackupAsync_SameSecondCallsDoNotOverwrite()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var sameSecond = new DateTime(2026, 12, 28, 15, 0, 0, 123);
        var manager = new ServiceBackupManager(
            _pathGuard,
            _options,
            NullLogger<ServiceBackupManager>.Instance,
            clock: () => sameSecond);

        var first = await manager.CreateBackupAsync(BuildService(version: "v1"));
        var second = await manager.CreateBackupAsync(BuildService(version: "v2"));
        var third = await manager.CreateBackupAsync(BuildService(version: "v3"));

        Assert.Equal("2026-12-28_150000", first.BackupId);
        Assert.Equal("2026-12-28_150000_123", second.BackupId);
        Assert.Equal("2026-12-28_150000_124", third.BackupId);
        Assert.True(File.Exists(first.ArchiveFullPath));
        Assert.True(File.Exists(second.ArchiveFullPath));
        Assert.True(File.Exists(third.ArchiveFullPath));
    }

    [Fact]
    public async Task CreateBackupAsync_SkipsNtfsJunctionPointingOutsideWorkDirectory()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "safe-app");
        await File.WriteAllTextAsync(Path.Combine(_externalDir, "secret.key"), "DO-NOT-PACK");

        var junctionPath = Path.Combine(_workDir, "linked-outside");
        var psi = new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{junctionPath}\" \"{_externalDir}\"")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using (var proc = Process.Start(psi)!)
        {
            await proc.WaitForExitAsync();
            Assert.Equal(0, proc.ExitCode);
        }

        _createdJunctions.Add(junctionPath);
        Assert.True((File.GetAttributes(junctionPath) & FileAttributes.ReparsePoint) != 0);

        var manager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        var backup = await manager.CreateBackupAsync(BuildService());

        using var archive = ZipFile.OpenRead(backup.ArchiveFullPath);
        var entryNames = archive.Entries.Select(e => e.FullName).ToList();
        Assert.Contains("App.exe", entryNames);
        Assert.DoesNotContain(entryNames, n => n.Contains("secret.key", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(entryNames, n => n.Contains("linked-outside", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("../other")]
    [InlineData(@"..\other")]
    [InlineData("2026-12-28_120000/../evil")]
    [InlineData("latest")]
    [InlineData("")]
    public void ResolveBackupDir_RejectsPathTraversalAndInvalidBackupId(string invalidBackupId)
    {
        var manager = new ServiceBackupManager(_pathGuard, _options, NullLogger<ServiceBackupManager>.Instance);
        Assert.Throws<UserFriendlyException>(() => manager.ResolveBackupDir("BackupSvc", invalidBackupId));
    }

    [Fact]
    public async Task ListBackupsAsync_ReturnsDescendingOrder_AndVerifyDetectsTamperedArchive()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "App.exe"), "v1");
        var clockValue = new DateTime(2026, 12, 28, 10, 0, 0);
        var manager = new ServiceBackupManager(
            _pathGuard,
            _options,
            NullLogger<ServiceBackupManager>.Instance,
            clock: () => clockValue);

        var b1 = await manager.CreateBackupAsync(BuildService(version: "v1.0"));
        clockValue = new DateTime(2026, 12, 28, 11, 0, 0);
        var b2 = await manager.CreateBackupAsync(BuildService(version: "v2.0"));
        clockValue = new DateTime(2026, 12, 28, 12, 0, 0);
        var b3 = await manager.CreateBackupAsync(BuildService(version: "v3.0"));

        var list = await manager.ListBackupsAsync("BackupSvc");
        Assert.Equal(3, list.Count);
        Assert.Equal(new[] { b3.BackupId, b2.BackupId, b1.BackupId }, list.Select(x => x.BackupId).ToArray());
        Assert.Equal("v3.0", list[0].Version);

        // 校验正常备份通过
        var verified = await manager.VerifyAndGetBackupArchiveAsync("BackupSvc", b1.BackupId);
        Assert.Equal(b1.ArchiveSha256, verified.ArchiveSha256);

        // 篡改 backup.zip 后触发 SHA256 拦截
        await File.AppendAllTextAsync(b1.ArchiveFullPath, "tampered");
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            manager.VerifyAndGetBackupArchiveAsync("BackupSvc", b1.BackupId));
        Assert.Contains("SHA256", ex.Message);
    }
}
