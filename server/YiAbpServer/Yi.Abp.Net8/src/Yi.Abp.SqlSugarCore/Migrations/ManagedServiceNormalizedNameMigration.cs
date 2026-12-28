using System.Data;
using Microsoft.Extensions.Logging;
using SqlSugar;
using Yi.Abp.Domain.Entities;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.SqlSugarCore.Migrations
{
    public sealed record ManagedServiceBackfillResult(
        bool TableExists,
        bool ColumnAdded,
        int BackfilledCount,
        int SkippedConflictCount,
        int SkippedEmptyNameCount);

    /// <summary>
    /// 旧库 Sk_ManagedService.NormalizedServiceName 启动幂等迁移与回填：
    /// 1. 在 CodeFirst.InitTables 之前检测旧表是否缺少 NormalizedServiceName 列；
    ///    若缺列则先以可空列方式补列并完成逐行幂等回填，避免 InitTables 以默认空串建唯一索引导致多行旧库启动失败；
    /// 2. 对存在历史大小写重复的记录记录 Warning 并跳过（保留 NULL），确保唯一索引创建与应用启动不被阻塞；
    /// 3. 重复执行完全幂等。
    /// </summary>
    public class ManagedServiceNormalizedNameMigration : ISqlSugarSchemaMigration
    {
        public const string TableName = "Sk_ManagedService";
        public const string NormalizedColumnName = nameof(ManagedServiceEntity.NormalizedServiceName);
        public const string ServiceNameColumnName = nameof(ManagedServiceEntity.ServiceName);
        public const string IdColumnName = nameof(ManagedServiceEntity.Id);
        public const string IsDeletedColumnName = nameof(ManagedServiceEntity.IsDeleted);
        public const string CreationTimeColumnName = nameof(ManagedServiceEntity.CreationTime);

        private readonly ILogger<ManagedServiceNormalizedNameMigration> _logger;

        public ManagedServiceNormalizedNameMigration(ILogger<ManagedServiceNormalizedNameMigration> logger)
        {
            _logger = logger;
        }

        public async Task BeforeInitTablesAsync(ISqlSugarClient db, CancellationToken cancellationToken = default)
        {
            await PrepareAndBackfillBeforeInitTablesAsync(db, cancellationToken);
        }

        public async Task AfterDatabaseInitializedAsync(
            ISqlSugarClient db,
            bool codeFirstExecuted,
            CancellationToken cancellationToken = default)
        {
            // 若本次启动已执行 BeforeInitTablesAsync + InitTables，历史表已在 InitTables 之前完成回填，避免重复扫描/重复告警
            if (codeFirstExecuted)
            {
                return;
            }

            await BackfillNormalizedServiceNamesAsync(db, columnAdded: false, cancellationToken);
        }

        /// <summary>
        /// 在 CodeFirst.InitTables 之前补齐缺失的 NormalizedServiceName 列并执行幂等回填。
        /// </summary>
        public async Task<ManagedServiceBackfillResult> PrepareAndBackfillBeforeInitTablesAsync(
            ISqlSugarClient db,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(db);

            if (!db.DbMaintenance.IsAnyTable(TableName, isCache: false))
            {
                return new ManagedServiceBackfillResult(
                    TableExists: false,
                    ColumnAdded: false,
                    BackfilledCount: 0,
                    SkippedConflictCount: 0,
                    SkippedEmptyNameCount: 0);
            }

            var columnAdded = false;
            if (!db.DbMaintenance.IsAnyColumn(TableName, NormalizedColumnName, isCache: false))
            {
                // 以可空列且无空串默认值补列：历史行初始为 NULL，跳过冲突行时多个 NULL 不会触发 UNIQUE 索引冲突
                db.DbMaintenance.AddColumn(TableName, new DbColumnInfo
                {
                    TableName = TableName,
                    DbColumnName = NormalizedColumnName,
                    DataType = "varchar",
                    Length = 64,
                    IsNullable = true
                });
                columnAdded = true;

                _logger.LogInformation(
                    "检测到旧库表 {TableName} 缺少 {ColumnName} 列，已前置补齐可空列并准备执行历史数据幂等回填。",
                    TableName,
                    NormalizedColumnName);
            }

            return await BackfillNormalizedServiceNamesAsync(db, columnAdded, cancellationToken);
        }

        /// <summary>
        /// 对已存在 Sk_ManagedService 表中 NormalizedServiceName 为空/空白的历史行执行幂等回填。
        /// </summary>
        public async Task<ManagedServiceBackfillResult> BackfillNormalizedServiceNamesAsync(
            ISqlSugarClient db,
            bool columnAdded = false,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(db);

            if (!db.DbMaintenance.IsAnyTable(TableName, isCache: false))
            {
                return new ManagedServiceBackfillResult(
                    TableExists: false,
                    ColumnAdded: columnAdded,
                    BackfilledCount: 0,
                    SkippedConflictCount: 0,
                    SkippedEmptyNameCount: 0);
            }

            var columnInfos = db.DbMaintenance.GetColumnInfosByTableName(TableName, isCache: false);
            var normalizedColumn = columnInfos.FirstOrDefault(
                c => string.Equals(c.DbColumnName, NormalizedColumnName, StringComparison.OrdinalIgnoreCase));
            var hasServiceNameColumn = columnInfos.Any(
                c => string.Equals(c.DbColumnName, ServiceNameColumnName, StringComparison.OrdinalIgnoreCase));

            if (normalizedColumn == null || !hasServiceNameColumn)
            {
                return new ManagedServiceBackfillResult(
                    TableExists: true,
                    ColumnAdded: columnAdded,
                    BackfilledCount: 0,
                    SkippedConflictCount: 0,
                    SkippedEmptyNameCount: 0);
            }

            var hasIsDeletedColumn = columnInfos.Any(
                c => string.Equals(c.DbColumnName, IsDeletedColumnName, StringComparison.OrdinalIgnoreCase));
            var hasCreationTimeColumn = columnInfos.Any(
                c => string.Equals(c.DbColumnName, CreationTimeColumnName, StringComparison.OrdinalIgnoreCase));

            // 1. 先加载所有已占用的非空 NormalizedServiceName
            var occupied = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var existingSql =
                $"SELECT {NormalizedColumnName} FROM {TableName} " +
                $"WHERE {NormalizedColumnName} IS NOT NULL AND TRIM({NormalizedColumnName}) <> ''";
            var existingTable = await db.Ado.GetDataTableAsync(existingSql);
            foreach (DataRow row in existingTable.Rows)
            {
                var value = row[0] == DBNull.Value ? null : Convert.ToString(row[0]);
                var normalized = ManagedServiceEntity.NormalizeServiceName(value);
                if (!string.IsNullOrEmpty(normalized))
                {
                    occupied.Add(normalized);
                }
            }

            // 2. 查询待回填历史行（未软删除记录优先，其次按创建时间与 Id 确定性排序）
            var orderByClauses = new List<string>();
            if (hasIsDeletedColumn)
            {
                orderByClauses.Add($"{IsDeletedColumnName} ASC");
            }

            if (hasCreationTimeColumn)
            {
                orderByClauses.Add($"{CreationTimeColumnName} ASC");
            }

            orderByClauses.Add($"{IdColumnName} ASC");

            var candidatesSql =
                $"SELECT {IdColumnName}, {ServiceNameColumnName}, {NormalizedColumnName} FROM {TableName} " +
                $"WHERE {NormalizedColumnName} IS NULL OR TRIM({NormalizedColumnName}) = '' " +
                $"ORDER BY {string.Join(", ", orderByClauses)}";

            var candidatesTable = await db.Ado.GetDataTableAsync(candidatesSql);
            if (candidatesTable.Rows.Count == 0)
            {
                return new ManagedServiceBackfillResult(
                    TableExists: true,
                    ColumnAdded: columnAdded,
                    BackfilledCount: 0,
                    SkippedConflictCount: 0,
                    SkippedEmptyNameCount: 0);
            }

            var backfilledCount = 0;
            var skippedConflictCount = 0;
            var skippedEmptyNameCount = 0;
            var updateSql =
                $"UPDATE {TableName} SET {NormalizedColumnName} = @normalized " +
                $"WHERE {IdColumnName} = @id AND ({NormalizedColumnName} IS NULL OR TRIM({NormalizedColumnName}) = '')";
            var clearBlankToNullSql =
                $"UPDATE {TableName} SET {NormalizedColumnName} = NULL WHERE {IdColumnName} = @id";

            foreach (DataRow row in candidatesTable.Rows)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var rawId = row[IdColumnName];
                var rawServiceName = row[ServiceNameColumnName] == DBNull.Value
                    ? null
                    : Convert.ToString(row[ServiceNameColumnName]);
                var rawNormalized = row[NormalizedColumnName] == DBNull.Value
                    ? null
                    : Convert.ToString(row[NormalizedColumnName]);

                var normalized = ManagedServiceEntity.NormalizeServiceName(rawServiceName);
                if (string.IsNullOrEmpty(normalized))
                {
                    skippedEmptyNameCount++;
                    _logger.LogWarning(
                        "跳过 {TableName} 历史记录（Id={Id}）：{ServiceNameColumn} 为空，无法回填 {NormalizedColumn}。",
                        TableName,
                        rawId,
                        ServiceNameColumnName,
                        NormalizedColumnName);

                    if (normalizedColumn.IsNullable && rawNormalized != null)
                    {
                        await db.Ado.ExecuteCommandAsync(clearBlankToNullSql, new SugarParameter("@id", rawId));
                    }

                    continue;
                }

                if (occupied.Contains(normalized))
                {
                    skippedConflictCount++;
                    _logger.LogWarning(
                        "跳过 {TableName} 历史冲突记录（Id={Id}，ServiceName={ServiceName}，NormalizedServiceName={NormalizedServiceName}）：存在大小写不敏感重复服务名，已跳过回填以避免阻塞启动，请人工清理重复记录。",
                        TableName,
                        rawId,
                        rawServiceName,
                        normalized);

                    // 若列可空且当前为空白字符串，置为 NULL，确保后续建唯一索引时不因多行空串冲突失败
                    if (normalizedColumn.IsNullable && rawNormalized != null)
                    {
                        await db.Ado.ExecuteCommandAsync(clearBlankToNullSql, new SugarParameter("@id", rawId));
                    }

                    continue;
                }

                try
                {
                    var affected = await db.Ado.ExecuteCommandAsync(
                        updateSql,
                        new SugarParameter("@normalized", normalized),
                        new SugarParameter("@id", rawId));

                    if (affected > 0)
                    {
                        occupied.Add(normalized);
                        backfilledCount++;
                    }
                }
                catch (Exception ex) when (IsUniqueConstraintException(ex))
                {
                    skippedConflictCount++;
                    _logger.LogWarning(
                        ex,
                        "回填 {TableName}.{NormalizedColumn} 触发唯一约束冲突，已跳过记录（Id={Id}，ServiceName={ServiceName}，NormalizedServiceName={NormalizedServiceName}）。",
                        TableName,
                        NormalizedColumnName,
                        rawId,
                        rawServiceName,
                        normalized);
                }
            }

            if (backfilledCount > 0 || skippedConflictCount > 0 || skippedEmptyNameCount > 0)
            {
                _logger.LogInformation(
                    "{TableName}.{NormalizedColumn} 启动幂等回填完成：成功回填 {BackfilledCount} 条，跳过冲突 {SkippedConflictCount} 条，跳过空服务名 {SkippedEmptyNameCount} 条。",
                    TableName,
                    NormalizedColumnName,
                    backfilledCount,
                    skippedConflictCount,
                    skippedEmptyNameCount);
            }

            return new ManagedServiceBackfillResult(
                TableExists: true,
                ColumnAdded: columnAdded,
                BackfilledCount: backfilledCount,
                SkippedConflictCount: skippedConflictCount,
                SkippedEmptyNameCount: skippedEmptyNameCount);
        }

        private static bool IsUniqueConstraintException(Exception ex)
        {
            for (var current = ex; current != null; current = current.InnerException)
            {
                var msg = current.Message;
                if (string.IsNullOrEmpty(msg))
                {
                    continue;
                }

                if (msg.Contains("UNIQUE constraint failed", StringComparison.OrdinalIgnoreCase) ||
                    msg.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) ||
                    msg.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) ||
                    msg.Contains("Cannot insert duplicate key", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
