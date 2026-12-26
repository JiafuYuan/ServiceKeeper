using System.Data;
using System.Data.Common;
using SqlSugar;

namespace Yi.Framework.SqlSugarCore
{
    /// <summary>
    /// SQLite 连接字符串路径解析与 WAL 模式辅助工具
    /// 避免在 Windows Service 场景下依赖 Environment.CurrentDirectory (C:\Windows\System32)
    /// </summary>
    public static class SqliteConnectionStringHelper
    {
        public const int DefaultBusyTimeoutMs = 5000;

        /// <summary>
        /// 若连接字符串中的 DataSource / Data Source 为相对路径，则基于 baseDirectory（默认 AppContext.BaseDirectory）
        /// 解析为绝对路径，并自动创建父目录；跳过 :memory: 内存数据库。
        /// </summary>
        public static string NormalizeAndEnsureDirectory(string? connectionString, string? baseDirectory = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return connectionString ?? string.Empty;
            }

            var effectiveBaseDir = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppContext.BaseDirectory
                : baseDirectory;

            var segments = connectionString.Split(';');
            var hasMemoryMode = segments.Any(seg =>
            {
                var eqIndex = seg.IndexOf('=');
                if (eqIndex <= 0)
                {
                    return false;
                }

                var key = seg[..eqIndex].Trim();
                var val = Unquote(seg[(eqIndex + 1)..].Trim());
                return key.Equals("Mode", StringComparison.OrdinalIgnoreCase) &&
                       val.Equals("Memory", StringComparison.OrdinalIgnoreCase);
            });

            if (hasMemoryMode)
            {
                return connectionString;
            }

            var modified = false;
            for (var i = 0; i < segments.Length; i++)
            {
                var segment = segments[i];
                if (string.IsNullOrWhiteSpace(segment))
                {
                    continue;
                }

                var eqIndex = segment.IndexOf('=');
                if (eqIndex <= 0)
                {
                    continue;
                }

                var rawKey = segment[..eqIndex];
                var trimmedKey = rawKey.Trim();
                if (!trimmedKey.Equals("DataSource", StringComparison.OrdinalIgnoreCase) &&
                    !trimmedKey.Equals("Data Source", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var rawValue = segment[(eqIndex + 1)..].Trim();
                var unquotedValue = Unquote(rawValue);

                if (IsInMemoryDataSource(unquotedValue))
                {
                    return connectionString;
                }

                if (string.IsNullOrWhiteSpace(unquotedValue))
                {
                    continue;
                }

                var resolvedPath = Path.IsPathRooted(unquotedValue)
                    ? Path.GetFullPath(unquotedValue)
                    : Path.GetFullPath(Path.Combine(effectiveBaseDir, unquotedValue));

                var parentDir = Path.GetDirectoryName(resolvedPath);
                if (!string.IsNullOrWhiteSpace(parentDir))
                {
                    Directory.CreateDirectory(parentDir);
                }

                var formattedValue = resolvedPath.Contains(';')
                    ? $"\"{resolvedPath}\""
                    : resolvedPath;

                segments[i] = $"{trimmedKey}={formattedValue}";
                modified = true;
            }

            return modified ? string.Join(';', segments) : connectionString;
        }

        /// <summary>
        /// 尝试从 SQLite 连接字符串提取 DataSource 路径（不含引号）。
        /// </summary>
        public static bool TryExtractDataSourcePath(string? connectionString, out string? dataSourcePath)
        {
            dataSourcePath = null;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return false;
            }

            foreach (var segment in connectionString.Split(';'))
            {
                var eqIndex = segment.IndexOf('=');
                if (eqIndex <= 0)
                {
                    continue;
                }

                var key = segment[..eqIndex].Trim();
                if (key.Equals("DataSource", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("Data Source", StringComparison.OrdinalIgnoreCase))
                {
                    dataSourcePath = Unquote(segment[(eqIndex + 1)..].Trim());
                    return !string.IsNullOrWhiteSpace(dataSourcePath);
                }
            }

            return false;
        }

        /// <summary>
        /// 在 SQLite 数据库连接上启用 WAL 日志模式与忙等待超时，防止并发写锁库。
        /// </summary>
        public static void EnsureWalAndBusyTimeout(ISqlSugarClient db, int busyTimeoutMs = DefaultBusyTimeoutMs)
        {
            if (db == null)
            {
                return;
            }

            var timeout = busyTimeoutMs <= 0 ? DefaultBusyTimeoutMs : busyTimeoutMs;
            db.Ado.ExecuteCommand($"PRAGMA journal_mode=WAL; PRAGMA busy_timeout={timeout};");
        }

        /// <summary>
        /// 为 SQLite 底层连接挂接打开事件，确保每个打开的连接均配置 busy_timeout。
        /// </summary>
        public static void AttachBusyTimeoutOnOpen(ISqlSugarClient db, int busyTimeoutMs = DefaultBusyTimeoutMs)
        {
            if (db?.Ado?.Connection == null)
            {
                return;
            }

            var timeout = busyTimeoutMs <= 0 ? DefaultBusyTimeoutMs : busyTimeoutMs;
            if (db.Ado.Connection is not DbConnection connection)
            {
                return;
            }

            connection.StateChange += (sender, args) =>
            {
                if (args.OriginalState != ConnectionState.Open &&
                    args.CurrentState == ConnectionState.Open &&
                    sender is IDbConnection openConn)
                {
                    try
                    {
                        using var cmd = openConn.CreateCommand();
                        cmd.CommandText = $"PRAGMA busy_timeout={timeout};";
                        cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        // 忽略瞬时 PRAGMA 设置异常，避免阻断正常连接
                    }
                }
            };
        }

        private static bool IsInMemoryDataSource(string value)
        {
            return value.Equals(":memory:", StringComparison.OrdinalIgnoreCase) ||
                   value.StartsWith("file::memory:", StringComparison.OrdinalIgnoreCase);
        }

        private static string Unquote(string value)
        {
            if (value.Length >= 2 &&
                ((value.StartsWith('"') && value.EndsWith('"')) ||
                 (value.StartsWith('\'') && value.EndsWith('\''))))
            {
                return value[1..^1];
            }

            return value;
        }
    }
}
