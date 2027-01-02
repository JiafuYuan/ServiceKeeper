import { http } from "@/utils/http";

export type ServiceStatus =
  | "Unknown"
  | "NotInstalled"
  | "Stopped"
  | "Starting"
  | "Running"
  | "Stopping"
  | "Paused"
  | "Error";

export type ServiceDeployMode = "WindowsService" | "WebDirectory";

export type HealthCheckType = "None" | "Http" | "Tcp";

export type ServiceStartMode = "Auto" | "DelayedAuto" | "Demand" | "Disabled";

export type ServiceExitAction = "Restart" | "Ignore" | "Exit" | "Suicide";

export interface ServiceEnvVarItem {
  key: string;
  value: string;
}

export interface ManagedServiceItem {
  id: string;
  serviceName: string;
  deployMode: ServiceDeployMode;
  displayName: string;
  description?: string | null;
  workDirectory: string;
  executablePath: string;
  arguments?: string | null;
  stdoutLogPath: string;
  stderrLogPath: string;
  preservePatternsJson: string;
  preservePatterns: string[];
  stopTimeoutSeconds: number;
  healthCheckSeconds: number;
  autoRollbackOnFail: boolean;
  monitorEnabled: boolean;
  healthCheckType: HealthCheckType;
  healthCheckUrl?: string | null;
  healthCheckTcpHost?: string | null;
  healthCheckTcpPort?: number | null;
  healthCheckTimeoutSeconds: number;
  healthCheckExpectedStatusCode?: number | null;
  maxBackupsToKeep?: number | null;
  environmentVariablesJson?: string | null;
  environmentVariables: ServiceEnvVarItem[];
  startMode: ServiceStartMode;
  restartDelayMs: number;
  throttleSeconds: number;
  exitAction: ServiceExitAction | string;
  currentVersion?: string | null;
  lastKnownStatus: ServiceStatus;
  lastPid?: number | null;
  lastCheckTime?: string | null;
  lastStartTime?: string | null;
  creationTime: string;
  lastModificationTime?: string | null;
}

export interface ManagedServiceFormModel {
  serviceName: string;
  deployMode: ServiceDeployMode;
  displayName: string;
  description?: string;
  workDirectory: string;
  executablePath: string;
  arguments?: string;
  stdoutLogPath?: string;
  stderrLogPath?: string;
  preservePatterns: string[];
  stopTimeoutSeconds: number;
  healthCheckSeconds: number;
  autoRollbackOnFail: boolean;
  monitorEnabled: boolean;
  healthCheckType?: HealthCheckType;
  healthCheckUrl?: string;
  healthCheckTcpHost?: string;
  healthCheckTcpPort?: number | null;
  healthCheckTimeoutSeconds?: number;
  healthCheckExpectedStatusCode?: number | null;
  maxBackupsToKeep?: number | null;
  environmentVariables?: ServiceEnvVarItem[];
  startMode?: ServiceStartMode;
  restartDelayMs?: number;
  throttleSeconds?: number;
  exitAction?: ServiceExitAction | string;
  currentVersion?: string;
}

export interface NssmInfo {
  isAvailable: boolean;
  resolvedPath?: string | null;
  version?: string | null;
  source: string;
  message: string;
}

export interface ServiceControlResult {
  serviceId: string;
  serviceName: string;
  action: string;
  isSuccess: boolean;
  exitCode: number;
  currentStatus: ServiceStatus;
  message: string;
  standardOutput: string;
  standardError: string;
}

export interface PagedResponse<T> {
  totalCount: number;
  items: T[];
}

export const DEFAULT_PRESERVE_PATTERNS: string[] = [
  "appsettings.json",
  "appsettings.*.json",
  "logs/**",
  "data/**"
];

/** 分页查询托管服务 */
export const getManagedServiceList = (params?: Record<string, any>) => {
  return http.request<{ data: PagedResponse<ManagedServiceItem> }>(
    "get",
    "/managed-service",
    { params }
  );
};

/** 查询单个托管服务详情 */
export const getManagedService = (id: string) => {
  return http.request<{ data: ManagedServiceItem }>(
    "get",
    `/managed-service/${id}`
  );
};

/** 新增托管服务 */
export const createManagedService = (data: ManagedServiceFormModel) => {
  return http.request<{ data: ManagedServiceItem }>(
    "post",
    "/managed-service",
    { data }
  );
};

