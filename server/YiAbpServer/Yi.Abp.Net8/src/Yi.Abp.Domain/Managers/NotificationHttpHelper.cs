using System.Text;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 有界 HTTP 响应体读取结果
    /// </summary>
    public readonly record struct BoundedHttpResponseBody(string Content, int BytesRead, bool IsTruncated);

    /// <summary>
    /// 通知渠道 HTTP 响应有界读取辅助类（防止恶意/异常远端大响应体导致托管堆 OOM）
    /// </summary>
    public static class NotificationHttpHelper
    {
        public const int DefaultMaxResponseBytes = 65536;
        private const int ReadBufferSize = 8192;

        /// <summary>
        /// 按块从 HttpContent 底层流最多读取 <paramref name="maxBytes"/> 字节即停止，
        /// 超出上限时标记截断并安全解码 UTF-8（丢弃末尾残缺多字节序列，不抛解码异常）。
        /// </summary>
        public static async Task<BoundedHttpResponseBody> ReadBoundedResponseAsync(
            HttpContent? content,
            int maxBytes = DefaultMaxResponseBytes,
            CancellationToken cancellationToken = default)
        {
            if (maxBytes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxBytes), "maxBytes 必须大于 0。");
            }

            if (content == null)
            {
                return new BoundedHttpResponseBody(string.Empty, 0, false);
            }

            await using var stream = await content.ReadAsStreamAsync(cancellationToken);
            var bufferSize = Math.Min(ReadBufferSize, maxBytes);
            var buffer = new byte[bufferSize];
            using var memoryStream = new MemoryStream(bufferSize);

            var totalRead = 0;
            while (totalRead < maxBytes)
            {
                var toRead = Math.Min(buffer.Length, maxBytes - totalRead);
                var read = await stream.ReadAsync(buffer.AsMemory(0, toRead), cancellationToken);
                if (read == 0)
                {
                    break;
                }

                memoryStream.Write(buffer, 0, read);
                totalRead += read;
            }

            var isTruncated = false;
            if (totalRead == maxBytes)
            {
                var probeRead = await stream.ReadAsync(buffer.AsMemory(0, 1), cancellationToken);
                isTruncated = probeRead > 0;
            }

            if (totalRead == 0)
            {
                return new BoundedHttpResponseBody(string.Empty, 0, false);
            }

            var text = DecodeUtf8Safe(memoryStream.GetBuffer(), totalRead, isTruncated);
            return new BoundedHttpResponseBody(text, totalRead, isTruncated);
        }

        private static string DecodeUtf8Safe(byte[] bytes, int count, bool isTruncated)
        {
            var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false);
            var decoder = utf8.GetDecoder();
            var charBuffer = new char[utf8.GetMaxCharCount(count)];
            var charCount = decoder.GetChars(bytes, 0, count, charBuffer, 0, flush: !isTruncated);
            var start = charCount > 0 && charBuffer[0] == '\uFEFF' ? 1 : 0;
            return new string(charBuffer, start, charCount - start);
        }
    }
}
