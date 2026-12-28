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
}
