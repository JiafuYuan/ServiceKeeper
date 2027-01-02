using Microsoft.Extensions.Logging;
using SqlSugar;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.SqlSugarCore.Migrations
{
    /// <summary>
    /// v1.1 阶段 2 旧 SQLite 库无损加列默认值迁移：
    /// SqlSugar CodeFirst 在 SQLite 上执行 ALTER TABLE ADD COLUMN 时会对非空整型列回退默认 0，
    /// 因此在 InitTables 之前对旧表前置补齐带真实默认值的非零列（HealthCheckTimeoutSeconds=5、
    /// RestartDelayMs=5000、ThrottleSeconds=15）并回填 ExitAction='Restart'；重复执行完全幂等，
    /// 绝不覆盖用户显式保存的 0 值。
    /// </summary>
    public class ManagedServiceOpsHardeningMigration : ISqlSugarSchemaMigration
    {
        public const string TableName = "Sk_ManagedService";

        private readonly ILogger<ManagedServiceOpsHardeningMigration> _logger;

        public ManagedServiceOpsHardeningMigration(ILogger<ManagedServiceOpsHardeningMigration> logger)
        {
            _logger = logger;
        }

        public async Task BeforeInitTablesAsync(ISqlSugarClient db, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(db);

            if (db.CurrentConnectionConfig.DbType != DbType.Sqlite)
            {
                return;
            }

            if (!db.DbMaintenance.IsAnyTable(TableName, isCache: false))
            {
                return;
            }

            var addedColumns = new List<string>();

            if (!db.DbMaintenance.IsAnyColumn(TableName, nameof(ManagedServiceEntity.HealthCheckTimeoutSeconds), isCache: false))
            {
                await db.Ado.ExecuteCommandAsync(
                    $"ALTER TABLE {TableName} ADD COLUMN {nameof(ManagedServiceEntity.HealthCheckTimeoutSeconds)} INTEGER NOT NULL DEFAULT 5;");
                addedColumns.Add(nameof(ManagedServiceEntity.HealthCheckTimeoutSeconds));
            }

            if (!db.DbMaintenance.IsAnyColumn(TableName, nameof(ManagedServiceEntity.RestartDelayMs), isCache: false))
            {
                await db.Ado.ExecuteCommandAsync(
                    $"ALTER TABLE {TableName} ADD COLUMN {nameof(ManagedServiceEntity.RestartDelayMs)} INTEGER NOT NULL DEFAULT 5000;");
                addedColumns.Add(nameof(ManagedServiceEntity.RestartDelayMs));
            }

            if (!db.DbMaintenance.IsAnyColumn(TableName, nameof(ManagedServiceEntity.ThrottleSeconds), isCache: false))
            {
                await db.Ado.ExecuteCommandAsync(
                    $"ALTER TABLE {TableName} ADD COLUMN {nameof(ManagedServiceEntity.ThrottleSeconds)} INTEGER NOT NULL DEFAULT 15;");
                addedColumns.Add(nameof(ManagedServiceEntity.ThrottleSeconds));
            }

            if (!db.DbMaintenance.IsAnyColumn(TableName, nameof(ManagedServiceEntity.ExitAction), isCache: false))
            {
                await db.Ado.ExecuteCommandAsync(
                    $"ALTER TABLE {TableName} ADD COLUMN {nameof(ManagedServiceEntity.ExitAction)} VARCHAR(32) NULL DEFAULT '{NssmExecutor.DefaultExitAction}';");
                addedColumns.Add(nameof(ManagedServiceEntity.ExitAction));
            }

            if (addedColumns.Count > 0)
            {
                _logger.LogInformation(
                    "检测到旧库表 {TableName} 缺少 v1.1 阶段 2 默认值列，已前置无损补齐：{Columns}。",
                    TableName,
                    string.Join(", ", addedColumns));
            }
        }

        public Task AfterDatabaseInitializedAsync(
            ISqlSugarClient db,
            bool codeFirstExecuted,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
