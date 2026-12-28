using System.Text;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class ServiceConfigManagerTests : IDisposable
{
    private readonly string _workDir;
    private readonly ServiceConfigManager _manager;

    public ServiceConfigManagerTests()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _workDir = Path.Combine(Path.GetTempPath(), $"sk-config-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(_workDir, "logs"));
        Directory.CreateDirectory(Path.Combine(_workDir, "config"));

        File.WriteAllText(
            Path.Combine(_workDir, "appsettings.json"),
            "{\n  \"Service\": \"Demo\",\n  \"Port\": 5000\n}",
            new UTF8Encoding(false));
        File.WriteAllText(
            Path.Combine(_workDir, "appsettings.Production.json"),
            "{\"Port\": 8080}",
            new UTF8Encoding(false));
        File.WriteAllText(
            Path.Combine(_workDir, "notes.txt"),
            "hello world",
            new UTF8Encoding(false));
        File.WriteAllBytes(
            Path.Combine(_workDir, "app.bin"),
            new byte[] { 0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00 });

        _manager = new ServiceConfigManager(new PathGuard(), new PreservePatternMatcher());
    }

    public void Dispose()
    {
        if (Directory.Exists(_workDir))
        {
            try
            {
                Directory.Delete(_workDir, recursive: true);
            }
            catch
            {
                // 忽略清理异常
            }
        }
    }

    [Fact]
    public async Task ListEntriesAsync_MarksPreservedBackupAndEditableFlags()
    {
        File.WriteAllText(Path.Combine(_workDir, "appsettings.json.20260101_000000.bak"), "{}");

        var list = await _manager.ListEntriesAsync(
            _workDir,
            ManagedServiceEntity.DefaultPreservePatternsJson);

        Assert.False(list.IsTruncated);
        var logsDir = Assert.Single(list.Items, i => i.Name == "logs");
        Assert.True(logsDir.IsDirectory);
        Assert.True(logsDir.IsPreserved);
        Assert.False(logsDir.IsEditable);

        var appSettings = Assert.Single(list.Items, i => i.Name == "appsettings.json");
        Assert.True(appSettings.IsPreserved);
        Assert.False(appSettings.IsBackupFile);
        Assert.True(appSettings.IsEditable);

        var bakFile = Assert.Single(list.Items, i => i.Name == "appsettings.json.20260101_000000.bak");
        Assert.True(bakFile.IsBackupFile);
        Assert.False(bakFile.IsEditable);

        var binFile = Assert.Single(list.Items, i => i.Name == "app.bin");
        Assert.False(binFile.IsEditable);
    }

    [Fact]
    public async Task ListEntriesAsync_CapsAt500ItemsAndMarksTruncated()
    {
        var bigDir = Path.Combine(_workDir, "many");
        Directory.CreateDirectory(bigDir);
        for (var i = 0; i < 510; i++)
        {
            File.WriteAllText(Path.Combine(bigDir, $"f_{i:D4}.txt"), "x");
        }

        var result = await _manager.ListEntriesAsync(_workDir, null, "many");
        Assert.True(result.IsTruncated);
        Assert.Equal(ServiceConfigManager.MaxDirectoryEntries, result.Items.Count);
    }

    [Fact]
    public async Task SaveFileAsync_ValidJson_CreatesTimestampBackupAndReplacesAtomically()
    {
        var originalText = await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json"));
        var updatedJson = "{\n  // 支持注释和尾随逗号\n  \"Service\": \"DemoV2\",\n  \"Port\": 9000,\n}";

        var saved = await _manager.SaveFileAsync(_workDir, "appsettings.json", updatedJson);

        Assert.Equal("appsettings.json", saved.RelativePath);
        Assert.False(string.IsNullOrWhiteSpace(saved.BackupRelativePath));
        Assert.EndsWith(".bak", saved.BackupRelativePath, StringComparison.OrdinalIgnoreCase);

        // 原文件内容完整保存在 .bak 中
        var backupFullPath = Path.Combine(_workDir, saved.BackupRelativePath!.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(backupFullPath));
        Assert.Equal(originalText, await File.ReadAllTextAsync(backupFullPath));

        // 目标文件已更新为新内容，且无残留临时文件
        Assert.Equal(updatedJson, await File.ReadAllTextAsync(Path.Combine(_workDir, "appsettings.json")));
        Assert.Empty(Directory.GetFiles(_workDir, "*.sktmp"));

        // 读取时能看到关联的 .bak 备份清单
        var readBack = await _manager.ReadFileAsync(_workDir, ManagedServiceEntity.DefaultPreservePatternsJson, "appsettings.json");
        Assert.Contains(readBack.Backups, b => b.RelativePath == saved.BackupRelativePath);
    }

    [Fact]
    public async Task SaveFileAsync_MultipleSavesInSameSecond_CreatesDistinctBackupFiles()
    {
        var bakPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 1; i <= 4; i++)
        {
            var res = await _manager.SaveFileAsync(_workDir, "appsettings.json", $"{{\"step\": {i}}}");
            Assert.False(string.IsNullOrWhiteSpace(res.BackupRelativePath));
            Assert.True(bakPaths.Add(res.BackupRelativePath!), $"重复的备份路径：{res.BackupRelativePath}");
        }

        Assert.Equal(4, bakPaths.Count);
        foreach (var bak in bakPaths)
        {
            Assert.True(File.Exists(Path.Combine(_workDir, bak)));
        }
    }

    [Fact]
    public async Task SaveFileAsync_InvalidJson_RejectsAndLeavesOriginalUntouched()
    {
        var targetPath = Path.Combine(_workDir, "appsettings.json");
        var beforeContent = await File.ReadAllTextAsync(targetPath);
        var beforeBaks = Directory.GetFiles(_workDir, "*.bak");

        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.SaveFileAsync(_workDir, "appsettings.json", "{\n  \"Port\": 5000\n  \"Broken\": true\n}"));

        Assert.Contains("JSON", ex.Message);
        Assert.Equal(beforeContent, await File.ReadAllTextAsync(targetPath));
        Assert.Equal(beforeBaks.Length, Directory.GetFiles(_workDir, "*.bak").Length);
        Assert.Empty(Directory.GetFiles(_workDir, "*.sktmp"));
    }

    [Fact]
    public async Task ReadAndSave_RejectsBinaryOversizedAndBakOverwrite()
    {
        // 二进制文件拒绝读取
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.ReadFileAsync(_workDir, null, "app.bin"));

        // 超大文件 (> 2MB) 拒绝读取与保存
        var hugePath = Path.Combine(_workDir, "huge.txt");
        await File.WriteAllTextAsync(hugePath, new string('A', ServiceConfigManager.MaxFileSizeBytes + 1024));
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.ReadFileAsync(_workDir, null, "huge.txt"));
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.SaveFileAsync(_workDir, "notes.txt", new string('B', ServiceConfigManager.MaxFileSizeBytes + 1024)));

        // .bak 允许只读预览，但禁止覆写
        var saved = await _manager.SaveFileAsync(_workDir, "appsettings.json", "{\"v\":2}");
        var preview = await _manager.ReadFileAsync(_workDir, null, saved.BackupRelativePath!);
        Assert.True(preview.IsBackupFile);
        Assert.True(preview.IsReadOnly);

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.SaveFileAsync(_workDir, saved.BackupRelativePath!, "{\"tamper\":true}"));
    }

    [Fact]
    public async Task ReadAndSave_PreservesGbkAndUtf8BomEncoding()
    {
        var gbk = Encoding.GetEncoding(936);
        var gbkPath = Path.Combine(_workDir, "config", "legacy.ini");
        await File.WriteAllBytesAsync(gbkPath, gbk.GetBytes("标题=服务配置"));

        var gbkRead = await _manager.ReadFileAsync(_workDir, null, "config/legacy.ini");
        Assert.Equal("GBK", gbkRead.Encoding);
        Assert.Equal("标题=服务配置", gbkRead.Content);

        var gbkSaved = await _manager.SaveFileAsync(_workDir, "config/legacy.ini", "标题=更新后的中文");
        Assert.Equal("GBK", gbkSaved.Encoding);
        Assert.Equal("标题=更新后的中文", gbk.GetString(await File.ReadAllBytesAsync(gbkPath)));

        var bomPath = Path.Combine(_workDir, "config", "bom.json");
        await File.WriteAllTextAsync(bomPath, "{\"msg\":\"你好\"}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        var bomRead = await _manager.ReadFileAsync(_workDir, null, "config/bom.json");
        Assert.Equal("UTF-8 BOM", bomRead.Encoding);

        await _manager.SaveFileAsync(_workDir, "config/bom.json", "{\"msg\":\"世界\"}");
        var savedBytes = await File.ReadAllBytesAsync(bomPath);
        Assert.True(savedBytes.Length >= 3 && savedBytes[0] == 0xEF && savedBytes[1] == 0xBB && savedBytes[2] == 0xBF);
    }

    [Fact]
    public async Task SaveFileAsync_OversizedInvalidJson_RejectsBySizeLimitBeforeJsonValidation()
    {
        var hugeInvalidJson = "{ invalid json " + new string('X', ServiceConfigManager.MaxFileSizeBytes + 1024);
        var ex = await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _manager.SaveFileAsync(_workDir, "appsettings.json", hugeInvalidJson));

        Assert.Contains("2 MB", ex.Message);
        Assert.DoesNotContain("JSON", ex.Message);
    }

    [Fact]
    public async Task SaveFileAsync_ConcurrentSavesInSameMillisecond_DoNotCollideOnBackupNames()
    {
        var tasks = Enumerable.Range(1, 6).Select(i =>
            _manager.SaveFileAsync(_workDir, $"config/concurrent_{i}.json", $"{{\"v\":{i}}}"));
        await Task.WhenAll(tasks);

        // 对同一文件并发执行多次保存（允许因目标替换竞态产生个别 UserFriendlyException，但绝不因 .bak 撞名失败）
        var results = new List<string>();
        var backupFilesBefore = Directory.GetFiles(_workDir, "appsettings.json.*.bak").Length;
        for (var round = 0; round < 5; round++)
        {
            var r = await _manager.SaveFileAsync(_workDir, "appsettings.json", $"{{\"round\":{round}}}");
            Assert.NotNull(r.BackupRelativePath);
            results.Add(r.BackupRelativePath!);
        }

        Assert.Equal(5, results.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(backupFilesBefore + 5, Directory.GetFiles(_workDir, "appsettings.json.*.bak").Length);
    }

    [Fact]
    public async Task SaveFileAsync_WhenAtomicReplaceFails_CleansUpTempFileAndNewlyCreatedBackup()
    {
        var targetPath = Path.Combine(_workDir, "notes.txt");
        var baksBefore = Directory.GetFiles(_workDir, "notes.txt.*.bak").Length;

        // 以 FileShare.Read 独占锁定目标文件，使 File.Replace 替换失败（同时备份读取仍可打开）
        await using (var lockStream = new FileStream(targetPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            await Assert.ThrowsAsync<UserFriendlyException>(() =>
                _manager.SaveFileAsync(_workDir, "notes.txt", "new content that cannot replace locked file"));
        }

        // 失败后不得残留临时文件 .sktmp，且本次新建的 .bak 应已自动清理
        Assert.Empty(Directory.GetFiles(_workDir, "*.sktmp"));
        Assert.Equal(baksBefore, Directory.GetFiles(_workDir, "notes.txt.*.bak").Length);
        Assert.Equal("hello world", await File.ReadAllTextAsync(targetPath));
    }
}
