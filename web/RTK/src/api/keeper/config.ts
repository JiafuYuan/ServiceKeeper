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
