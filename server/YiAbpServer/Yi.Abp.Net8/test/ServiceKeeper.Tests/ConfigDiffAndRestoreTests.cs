using System.Text;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class ConfigDiffAndRestoreTests : IDisposable
{
    private readonly string _workDir;
    private readonly ServiceConfigManager _manager;

    public ConfigDiffAndRestoreTests()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _workDir = Path.Combine(Path.GetTempPath(), $"sk-diff-restore-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(_workDir, "sub"));
        _manager = new ServiceConfigManager(new PathGuard(), new PreservePatternMatcher());
    }

    public void Dispose()
    {
        FileSystemCleanupHelper.SafeDeleteDirectory(_workDir);
    }

    [Fact]
    public async Task DiffFilesAsync_ComputesAccurateAddedRemovedAndLineNumbers()
    {
        var leftContent = "line1\nline2\nline3\nline4";
        var rightContent = "line1\nline2-mod\nline3\nline4\nline5";
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), leftContent, new UTF8Encoding(false));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json.new"), rightContent, new UTF8Encoding(false));

        var diff = await _manager.DiffFilesAsync(_workDir, "appsettings.json", "appsettings.json.new");

        Assert.False(diff.IsFallbackDiff);
        Assert.Equal("appsettings.json", diff.LeftRelativePath);
        Assert.Equal("appsettings.json.new", diff.RightRelativePath);
        Assert.Equal(2, diff.AddedLineCount);
        Assert.Equal(1, diff.RemovedLineCount);

        var removed = Assert.Single(diff.Lines, l => l.Type == ConfigDiffLine.TypeRemoved);
        Assert.Equal(2, removed.LeftLineNumber);
        Assert.Null(removed.RightLineNumber);
        Assert.Equal("line2", removed.Text);

        var added = diff.Lines.Where(l => l.Type == ConfigDiffLine.TypeAdded).ToList();
        Assert.Equal(2, added.Count);
        Assert.Contains(added, l => l.RightLineNumber == 2 && l.Text == "line2-mod" && l.LeftLineNumber == null);
        Assert.Contains(added, l => l.RightLineNumber == 5 && l.Text == "line5" && l.LeftLineNumber == null);
    }

    [Fact]
    public async Task DiffFilesAsync_FallsBackToLinearDiff_WhenProductExceedsTwoMillion()
    {
        // 1500 * 1500 = 2,250,000 > 2,000,000
        var leftLines = Enumerable.Range(1, 1500).Select(i => $"row-{i}").ToArray();
        var rightLines = Enumerable.Range(1, 1500).Select(i => i == 500 ? "row-500-changed" : $"row-{i}").ToArray();

        await File.WriteAllTextAsync(Path.Combine(_workDir, "big_a.txt"), string.Join('\n', leftLines));
        await File.WriteAllTextAsync(Path.Combine(_workDir, "big_b.txt"), string.Join('\n', rightLines));

        var diff = await _manager.DiffFilesAsync(_workDir, "big_a.txt", "big_b.txt");

        Assert.True(diff.IsFallbackDiff);
        Assert.Equal(1, diff.AddedLineCount);
        Assert.Equal(1, diff.RemovedLineCount);
        Assert.Equal(1501, diff.Lines.Count);
    }

    [Fact]
    public async Task RestoreBackupAsync_BacksUpCurrentLiveFileFirst_AndRestoresAtomically()
    {
        var livePath = Path.Combine(_workDir, "appsettings.json");
        var v1 = "{\n  \"Port\": 5000\n}";
        var v2 = "{\n  \"Port\": 6000\n}";
        await File.WriteAllTextAsync(livePath, v1, new UTF8Encoding(false));

        // 先保存生成 v1 的合法 .bak 备份
        var saved = await _manager.SaveFileAsync(_workDir, "appsettings.json", v2);
        Assert.NotNull(saved.BackupRelativePath);
        Assert.Equal(v2, await File.ReadAllTextAsync(livePath));

        // 一键还原至 v1 备份
        var restored = await _manager.RestoreBackupAsync(_workDir, "appsettings.json", saved.BackupRelativePath!);

        Assert.Equal("appsettings.json", restored.TargetRelativePath);
        Assert.Equal(saved.BackupRelativePath, restored.RestoredFromBackup);
        Assert.False(string.IsNullOrWhiteSpace(restored.NewBackupRelativePath));
        Assert.NotEqual(saved.BackupRelativePath, restored.NewBackupRelativePath);

        // 现网内容已恢复为 v1
        Assert.Equal(v1, await File.ReadAllTextAsync(livePath));

        // 还原前自动生成的新 .bak 保存了 v2 现网内容
        var newBakFull = Path.Combine(_workDir, restored.NewBackupRelativePath!.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(newBakFull));
        Assert.Equal(v2, await File.ReadAllTextAsync(newBakFull));
        Assert.Empty(Directory.GetFiles(_workDir, "*.sktmp"));
    }

    [Fact]
    public async Task RestoreBackupAsync_RejectsCrossDirectoryNonBakAndUnrelatedBackupFiles()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"v\":1}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "other.json"), "{\"v\":9}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "other.json.20260101_120000.bak"), "{\"v\":9}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json.evil.bak"), "{\"v\":9}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "sub", "appsettings.json.20260101_120000.bak"), "{\"v\":9}");

        // 跨目录同名格式 .bak 拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "appsettings.json", "sub/appsettings.json.20260101_120000.bak"));

        // 非 .bak 普通文件冒充备份拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "appsettings.json", "other.json"));

        // 其他文件的 .bak 拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "appsettings.json", "other.json.20260101_120000.bak"));

        // 非合法时间戳命名 .bak 拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "appsettings.json", "appsettings.json.evil.bak"));

        // 目标自身为 .bak 拒绝
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "other.json.20260101_120000.bak", "other.json.20260101_120000.bak"));

        // 现网文件毫发无损
        Assert.Equal("{\"v\":1}", await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
    }

    [Fact]
    public async Task RestoreBackupAsync_RejectsInvalidJsonBackup_WithoutModifyingLiveFileOrCreatingBackup()
    {
        var livePath = Path.Combine(_workDir, "appsettings.json");
        await File.WriteAllTextAsync(livePath, "{\"valid\":true}");
        var brokenBakName = "appsettings.json.20260101_120000.bak";
        await File.WriteAllTextAsync(Path.Combine(_workDir, brokenBakName), "{ broken json ");

        var bakCountBefore = Directory.GetFiles(_workDir, "appsettings.json.*.bak").Length;

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.RestoreBackupAsync(_workDir, "appsettings.json", brokenBakName));

        Assert.Contains("JSON", ex.Message);
        Assert.Equal("{\"valid\":true}", await File.ReadAllTextAsync(livePath));
        Assert.Equal(bakCountBefore, Directory.GetFiles(_workDir, "appsettings.json.*.bak").Length);
    }

    [Fact]
    public async Task ReadFileAsync_FindRelatedBackups_ReturnsOnlyValidTimestampedBackups()
    {
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json"), "{\"v\":1}");

        // 合法时间戳格式 .bak
        var valid1 = "appsettings.json.20260101_120000.bak";
        var valid2 = "appsettings.json.20260101_120001_500.bak";
        var valid3 = "appsettings.json.20260101_120001_500_2.bak";
        await File.WriteAllTextAsync(Path.Combine(_workDir, valid1), "{\"v\":0}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, valid2), "{\"v\":0}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, valid3), "{\"v\":0}");

        // 非合法时间戳格式或其他文件的 .bak（必须被过滤，与 RestoreBackupAsync 口径完全一致）
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json.manual.bak"), "{\"v\":0}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json.evil.bak"), "{\"v\":0}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "appsettings.json.bak"), "{\"v\":0}");
        await File.WriteAllTextAsync(Path.Combine(_workDir, "other.json.20260101_120000.bak"), "{\"v\":0}");

        var detail = await _manager.ReadFileAsync(_workDir, null, "appsettings.json");
        var returnedNames = detail.Backups.Select(b => b.FileName).ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Equal(3, returnedNames.Count);
        Assert.Contains(valid1, returnedNames);
        Assert.Contains(valid2, returnedNames);
        Assert.Contains(valid3, returnedNames);
        Assert.DoesNotContain("appsettings.json.manual.bak", returnedNames);
        Assert.DoesNotContain("appsettings.json.evil.bak", returnedNames);
        Assert.DoesNotContain("appsettings.json.bak", returnedNames);
        Assert.DoesNotContain("other.json.20260101_120000.bak", returnedNames);

        // 预览合法 .bak 文件自身时，关联同族历史备份列表也严格只包含合法时间戳 .bak
        var bakPreview = await _manager.ReadFileAsync(_workDir, null, valid1);
        var previewNames = bakPreview.Backups.Select(b => b.FileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.Equal(3, previewNames.Count);
        Assert.DoesNotContain("appsettings.json.manual.bak", previewNames);
    }
}
