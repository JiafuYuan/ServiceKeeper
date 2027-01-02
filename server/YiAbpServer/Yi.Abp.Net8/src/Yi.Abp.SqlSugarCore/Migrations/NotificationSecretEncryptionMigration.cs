using Microsoft.Extensions.Logging;
using SqlSugar;
using Volo.Abp;
using Yi.Abp.Domain.Entities;
using Yi.Abp.Domain.Managers;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Abp.SqlSugarCore.Migrations
{
    public sealed record NotificationSecretMigrationResult(
        bool TableExists,
        int ScannedCount,
        int MigratedCount,
        int SkippedInvalidCount);

    /// <summary>
    /// 启动幂等迁移：扫描 Sk_NotificationChannel 并将未带 enc:v1: 前缀的历史明文敏感凭据
    /// 经 INotificationSecretProtector 加密后以定向列更新写回 ConfigJson（二次启动零写入）。
    /// </summary>
    public class NotificationSecretEncryptionMigration : ISqlSugarSchemaMigration
    {
        public const string TableName = "Sk_NotificationChannel";

        private readonly INotificationSecretProtector _secretProtector;
        private readonly ILogger<NotificationSecretEncryptionMigration> _logger;

        public NotificationSecretEncryptionMigration(
            INotificationSecretProtector secretProtector,
            ILogger<NotificationSecretEncryptionMigration> logger)
        {
            _secretProtector = secretProtector;
            _logger = logger;
        }

        public Task BeforeInitTablesAsync(ISqlSugarClient db, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public async Task AfterDatabaseInitializedAsync(
            ISqlSugarClient db,
            bool codeFirstExecuted,
            CancellationToken cancellationToken = default)
        {
            await MigratePlaintextSecretsAsync(db, cancellationToken);
        }

        public async Task<NotificationSecretMigrationResult> MigratePlaintextSecretsAsync(
            ISqlSugarClient db,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(db);

            if (!db.DbMaintenance.IsAnyTable(TableName, isCache: false))
            {
                return new NotificationSecretMigrationResult(
                    TableExists: false,
                    ScannedCount: 0,
                    MigratedCount: 0,
                    SkippedInvalidCount: 0);
            }

            var channels = await db.Queryable<NotificationChannelEntity>()
                .ClearFilter<ISoftDelete>()
                .Select(x => new { x.Id, x.Name, x.ChannelType, x.ConfigJson })
                .ToListAsync();

            var migratedCount = 0;
            var skippedInvalidCount = 0;

            foreach (var row in channels)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    if (!NotificationConfigSanitizer.TryEncryptPlaintextSecrets(
                            row.ChannelType,
                            row.ConfigJson,
                            _secretProtector,
                            out var encryptedConfigJson))
                    {
                        continue;
                    }

                    // SqlSugar 的 Updateable 默认不启用 QueryFilter（仅在显式调用 EnableQueryFilter() 时生效），
                    // 结合上方 Queryable.ClearFilter<ISoftDelete>() 可确保已软删除行同样被定向更新加密。
                    var affected = await db.Updateable<NotificationChannelEntity>()
                        .SetColumns(x => x.ConfigJson == encryptedConfigJson)
                        .Where(x => x.Id == row.Id)
                        .ExecuteCommandAsync();

                    if (affected > 0)
                    {
                        migratedCount++;
                    }
                }
                catch (Exception ex)
                {
                    skippedInvalidCount++;
                    _logger.LogWarning(
                        ex,
                        "迁移通知渠道凭据静态加密失败，已跳过记录：ChannelId={ChannelId}, ChannelName={ChannelName}, ChannelType={ChannelType}",
                        row.Id,
                        row.Name,
                        row.ChannelType);
                }
            }

            if (migratedCount > 0 || skippedInvalidCount > 0)
            {
                _logger.LogInformation(
                    "Sk_NotificationChannel 凭据静态加密兼容迁移完成：扫描 {ScannedCount} 条，新加密 {MigratedCount} 条，跳过异常 {SkippedInvalidCount} 条。",
                    channels.Count,
                    migratedCount,
                    skippedInvalidCount);
            }

            return new NotificationSecretMigrationResult(
                TableExists: true,
                ScannedCount: channels.Count,
                MigratedCount: migratedCount,
                SkippedInvalidCount: skippedInvalidCount);
        }
    }
}
