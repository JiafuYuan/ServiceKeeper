using System.Text;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class ServiceLogReaderTests : IDisposable
{
    private readonly string _workDir;
    private readonly ServiceLogReader _reader;

    public ServiceLogReaderTests()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _workDir = Path.Combine(Path.GetTempPath(), $"sk-log-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(_workDir, "logs"));
        _reader = new ServiceLogReader(new PathGuard());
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
    public async Task ReadLogAsync_WhileAnotherStreamHoldsWriteLock_ReadsTailAndIncrementalWithoutError()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");

        // 模拟运行中的 Windows 服务进程持续独占写句柄打开日志文件（仅允许 FileShare.ReadWrite）
        await using var writerStream = new FileStream(
            logPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.ReadWrite);
        await using var writer = new StreamWriter(writerStream, new UTF8Encoding(false))
        {
            AutoFlush = true
        };

        await writer.WriteLineAsync("[INFO] 服务已启动 - 中文日志第一行");
        await writer.WriteLineAsync("[INFO] 监听端口 19001");

        // 1. 持锁期间读取尾行（tail）必须成功
        var tailResult = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 100, offset: null);
        Assert.True(tailResult.FileExists);
        Assert.Equal("UTF-8", tailResult.Encoding);
        Assert.Equal(2, tailResult.Lines.Count);
        Assert.Contains("中文日志第一行", tailResult.Content);
        Assert.True(tailResult.NextOffset > 0);

        // 2. 持锁期间继续追加写入，增量 offset 拉取仅返回新增内容
        await writer.WriteLineAsync("[WARN] 新增增量中文日志行");
        var incResult = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 100, offset: tailResult.NextOffset);
        Assert.True(incResult.FileExists);
        Assert.False(incResult.Truncated);
        Assert.Single(incResult.Lines);
        Assert.Equal("[WARN] 新增增量中文日志行", incResult.Lines[0]);
        Assert.True(incResult.NextOffset > tailResult.NextOffset);

        // 3. 无新写入时增量拉取返回空内容且 offset 不变
        var idleResult = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 100, offset: incResult.NextOffset);
        Assert.Empty(idleResult.Lines);
        Assert.Equal(incResult.NextOffset, idleResult.NextOffset);
    }

    [Fact]
    public async Task ReadLogAsync_LargeFileTail_ReturnsExactLastNLines()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        var sb = new StringBuilder();
        for (var i = 1; i <= 2500; i++)
        {
            sb.AppendLine($"2026-12-28 10:00:00 [INFO] Line-{i:D4} 服务运行正常 负载指标={i % 100}%");
        }

        await File.WriteAllTextAsync(logPath, sb.ToString(), new UTF8Encoding(false));

        var result = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 50, offset: null);
        Assert.True(result.FileExists);
        Assert.Equal(50, result.Lines.Count);
        Assert.Contains("Line-2451", result.Lines[0]);
        Assert.Contains("Line-2500", result.Lines[^1]);
    }

    [Fact]
    public async Task ReadLogAsync_WhenLogRotatedOrTruncated_ResetsOffsetAndSetsTruncatedFlag()
    {
        var logPath = Path.Combine(_workDir, "logs", "stderr.log");
        await File.WriteAllTextAsync(logPath, new string('X', 4096) + "\nold line\n", new UTF8Encoding(false));

        var initial = await _reader.ReadLogAsync(_workDir, null, "stderr", tailLines: 50, offset: null);
        Assert.True(initial.NextOffset > 4000);

        // 模拟日志轮转/截断后写入更短的新内容
        await File.WriteAllTextAsync(logPath, "[ERR] 轮转后的新错误日志\n", new UTF8Encoding(false));

        var afterRotate = await _reader.ReadLogAsync(_workDir, null, "stderr", tailLines: 50, offset: initial.NextOffset);
        Assert.True(afterRotate.FileExists);
        Assert.True(afterRotate.Truncated);
        Assert.Single(afterRotate.Lines);
        Assert.Equal("[ERR] 轮转后的新错误日志", afterRotate.Lines[0]);
        Assert.True(afterRotate.NextOffset < initial.NextOffset);
    }

    [Fact]
    public async Task ReadLogAsync_DecodesGbkChineseLogGracefully()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        var gbk = Encoding.GetEncoding(936);
        await File.WriteAllBytesAsync(logPath, gbk.GetBytes("中文 Windows GBK 编码日志输出\r\n第二行状态正常\r\n"));

        var result = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 20, offset: null);
        Assert.True(result.FileExists);
        Assert.Equal("GBK", result.Encoding);
        Assert.Equal(2, result.Lines.Count);
        Assert.Equal("中文 Windows GBK 编码日志输出", result.Lines[0]);
        Assert.Equal("第二行状态正常", result.Lines[1]);
    }

    [Fact]
    public async Task ReadLogAsync_MissingFileReturnsNormalResult_InvalidStreamThrows()
    {
        var missing = await _reader.ReadLogAsync(_workDir, null, "stderr", tailLines: 200, offset: null);
        Assert.False(missing.FileExists);
        Assert.Equal(0, missing.FileLength);
        Assert.Equal(0, missing.NextOffset);
        Assert.Empty(missing.Lines);

        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _reader.ReadLogAsync(_workDir, null, "invalid_stream"));
    }
}
