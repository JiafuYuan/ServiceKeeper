namespace Yi.Abp.Domain.Shared.Options
{
    /// <summary>
    /// ServiceKeeper 运行期配置项（绑定 appsettings.json 中的 "ServiceKeeper" 节）
    /// 所有相对路径默认基于 AppContext.BaseDirectory 解析，避免 Windows Service 工作目录漂移。
    /// </summary>
    public class ServiceKeeperOptions
    {
        public const string SectionName = "ServiceKeeper";

        /// <summary>
        /// 可选：显式指定的 nssm.exe 路径（支持绝对路径或相对 AppContext.BaseDirectory 的路径）
        /// </summary>
        public string NssmPath { get; set; } = string.Empty;

        /// <summary>
        /// 后台监控巡检间隔（秒）
        /// </summary>
        public int MonitorIntervalSeconds { get; set; } = 10;

        /// <summary>
        /// 默认停服超时时间（秒）
        /// </summary>
        public int DefaultStopTimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// 默认健康检查观察时间（秒）
        /// </summary>
        public int DefaultHealthCheckSeconds { get; set; } = 15;

        /// <summary>
        /// 默认告警冷却时间（分钟）
        /// </summary>
        public int DefaultAlertCooldownMinutes { get; set; } = 15;

        /// <summary>
        /// 数据根目录（默认 "data"）
        /// </summary>
        public string DataRootDir { get; set; } = "data";

        /// <summary>
        /// 备份根目录（默认 "backups"）
        /// </summary>
        public string BackupsRootDir { get; set; } = "backups";

        /// <summary>
        /// 升级包根目录（默认 "packages"）
        /// </summary>
        public string PackagesRootDir { get; set; } = "packages";

        public string GetDataRootPath(string? baseDirectory = null)
            => ResolvePath(DataRootDir, "data", baseDirectory);

        public string GetBackupsRootPath(string? baseDirectory = null)
            => ResolvePath(BackupsRootDir, "backups", baseDirectory);

        public string GetPackagesRootPath(string? baseDirectory = null)
            => ResolvePath(PackagesRootDir, "packages", baseDirectory);

        public string? GetConfiguredNssmPath(string? baseDirectory = null)
        {
            if (string.IsNullOrWhiteSpace(NssmPath))
            {
                return null;
            }

            var trimmed = NssmPath.Trim();
            if (Path.IsPathRooted(trimmed))
            {
                return Path.GetFullPath(trimmed);
            }

            var effectiveBase = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppContext.BaseDirectory
                : baseDirectory;

            return Path.GetFullPath(Path.Combine(effectiveBase, trimmed));
        }

        public static string ResolvePath(string? configuredPath, string defaultRelative, string? baseDirectory = null)
        {
            var effectiveBase = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppContext.BaseDirectory
                : baseDirectory;

            var target = string.IsNullOrWhiteSpace(configuredPath)
                ? defaultRelative
                : configuredPath.Trim();

            return Path.IsPathRooted(target)
                ? Path.GetFullPath(target)
                : Path.GetFullPath(Path.Combine(effectiveBase, target));
        }
    }
}
