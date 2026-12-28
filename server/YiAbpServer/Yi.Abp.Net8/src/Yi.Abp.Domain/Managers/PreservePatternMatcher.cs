using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Volo.Abp.DependencyInjection;
using Yi.Abp.Domain.Entities;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 升级保留白名单匹配器（M2 用于配置树标记，M3 升级引擎直接复用）
    /// 支持标准 glob：*（单级）、**（跨级，含零级或多级）、?（单字符）、目录尾斜杠、Windows 大小写不敏感。
    /// </summary>
    public interface IPreservePatternMatcher
    {
        IReadOnlyList<string> ParsePatterns(string? preservePatternsJson);

        bool IsMatch(string relativePath, IEnumerable<string> patterns, bool isDirectory = false);

        bool IsMatch(string relativePath, string? preservePatternsJson, bool isDirectory = false);
    }

    public class PreservePatternMatcher : IPreservePatternMatcher, ITransientDependency
    {
        private static readonly IReadOnlyList<string> DefaultPatterns =
        [
            "appsettings.json",
            "appsettings.*.json",
            "logs/**",
            "data/**"
        ];

        public IReadOnlyList<string> ParsePatterns(string? preservePatternsJson)
        {
            if (string.IsNullOrWhiteSpace(preservePatternsJson))
            {
                return DefaultPatterns;
            }

            try
            {
                var parsed = JsonSerializer.Deserialize<List<string>>(preservePatternsJson);
                if (parsed == null)
                {
                    return DefaultPatterns;
                }

                return parsed
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch
            {
                return DefaultPatterns;
            }
        }

        public bool IsMatch(string relativePath, string? preservePatternsJson, bool isDirectory = false)
        {
            var patterns = ParsePatterns(preservePatternsJson);
            return IsMatch(relativePath, patterns, isDirectory);
        }

        public bool IsMatch(string relativePath, IEnumerable<string> patterns, bool isDirectory = false)
        {
            var normalizedPath = NormalizePath(relativePath);
            if (string.IsNullOrEmpty(normalizedPath) || patterns == null)
            {
                return false;
            }

            foreach (var rawPattern in patterns)
            {
                if (string.IsNullOrWhiteSpace(rawPattern))
                {
                    continue;
                }

                if (MatchesSinglePattern(normalizedPath, rawPattern, isDirectory))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesSinglePattern(string normalizedPath, string rawPattern, bool isDirectory)
        {
            var pattern = rawPattern.Trim().Replace('\\', '/');
            while (pattern.StartsWith("./", StringComparison.Ordinal))
            {
                pattern = pattern[2..];
            }

            pattern = pattern.TrimStart('/');
            if (string.IsNullOrEmpty(pattern))
            {
                return false;
            }

            // 处理目录尾斜杠，例如 "logs/" 等价于目录 "logs" 及 "logs/**"
            if (pattern.EndsWith('/'))
            {
                var dirPrefix = pattern.TrimEnd('/');
                if (string.IsNullOrEmpty(dirPrefix))
                {
                    return false;
                }

                if (isDirectory && MatchGlob(normalizedPath, dirPrefix))
                {
                    return true;
                }

                return MatchGlob(normalizedPath, $"{dirPrefix}/**");
            }

            // 处理 "dir/**"：除匹配 dir 下所有文件/子目录外，在文件树中查看 dir 目录本身时也应标记为受保护
            if (isDirectory && pattern.EndsWith("/**", StringComparison.Ordinal))
            {
                var dirPrefix = pattern[..^3];
                if (!string.IsNullOrEmpty(dirPrefix) && MatchGlob(normalizedPath, dirPrefix))
                {
                    return true;
                }
            }

            return MatchGlob(normalizedPath, pattern);
        }

        private static bool MatchGlob(string normalizedPath, string pattern)
        {
            var regexPattern = ConvertGlobToRegex(pattern);
            return Regex.IsMatch(
                normalizedPath,
                regexPattern,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        internal static string ConvertGlobToRegex(string glob)
        {
            var sb = new StringBuilder("^");
            var i = 0;

            while (i < glob.Length)
            {
                if (glob[i] == '*')
                {
                    var isDoubleStar = i + 1 < glob.Length && glob[i + 1] == '*';
                    if (isDoubleStar)
                    {
                        // 合并连续的 *（如 ***）
                        while (i < glob.Length && glob[i] == '*')
                        {
                            i++;
                        }

                        if (i < glob.Length && glob[i] == '/')
                        {
                            // "**/": 匹配零级或多级目录
                            sb.Append("(?:.+/)?");
                            i++;
                        }
                        else if (sb.Length >= 2 && sb[^1] == '/')
                        {
                            // ".../**" 在结尾：前一个 '/' 已经写入，要求匹配至少一个字符（目录本身在上层 isDirectory 分支处理）
                            sb.Append(".+");
                        }
                        else
                        {
                            // 独立 "**" 或 "**suffix"
                            sb.Append(".*");
                        }
                    }
                    else
                    {
                        // 单级通配 '*'，不跨 '/'
                        sb.Append("[^/]*");
                        i++;
                    }
                }
                else if (glob[i] == '?')
                {
                    // 单字符通配 '?'，不跨 '/'
                    sb.Append("[^/]");
                    i++;
                }
                else
                {
                    sb.Append(Regex.Escape(glob[i].ToString()));
                    i++;
                }
            }

            sb.Append('$');
            return sb.ToString();
        }

        private static string NormalizePath(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            var normalized = relativePath.Trim().Replace('\\', '/');
            while (normalized.StartsWith("./", StringComparison.Ordinal))
            {
                normalized = normalized[2..];
            }

            return normalized.Trim('/');
        }
    }
}
