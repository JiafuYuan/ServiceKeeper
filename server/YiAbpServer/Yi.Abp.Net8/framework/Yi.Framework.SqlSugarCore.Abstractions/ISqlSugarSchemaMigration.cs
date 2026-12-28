using SqlSugar;

namespace Yi.Framework.SqlSugarCore.Abstractions
{
    /// <summary>
    /// SqlSugar 启动期幂等结构与数据迁移钩子
    /// </summary>
    public interface ISqlSugarSchemaMigration
    {
        /// <summary>
        /// 在 CodeFirst.InitTables 执行之前调用（用于旧表补列与前置数据回填，避免新建唯一索引冲突）
        /// </summary>
        Task BeforeInitTablesAsync(ISqlSugarClient db, CancellationToken cancellationToken = default);

        /// <summary>
        /// 在数据库初始化完成后调用（<paramref name="codeFirstExecuted"/> 指示本次启动是否已执行 BeforeInitTablesAsync + InitTables）
        /// </summary>
        Task AfterDatabaseInitializedAsync(
            ISqlSugarClient db,
            bool codeFirstExecuted,
            CancellationToken cancellationToken = default);
    }
}
