using System.Text;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Xunit;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Options;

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

    [Fact]
    public async Task ReadLogAsync_GbkIncrementalAppend_DecodesChineseWithoutMojibake()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        var gbk = Encoding.GetEncoding(936);

        // 1. 初始写入 GBK 日志并读取拿到 NextOffset
        await File.WriteAllBytesAsync(logPath, gbk.GetBytes("第一行正常日志\r\n"));
        var initial = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 50, offset: null);
        Assert.True(initial.FileExists);
        Assert.Equal("GBK", initial.Encoding);
        Assert.Single(initial.Lines);
        Assert.Equal("第一行正常日志", initial.Lines[0]);
        Assert.True(initial.NextOffset > 0);

        // 2. 追加 GBK 中文日志（"服" 首字节 0xB7 处于 0x80..0xBF 区间，旧实现会误裁导致乱码）
        await using (var appendStream = new FileStream(logPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
        {
            var appendBytes = gbk.GetBytes("服务运行正常\r\n报错了\r\n");
            await appendStream.WriteAsync(appendBytes);
            await appendStream.FlushAsync();
        }

        // 3. 增量拉取必须精确返回两行中文，零乱码
        var incremental = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 50, offset: initial.NextOffset);
        Assert.True(incremental.FileExists);
        Assert.False(incremental.Truncated);
        Assert.Equal("GBK", incremental.Encoding);
        Assert.Equal(2, incremental.Lines.Count);
        Assert.Equal("服务运行正常", incremental.Lines[0]);
        Assert.Equal("报错了", incremental.Lines[1]);
    }

    [Fact]
    public async Task ReadLogAsync_Utf8UltraLongSingleLineAcross512KbBoundary_PreservesAll200kChineseChars()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        const int expectedCharCount = 200_000;
        var payload = new string('中', expectedCharCount) + "\n";
        await File.WriteAllTextAsync(logPath, payload, new UTF8Encoding(false));

        var sb = new StringBuilder(expectedCharCount + 2);
        long offset = 0;
        var chunks = 0;
        while (true)
        {
            var res = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 100, offset: offset);
            chunks++;
            Assert.True(chunks <= 10, "增量拉取不应陷入死循环");
            Assert.Equal("UTF-8", res.Encoding);
            Assert.DoesNotContain('\uFFFD', res.Content);
            sb.Append(res.Content);
            Assert.True(res.NextOffset > offset, "每次增量读取必须推进 NextOffset");
            offset = res.NextOffset;

            if (!res.HasMore)
            {
                break;
            }
        }

        Assert.True(chunks >= 2, "600 KB 单行应跨越 512 KB 块边界分多块拉取");
        var combined = sb.ToString();
        Assert.Equal(expectedCharCount, combined.Count(c => c == '中'));
        Assert.Equal(payload, combined);
    }

    [Fact]
    public async Task ReadLogAsync_GbkUltraLongSingleLineAcross512KbBoundary_PreservesAllCharacters()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        var gbk = Encoding.GetEncoding(936);
        // 首字符 'A' 占 1 字节，使 512 KB 边界（524288 字节）恰好落在某个 2 字节 GBK 汉字中间
        const int chineseCount = 280_000;
        var payload = "A" + new string('中', chineseCount) + "\n";
        await File.WriteAllBytesAsync(logPath, gbk.GetBytes(payload));

        var sb = new StringBuilder(payload.Length);
        long offset = 0;
        var chunks = 0;
        while (true)
        {
            var res = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 100, offset: offset);
            chunks++;
            Assert.True(chunks <= 10);
            Assert.Equal("GBK", res.Encoding);
            sb.Append(res.Content);
            Assert.True(res.NextOffset > offset);
            offset = res.NextOffset;

            if (!res.HasMore)
            {
                break;
            }
        }

        Assert.True(chunks >= 2);
        Assert.Equal(payload, sb.ToString());
    }

    [Fact]
    public async Task ReadLogAsync_IncrementalNewlineAtIndexZero_AdvancesOffsetWithoutInfiniteLoop()
    {
        var logPath = Path.Combine(_workDir, "logs", "stdout.log");
        var payload = "\n" + new string('A', ServiceLogReader.MaxIncrementalReadBytes + 1024);
        await File.WriteAllTextAsync(logPath, payload, new UTF8Encoding(false));

        var first = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 50, offset: 0);
        Assert.Equal(1, first.NextOffset);
        Assert.True(first.HasMore);
        Assert.Equal("\n", first.Content);

        var sb = new StringBuilder(first.Content);
        long offset = first.NextOffset;
        var steps = 1;
        while (true)
        {
            var next = await _reader.ReadLogAsync(_workDir, null, "stdout", tailLines: 50, offset: offset);
            steps++;
            Assert.True(steps <= 10);
            Assert.True(next.NextOffset > offset);
            sb.Append(next.Content);
            offset = next.NextOffset;
            if (!next.HasMore)
            {
                break;
            }
        }

        Assert.Equal(payload, sb.ToString());
    }

    [Fact]
    public async Task ReadLogAsync_BlocksExternalHostFileByDefault_AllowsWhenInAllowedLogRoots()
    {
        await Assert.ThrowsAsync<UserFriendlyException>(() =>
            _reader.ReadLogAsync(_workDir, @"C:\Windows\win.ini", "stdout"));

        var externalRoot = Path.Combine(Path.GetTempPath(), $"sk-ext-logs-{Guid.NewGuid():N}");
        try
        {
            Directory.CreateDirectory(externalRoot);
            var extLog = Path.Combine(externalRoot, "svc.log");
            await File.WriteAllTextAsync(extLog, "whitelisted-log-line\n", new UTF8Encoding(false));

            var whitelistedReader = new ServiceLogReader(new PathGuard(Options.Create(new ServiceKeeperOptions
            {
                AllowedLogRoots = new List<string> { externalRoot }
            })));

            var result = await whitelistedReader.ReadLogAsync(_workDir, extLog, "stdout", tailLines: 20, offset: null);
            Assert.True(result.FileExists);
            Assert.Single(result.Lines);
            Assert.Equal("whitelisted-log-line", result.Lines[0]);
        }
        finally
        {
            if (Directory.Exists(externalRoot))
            {
                Directory.Delete(externalRoot, recursive: true);
            }
        }
    }
}
