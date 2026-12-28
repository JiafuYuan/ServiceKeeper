using SqlSugar;
using Xunit;
using Yi.Framework.SqlSugarCore;

namespace ServiceKeeper.Tests;

public class SqliteConnectionStringHelperTests
{
    [Fact]
    public void NormalizeAndEnsureDirectory_ResolvesRelativePathAgainstBaseDirAndCreatesDirectory()
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-test-{Guid.NewGuid():N}");
        try
        {
            var normalized = SqliteConnectionStringHelper.NormalizeAndEnsureDirectory(
                "DataSource=data/servicekeeper.db",
                tempBase);

            var expectedPath = Path.GetFullPath(Path.Combine(tempBase, "data", "servicekeeper.db"));
            Assert.Equal($"DataSource={expectedPath}", normalized);
            Assert.True(Directory.Exists(Path.GetDirectoryName(expectedPath)));
        }
        finally
        {
            if (Directory.Exists(tempBase))
            {
                Directory.Delete(tempBase, recursive: true);
            }
        }
    }

    [Fact]
    public void NormalizeAndEnsureDirectory_SupportsDataSourceWithSpaceAndPreservesExtraParameters()
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-test-{Guid.NewGuid():N}");
        try
        {
            var normalized = SqliteConnectionStringHelper.NormalizeAndEnsureDirectory(
                "Data Source=nested/sub/app.db;Cache=Shared;Pooling=True",
                tempBase);

            var expectedPath = Path.GetFullPath(Path.Combine(tempBase, "nested", "sub", "app.db"));
            Assert.Equal($"Data Source={expectedPath};Cache=Shared;Pooling=True", normalized);
            Assert.True(Directory.Exists(Path.GetDirectoryName(expectedPath)));
        }
        finally
        {
            if (Directory.Exists(tempBase))
            {
                Directory.Delete(tempBase, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData("DataSource=:memory:")]
    [InlineData("Data Source=:memory:;Cache=Shared")]
    [InlineData("DataSource=file::memory:?cache=shared")]
    [InlineData("DataSource=temp.db;Mode=Memory")]
    public void NormalizeAndEnsureDirectory_SkipsInMemoryDatabases(string connStr)
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-mem-{Guid.NewGuid():N}");
        var normalized = SqliteConnectionStringHelper.NormalizeAndEnsureDirectory(connStr, tempBase);

        Assert.Equal(connStr, normalized);
        Assert.False(Directory.Exists(tempBase));
    }

    [Fact]
    public void EnsureWalAndBusyTimeout_EnablesWalModeAndBusyTimeoutOnRealSqliteFile()
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-wal-{Guid.NewGuid():N}");
        try
        {
            var connStr = SqliteConnectionStringHelper.NormalizeAndEnsureDirectory(
                "DataSource=data/wal-test.db",
                tempBase);

            using var db = new SqlSugarClient(new ConnectionConfig
            {
                DbType = DbType.Sqlite,
                ConnectionString = connStr,
                IsAutoCloseConnection = false
            });

            SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(db, 5000);

            var journalMode = db.Ado.GetString("PRAGMA journal_mode;");
            var busyTimeout = db.Ado.GetInt("PRAGMA busy_timeout;");

            Assert.Equal("wal", journalMode, ignoreCase: true);
            Assert.Equal(5000, busyTimeout);

            db.Ado.Close();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        }
        finally
        {
            if (Directory.Exists(tempBase))
            {
                Directory.Delete(tempBase, recursive: true);
            }
        }
    }

    [Fact]
    public void BuildBackupFilePath_RootsBackupUnderBaseDirectoryDatabaseBackup()
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-bkp-{Guid.NewGuid():N}");
        var ts = new DateTime(2026, 12, 26, 18, 30, 45);

        var path = SqliteConnectionStringHelper.BuildBackupFilePath("main", tempBase, ts);

        var expected = Path.Combine(tempBase, "database_backup", "20261226_183045_main.db");
        Assert.Equal(expected, path);
        Assert.True(Path.IsPathFullyQualified(path));
    }

    [Fact]
    public void ConfigureSqliteConnectionConfig_AppliesBusyTimeoutAndWalAcrossOriginalAndCopyNewClients()
    {
        var tempBase = Path.Combine(Path.GetTempPath(), $"sk-sqlite-copynew-{Guid.NewGuid():N}");
        try
        {
            var config = new ConnectionConfig
            {
                DbType = DbType.Sqlite,
                ConnectionString = "DataSource=data/copynew-test.db",
                IsAutoCloseConnection = true
            };

            SqliteConnectionStringHelper.ConfigureSqliteConnectionConfig(config, 5000, tempBase);

            using var db = new SqlSugarClient(config);
            SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(db, 5000);
            SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(db, 5000);

            var mainBusyTimeout = db.Ado.GetInt("PRAGMA busy_timeout;");
            var mainJournalMode = db.Ado.GetString("PRAGMA journal_mode;");
            Assert.Equal(5000, mainBusyTimeout);
            Assert.Equal("wal", mainJournalMode, ignoreCase: true);

            using var copiedDb = db.CopyNew();
            var copiedBusyTimeout = copiedDb.Ado.GetInt("PRAGMA busy_timeout;");
            var copiedJournalMode = copiedDb.Ado.GetString("PRAGMA journal_mode;");
            Assert.Equal(5000, copiedBusyTimeout);
            Assert.Equal("wal", copiedJournalMode, ignoreCase: true);

            // 验证 SQLite 备份文件能正常落盘到基于 baseDir 的 database_backup 路径
            var backupPath = SqliteConnectionStringHelper.BuildBackupFilePath(
                db.Ado.Connection.Database,
                tempBase);
            Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
            db.DbMaintenance.BackupDataBase(null, backupPath);
            Assert.True(File.Exists(backupPath), $"Expected SQLite backup file at {backupPath}");

            copiedDb.Ado.Close();
            db.Ado.Close();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        }
        finally
        {
            if (Directory.Exists(tempBase))
            {
                Directory.Delete(tempBase, recursive: true);
            }
        }
    }
}