/** 修改托管服务 */
export const updateManagedService = (
  id: string,
  data: ManagedServiceFormModel
) => {
  return http.request<{ data: ManagedServiceItem }>(
    "put",
    `/managed-service/${id}`,
    { data }
  );
};

/** 删除托管服务记录 */
export const deleteManagedService = (id: string) => {
  return http.request("delete", `/managed-service/${id}`);
};

/** 探测主机 NSSM 运行环境 */
export const getNssmInfo = () => {
  return http.request<{ data: NssmInfo }>("get", "/managed-service/nssm-info");
};

/** 安装 Windows 服务 */
export const installManagedService = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/install`
  );
};

/** 启动 Windows 服务 */
export const startManagedService = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/start`
  );
};

/** 停止 Windows 服务 */
export const stopManagedService = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/stop`
  );
};

/** 重启 Windows 服务 */
export const restartManagedService = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/restart`
  );
};

/** 卸载 Windows 服务 */
export const uninstallManagedService = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/uninstall`
  );
};

/** 同步已安装 Windows 服务的 NSSM 运行配置 */
export const syncNssmConfig = (id: string) => {
  return http.request<{ data: ServiceControlResult }>(
    "post",
    `/managed-service/${id}/sync-nssm-config`
  );
};

/** 实时刷新单个服务状态 */
export const refreshManagedServiceStatus = (id: string) => {
  return http.request<{ data: ManagedServiceItem }>(
    "post",
    `/managed-service/${id}/refresh-status`
  );
};

/** 仅更新托管服务的升级保留白名单 */
export const updateManagedServicePreservePatterns = (
  id: string,
  preservePatterns: string[]
) => {
  return http.request<{ data: ManagedServiceItem }>(
    "put",
    `/managed-service/${id}/preserve-patterns`,
    { data: { preservePatterns } }
  );
};

export type StartupProgramKind = "DotNetAppHost" | "DotNetDll" | "NativeExe";

export interface StartupProgramCandidate {
  kind: StartupProgramKind | string;
  displayName: string;
  relativePath: string;
  executablePath: string;
  arguments: string;
  isRecommended: boolean;
  reason: string;
}

export interface StartupProgramDetectionResult {
  workDirectory: string;
  directoryExists: boolean;
  isTruncated: boolean;
  scannedFileCount: number;
  candidates: StartupProgramCandidate[];
}

export interface BootstrapUploadedPackage {
  packageToken: string;
  fileName: string;
  sizeBytes: number;
  sha256: string;
  entryCount: number;
  topLevelEntries: string[];
  suggestedStripTopLevel: boolean;
  candidates: StartupProgramCandidate[];
  candidatesWhenStripped: StartupProgramCandidate[];
}

export interface CreateServiceFromPackagePayload
  extends ManagedServiceFormModel {
  packageToken: string;
  stripTopLevelDirectory: boolean;
}

/** 扫描工作目录自动识别启动程序候选 */
export const detectStartupPrograms = (workDirectory: string) => {
  return http.request<{ data: StartupProgramDetectionResult }>(
    "get",
    "/managed-service/detect-startup",
    {
      params: { workDirectory }
    }
  );
};

/** 上传压缩包并预检建服候选启动程序 */
export const uploadBootstrapPackage = (
  file: File,
  onUploadProgress?: (percent: number) => void
) => {
  const formData = new FormData();
  formData.append("file", file);

  return http.request<{ data: BootstrapUploadedPackage }>(
    "post",
    "/managed-service/upload-bootstrap-package",
    {
      data: formData,
      timeout: 600000,
      onUploadProgress: evt => {
        if (onUploadProgress && evt.total && evt.total > 0) {
          onUploadProgress(
            Math.min(100, Math.round((evt.loaded * 100) / evt.total))
          );
        }
      }
    },
    {
      headers: { "Content-Type": "multipart/form-data" }
    }
  );
};

/** 从已预检压缩包一键解压并建服 */
export const createServiceFromPackage = (
  data: CreateServiceFromPackagePayload
) => {
  return http.request<{ data: ManagedServiceItem }>(
    "post",
    "/managed-service/create-from-package",
    {
      data,
      timeout: 600000
    }
  );
};
