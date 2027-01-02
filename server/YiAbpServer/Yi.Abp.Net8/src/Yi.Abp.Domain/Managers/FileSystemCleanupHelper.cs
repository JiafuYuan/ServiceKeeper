using Volo.Abp;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 文件系统安全清理工具：
    /// 1. 递归删除目录时严格检测并跳过 NTFS 符号链接/目录联接（ReparsePoint），
    ///    对联接本身仅执行非递归删除，绝不进入或删除联接指向的外部目标；
    /// 2. 对普通子文件与目录先剥离 ReadOnly 属性后再删除，杜绝 Windows 只读属性导致清理残留。
    /// </summary>
    public static class FileSystemCleanupHelper
    {
        public static bool IsReparsePoint(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            try
            {
                return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 沿盘符/UNC 根路径逐级向下检测每个已存在的祖先目录与目标目录自身，
        /// 任一节点包含 NTFS ReparsePoint/Junction/符号链接即立即拒绝。
        /// </summary>
        public static void EnsureNoReparsePointOnTargetOrAncestors(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
            {
                return;
            }

            var root = Path.GetPathRoot(fullPath);
            if (string.IsNullOrEmpty(root))
            {
                return;
            }

            var relative = Path.GetRelativePath(root, fullPath);
            if (relative == ".")
            {
                return;
            }

            var current = root;
            foreach (var segment in relative.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries))
            {
                current = Path.Combine(current, segment);
                if (!Directory.Exists(current) && !File.Exists(current))
                {
                    break;
                }

                if (IsReparsePoint(current))
                {
                    throw new UserFriendlyException(
                        $"安全拦截：工作目录路径包含符号链接或目录联接（{current}），已拒绝操作。");
                }
            }
        }

        public static void ClearReadOnlyAttribute(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                var attrs = File.GetAttributes(path);
                if ((attrs & FileAttributes.ReparsePoint) != 0)
                {
                    return;
                }

                if ((attrs & FileAttributes.ReadOnly) != 0)
                {
                    File.SetAttributes(path, attrs & ~FileAttributes.ReadOnly);
                }
            }
            catch
            {
            }
        }

        public static void SafeDeleteFile(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                if (!File.Exists(path))
                {
                    return;
                }

                ClearReadOnlyAttribute(path);
                File.Delete(path);
            }
            catch
            {
            }
        }

        public static void SafeDeleteDirectory(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                return;
            }

            try
            {
                DeleteDirectorySafeInternal(path);
            }
            catch
            {
            }
        }

        private static void DeleteDirectorySafeInternal(string dirPath)
        {
            FileAttributes dirAttrs;
            try
            {
                dirAttrs = File.GetAttributes(dirPath);
            }
            catch
            {
                return;
            }

            // 若当前目录为 ReparsePoint/Junction，绝不进入其子项，仅删除联接自身
            if ((dirAttrs & FileAttributes.ReparsePoint) != 0)
            {
                TryDelete(() => Directory.Delete(dirPath, recursive: false));
                return;
            }

            IEnumerable<FileSystemInfo> entries;
            try
            {
                entries = new DirectoryInfo(dirPath).EnumerateFileSystemInfos();
            }
            catch
            {
                entries = Array.Empty<FileSystemInfo>();
            }

            foreach (var entry in entries)
            {
                FileAttributes entryAttrs;
                try
                {
                    entryAttrs = entry.Attributes;
                }
                catch
                {
                    continue;
                }

                if ((entryAttrs & FileAttributes.ReparsePoint) != 0)
                {
                    if ((entryAttrs & FileAttributes.Directory) != 0)
                    {
                        TryDelete(() => Directory.Delete(entry.FullName, recursive: false));
                    }
                    else
                    {
                        TryDelete(() => File.Delete(entry.FullName));
                    }

                    continue;
                }

                if (entry is DirectoryInfo subDir)
                {
                    DeleteDirectorySafeInternal(subDir.FullName);
                }
                else
                {
                    ClearReadOnlyAttribute(entry.FullName);
                    TryDelete(() => File.Delete(entry.FullName));
                }
            }

            ClearReadOnlyAttribute(dirPath);
            TryDelete(() => Directory.Delete(dirPath, recursive: false));
        }

        private static void TryDelete(Action action)
        {
            try
            {
                action();
            }
            catch
            {
            }
        }
    }
}
