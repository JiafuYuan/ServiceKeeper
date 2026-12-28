using System.Text;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    public class ServiceLogReadResult
    {
        public string Stream { get; set; } = "stdout";

        public string FilePath { get; set; } = string.Empty;

        public bool FileExists { get; set; }

        public string Content { get; set; } = string.Empty;

        public List<string> Lines { get; set; } = new();

        public long FileLength { get; set; }

        public long NextOffset { get; set; }

        public bool Truncated { get; set; }

        public bool HasMore { get; set; }

        public string Encoding { get; set; } = "UTF-8";

        public DateTime? LastModifiedTime { get; set; }
    }

    /// <summary>
    /// 实时日志读取器（支持 Windows FileShare.ReadWrite | FileShare.Delete 防锁死、尾行倒序分块读取、增量 offset 拉取、轮转截断检测与 UTF-8/GBK 容错解码）
    /// </summary>
    public interface IServiceLogReader
    {
        Task<ServiceLogReadResult> ReadLogAsync(
            string workDirectory,
            string? configuredLogPath,
            string streamType,
            int tailLines = ServiceLogReader.DefaultTailLines,
            long? offset = null,
            CancellationToken cancellationToken = default);
    }

    public class ServiceLogReader : IServiceLogReader, ITransientDependency
    {
        public const int DefaultTailLines = 200;
        public const int MinTailLines = 1;
        public const int MaxTailLines = 2000;
        public const int TailChunkSize = 8192;
        public const int MaxTailScanBytes = 4 * 1024 * 1024;
        public const int MaxIncrementalReadBytes = 512 * 1024;

        private static readonly UTF8Encoding StrictUtf8NoBom = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        static ServiceLogReader()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private readonly IPathGuard _pathGuard;

        public ServiceLogReader(IPathGuard pathGuard)
        {
            _pathGuard = pathGuard;
        }

        public async Task<ServiceLogReadResult> ReadLogAsync(
            string workDirectory,
            string? configuredLogPath,
            string streamType,
            int tailLines = DefaultTailLines,
            long? offset = null,
            CancellationToken cancellationToken = default)
        {
            var normalizedStream = NormalizeStreamType(streamType);
            var defaultFileName = normalizedStream == "stderr" ? "stderr.log" : "stdout.log";
            var resolvedPath = _pathGuard.ResolveAndGuardLogPath(workDirectory, configuredLogPath, defaultFileName);

            if (!File.Exists(resolvedPath))
            {
                return new ServiceLogReadResult
                {
                    Stream = normalizedStream,
                    FilePath = resolvedPath,
                    FileExists = false,
                    Content = string.Empty,
                    Lines = new List<string>(),
                    FileLength = 0,
                    NextOffset = 0,
                    Truncated = false,
                    HasMore = false,
                    Encoding = "UTF-8",
                    LastModifiedTime = null
                };
            }

            var clampedTailLines = Math.Clamp(tailLines <= 0 ? DefaultTailLines : tailLines, MinTailLines, MaxTailLines);

            try
            {
                await using var stream = new FileStream(
                    resolvedPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);

                var lastModified = File.GetLastWriteTime(resolvedPath);
                var currentLength = stream.Length;

                if (offset.HasValue)
                {
                    return await ReadIncrementalAsync(
                        stream,
                        normalizedStream,
                        resolvedPath,
                        currentLength,
                        offset.Value,
                        lastModified,
                        cancellationToken);
                }

                return await ReadTailAsync(
                    stream,
                    normalizedStream,
                    resolvedPath,
                    currentLength,
                    clampedTailLines,
                    lastModified,
                    cancellationToken);
            }
            catch (FileNotFoundException)
            {
                return new ServiceLogReadResult
                {
                    Stream = normalizedStream,
                    FilePath = resolvedPath,
                    FileExists = false,
                    Content = string.Empty,
                    Lines = new List<string>(),
                    FileLength = 0,
                    NextOffset = 0,
                    Truncated = false,
                    HasMore = false,
                    Encoding = "UTF-8",
                    LastModifiedTime = null
                };
            }
            catch (DirectoryNotFoundException)
            {
                return new ServiceLogReadResult
                {
                    Stream = normalizedStream,
                    FilePath = resolvedPath,
                    FileExists = false,
                    Content = string.Empty,
                    Lines = new List<string>(),
                    FileLength = 0,
                    NextOffset = 0,
                    Truncated = false,
                    HasMore = false,
                    Encoding = "UTF-8",
                    LastModifiedTime = null
                };
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UserFriendlyException($"无权读取日志文件：{ex.Message}");
            }
            catch (IOException ex)
            {
                throw new UserFriendlyException($"读取日志文件失败：{ex.Message}");
            }
        }

        private static async Task<ServiceLogReadResult> ReadTailAsync(
            FileStream stream,
            string normalizedStream,
            string resolvedPath,
            long currentLength,
            int tailLines,
            DateTime lastModified,
            CancellationToken cancellationToken)
        {
            if (currentLength <= 0)
            {
                return new ServiceLogReadResult
                {
                    Stream = normalizedStream,
                    FilePath = resolvedPath,
                    FileExists = true,
                    Content = string.Empty,
                    Lines = new List<string>(),
                    FileLength = 0,
                    NextOffset = 0,
                    Truncated = false,
                    HasMore = false,
                    Encoding = "UTF-8",
                    LastModifiedTime = lastModified
                };
            }

            // 从文件末尾倒序分块读取，避免大日志文件 OOM
            var minStartPos = Math.Max(0, currentLength - MaxTailScanBytes);
            var position = currentLength;
            var chunks = new List<byte[]>();
            var newlineCount = 0;

            while (position > minStartPos)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var readSize = (int)Math.Min(TailChunkSize, position - minStartPos);
                position -= readSize;
                stream.Seek(position, SeekOrigin.Begin);

                var buffer = new byte[readSize];
                var read = await ReadExactUpToAsync(stream, buffer, cancellationToken);
                if (read <= 0)
                {
                    break;
                }

                if (read < buffer.Length)
                {
                    Array.Resize(ref buffer, read);
                }

                chunks.Add(buffer);

                for (var i = buffer.Length - 1; i >= 0; i--)
                {
                    if (buffer[i] == (byte)'\n')
                    {
                        newlineCount++;
                    }
                }

                // 多留 1 个换行余量，保证尾行末尾换行时仍能切出完整 tailLines 行
                if (newlineCount > tailLines + 1)
                {
                    break;
                }
            }

            chunks.Reverse();
            var totalBytes = chunks.Sum(c => c.Length);
            var combined = new byte[totalBytes];
            var copyOffset = 0;
            foreach (var chunk in chunks)
            {
                Buffer.BlockCopy(chunk, 0, combined, copyOffset, chunk.Length);
                copyOffset += chunk.Length;
            }

            var startedMidFile = position > 0;
            // 仅在确实从文件中部任意字节偏移切块时，允许在 UTF-8 分支内跳过开头续字节；绝不对 GBK 分支裁剪
            var (decoded, encodingName) = DecodeLogBytes(
                combined,
                isStartOfFile: !startedMidFile,
                trimLeadingUtf8Continuations: startedMidFile);
            var allLines = SplitLines(decoded);

            // 若从文件中部开始扫描且不是从文件开头读起，丢弃首行可能残缺的半行
            if (startedMidFile && allLines.Count > tailLines)
            {
                allLines.RemoveAt(0);
            }

            if (allLines.Count > tailLines)
            {
                allLines = allLines.Skip(allLines.Count - tailLines).ToList();
            }

            var content = string.Join('\n', allLines);
            return new ServiceLogReadResult
            {
                Stream = normalizedStream,
                FilePath = resolvedPath,
                FileExists = true,
                Content = content,
                Lines = allLines,
                FileLength = currentLength,
                NextOffset = currentLength,
                Truncated = false,
                HasMore = false,
                Encoding = encodingName,
                LastModifiedTime = lastModified
            };
        }

        private static async Task<ServiceLogReadResult> ReadIncrementalAsync(
            FileStream stream,
            string normalizedStream,
            string resolvedPath,
            long currentLength,
            long requestedOffset,
            DateTime lastModified,
            CancellationToken cancellationToken)
        {
            var effectiveOffset = Math.Max(0, requestedOffset);
            var truncated = false;

            // 文件长度小于上次 offset，说明日志发生了轮转或截断，自动重置从头拉取
            if (currentLength < effectiveOffset)
            {
                truncated = true;
                effectiveOffset = 0;
            }

            if (currentLength == effectiveOffset)
            {
                return new ServiceLogReadResult
                {
                    Stream = normalizedStream,
                    FilePath = resolvedPath,
                    FileExists = true,
                    Content = string.Empty,
                    Lines = new List<string>(),
                    FileLength = currentLength,
                    NextOffset = currentLength,
                    Truncated = truncated,
                    HasMore = false,
                    Encoding = "UTF-8",
                    LastModifiedTime = lastModified
                };
            }

            var remaining = currentLength - effectiveOffset;
            var toRead = (int)Math.Min(remaining, MaxIncrementalReadBytes);
            stream.Seek(effectiveOffset, SeekOrigin.Begin);

            var buffer = new byte[toRead];
            var actualRead = await ReadExactUpToAsync(stream, buffer, cancellationToken);
            if (actualRead < buffer.Length)
            {
                Array.Resize(ref buffer, actualRead);
            }

            // 如果单次达到上限且未读到文件末尾，优先回退至最后一个完整换行符；
            // 若整块无换行符（超长单行 > 512 KB），则按 UTF-8 / GBK 字符边界回退未闭合多字节尾部
            var hasMore = effectiveOffset + actualRead < currentLength;
            if (hasMore && actualRead > 0)
            {
                var lastNewline = Array.LastIndexOf(buffer, (byte)'\n');
                if (lastNewline >= 0)
                {
                    actualRead = lastNewline + 1;
                    Array.Resize(ref buffer, actualRead);
                }
                else
                {
                    var trimmedLength = AlignChunkEndToCharacterBoundary(buffer, isStartOfFile: effectiveOffset == 0);
                    if (trimmedLength > 0 && trimmedLength < actualRead)
                    {
                        actualRead = trimmedLength;
                        Array.Resize(ref buffer, actualRead);
                    }
                }
            }

            var nextOffset = effectiveOffset + actualRead;
            // 增量拉取起点已经对齐，禁止跳过开头 0x80..0xBF，避免误伤 GBK 中文首字节
            var (decoded, encodingName) = DecodeLogBytes(
                buffer,
                isStartOfFile: effectiveOffset == 0,
                trimLeadingUtf8Continuations: false);
            var lines = SplitLines(decoded);

            return new ServiceLogReadResult
            {
                Stream = normalizedStream,
                FilePath = resolvedPath,
                FileExists = true,
                Content = decoded,
                Lines = lines,
                FileLength = currentLength,
                NextOffset = nextOffset,
                Truncated = truncated,
                HasMore = nextOffset < currentLength,
                Encoding = encodingName,
                LastModifiedTime = lastModified
            };
        }

        /// <summary>
        /// 当增量块超过 512 KB 且整块无 '\n' 时，对齐块尾至完整的多字节字符边界：
        /// 1. 优先识别末尾 1~3 字节未闭合的 UTF-8 序列并验证前缀是否为合法 UTF-8；
        /// 2. 若块内容非合法 UTF-8（将回退 GBK），则从前向后扫描双字节对，若末字节为孤立的 GBK 高位首字节（0x81..0xFE）则回退 1 字节。
        /// </summary>
        private static int AlignChunkEndToCharacterBoundary(byte[] buffer, bool isStartOfFile)
        {
            var len = buffer.Length;
            if (len <= 1)
            {
                return len;
            }

            var bomStart = isStartOfFile && len >= 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF
                ? 3
                : 0;

            var incompleteUtf8Tail = GetTrailingIncompleteUtf8ByteCount(buffer);
            var utf8CandidateEnd = len - incompleteUtf8Tail;
            if (utf8CandidateEnd > bomStart && IsValidStrictUtf8(buffer, bomStart, utf8CandidateEnd - bomStart))
            {
                return utf8CandidateEnd;
            }

            // 若整块本身就是完整合法 UTF-8，直接保留全长
            if (incompleteUtf8Tail > 0 && IsValidStrictUtf8(buffer, bomStart, len - bomStart))
            {
                return len;
            }

            // 非 UTF-8 走 GBK 路径：从前向后扫描完整双字节对，判断末尾是否为未配对的孤立首字节
            if (HasTrailingUnpairedGbkLeadByte(buffer))
            {
                return len - 1;
            }

            return len;
        }

        private static int GetTrailingIncompleteUtf8ByteCount(ReadOnlySpan<byte> buffer)
        {
            var len = buffer.Length;
            if (len == 0)
            {
                return 0;
            }

            var continuationCount = 0;
            var pos = len - 1;
            while (pos >= 0 && continuationCount < 3 && (buffer[pos] & 0xC0) == 0x80)
            {
                continuationCount++;
                pos--;
            }

            if (pos < 0)
            {
                return 0;
            }

            var lead = buffer[pos];
            int expectedLength;
            if (lead is >= 0xC2 and <= 0xDF)
            {
                expectedLength = 2;
            }
            else if (lead is >= 0xE0 and <= 0xEF)
            {
                expectedLength = 3;
            }
            else if (lead is >= 0xF0 and <= 0xF4)
            {
                expectedLength = 4;
            }
            else
            {
                return 0;
            }

            var availableLength = len - pos;
            return availableLength < expectedLength ? availableLength : 0;
        }

        private static bool IsValidStrictUtf8(byte[] buffer, int index, int count)
        {
            if (count <= 0)
            {
                return true;
            }

            try
            {
                _ = StrictUtf8NoBom.GetCharCount(buffer, index, count);
                return true;
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
        }

        private static bool HasTrailingUnpairedGbkLeadByte(ReadOnlySpan<byte> buffer)
        {
            var i = 0;
            var len = buffer.Length;
            while (i < len)
            {
                var b = buffer[i];
                if (b < 0x80)
                {
                    i++;
                    continue;
                }

                if (b is >= 0x81 and <= 0xFE)
                {
                    if (i == len - 1)
                    {
                        return true;
                    }

                    var trail = buffer[i + 1];
                    if (trail is >= 0x40 and <= 0xFE && trail != 0x7F)
                    {
                        i += 2;
                    }
                    else
                    {
                        i++;
                    }

                    continue;
                }

                i++;
            }

            return false;
        }

        private static async Task<int> ReadExactUpToAsync(
            FileStream stream,
            byte[] buffer,
            CancellationToken cancellationToken)
        {
            var total = 0;
            while (total < buffer.Length)
            {
                var read = await stream.ReadAsync(
                    buffer.AsMemory(total, buffer.Length - total),
                    cancellationToken);
                if (read == 0)
                {
                    break;
                }

                total += read;
            }

            return total;
        }

        private static (string Text, string EncodingName) DecodeLogBytes(
            byte[] bytes,
            bool isStartOfFile,
            bool trimLeadingUtf8Continuations)
        {
            if (bytes.Length == 0)
            {
                return (string.Empty, "UTF-8");
            }

            var bomStart = 0;
            if (isStartOfFile && bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                bomStart = 3;
            }

            if (bomStart >= bytes.Length)
            {
                return (string.Empty, "UTF-8");
            }

            // 仅在 UTF-8 解码尝试分支内处理文件中部切块可能产生的前导 UTF-8 续字节 (10xxxxxx)
            var utf8Start = bomStart;
            if (trimLeadingUtf8Continuations)
            {
                while (utf8Start < bytes.Length && (bytes[utf8Start] & 0xC0) == 0x80)
                {
                    utf8Start++;
                }
            }

            if (utf8Start < bytes.Length)
            {
                try
                {
                    var text = StrictUtf8NoBom.GetString(bytes, utf8Start, bytes.Length - utf8Start);
                    return (text, "UTF-8");
                }
                catch (DecoderFallbackException)
                {
                    // 回退至 GBK（绝不使用 utf8Start，保留完整原始字节避免误伤 GBK 首字节）
                }
            }

            try
            {
                var gbk = Encoding.GetEncoding(936);
                return (gbk.GetString(bytes, bomStart, bytes.Length - bomStart), "GBK");
            }
            catch
            {
                return (Encoding.UTF8.GetString(bytes, bomStart, bytes.Length - bomStart), "UTF-8");
            }
        }

        private static List<string> SplitLines(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new List<string>();
            }

            var normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
            var parts = normalized.Split('\n').ToList();
            if (parts.Count > 0 && parts[^1].Length == 0)
            {
                parts.RemoveAt(parts.Count - 1);
            }

            return parts;
        }

        private static string NormalizeStreamType(string? streamType)
        {
            if (string.IsNullOrWhiteSpace(streamType))
            {
                return "stdout";
            }

            var trimmed = streamType.Trim().ToLowerInvariant();
            if (trimmed is "stdout" or "stderr")
            {
                return trimmed;
            }

            throw new UserFriendlyException("日志流类型仅支持 stdout 或 stderr。");
        }
    }
}
