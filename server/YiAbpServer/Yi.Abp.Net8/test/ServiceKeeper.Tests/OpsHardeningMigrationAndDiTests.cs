using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using SqlSugar;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Xunit;
using Yi.Abp.Application.Services;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Abp.Domain.Shared.Enums;
using Yi.Abp.Domain.Shared.Models;
using Yi.Abp.SqlSugarCore.Migrations;
using Yi.Framework.SqlSugarCore;

namespace ServiceKeeper.Tests;

/// <summary>
/// v1.1 阶段 2 旧 SQLite 库无损升级加列验证 + Autofac 单一 public 构造函数反射锁定测试
/// </summary>
public class OpsHardeningMigrationAndDiTests : IDisposable
{
    private readonly string _tempDir;
    private readonly List<SqlSugarClient> _clients = new();

    public OpsHardeningMigrationAndDiTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"sk-p2-migration-di-{Guid.NewGuid():N}");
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
            }
        }

        SqliteConnection.ClearAllPools();
        FileSystemCleanupHelper.SafeDeleteDirectory(_tempDir);
    }

    [Fact]
    public async Task LegacyV11Phase1SqliteDb_UpgradeInitTables_AddsNewColumnsLosslesslyAndPreservesExistingRows()
    {
        var db = CreateSqliteClient("legacy-v11-p1.db");

        // 模拟 v1.1 阶段 1 表结构（不含阶段 2 新增的 12 个列）
        const string legacySchema = """
            CREATE TABLE Sk_ManagedService (
                Id VARCHAR(36) NOT NULL PRIMARY KEY,
                ServiceName VARCHAR(64) NOT NULL,
                NormalizedServiceName VARCHAR(64) NOT NULL DEFAULT '',
                DeployMode INTEGER NOT NULL DEFAULT 0,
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
            CREATE UNIQUE INDEX uk_Sk_ManagedService_NormalizedServiceName ON Sk_ManagedService (NormalizedServiceName ASC);
            """;

        await db.Ado.ExecuteCommandAsync(legacySchema);

        var legacyId = Guid.NewGuid();
        await db.Ado.ExecuteCommandAsync(
            """
            INSERT INTO Sk_ManagedService (
                Id, ServiceName, NormalizedServiceName, DeployMode, DisplayName, WorkDirectory, ExecutablePath,
                StdoutLogPath, StderrLogPath, PreservePatternsJson,
                StopTimeoutSeconds, HealthCheckSeconds, AutoRollbackOnFail, MonitorEnabled,
                LastKnownStatus, IsDeleted, CreationTime
            ) VALUES (
                @id, 'LegacySvc', 'LEGACYSVC', 0, 'Legacy Service', 'D:\Apps\Legacy', 'Legacy.exe',
                'D:\Apps\Legacy\logs\stdout.log', 'D:\Apps\Legacy\logs\stderr.log', '[]',
                30, 15, 1, 1,
                4, 0, '2026-01-01 10:00:00'
            );
            """,
            new SugarParameter("@id", legacyId.ToString()));

        Assert.False(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckType", isCache: false));
        Assert.False(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "MaxBackupsToKeep", isCache: false));
        Assert.False(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "EnvironmentVariablesJson", isCache: false));

        // 首次启动升级：执行阶段 2 迁移前置加列 -> CodeFirst.InitTables -> AfterDatabaseInitialized
        var migration = new ManagedServiceOpsHardeningMigration(NullLogger<ManagedServiceOpsHardeningMigration>.Instance);
        await migration.BeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        await migration.AfterDatabaseInitializedAsync(db, codeFirstExecuted: true);

        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckType", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckUrl", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckTcpHost", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckTcpPort", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckTimeoutSeconds", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "HealthCheckExpectedStatusCode", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "MaxBackupsToKeep", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "EnvironmentVariablesJson", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "StartMode", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "RestartDelayMs", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "ThrottleSeconds", isCache: false));
        Assert.True(db.DbMaintenance.IsAnyColumn("Sk_ManagedService", "ExitAction", isCache: false));

        // 旧记录读取无损且带有安全默认值
        var loadedLegacy = await db.Queryable<ManagedServiceEntity>().FirstAsync(x => x.Id == legacyId);
        Assert.NotNull(loadedLegacy);
        Assert.Equal("LegacySvc", loadedLegacy!.ServiceName);
        Assert.Equal(HealthCheckTypeEnum.None, loadedLegacy.HealthCheckType);
        Assert.Equal(5, loadedLegacy.HealthCheckTimeoutSeconds);
        Assert.Null(loadedLegacy.MaxBackupsToKeep);
        Assert.Equal(ServiceStartModeEnum.Auto, loadedLegacy.StartMode);
        Assert.Equal(5000, loadedLegacy.RestartDelayMs);
        Assert.Equal(15, loadedLegacy.ThrottleSeconds);
        Assert.Equal("Restart", loadedLegacy.ExitAction);

        // 新记录携带全量新字段正常写入与读取
        var newEntity = new ManagedServiceEntity(Guid.NewGuid())
        {
            ServiceName = "Phase2Svc",
            DisplayName = "Phase 2 Service",
            WorkDirectory = @"D:\Apps\P2",
            ExecutablePath = "P2.exe",
            StdoutLogPath = @"D:\Apps\P2\logs\stdout.log",
            StderrLogPath = @"D:\Apps\P2\logs\stderr.log",
            HealthCheckType = HealthCheckTypeEnum.Tcp,
            HealthCheckTcpHost = "127.0.0.1",
            HealthCheckTcpPort = 5050,
            HealthCheckTimeoutSeconds = 10,
            MaxBackupsToKeep = 7,
            StartMode = ServiceStartModeEnum.DelayedAuto,
            RestartDelayMs = 6000,
            ThrottleSeconds = 20,
            ExitAction = "Restart",
            EnvironmentVariablesJson = NssmExecutor.SerializeEnvironmentVariables(new[]
            {
                new ServiceEnvVarItem { Key = "ASPNETCORE_ENVIRONMENT", Value = "Production" }
            })
        };
        await db.Insertable(newEntity).ExecuteCommandAsync();

        // 幂等重复迁移与 InitTables 无异常
        await migration.BeforeInitTablesAsync(db);
        db.CodeFirst.InitTables<ManagedServiceEntity>();
        var all = await db.Queryable<ManagedServiceEntity>().ToListAsync();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void AllPhase2DiTypes_StrictlyExposeSinglePublicConstructor_ForAutofacCompatibility()
    {
        var diTypes = new[]
        {
            typeof(AppHealthProbe),
            typeof(TcpConnectProbe),
            typeof(RetentionCleanupManager),
            typeof(RetentionCleanupHostedService),
            typeof(ManagedServiceOpsHardeningMigration),
            typeof(NotificationSecretEncryptionMigration),
            typeof(DataProtectionNotificationSecretProtector),
            typeof(NotificationAppService),
            typeof(SmtpNotificationChannel),
            typeof(ImWebhookNotificationChannel),
            typeof(CustomWebhookNotificationChannel),
            typeof(AlertDispatcher),
            typeof(ServiceMonitorPoller),
            typeof(ServiceMonitorStore),
            typeof(ServiceMonitorAppService),
            typeof(ServiceUpgradeManager),
            typeof(ManagedServiceAppService),
            typeof(NssmExecutor),
            typeof(ServiceUpgradeLockRegistry)
        };

        foreach (var type in diTypes)
        {
            var publicCtors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            Assert.True(
                publicCtors.Length == 1,
                $"Autofac DI 强约束违背：{type.FullName} 应严格仅有 1 个 public 构造函数，实际发现 {publicCtors.Length} 个。");
        }
    }

    private SqlSugarClient CreateSqliteClient(string dbFileName)
    {
        var config = new ConnectionConfig
        {
            DbType = DbType.Sqlite,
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
}
