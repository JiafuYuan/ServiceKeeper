using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Volo.Abp.DependencyInjection;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 升级保留白名单匹配器（M2 用于配置树标记，M3 升级引擎直接复用）
    /// 支持标准 glob：*（单级）、**（跨级，含零级或多级）、?（单字符）、目录尾斜杠、Windows 大小写不敏感。
    /// 采用线性/多项式时间复杂度 O(N*M) 非回溯 DP 匹配，彻底消除正则回溯 ReDoS 风险。
    /// </summary>
    public interface IPreservePatternMatcher
    {
        IReadOnlyList<string> ParsePatterns(string? preservePatternsJson);

        bool IsMatch(string relativePath, IEnumerable<string> patterns, bool isDirectory = false);

        bool IsMatch(string relativePath, string? preservePatternsJson, bool isDirectory = false);
    }

    public class PreservePatternMatcher : IPreservePatternMatcher, ITransientDependency
    {
        public const int MaxPatternLength = 256;
        public const int MaxPatternCount = 100;
        public const int MaxJsonCacheEntries = 256;
        public const int MaxRuleCacheEntries = 512;

        private static readonly IReadOnlyList<string> DefaultPatterns =
        [
            "appsettings.json",
            "appsettings.*.json",
            "logs/**",
            "data/**"
        ];

        private static readonly ConcurrentDictionary<string, CompiledPatternSet> JsonCache = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, CompiledRule?> RuleCache = new(StringComparer.Ordinal);
        private static readonly CompiledPatternSet DefaultPatternSet = CompilePatternList(DefaultPatterns);

        public IReadOnlyList<string> ParsePatterns(string? preservePatternsJson)
        {
            return GetOrCompilePatternSet(preservePatternsJson).RawPatterns;
        }

        public bool IsMatch(string relativePath, string? preservePatternsJson, bool isDirectory = false)
        {
            var normalizedPath = NormalizePath(relativePath);
            if (string.IsNullOrEmpty(normalizedPath))
            {
                return false;
            }

            var compiledSet = GetOrCompilePatternSet(preservePatternsJson);
            return MatchesCompiledRules(normalizedPath, compiledSet.Rules, isDirectory);
        }

        public bool IsMatch(string relativePath, IEnumerable<string> patterns, bool isDirectory = false)
        {
            var normalizedPath = NormalizePath(relativePath);
            if (string.IsNullOrEmpty(normalizedPath) || patterns == null)
            {
                return false;
            }

            var processedCount = 0;
            foreach (var rawPattern in patterns)
            {
                if (string.IsNullOrWhiteSpace(rawPattern))
                {
                    continue;
                }

                var trimmed = rawPattern.Trim();
                if (trimmed.Length > MaxPatternLength)
                {
                    continue;
                }

                processedCount++;
                if (processedCount > MaxPatternCount)
                {
                    break;
                }

                var rule = GetOrCompileSingleRule(trimmed);
                if (rule != null && MatchesCompiledRule(normalizedPath, rule, isDirectory))
                {
                    return true;
                }
            }

            return false;
        }

        internal static bool MatchGlob(string normalizedPath, string pattern)
        {
            if (string.IsNullOrEmpty(normalizedPath) || string.IsNullOrEmpty(pattern) || pattern.Length > MaxPatternLength)
            {
                return false;
            }

            var normalizedPattern = NormalizeGlobPattern(pattern);
            if (string.IsNullOrEmpty(normalizedPattern))
            {
                return false;
            }

            var tokens = TokenizeGlob(normalizedPattern);
            return MatchTokens(normalizedPath, tokens);
        }

        private static CompiledPatternSet GetOrCompilePatternSet(string? preservePatternsJson)
        {
            if (string.IsNullOrWhiteSpace(preservePatternsJson))
            {
                return DefaultPatternSet;
            }

            if (JsonCache.TryGetValue(preservePatternsJson, out var cached))
            {
                return cached;
            }

            CompiledPatternSet compiled;
            try
            {
                var parsed = JsonSerializer.Deserialize<List<string>>(preservePatternsJson);
                if (parsed == null)
                {
                    return DefaultPatternSet;
                }

                var cleaned = parsed
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .Where(p => p.Length <= MaxPatternLength)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(MaxPatternCount)
                    .ToList();

                compiled = CompilePatternList(cleaned);
            }
            catch
            {
                return DefaultPatternSet;
            }

            if (JsonCache.Count >= MaxJsonCacheEntries)
            {
                JsonCache.Clear();
            }

            JsonCache[preservePatternsJson] = compiled;
            return compiled;
        }

        private static CompiledPatternSet CompilePatternList(IReadOnlyList<string> patterns)
        {
            var rules = new List<CompiledRule>(patterns.Count);
            foreach (var p in patterns)
            {
                var compiled = GetOrCompileSingleRule(p);
                if (compiled != null)
                {
                    rules.Add(compiled);
                }
            }

            return new CompiledPatternSet(patterns, rules);
        }

        private static CompiledRule? GetOrCompileSingleRule(string trimmedPattern)
        {
            if (trimmedPattern.Length == 0 || trimmedPattern.Length > MaxPatternLength)
            {
                return null;
            }

            if (RuleCache.TryGetValue(trimmedPattern, out var cached))
            {
                return cached;
            }

            var compiled = CompileSingleRule(trimmedPattern);
            if (RuleCache.Count >= MaxRuleCacheEntries)
            {
                RuleCache.Clear();
            }

            RuleCache[trimmedPattern] = compiled;
            return compiled;
        }

        private static CompiledRule? CompileSingleRule(string rawPattern)
        {
            var pattern = rawPattern.Trim().Replace('\\', '/');
            while (pattern.StartsWith("./", StringComparison.Ordinal))
            {
                pattern = pattern[2..];
            }

            pattern = CollapseSlashes(pattern).TrimStart('/');
            if (string.IsNullOrEmpty(pattern))
            {
                return null;
            }

            // 处理目录尾斜杠，例如 "logs/" 等价于目录 "logs" 及 "logs/**"
            if (pattern.EndsWith('/'))
            {
                var dirPrefix = NormalizeGlobPattern(pattern.TrimEnd('/'));
                if (string.IsNullOrEmpty(dirPrefix))
                {
                    return null;
                }

                var dirTokens = TokenizeGlob(dirPrefix);
                var subTreeTokens = TokenizeGlob(NormalizeGlobPattern($"{dirPrefix}/**"));
                return new CompiledRule(subTreeTokens, dirTokens);
            }

            var normalized = NormalizeGlobPattern(pattern);
            if (string.IsNullOrEmpty(normalized))
            {
                return null;
            }

            // 处理 "dir/**"：除匹配 dir 下所有文件/子目录外，在文件树中查看 dir 目录本身时也应标记为受保护
            GlobToken[]? directoryPrefixTokens = null;
            if (normalized.EndsWith("/**", StringComparison.Ordinal))
            {
                var dirPrefix = normalized[..^3];
                if (!string.IsNullOrEmpty(dirPrefix))
                {
                    directoryPrefixTokens = TokenizeGlob(dirPrefix);
                }
            }

            var mainTokens = TokenizeGlob(normalized);
            return new CompiledRule(mainTokens, directoryPrefixTokens);
        }

        private static bool MatchesCompiledRules(
            string normalizedPath,
            IReadOnlyList<CompiledRule> rules,
            bool isDirectory)
        {
            for (var i = 0; i < rules.Count; i++)
            {
                if (MatchesCompiledRule(normalizedPath, rules[i], isDirectory))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesCompiledRule(string normalizedPath, CompiledRule rule, bool isDirectory)
        {
            if (isDirectory && rule.DirectoryPrefixTokens != null &&
                MatchTokens(normalizedPath, rule.DirectoryPrefixTokens))
            {
                return true;
            }

            return MatchTokens(normalizedPath, rule.MainTokens);
        }

        /// <summary>
        /// 规范化 glob 模式：折叠重复 '/'、3+ 连续 '*' -> '**'、以及重复的 '**/**' 段。
        /// </summary>
        internal static string NormalizeGlobPattern(string rawPattern)
        {
            if (string.IsNullOrWhiteSpace(rawPattern))
            {
                return string.Empty;
            }

            var s = CollapseSlashes(rawPattern.Trim().Replace('\\', '/'));
            while (s.StartsWith("./", StringComparison.Ordinal))
            {
                s = s[2..];
            }

            s = s.TrimStart('/');
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            // 1. 折叠超过 2 个的连续 '*' 为 '**'
            var starCollapsed = new StringBuilder(s.Length);
            var starRun = 0;
            for (var i = 0; i < s.Length; i++)
            {
                if (s[i] == '*')
                {
                    starRun++;
                    if (starRun <= 2)
                    {
                        starCollapsed.Append('*');
                    }
                }
                else
                {
                    starRun = 0;
                    starCollapsed.Append(s[i]);
                }
            }

            // 2. 折叠连续的 '**' 路径段（如 "**/**/x" -> "**/x"，"a/**/**/**" -> "a/**"）
            var segments = starCollapsed.ToString().Split('/');
            var merged = new List<string>(segments.Length);
            foreach (var seg in segments)
            {
                if (seg == "**" && merged.Count > 0 && merged[^1] == "**")
                {
                    continue;
                }

                merged.Add(seg);
            }

            return string.Join('/', merged);
        }

        private static GlobToken[] TokenizeGlob(string normalizedPattern)
        {
            var tokens = new List<GlobToken>(normalizedPattern.Length);
            var i = 0;

            while (i < normalizedPattern.Length)
            {
                var ch = normalizedPattern[i];
                if (ch == '*')
                {
                    var isDoubleStar = i + 1 < normalizedPattern.Length && normalizedPattern[i + 1] == '*';
                    if (isDoubleStar)
                    {
                        var precededByBoundary = i == 0 || normalizedPattern[i - 1] == '/';
                        while (i < normalizedPattern.Length && normalizedPattern[i] == '*')
                        {
                            i++;
                        }

                        if (precededByBoundary && i < normalizedPattern.Length && normalizedPattern[i] == '/')
                        {
                            // "**/": 匹配零级或多级完整目录段
                            tokens.Add(new GlobToken(GlobTokenKind.DoubleStarSlash, '\0'));
                            i++;
                        }
                        else if (i == normalizedPattern.Length &&
                                 tokens.Count > 0 &&
                                 tokens[^1].Kind == GlobTokenKind.Literal &&
                                 tokens[^1].Char == '/')
                        {
                            // ".../**" 结尾：替换前一个 '/' 为匹配 '/' + 至少一个任意字符（目录本身由 DirectoryPrefixTokens 处理）
                            tokens[^1] = new GlobToken(GlobTokenKind.SlashDoubleStarEnd, '\0');
                        }
                        else
                        {
                            // 独立 "**" 或内嵌 "**"
                            tokens.Add(new GlobToken(GlobTokenKind.DoubleStarAny, '\0'));
                        }
                    }
                    else
                    {
                        // 单级通配 '*'，不跨 '/'
                        tokens.Add(new GlobToken(GlobTokenKind.SingleStar, '\0'));
                        i++;
                    }
                }
                else if (ch == '?')
                {
                    // 单字符通配 '?'，不跨 '/'
                    tokens.Add(new GlobToken(GlobTokenKind.SingleChar, '\0'));
                    i++;
                }
                else
                {
                    tokens.Add(new GlobToken(GlobTokenKind.Literal, char.ToUpperInvariant(ch)));
                    i++;
                }
            }

            return tokens.ToArray();
        }

        /// <summary>
        /// O(M * N) 非回溯双行动态规划匹配器（无正则、无指数级回溯）。
        /// </summary>
        private static bool MatchTokens(string path, GlobToken[] tokens)
        {
            var n = path.Length;
            var dp = new bool[n + 1];
            var next = new bool[n + 1];
            dp[0] = true;

            for (var t = 0; t < tokens.Length; t++)
            {
                Array.Clear(next, 0, next.Length);
                var token = tokens[t];

                switch (token.Kind)
                {
                    case GlobTokenKind.Literal:
                    {
                        var target = token.Char;
                        for (var j = 0; j < n; j++)
                        {
                            if (dp[j] && char.ToUpperInvariant(path[j]) == target)
                            {
                                next[j + 1] = true;
                            }
                        }

                        break;
                    }
                    case GlobTokenKind.SingleChar:
                    {
                        for (var j = 0; j < n; j++)
                        {
                            if (dp[j] && path[j] != '/')
                            {
                                next[j + 1] = true;
                            }
                        }

                        break;
                    }
                    case GlobTokenKind.SingleStar:
                    {
                        var reachable = false;
                        for (var j = 0; j <= n; j++)
                        {
                            if (dp[j])
                            {
                                reachable = true;
                            }

                            next[j] = reachable;
                            if (j < n && path[j] == '/')
                            {
                                reachable = false;
                            }
                        }

                        break;
                    }
                    case GlobTokenKind.DoubleStarSlash:
                    {
                        var seenStart = false;
                        for (var j = 0; j <= n; j++)
                        {
                            if (dp[j])
                            {
                                next[j] = true;
                            }

                            if (j < n)
                            {
                                if (seenStart && path[j] == '/')
                                {
                                    next[j + 1] = true;
                                }

                                if (dp[j])
                                {
                                    seenStart = true;
                                }
                            }
                        }

                        break;
                    }
                    case GlobTokenKind.SlashDoubleStarEnd:
                    {
                        var afterSlash = false;
                        for (var j = 0; j < n; j++)
                        {
                            if (afterSlash)
                            {
                                next[j + 1] = true;
                            }

                            if (dp[j] && path[j] == '/')
                            {
                                afterSlash = true;
                            }
                        }

                        break;
                    }
                    case GlobTokenKind.DoubleStarAny:
                    {
                        var reachable = false;
                        for (var j = 0; j <= n; j++)
                        {
                            if (dp[j])
                            {
                                reachable = true;
                            }

                            next[j] = reachable;
                        }

                        break;
                    }
                }

                // 提前剪枝：若当前步没有任何可达状态，立即返回 false
                var anyReachable = false;
                for (var j = 0; j <= n; j++)
                {
                    if (next[j])
                    {
                        anyReachable = true;
                        break;
                    }
                }

                if (!anyReachable)
                {
                    return false;
                }

                (dp, next) = (next, dp);
            }

            return dp[n];
        }

        private static string CollapseSlashes(string input)
        {
            if (!input.Contains("//", StringComparison.Ordinal))
            {
                return input;
            }

            var sb = new StringBuilder(input.Length);
            var prevSlash = false;
            for (var i = 0; i < input.Length; i++)
            {
                var c = input[i];
                if (c == '/')
                {
                    if (!prevSlash)
                    {
                        sb.Append('/');
                        prevSlash = true;
                    }
                }
                else
                {
                    sb.Append(c);
                    prevSlash = false;
                }
            }

            return sb.ToString();
        }

        private static string NormalizePath(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            var normalized = CollapseSlashes(relativePath.Trim().Replace('\\', '/'));
            while (normalized.StartsWith("./", StringComparison.Ordinal))
            {
                normalized = normalized[2..];
            }

            return normalized.Trim('/');
        }

        private enum GlobTokenKind : byte
        {
            Literal,
            SingleChar,
            SingleStar,
            DoubleStarSlash,
            SlashDoubleStarEnd,
            DoubleStarAny
        }

        private readonly record struct GlobToken(GlobTokenKind Kind, char Char);

        private sealed class CompiledRule
        {
            public CompiledRule(GlobToken[] mainTokens, GlobToken[]? directoryPrefixTokens)
            {
                MainTokens = mainTokens;
                DirectoryPrefixTokens = directoryPrefixTokens;
            }

            public GlobToken[] MainTokens { get; }

            public GlobToken[]? DirectoryPrefixTokens { get; }
        }

        private sealed class CompiledPatternSet
        {
            public CompiledPatternSet(IReadOnlyList<string> rawPatterns, IReadOnlyList<CompiledRule> rules)
            {
                RawPatterns = rawPatterns;
                Rules = rules;
            }

            public IReadOnlyList<string> RawPatterns { get; }

            public IReadOnlyList<CompiledRule> Rules { get; }
        }
    }
}
