using System.Data;
using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Xunit;
using Yi.Abp.Domain.Entities;
using Yi.Abp.SqlSugarCore.Migrations;
using Yi.Framework.SqlSugarCore;

namespace ServiceKeeper.Tests;

/// <summary>
/// 真实 SQLite 旧库 Sk_ManagedService.NormalizedServiceName 迁移与启动幂等回填测试
/// </summary>
public class ManagedServiceNormalizedNameMigrationTests : IDisposable
{
    private readonly string _tempDir;
    private readonly List<SqlSugarClient> _clients = new();

    public ManagedServiceNormalizedNameMigrationTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-migration-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        foreach (var client in _clients)
        {
            try
            {
                client.Ado.Close();
                client.Dispose();
            }
            catch
            {
                // 忽略测试清理阶段关闭异常
            }
        }

        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDir))
        {
            try
            {
                Directory.Delete(_tempDir, recursive: true);
            }
            catch
            {
                // 忽略瞬时句柄延迟释放
            }
        }
    }

    private SqlSugarClient CreateSqliteClient(string dbFileName)
    {
        var config = new ConnectionConfig
        {
            DbType = SqlSugar.DbType.Sqlite,
            ConnectionString = $"DataSource=data/{dbFileName}",
            IsAutoCloseConnection = true,
            ConfigureExternalServices = new ConfigureExternalServices
            {
                EntityService = (propertyInfo, columnInfo) =>
                {
                    if (new NullabilityInfoContext().Create(propertyInfo).WriteState is NullabilityState.Nullable)
                    {
                        columnInfo.IsNullable = true;
                    }

                    if (propertyInfo.Name == nameof(IHasConcurrencyStamp.ConcurrencyStamp))
                    {
                        columnInfo.IsEnableUpdateVersionValidation = true;
                    }

                    if (propertyInfo.PropertyType == typeof(ExtraPropertyDictionary))
                    {
                        columnInfo.IsIgnore = true;
                    }

                    if (propertyInfo.Name == nameof(Entity<object>.Id))
                    {
                        columnInfo.IsPrimarykey = true;
                    }
                }
            }
        };

        SqliteConnectionStringHelper.ConfigureSqliteConnectionConfig(config, 5000, _tempDir);
        var db = new SqlSugarClient(config);
        SqliteConnectionStringHelper.AttachBusyTimeoutOnOpen(db, 5000);
        SqliteConnectionStringHelper.EnsureWalAndBusyTimeout(db, 5000);
        _clients.Add(db);
        return db;
    }

    /// <summary>
    /// 模拟 M1 早期旧库结构：存在 Sk_ManagedService 表与原 ServiceName 唯一索引，但无 NormalizedServiceName 列与索引
    /// </summary>
    private static async Task CreateLegacyManagedServiceTableAsync(ISqlSugarClient db)
    {
        const string sql = """
            CREATE TABLE Sk_ManagedService (
                Id VARCHAR(36) NOT NULL PRIMARY KEY,
                ServiceName VARCHAR(64) NOT NULL,
                DisplayName VARCHAR(128) NOT NULL,
                Description VARCHAR(500) NULL,
                WorkDirectory VARCHAR(512) NOT NULL,
                ExecutablePath VARCHAR(512) NOT NULL,
                Arguments VARCHAR(1000) NULL,
                StdoutLogPath VARCHAR(512) NOT NULL,
                StderrLogPath VARCHAR(512) NOT NULL,
                PreservePatternsJson TEXT NOT NULL,
                StopTimeoutSeconds INTEGER NOT NULL,
                HealthCheckSeconds INTEGER NOT NULL,
                AutoRollbackOnFail INTEGER NOT NULL,
                MonitorEnabled INTEGER NOT NULL,
                CurrentVersion VARCHAR(64) NULL,
                LastKnownStatus INTEGER NOT NULL,
                LastPid INTEGER NULL,
                LastCheckTime TEXT NULL,
                LastStartTime TEXT NULL,
                IsDeleted INTEGER NOT NULL,
                CreationTime TEXT NOT NULL,
                CreatorId VARCHAR(36) NULL,
                LastModificationTime TEXT NULL,
                LastModifierId VARCHAR(36) NULL
            );
            CREATE UNIQUE INDEX uk_Sk_ManagedService_ServiceName ON Sk_ManagedService (ServiceName ASC);
            """;

        await db.Ado.ExecuteCommandAsync(sql);
    }

    private static async Task InsertLegacyRowAsync(
        ISqlSugarClient db,
        Guid id,
        string serviceName,
        bool isDeleted = false,
        DateTime? creationTime = null)
    {
        const string sql = """
            INSERT INTO Sk_ManagedService (
                Id, ServiceName, DisplayName, WorkDirectory, ExecutablePath,
                StdoutLogPath, StderrLogPath, PreservePatternsJson,
                StopTimeoutSeconds, HealthCheckSeconds, AutoRollbackOnFail, MonitorEnabled,
                LastKnownStatus, IsDeleted, CreationTime
            ) VALUES (
                @id, @serviceName, @displayName, @workDir, @exePath,
                @stdout, @stderr, @patterns,
                30, 15, 1, 1,
                1, @isDeleted, @creationTime
            );
            """;

        await db.Ado.ExecuteCommandAsync(
            sql,
            new SugarParameter("@id", id.ToString()),
            new SugarParameter("@serviceName", serviceName),
            new SugarParameter("@displayName", $"{serviceName} Display"),
            new SugarParameter("@workDir", @"D:\Apps\Demo"),
            new SugarParameter("@exePath", "Demo.exe"),
            new SugarParameter("@stdout", @"D:\Apps\Demo\logs\stdout.log"),
            new SugarParameter("@stderr", @"D:\Apps\Demo\logs\stderr.log"),
            new SugarParameter("@patterns", ManagedServiceEntity.DefaultPreservePatternsJson),
            new SugarParameter("@isDeleted", isDeleted ? 1 : 0),
            new SugarParameter("@creationTime", (creationTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss")));
    }

    private static async Task<Dictionary<string, string?>> ReadRawNormalizedNamesByIdAsync(ISqlSugarClient db)
    {
        var table = await db.Ado.GetDataTableAsync("SELECT Id, NormalizedServiceName FROM Sk_ManagedService");
        var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in table.Rows)
        {
            var id = Convert.ToString(row["Id"])!;
            var normalized = row["NormalizedServiceName"] == DBNull.Value
                ? null
                : Convert.ToString(row["NormalizedServiceName"]);
            result[id] = normalized;
        }

        return result;
    }

    private static async Task<bool> HasUniqueIndexAsync(ISqlSugarClient db, string indexName)
    {
        var table = await db.Ado.GetDataTableAsync("PRAGMA index_list('Sk_ManagedService')");
        foreach (DataRow row in table.Rows)
        {
            var name = Convert.ToString(row["name"]);
            var isUnique = Convert.ToInt32(row["unique"]) == 1;
            if (isUnique && string.Equals(name, indexName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    [Fact]
    public async Task LegacySqliteTableWithoutNormalizedColumn_MultiRowUpgrade_BackfillsAllRowsCreatesUniqueIndexAndIsIdempotent()
    {
        var db = CreateSqliteClient("legacy-multirow.db");
        await CreateLegacyManagedServiceTableAsync(db);

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();
        var baseTime = new DateTime(2026, 1, 1, 10, 0, 0);

        await InsertLegacyRowAsync(db, id1, "SvcAlpha", creationTime: baseTime);
        await InsertLegacyRowAsync(db, id2, "  SvcBeta  ", creationTime: baseTime.AddMinutes(1));
        await InsertLegacyRowAsync(db, id3, "Svc.Gamma-1", creationTime: baseTime.AddMinutes(2));

        Assert.False(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "NormalizedServiceName", isCache: false));

        var logger = new RecordingLogger<ManagedServiceNormalizedNameMigration>();
        var migration = new ManagedServiceNormalizedNameMigration(logger);

        // 首次升级启动：Pre-InitTables -> CodeFirst.InitTables -> AfterDatabaseInitialized
        var firstResult = await migration.PrepareAndBackfillBeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: true);

        Assert.True(firstResult.TableExists);
        Assert.True(firstResult.ColumnAdded);
        Assert.Equal(3, firstResult.BackfilledCount);
        Assert.Equal(0, firstResult.SkippedConflictCount);
        Assert.Equal(0, firstResult.SkippedEmptyNameCount);
        Assert.Empty(logger.Warnings);

        var rawMap = await ReadRawNormalizedNamesByIdAsync(db);
        Assert.Equal("SVCALPHA", rawMap[id1.ToString()]);
        Assert.Equal("SVCBETA", rawMap[id2.ToString()]);
        Assert.Equal("SVC.GAMMA-1", rawMap[id3.ToString()]);

        // 验证唯一索引已创建并在数据库层生效
        Assert.True(await HasUniqueIndexAsync(db, "uk_Sk_ManagedService_NormalizedServiceName"));
        var conflictEntity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "svcalpha",
            DisplayName = "Conflict",
            WorkDirectory = @"D:\Apps\Demo",
            ExecutablePath = "Demo.exe",
            StdoutLogPath = @"D:\Apps\Demo\logs\stdout.log",
            StderrLogPath = @"D:\Apps\Demo\logs\stderr.log"
        };
        await Assert.ThrowsAnyAsync<Exception>(() => db.Insertable(conflictEntity).ExecuteCommandAsync());

        // 正常实体查询无异常
        var entities = await db.Queryable<ManagedServiceEntity>().ToListAsync();
        Assert.Equal(3, entities.Count);

        // 第二次启动（幂等性验证）
        var secondResult = await migration.PrepareAndBackfillBeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: true);

        Assert.True(secondResult.TableExists);
        Assert.False(secondResult.ColumnAdded);
        Assert.Equal(0, secondResult.BackfilledCount);
        Assert.Equal(0, secondResult.SkippedConflictCount);
        Assert.Equal(0, secondResult.SkippedEmptyNameCount);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public async Task LegacySqliteTableWithoutNormalizedColumn_WithCaseInsensitiveDuplicates_SkipsConflictsLogsWarningAndDoesNotBlockStartup()
    {
        var db = CreateSqliteClient("legacy-duplicates.db");
        await CreateLegacyManagedServiceTableAsync(db);

        var baseTime = new DateTime(2026, 1, 1, 10, 0, 0);
        var demoFirstId = Guid.NewGuid();
        var demoLowerId = Guid.NewGuid();
        var demoUpperId = Guid.NewGuid();
        var deletedActiveId = Guid.NewGuid();
        var activeLiveId = Guid.NewGuid();
        var healthyId = Guid.NewGuid();

        // 3 条活动大小写重复记录（验证多条冲突行同时存在时仍不阻塞唯一索引创建）
        await InsertLegacyRowAsync(db, demoFirstId, "DemoSvc", isDeleted: false, creationTime: baseTime);
        await InsertLegacyRowAsync(db, demoLowerId, "demosvc", isDeleted: false, creationTime: baseTime.AddMinutes(1));
        await InsertLegacyRowAsync(db, demoUpperId, "DEMOSVC", isDeleted: false, creationTime: baseTime.AddMinutes(2));

        // 1 条更早的软删除记录 + 1 条未删除活动记录（未删除记录应优先获得回填）
        await InsertLegacyRowAsync(db, deletedActiveId, "activesvc", isDeleted: true, creationTime: baseTime.AddMinutes(-10));
        await InsertLegacyRowAsync(db, activeLiveId, "ActiveSvc", isDeleted: false, creationTime: baseTime.AddMinutes(3));

        // 1 条无冲突记录
        await InsertLegacyRowAsync(db, healthyId, "HealthySvc", isDeleted: false, creationTime: baseTime.AddMinutes(4));

        var logger = new RecordingLogger<ManagedServiceNormalizedNameMigration>();
        var migration = new ManagedServiceNormalizedNameMigration(logger);

        // 升级启动不应抛异常
        var result = await migration.PrepareAndBackfillBeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: true);

        Assert.True(result.TableExists);
        Assert.True(result.ColumnAdded);
        Assert.Equal(3, result.BackfilledCount);
        Assert.Equal(3, result.SkippedConflictCount);
        Assert.Equal(0, result.SkippedEmptyNameCount);

        // 每条冲突记录均记录了 Warning 日志
        Assert.Equal(3, logger.Warnings.Count);
        Assert.Contains(logger.Warnings, msg => msg.Contains("demosvc", StringComparison.Ordinal));
        Assert.Contains(logger.Warnings, msg => msg.Contains("DEMOSVC", StringComparison.Ordinal));
        Assert.Contains(logger.Warnings, msg => msg.Contains("activesvc", StringComparison.Ordinal));

        var rawMap = await ReadRawNormalizedNamesByIdAsync(db);
        Assert.Equal("DEMOSVC", rawMap[demoFirstId.ToString()]);
        Assert.Null(rawMap[demoLowerId.ToString()]);
        Assert.Null(rawMap[demoUpperId.ToString()]);
        Assert.Equal("ACTIVESVC", rawMap[activeLiveId.ToString()]);
        Assert.Null(rawMap[deletedActiveId.ToString()]);
        Assert.Equal("HEALTHYSVC", rawMap[healthyId.ToString()]);

        // 唯一索引仍然成功创建且正常读取全部记录不报错
        Assert.True(await HasUniqueIndexAsync(db, "uk_Sk_ManagedService_NormalizedServiceName"));
        var allEntities = await db.Queryable<ManagedServiceEntity>().ToListAsync();
        Assert.Equal(6, allEntities.Count);

        // 重复启动仍然不抛异常且不会修改已回填行
        var rerunResult = await migration.PrepareAndBackfillBeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        Assert.False(rerunResult.ColumnAdded);
        Assert.Equal(0, rerunResult.BackfilledCount);
        Assert.Equal(3, rerunResult.SkippedConflictCount);
    }

    [Fact]
    public async Task ExistingTableWithNullOrBlankNormalizedColumn_BackfillOnlyPath_BackfillsAndSkipsConflictsIdempotently()
    {
        var db = CreateSqliteClient("existing-blanks.db");
        await CreateLegacyManagedServiceTableAsync(db);
        await db.Ado.ExecuteCommandAsync("ALTER TABLE Sk_ManagedService ADD COLUMN NormalizedServiceName VARCHAR(64) NULL;");

        var baseTime = new DateTime(2026, 2, 1, 8, 0, 0);
        var alreadySetId = Guid.NewGuid();
        var conflictBlankId = Guid.NewGuid();
        var nullRowId = Guid.NewGuid();
        var spacesRowId = Guid.NewGuid();

        await InsertLegacyRowAsync(db, alreadySetId, "AlreadySet", creationTime: baseTime);
        await InsertLegacyRowAsync(db, conflictBlankId, "alreadyset", creationTime: baseTime.AddMinutes(1));
        await InsertLegacyRowAsync(db, nullRowId, "BlankNullSvc", creationTime: baseTime.AddMinutes(2));
        await InsertLegacyRowAsync(db, spacesRowId, "BlankSpacesSvc", creationTime: baseTime.AddMinutes(3));

        await db.Ado.ExecuteCommandAsync(
            "UPDATE Sk_ManagedService SET NormalizedServiceName = 'ALREADYSET' WHERE Id = @id",
            new SugarParameter("@id", alreadySetId.ToString()));
        await db.Ado.ExecuteCommandAsync(
            "UPDATE Sk_ManagedService SET NormalizedServiceName = '' WHERE Id = @id",
            new SugarParameter("@id", conflictBlankId.ToString()));
        await db.Ado.ExecuteCommandAsync(
            "UPDATE Sk_ManagedService SET NormalizedServiceName = '   ' WHERE Id = @id",
            new SugarParameter("@id", spacesRowId.ToString()));

        var logger = new RecordingLogger<ManagedServiceNormalizedNameMigration>();
        var migration = new ManagedServiceNormalizedNameMigration(logger);

        // 模拟 EnabledCodeFirst = false 场景下仅走 AfterDatabaseInitializedAsync
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: false);

        var rawMap = await ReadRawNormalizedNamesByIdAsync(db);
        Assert.Equal("ALREADYSET", rawMap[alreadySetId.ToString()]);
        Assert.Null(rawMap[conflictBlankId.ToString()]);
        Assert.Equal("BLANKNULLSVC", rawMap[nullRowId.ToString()]);
        Assert.Equal("BLANKSPACESSVC", rawMap[spacesRowId.ToString()]);
        Assert.Single(logger.Warnings);
        Assert.Contains("alreadyset", logger.Warnings[0], StringComparison.Ordinal);

        // 幂等重复执行
        var secondResult = await migration.BackfillNormalizedServiceNamesAsync(db);
        Assert.Equal(0, secondResult.BackfilledCount);
        Assert.Equal(1, secondResult.SkippedConflictCount);
    }

    [Fact]
    public async Task FreshDatabaseWithoutTable_BeforeAndAfterInitTables_SucceedsWithoutWarnings()
    {
        var db = CreateSqliteClient("fresh.db");
        var logger = new RecordingLogger<ManagedServiceNormalizedNameMigration>();
        var migration = new ManagedServiceNormalizedNameMigration(logger);

        var preResult = await migration.PrepareAndBackfillBeforeInitTablesAsync(db);
        Assert.False(preResult.TableExists);
        Assert.False(preResult.ColumnAdded);

        db.CodeFirst.InitTables<ManagedServiceEntity>();
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: true);

        Assert.True(db.DbMaintenance.IsAnyTable("Sk_ManagedService", isCache: false));
        Assert.True(await HasUniqueIndexAsync(db, "uk_Sk_ManagedService_NormalizedServiceName"));
        Assert.Empty(logger.Warnings);
    }

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = new();

        public List<string> Warnings => Entries
            .Where(e => e.Level == LogLevel.Warning)
            .Select(e => e.Message)
            .ToList();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Entries.Add((logLevel, formatter(state, exception)));
        }
    }
}
