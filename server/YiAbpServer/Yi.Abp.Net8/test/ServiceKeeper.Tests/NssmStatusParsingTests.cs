using System.Text;
using Xunit;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;

namespace ServiceKeeper.Tests;

public class NssmStatusParsingTests
{
    static NssmStatusParsingTests()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    [Theory]
    [InlineData(0, "SERVICE_RUNNING\r\n", "", ServiceStatusEnum.Running)]
    [InlineData(0, "S\0E\0R\0V\0I\0C\0E\0_\0R\0U\0N\0N\0I\0N\0G\0\r\0\n\0", "", ServiceStatusEnum.Running)]
    [InlineData(0, "SERVICE_STOPPED\r\n", "", ServiceStatusEnum.Stopped)]
    [InlineData(0, "S\0E\0R\0V\0I\0C\0E\0_\0S\0T\0O\0P\0P\0E\0D\0", "", ServiceStatusEnum.Stopped)]
    [InlineData(0, "SERVICE_START_PENDING", "", ServiceStatusEnum.Starting)]
    [InlineData(0, "SERVICE_STOP_PENDING", "", ServiceStatusEnum.Stopping)]
    [InlineData(0, "SERVICE_PAUSED", "", ServiceStatusEnum.Paused)]
    [InlineData(0, "SERVICE_PAUSE_PENDING", "", ServiceStatusEnum.Paused)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): 指定的服务未安装。", ServiceStatusEnum.NotInstalled)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): The specified service does not exist as an installed service.", ServiceStatusEnum.NotInstalled)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): ERROR_SERVICE_DOES_NOT_EXIST", ServiceStatusEnum.NotInstalled)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): Error 1060", ServiceStatusEnum.NotInstalled)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): Access is denied.", ServiceStatusEnum.Error)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): 拒绝访问。", ServiceStatusEnum.Error)]
    [InlineData(3, "", "Can't open service!\r\nOpenService(): Error 5", ServiceStatusEnum.Error)]
    [InlineData(3, "C\0a\0n\0'\0t\0 \0o\0p\0e\0n\0 \0s\0e\0r\0v\0i\0c\0e\0!\0", "", ServiceStatusEnum.Error)]
    [InlineData(3, "C\0a\0n\0'\0t\0 \0o\0p\0e\0n\0 \0s\0e\0r\0v\0i\0c\0e\0!\0\r\0\n\0O\0p\0e\0n\0S\0e\0r\0v\0i\0c\0e\0(\0)\0:\0 \0T\0h\0e\0 \0s\0p\0e\0c\0i\0f\0i\0e\0d\0 \0s\0e\0r\0v\0i\0c\0e\0 \0d\0o\0e\0s\0 \0n\0o\0t\0 \0e\0x\0i\0s\0t\0 \0a\0s\0 \0a\0n\0 \0i\0n\0s\0t\0a\0l\0l\0e\0d\0 \0s\0e\0r\0v\0i\0c\0e\0.\0", "", ServiceStatusEnum.NotInstalled)]
    [InlineData(1, "", "The specified service does not exist as an installed service.", ServiceStatusEnum.NotInstalled)]
    [InlineData(5, "", "Access is denied.", ServiceStatusEnum.Error)]
    [InlineData(1060, "", "", ServiceStatusEnum.NotInstalled)]
    [InlineData(0, "", "", ServiceStatusEnum.Unknown)]
    public void ParseStatusOutput_MapsAllKnownStatesAndCleansUtf16Nulls(
        int exitCode,
        string stdout,
        string stderr,
        ServiceStatusEnum expected)
    {
        var result = NssmExecutor.ParseStatusOutput(exitCode, stdout, stderr);

        Assert.Equal(expected, result.Status);
        Assert.Equal(exitCode, result.ExitCode);
        Assert.DoesNotContain('\0', result.RawOutput);
        Assert.DoesNotContain('\0', result.RawError);
    }

    [Fact]
    public void DecodeProcessBytes_SupportsUtf16LeAndGbkChinese()
    {
        var utf16Bytes = Encoding.Unicode.GetBytes("SERVICE_RUNNING\r\n");
        var decodedUtf16 = NssmExecutor.SanitizeNssmOutput(NssmExecutor.DecodeProcessBytes(utf16Bytes));
        Assert.Equal("SERVICE_RUNNING", decodedUtf16);

        var gbkBytes = Encoding.GetEncoding(936).GetBytes("OpenService(): 指定的服务未安装。");
        var decodedGbk = NssmExecutor.SanitizeNssmOutput(NssmExecutor.DecodeProcessBytes(gbkBytes));
        Assert.Contains("指定的服务未安装", decodedGbk);
    }
}
