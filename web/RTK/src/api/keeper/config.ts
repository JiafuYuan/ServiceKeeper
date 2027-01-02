import { http } from "@/utils/http";

export interface ConfigEntryItem {
  relativePath: string;
  name: string;
  isDirectory: boolean;
  sizeBytes: number;
  lastModifiedTime: string;
  isPreserved: boolean;
  isBackupFile: boolean;
  isEditable: boolean;
}

export interface ConfigDirectoryEntries {
  serviceId: string;
  serviceName: string;
  workDirectory: string;
  currentSubPath: string;
  isTruncated: boolean;
  maxEntries: number;
  items: ConfigEntryItem[];
}

export interface ConfigBackupInfo {
  relativePath: string;
  fileName: string;
  sizeBytes: number;
  lastModifiedTime: string;
}

export interface ConfigFileDetail {
  serviceId: string;
  relativePath: string;
  fileName: string;
  content: string;
  encoding: string;
  sizeBytes: number;
  lastModifiedTime: string;
  sha256: string;
  isPreserved: boolean;
  isBackupFile: boolean;
  isReadOnly: boolean;
  isJson: boolean;
  backups: ConfigBackupInfo[];
}

export interface SaveConfigFilePayload {
  relativePath: string;
  content: string;
}

export interface SaveConfigFileResult {
  relativePath: string;
  backupRelativePath?: string | null;
  savedAt: string;
  sha256: string;
  encoding: string;
  sizeBytes: number;
  serviceIsRunning: boolean;
  suggestRestart: boolean;
}

export interface JsonValidationResult {
  isValid: boolean;
  lineNumber?: number | null;
  bytePositionInLine?: number | null;
  errorMessage?: string | null;
}

/** 浏览托管服务工作目录及子目录文件列表 */
export const getConfigEntries = (serviceId: string, subPath = "") => {
  return http.request<{ data: ConfigDirectoryEntries }>(
    "get",
    `/service-config/${serviceId}/entries`,
    {
      params: subPath ? { subPath } : undefined
    }
  );
};

export interface HostFsEntry {
  name: string;
  fullPath: string;
  isDirectory: boolean;
  isDrive: boolean;
  isExecutable: boolean;
  sizeBytes: number;
  lastModifiedTime?: string | null;
  description?: string | null;
}

export interface HostFsListResult {
  currentPath: string;
  parentPath?: string | null;
  isDriveList: boolean;
  isTruncated: boolean;
  maxEntries: number;
  items: HostFsEntry[];
}

/** 浏览本机磁盘与目录（用于选择工作目录或主程序文件） */
export const browseHostFs = (
  path = "",
  mode: "directory" | "executable" = "directory"
) => {
  return http.request<{ data: HostFsListResult }>(
    "get",
    "/service-config/host-fs",
    {
      params: path ? { path, mode } : { mode }
    }
  );
};

/** 按工作目录路径浏览目录及文件列表（用于新增/编辑服务时可视化选择保留项） */
export const browseWorkDirectory = (workDirectory: string, subPath = "") => {
  return http.request<{ data: ConfigDirectoryEntries }>(
    "get",
    "/service-config/browse-directory",
    {
      params: subPath ? { workDirectory, subPath } : { workDirectory }
    }
  );
};

/** 读取托管服务配置文件内容（支持 .bak 只读预览） */
export const getConfigFile = (serviceId: string, relativePath: string) => {
  return http.request<{ data: ConfigFileDetail }>(
    "get",
    `/service-config/${serviceId}/file`,
    {
      params: { relativePath }
    }
  );
};

/** 保存托管服务配置文件（JSON 强制校验 + 自动 .bak 备份 + 原子落盘） */
export const saveConfigFile = (
  serviceId: string,
  data: SaveConfigFilePayload
) => {
  return http.request<{ data: SaveConfigFileResult }>(
    "put",
    `/service-config/${serviceId}/file`,
    { data }
  );
};

/** 预校验 JSON 语法 */
export const validateConfigJson = (serviceId: string, content: string) => {
  return http.request<{ data: JsonValidationResult }>(
    "post",
    `/service-config/${serviceId}/validate-json`,
    {
      data: { content }
    }
  );
};

export interface ConfigDiffLine {
  type: "Unchanged" | "Added" | "Removed";
  leftLineNumber?: number | null;
  rightLineNumber?: number | null;
  text: string;
}

export interface ConfigDiffResult {
  leftRelativePath: string;
  rightRelativePath: string;
  leftContent: string;
  rightContent: string;
  leftEncoding: string;
  rightEncoding: string;
  addedLineCount: number;
  removedLineCount: number;
  isFallbackDiff: boolean;
  lines: ConfigDiffLine[];
}

export interface RestoreConfigBackupPayload {
  targetRelativePath: string;
  backupRelativePath: string;
}

export interface RestoreConfigBackupResult {
  targetRelativePath: string;
  restoredFromBackup: string;
  newBackupRelativePath?: string | null;
  savedAt: string;
  serviceIsRunning: boolean;
  suggestRestart: boolean;
}

/** 对比同服务下两个配置文件的行级差异 */
export const diffConfigFiles = (
  serviceId: string,
  leftRelativePath: string,
  rightRelativePath: string
) => {
  return http.request<{ data: ConfigDiffResult }>(
    "get",
    `/service-config/${serviceId}/diff`,
    {
      params: { leftRelativePath, rightRelativePath }
    }
  );
};

/** 一键还原同目录合法 .bak 备份（还原前先自动备份当前现网） */
export const restoreConfigBackup = (
  serviceId: string,
  data: RestoreConfigBackupPayload
) => {
  return http.request<{ data: RestoreConfigBackupResult }>(
    "post",
    `/service-config/${serviceId}/restore-backup`,
    { data }
  );
};
