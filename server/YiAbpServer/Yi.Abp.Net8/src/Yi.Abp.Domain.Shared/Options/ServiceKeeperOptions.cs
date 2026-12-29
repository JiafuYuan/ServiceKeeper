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

        /// <summary>
        /// 单个升级包大小上限（MB，默认 500）
        /// </summary>
        public int MaxPackageSizeMb { get; set; } = 500;

        /// <summary>
        /// 升级包解压后累计字节上限（MB，默认 2048，防 ZipBomb）
        /// </summary>
        public int MaxExtractedSizeMb { get; set; } = 2048;

        /// <summary>
        /// 升级包内最大条目数上限（默认 50000，防 ZipBomb）
        /// </summary>
        public int MaxZipEntryCount { get; set; } = 50000;

        /// <summary>
        /// 上传暂存升级包保留时长（小时，默认 24 小时，超期自动清理）
        /// </summary>
        public int UploadPackageTtlHours { get; set; } = 24;

        /// <summary>
        /// 允许读取的外部日志根目录白名单（默认空：严格锁定日志读取在各服务 WorkDirectory 内）
        /// 支持绝对路径或相对 AppContext.BaseDirectory 的路径。
        /// </summary>
        public List<string> AllowedLogRoots { get; set; } = new();

        public string GetDataRootPath(string? baseDirectory = null)
            => ResolvePath(DataRootDir, "data", baseDirectory);

        public string GetBackupsRootPath(string? baseDirectory = null)
            => ResolvePath(BackupsRootDir, "backups", baseDirectory);

        public string GetPackagesRootPath(string? baseDirectory = null)
            => ResolvePath(PackagesRootDir, "packages", baseDirectory);

        public string ResolveBackupsRootDir(string? baseDirectory = null)
            => GetBackupsRootPath(baseDirectory);

        public string ResolvePackagesRootDir(string? baseDirectory = null)
            => GetPackagesRootPath(baseDirectory);

        public long GetMaxPackageSizeBytes()
            => Math.Max(1L, MaxPackageSizeMb) * 1024L * 1024L;

        public long GetMaxExtractedSizeBytes()
            => Math.Max(1L, MaxExtractedSizeMb) * 1024L * 1024L;

        public int GetMaxZipEntryCount()
            => Math.Max(1, MaxZipEntryCount);

        public TimeSpan GetUploadPackageTtl()
            => TimeSpan.FromHours(Math.Max(1, UploadPackageTtlHours));

        public IReadOnlyList<string> GetAllowedLogRootPaths(string? baseDirectory = null)
        {
            if (AllowedLogRoots == null || AllowedLogRoots.Count == 0)
            {
                return Array.Empty<string>();
            }

            var effectiveBase = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppContext.BaseDirectory
                : baseDirectory;

            var comparer = OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal;

            var results = new List<string>(AllowedLogRoots.Count);
            foreach (var raw in AllowedLogRoots)
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                var trimmed = raw.Trim();
                // 拒绝驱动器相对路径或无盘符根路径
                if (Path.IsPathRooted(trimmed) && !Path.IsPathFullyQualified(trimmed))
                {
                    continue;
                }

                try
                {
                    var full = Path.IsPathFullyQualified(trimmed)
                        ? Path.GetFullPath(trimmed)
                        : Path.GetFullPath(Path.Combine(effectiveBase, trimmed));
                    results.Add(Path.TrimEndingDirectorySeparator(full));
                }
                catch
                {
                    // 忽略非法路径配置
                }
            }

            return results.Distinct(comparer).ToList();
        }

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
