using System.ComponentModel.DataAnnotations;

namespace Yi.Abp.Application.Contracts.Dtos.Keeper
{
    public class ConfigEntryDto
    {
        public string RelativePath { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsDirectory { get; set; }

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }

        public bool IsPreserved { get; set; }

        public bool IsBackupFile { get; set; }

        public bool IsEditable { get; set; }
    }

    public class ConfigDirectoryEntriesDto
    {
        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public string WorkDirectory { get; set; } = string.Empty;

        public string CurrentSubPath { get; set; } = string.Empty;

        public bool IsTruncated { get; set; }

        public int MaxEntries { get; set; }

        public List<ConfigEntryDto> Items { get; set; } = new();
    }

    public class ConfigBackupInfoDto
    {
        public string RelativePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }
    }

    public class ConfigFileDto
    {
        public Guid ServiceId { get; set; }

        public string RelativePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Encoding { get; set; } = "UTF-8";

        public long SizeBytes { get; set; }

        public DateTime LastModifiedTime { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public bool IsPreserved { get; set; }

        public bool IsBackupFile { get; set; }

        public bool IsReadOnly { get; set; }

        public bool IsJson { get; set; }

        public List<ConfigBackupInfoDto> Backups { get; set; } = new();
    }

    public class SaveConfigFileInput
    {
        [Required(ErrorMessage = "配置文件相对路径不能为空")]
        public string RelativePath { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }

    public class SaveConfigFileResultDto
    {
        public string RelativePath { get; set; } = string.Empty;

        public string? BackupRelativePath { get; set; }

        public DateTime SavedAt { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public string Encoding { get; set; } = "UTF-8";

        public long SizeBytes { get; set; }

        public bool ServiceIsRunning { get; set; }

        public bool SuggestRestart { get; set; }
    }

    public class ValidateJsonInput
    {
        public string Content { get; set; } = string.Empty;
    }

    public class JsonValidationResultDto
    {
        public bool IsValid { get; set; }

        public long? LineNumber { get; set; }

        public long? BytePositionInLine { get; set; }

        public string? ErrorMessage { get; set; }
    }

    public class HostFsEntryDto
    {
        public string Name { get; set; } = string.Empty;

        public string FullPath { get; set; } = string.Empty;

        public bool IsDirectory { get; set; }

        public bool IsDrive { get; set; }

        public bool IsExecutable { get; set; }

        public long SizeBytes { get; set; }

        public DateTime? LastModifiedTime { get; set; }

        public string? Description { get; set; }
    }

    public class HostFsListDto
    {
        public string CurrentPath { get; set; } = string.Empty;

        public string? ParentPath { get; set; }

        public bool IsDriveList { get; set; }

        public bool IsTruncated { get; set; }

        public int MaxEntries { get; set; }

        public List<HostFsEntryDto> Items { get; set; } = new();
    }

    public class ConfigDiffLineDto
    {
        public string Type { get; set; } = "Unchanged";

        public int? LeftLineNumber { get; set; }

        public int? RightLineNumber { get; set; }

        public string Text { get; set; } = string.Empty;
    }

    public class ConfigDiffDto
    {
        public string LeftRelativePath { get; set; } = string.Empty;

        public string RightRelativePath { get; set; } = string.Empty;

        public string LeftContent { get; set; } = string.Empty;

        public string RightContent { get; set; } = string.Empty;

        public string LeftEncoding { get; set; } = "UTF-8";

        public string RightEncoding { get; set; } = "UTF-8";

        public int AddedLineCount { get; set; }

        public int RemovedLineCount { get; set; }

        public bool IsFallbackDiff { get; set; }

        public List<ConfigDiffLineDto> Lines { get; set; } = new();
    }

    public class RestoreConfigBackupInput
    {
        [Required(ErrorMessage = "目标配置文件相对路径不能为空")]
        public string TargetRelativePath { get; set; } = string.Empty;

        [Required(ErrorMessage = "备份文件相对路径不能为空")]
        public string BackupRelativePath { get; set; } = string.Empty;
    }

    public class RestoreConfigBackupResultDto
    {
        public string TargetRelativePath { get; set; } = string.Empty;

        public string RestoredFromBackup { get; set; } = string.Empty;

        public string? NewBackupRelativePath { get; set; }

        public DateTime SavedAt { get; set; }

        public bool ServiceIsRunning { get; set; }

        public bool SuggestRestart { get; set; }
    }
}
