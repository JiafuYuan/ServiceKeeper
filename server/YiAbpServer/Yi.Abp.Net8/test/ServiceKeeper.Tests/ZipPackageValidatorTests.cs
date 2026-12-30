using System.IO.Compression;
using System.Text;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

namespace ServiceKeeper.Tests;

public class ZipPackageValidatorTests : IDisposable
{
    private readonly string _tempDir;
    private readonly PathGuard _pathGuard;

    public ZipPackageValidatorTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-zip-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _pathGuard = new PathGuard();
    }

    public void Dispose()
    {
        FileSystemCleanupHelper.SafeDeleteDirectory(_tempDir);
    }

    private string CreateZip(string fileName, Action<ZipArchive> populate)
    {
        var zipPath = Path.Combine(_tempDir, fileName);
        using var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var archive = new ZipArchive(fs, ZipArchiveMode.Create);
        populate(archive);
        return zipPath;
    }

    private static void AddTextEntry(ZipArchive archive, string entryName, string content, int externalAttributes = 0)
    {
        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
        if (externalAttributes != 0)
        {
            entry.ExternalAttributes = externalAttributes;
        }

        using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
        writer.Write(content);
    }

    [Fact]
    public async Task ValidateAndExtract_ValidZip_ComputesSha256_AndStripsSingleTopLevelDir()
    {
        var zipPath = CreateZip("release-v2.zip", archive =>
        {
            archive.CreateEntry("MyApp-v2/");
            AddTextEntry(archive, "MyApp-v2/App.dll", "binary-v2");
            AddTextEntry(archive, "MyApp-v2/appsettings.json", "{\"env\":\"new\"}");
            AddTextEntry(archive, "MyApp-v2/sub/helper.dll", "helper-v2");
        });

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());

        // 预检：识别单层顶层目录并建议剥离
        var preflight = await validator.ValidateAsync(zipPath, stripTopLevelDirectory: false);
        Assert.Equal("release-v2.zip", preflight.FileName);
        Assert.Equal(64, preflight.Sha256.Length);
        Assert.Equal(4, preflight.EntryCount);
        Assert.Equal(3, preflight.FileEntryCount);
        Assert.True(preflight.SuggestedStripTopLevel);
        Assert.False(preflight.StripTopLevelApplied);
        Assert.Single(preflight.TopLevelEntries);
        Assert.Equal("MyApp-v2", preflight.TopLevelEntries[0]);

        // 解压并启用剥离顶层目录
        var stagingDir = Path.Combine(_tempDir, "staging-strip");
        var extractResult = await validator.ValidateAndExtractAsync(zipPath, stagingDir, stripTopLevelDirectory: true);

        Assert.True(extractResult.StripTopLevelApplied);
        Assert.True(File.Exists(Path.Combine(stagingDir, "App.dll")));
        Assert.True(File.Exists(Path.Combine(stagingDir, "appsettings.json")));
        Assert.True(File.Exists(Path.Combine(stagingDir, "sub", "helper.dll")));
        Assert.False(Directory.Exists(Path.Combine(stagingDir, "MyApp-v2")));
        Assert.Equal(preflight.Sha256, extractResult.Sha256);
    }

    [Theory]
    [InlineData("../evil.dll")]
    [InlineData("sub/../../evil.dll")]
    [InlineData(@"C:\evil.dll")]
    [InlineData("CON.txt")]
    [InlineData("sub/NUL")]
    [InlineData("a.dll.")]
    [InlineData("a.dll ")]
    [InlineData("a.dll:stream")]
    [InlineData("/etc/passwd")]
    public async Task Validate_RejectsZipSlipAndWindowsPathAttacks(string maliciousEntryName)
    {
        var zipPath = CreateZip($"malicious-{Guid.NewGuid():N}.zip", archive =>
        {
            AddTextEntry(archive, maliciousEntryName, "evil");
        });

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        var stagingDir = Path.Combine(_tempDir, $"staging-{Guid.NewGuid():N}");

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            validator.ValidateAsync(zipPath));

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            validator.ValidateAndExtractAsync(zipPath, stagingDir));

        // 失败后 staging 目录必须被彻底清理
        Assert.False(Directory.Exists(stagingDir));
    }

    [Fact]
    public async Task Validate_RejectsUnixSymlinkEntry()
    {
        // Unix symlink mode: 0120777 => 0xA1FF << 16
        const int unixSymlinkAttr = 0xA1FF << 16;
        var zipPath = CreateZip("symlink.zip", archive =>
        {
            AddTextEntry(archive, "link.txt", "/etc/hosts", unixSymlinkAttr);
        });

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(zipPath));
        Assert.Contains("符号链接", ex.Message);
    }

    [Fact]
    public async Task Validate_RejectsCaseInsensitiveDuplicateEntriesAndFileDirCollision()
    {
        var dupZip = CreateZip("dup-case.zip", archive =>
        {
            AddTextEntry(archive, "App.dll", "a");
            AddTextEntry(archive, "app.dll", "b");
        });

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(dupZip));

        var collisionZip = CreateZip("file-dir-collision.zip", archive =>
        {
            AddTextEntry(archive, "config", "as-file");
            AddTextEntry(archive, "Config/app.json", "{}");
        });

        await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(collisionZip));
    }

    [Fact]
    public async Task Validate_RejectsEntryCountExceeded_ZipBomb()
    {
        var zipPath = CreateZip("many-entries.zip", archive =>
        {
            for (var i = 0; i < 12; i++)
            {
                AddTextEntry(archive, $"f{i}.txt", "x");
            }
        });

        var options = new ServiceKeeperOptions
        {
            MaxZipEntryCount = 10
        };
        var validator = new ZipPackageValidator(_pathGuard, options);
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(zipPath));
        Assert.Contains("条目数", ex.Message);
    }

    [Fact]
    public async Task ValidateAndExtract_RejectsActualExtractedSizeExceeded_HighCompressionZipBomb()
    {
        // 生成高压缩比 2.5 MB 全 0 数据（压缩后仅数 KB），验证 MaxExtractedSizeMb = 1 拦截并清理 staging
        var zipPath = Path.Combine(_tempDir, "bomb.zip");
        using (var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (var archive = new ZipArchive(fs, ZipArchiveMode.Create))
        {
            var entry = archive.CreateEntry("zeros.bin", CompressionLevel.SmallestSize);
            using var entryStream = entry.Open();
            var chunk = new byte[64 * 1024];
            for (var i = 0; i < 40; i++) // 40 * 64 KB = 2.5 MB
            {
                entryStream.Write(chunk, 0, chunk.Length);
            }
        }

        // 确认压缩包本身远小于 1 MB，属于典型高压缩比 ZipBomb
        Assert.True(new FileInfo(zipPath).Length < 50 * 1024);

        var options = new ServiceKeeperOptions
        {
            MaxPackageSizeMb = 10,
            MaxExtractedSizeMb = 1
        };
        var validator = new ZipPackageValidator(_pathGuard, options);
        var stagingDir = Path.Combine(_tempDir, "staging-bomb");

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            validator.ValidateAndExtractAsync(zipPath, stagingDir));
        Assert.Contains("ZipBomb", ex.Message);
        Assert.False(Directory.Exists(stagingDir));
    }

    [Fact]
    public async Task Validate_RejectsCorruptZipAndNonZipExtension()
    {
        var corruptPath = Path.Combine(_tempDir, "corrupt.zip");
        await File.WriteAllTextAsync(corruptPath, "this-is-not-a-valid-zip-file");

        var txtPath = Path.Combine(_tempDir, "package.txt");
        await File.WriteAllTextAsync(txtPath, "plain text");

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());

        await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(corruptPath));
        await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(txtPath));
    }

    [Theory]
    [InlineData(0x0400)] // FileAttributes.ReparsePoint
    [InlineData(0x0410)] // FileAttributes.Directory | FileAttributes.ReparsePoint
    public async Task Validate_RejectsWindowsReparsePointEntry(int reparseExternalAttributes)
    {
        var zipPath = CreateZip($"win-reparse-{reparseExternalAttributes:X}.zip", archive =>
        {
            AddTextEntry(archive, "link-win.dll", "target", reparseExternalAttributes);
        });

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() => validator.ValidateAsync(zipPath));
        Assert.Contains("重解析点", ex.Message);
    }

    [Fact]
    public void WouldExceedExtractedLimit_PreventsInt64Overflow()
    {
        const long max = 2L * 1024 * 1024 * 1024; // 2 GB

        // 正常边界
        Assert.False(ZipPackageValidator.WouldExceedExtractedLimit(0, max, max));
        Assert.True(ZipPackageValidator.WouldExceedExtractedLimit(1, max, max));

        // 若直接做 currentBytes + entryLength 会发生 Int64 有符号溢出回绕为负数，溢出安全实现必须返回 true
        Assert.True(ZipPackageValidator.WouldExceedExtractedLimit(long.MaxValue - 10, 100, long.MaxValue));
        Assert.True(ZipPackageValidator.WouldExceedExtractedLimit(100, long.MaxValue, max));
        Assert.True(ZipPackageValidator.WouldExceedExtractedLimit(0, -1, max));
    }

    [Fact]
    public async Task ValidateAndExtract_CleansUpReadOnlyStagingDirectoryOnFailure()
    {
        var corruptPath = Path.Combine(_tempDir, "bad-for-ro-staging.zip");
        await File.WriteAllTextAsync(corruptPath, "corrupt-bytes");

        var stagingDir = Path.Combine(_tempDir, "staging-with-ro");
        var roSubDir = Path.Combine(stagingDir, "ro-sub");
        Directory.CreateDirectory(roSubDir);
        var roFile = Path.Combine(roSubDir, "ro.txt");
        await File.WriteAllTextAsync(roFile, "readonly");
        File.SetAttributes(roFile, File.GetAttributes(roFile) | FileAttributes.ReadOnly);
        File.SetAttributes(roSubDir, File.GetAttributes(roSubDir) | FileAttributes.ReadOnly);

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            validator.ValidateAndExtractAsync(corruptPath, stagingDir));

        Assert.False(Directory.Exists(stagingDir));
    }

    [Fact]
    public async Task ValidateAndExtract_SupportsGbkChineseFilenamesWithoutFalseCollision()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936);

        var zipPath = Path.Combine(_tempDir, "gbk-chinese.zip");
        using (var fs = File.Create(zipPath))
        using (var archive = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: false, entryNameEncoding: gbk))
        {
            AddTextEntry(archive, "wwwroot/Template/租户分配终端.xlsx", "assign-content");
            AddTextEntry(archive, "wwwroot/Template/租户回收终端.xlsx", "reclaim-content");
        }

        var validator = new ZipPackageValidator(_pathGuard, new ServiceKeeperOptions());
        var stagingDir = Path.Combine(_tempDir, "staging-gbk");

        var extractResult = await validator.ValidateAndExtractAsync(zipPath, stagingDir);

        Assert.Equal(2, extractResult.FileEntryCount);
        Assert.Contains("wwwroot/Template/租户分配终端.xlsx", extractResult.ExtractedFileRelativePaths);
        Assert.Contains("wwwroot/Template/租户回收终端.xlsx", extractResult.ExtractedFileRelativePaths);
        Assert.Equal("assign-content", await File.ReadAllTextAsync(Path.Combine(stagingDir, "wwwroot", "Template", "租户分配终端.xlsx")));
        Assert.Equal("reclaim-content", await File.ReadAllTextAsync(Path.Combine(stagingDir, "wwwroot", "Template", "租户回收终端.xlsx")));
    }
}
