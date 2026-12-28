using System.Diagnostics;
using System.Text.Json;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;

namespace ServiceKeeper.Tests;

public class PreservePatternMatcherTests
{
    private readonly PreservePatternMatcher _matcher = new();

    [Theory]
    [InlineData("appsettings.json", false, true)]
    [InlineData("AppSettings.JSON", false, true)]
    [InlineData("appsettings.Production.json", false, true)]
    [InlineData("appsettings.Development.Local.json", false, true)]
    [InlineData("logs/stdout.log", false, true)]
    [InlineData(@"LOGS\2026\12\stdout.log", false, true)]
    [InlineData("logs", true, true)]
    [InlineData("logs/2026", true, true)]
    [InlineData("data/servicekeeper.db", false, true)]
    [InlineData("data/sub/cache/item.dat", false, true)]
    [InlineData("data", true, true)]
    public void DefaultPatterns_MatchesExpectedFilesAndDirectories(string relativePath, bool isDirectory, bool expected)
    {
        var matched = _matcher.IsMatch(relativePath, ManagedServiceEntity.DefaultPreservePatternsJson, isDirectory);
        Assert.Equal(expected, matched);
    }

    [Theory]
    [InlineData("MyApp.exe", false)]
    [InlineData("MyApp.dll", false)]
    [InlineData("sub/appsettings.json", false)]
    [InlineData("sub/appsettings.Production.json", false)]
    [InlineData("appsettings.json.bak", false)]
    [InlineData("logs2/stdout.log", false)]
    [InlineData("data_backup/file.db", false)]
    [InlineData("app/logs/stdout.log", false)]
    [InlineData("logs", false)]
    public void DefaultPatterns_DoesNotMatchUnprotectedPaths(string relativePath, bool isDirectory)
    {
        var matched = _matcher.IsMatch(relativePath, ManagedServiceEntity.DefaultPreservePatternsJson, isDirectory);
        Assert.False(matched);
    }

    [Fact]
    public void CustomPatterns_SupportsTrailingSlash_DoubleStar_AndSingleCharWildcard()
    {
        var patterns = new[]
        {
            "custom-dir/",
            "config/?.json",
            "**/secrets.yaml",
            "a/**/target.conf"
        };

        // 目录尾斜杠
        Assert.True(_matcher.IsMatch("custom-dir", patterns, isDirectory: true));
        Assert.True(_matcher.IsMatch("custom-dir/file.txt", patterns, isDirectory: false));
        Assert.True(_matcher.IsMatch("custom-dir/a/b/c.txt", patterns, isDirectory: false));
        Assert.False(_matcher.IsMatch("custom-dir2/file.txt", patterns, isDirectory: false));

        // 单字符 '?' 且不跨 '/'
        Assert.True(_matcher.IsMatch("config/a.json", patterns));
        Assert.True(_matcher.IsMatch("CONFIG/9.JSON", patterns));
        Assert.False(_matcher.IsMatch("config/ab.json", patterns));
        Assert.False(_matcher.IsMatch("config/a/b.json", patterns));

        // 跨级 '**'（零级与多级）
        Assert.True(_matcher.IsMatch("secrets.yaml", patterns));
        Assert.True(_matcher.IsMatch("env/secrets.yaml", patterns));
        Assert.True(_matcher.IsMatch("env/prod/secrets.yaml", patterns));

        Assert.True(_matcher.IsMatch("a/target.conf", patterns));
        Assert.True(_matcher.IsMatch("a/x/target.conf", patterns));
        Assert.True(_matcher.IsMatch("a/x/y/target.conf", patterns));
        Assert.False(_matcher.IsMatch("ab/target.conf", patterns));
    }

    [Fact]
    public void ParsePatterns_EmptyJsonArrayReturnsEmpty_NullReturnsDefaults()
    {
        Assert.Empty(_matcher.ParsePatterns("[]"));
        Assert.Equal(4, _matcher.ParsePatterns(null).Count);
        Assert.Equal(4, _matcher.ParsePatterns("   ").Count);
    }

    [Fact]
    public void MatchGlob_PathologicalReDoSPatterns_CompleteUnder50MsWithoutBacktracking()
    {
        // 预热 JIT，避免首次编译耗时干扰计时
        _ = _matcher.IsMatch("warmup/file.txt", new[] { "**/x", "*a*b" });

        // QA 复现用例 1: ("**/" * 16) + "x" 匹配 ("a/" * 18) + "b"
        var pattern1 = string.Concat(Enumerable.Repeat("**/", 16)) + "x";
        var path1 = string.Concat(Enumerable.Repeat("a/", 18)) + "b";

        var sw1 = Stopwatch.StartNew();
        var match1 = _matcher.IsMatch(path1, new[] { pattern1 });
        sw1.Stop();

        Assert.False(match1);
        Assert.True(sw1.ElapsedMilliseconds < 50, $"用例1耗时 {sw1.ElapsedMilliseconds} ms，超过 50 ms 上限");

        // QA 复现用例 2: ("*a" * 20) + "*b" 匹配 ("a" * 25) + "c"
        var pattern2 = string.Concat(Enumerable.Repeat("*a", 20)) + "*b";
        var path2 = new string('a', 25) + "c";

        var sw2 = Stopwatch.StartNew();
        var match2 = _matcher.IsMatch(path2, new[] { pattern2 });
        sw2.Stop();

        Assert.False(match2);
        Assert.True(sw2.ElapsedMilliseconds < 50, $"用例2耗时 {sw2.ElapsedMilliseconds} ms，超过 50 ms 上限");

        // 不可折叠的交替跨级通配用例: ("**/a/" * 8) + "x" 匹配 ("a/" * 18) + "b"
        var pattern3 = string.Concat(Enumerable.Repeat("**/a/", 8)) + "x";
        var sw3 = Stopwatch.StartNew();
        var match3 = _matcher.IsMatch(path1, new[] { pattern3 });
        sw3.Stop();

        Assert.False(match3);
        Assert.True(sw3.ElapsedMilliseconds < 50, $"用例3耗时 {sw3.ElapsedMilliseconds} ms，超过 50 ms 上限");
    }

    [Fact]
    public void PatternLimits_EnforcesMaxLength256AndMaxCount100()
    {
        var exactLimitPattern = new string('a', PreservePatternMatcher.MaxPatternLength);
        var overLimitPattern = new string('b', PreservePatternMatcher.MaxPatternLength + 1);

        var json = JsonSerializer.Serialize(new[] { exactLimitPattern, overLimitPattern });
        var parsed = _matcher.ParsePatterns(json);
        Assert.Single(parsed);
        Assert.Equal(exactLimitPattern, parsed[0]);
        Assert.True(_matcher.IsMatch(exactLimitPattern, new[] { exactLimitPattern }));
        Assert.False(_matcher.IsMatch(overLimitPattern, new[] { overLimitPattern }));

        var manyPatterns = Enumerable.Range(1, 150).Select(i => $"file_{i:D3}.json").ToList();
        var parsedMany = _matcher.ParsePatterns(JsonSerializer.Serialize(manyPatterns));
        Assert.Equal(PreservePatternMatcher.MaxPatternCount, parsedMany.Count);
        Assert.True(_matcher.IsMatch("file_100.json", manyPatterns));
        Assert.False(_matcher.IsMatch("file_101.json", manyPatterns));
    }
}
