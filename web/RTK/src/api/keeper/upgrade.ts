import { http } from "@/utils/http";
import type { PagedResponse, ServiceDeployMode } from "@/api/keeper/service";

export type UpgradeStatus =
  | "Pending"
  | "Stopping"
  | "BackingUp"
  | "Deploying"
  | "Starting"
  | "HealthChecking"
  | "Succeeded"
  | "Failed"
  | "RolledBack";

export type UpgradeOperationType = "Upgrade" | "Rollback";

export interface UploadedPackageInfo {
  packageToken: string;
  fileName: string;
  sizeBytes: number;
  sha256: string;
  entryCount: number;
  topLevelEntries: string[];
  suggestedStripTopLevel: boolean;
}

export interface ExecuteUpgradePayload {
  packageToken?: string;
  packageRelativePath?: string;
  targetVersion?: string;
  stripTopLevelDirectory: boolean;
  autoRollbackOnFail?: boolean;
  incrementalOverlay?: boolean;
}

export interface ExecuteRollbackPayload {
  backupId: string;
  restorePreservedFiles: boolean;
}

export interface ServiceBackupItem {
  backupId: string;
  serviceName: string;
  displayName?: string | null;
  version?: string | null;
  createdAt: string;
  fileCount: number;
  archiveSizeBytes: number;
  archiveSha256?: string | null;
  relativePath: string;
  hasValidArchive: boolean;
}

export interface UpgradeStepItem {
  stepName: string;
  stage: string;
  startedAt: string;
  finishedAt?: string | null;
  durationMs: number;
  isCompleted?: boolean;
  isSuccess: boolean;
  message: string;
}

export interface SkippedPreserveFileItem {
  relativePath: string;
  action:
    | "PreservedAndSavedAsNew"
    | "PreservedSkipped"
    | "CreatedMissingPreserved"
    | string;
  newFileRelativePath?: string | null;
}

export interface ServiceUpgradeLogItem {
  id: string;
  serviceId: string;
  serviceName: string;
  operationType: UpgradeOperationType;
  packageFileName?: string | null;
  packageSizeBytes?: number | null;
  packageSha256?: string | null;
  targetVersion?: string | null;
  backupPath?: string | null;
  status: UpgradeStatus;
  skippedFileCount: number;
  errorMessage?: string | null;
  autoRolledBack: boolean;
  startedAt: string;
  finishedAt?: string | null;
  durationMs: number;
  operatorName?: string | null;
}

export interface ServiceUpgradeLogDetail extends ServiceUpgradeLogItem {
  steps: UpgradeStepItem[];
  skippedFiles: SkippedPreserveFileItem[];
}

export interface UpgradeLogQueryParams {
  serviceId?: string;
  operationType?: UpgradeOperationType | "";
  status?: UpgradeStatus | "";
  keyword?: string;
  skipCount?: number;
  maxResultCount?: number;
}

export interface UpgradeAsyncAccepted {
  upgradeLogId: string;
  serviceId: string;
  serviceName: string;
  operationType: UpgradeOperationType;
  status: UpgradeStatus;
  startedAt: string;
}

export interface UpgradeProgressInfo {
  upgradeLogId: string;
  serviceId: string;
  serviceName: string;
  deployMode?: ServiceDeployMode;
  operationType: UpgradeOperationType;
  status: UpgradeStatus;
  isTerminal: boolean;
  currentStageIndex: number;
  totalStages: number;
  healthCheckSeconds: number;
  healthCheckRemainingSeconds?: number | null;
  backupPath?: string | null;
  autoRolledBack: boolean;
  errorMessage?: string | null;
  durationMs: number;
  startedAt: string;
  finishedAt?: string | null;
  targetVersion?: string | null;
  packageFileName?: string | null;
  steps: UpgradeStepItem[];
  skippedFiles: SkippedPreserveFileItem[];
}

export const TERMINAL_UPGRADE_STATUSES: UpgradeStatus[] = [
  "Succeeded",
  "Failed",
  "RolledBack"
];

export function isTerminalUpgradeStatus(status?: string | null): boolean {
  return Boolean(
    status && TERMINAL_UPGRADE_STATUSES.includes(status as UpgradeStatus)
  );
}

export type UpgradeStageKey =
  | "Pending"
  | "Stopping"
  | "BackingUp"
  | "Deploying"
  | "Starting"
  | "HealthChecking";

export interface UpgradeStageDefinition {
  key: UpgradeStageKey;
  title: string;
}

/** 按托管模式（WindowsService / WebDirectory）与操作类型（Upgrade / Rollback）返回实际执行的阶段列表 */
export function getUpgradeStageDefinitions(
  deployMode?: ServiceDeployMode | null,
  operationType: UpgradeOperationType = "Upgrade"
): UpgradeStageDefinition[] {
  const isWebDirectory = deployMode === "WebDirectory";
  if (operationType === "Rollback") {
    if (isWebDirectory) {
      return [
        { key: "Pending", title: "校验备份" },
        { key: "Deploying", title: "还原文件" }
      ];
    }
    return [
      { key: "Pending", title: "校验备份" },
      { key: "Stopping", title: "停止服务" },
      { key: "Deploying", title: "还原文件" },
      { key: "Starting", title: "启动服务" },
      { key: "HealthChecking", title: "健康观察" }
    ];
  }

  if (isWebDirectory) {
    return [
      { key: "Pending", title: "准备校验" },
      { key: "BackingUp", title: "日期备份" },
      { key: "Deploying", title: "目录部署" }
    ];
  }

  return [
    { key: "Pending", title: "准备校验" },
    { key: "Stopping", title: "停止服务" },
    { key: "BackingUp", title: "日期备份" },
    { key: "Deploying", title: "目录部署" },
    { key: "Starting", title: "启动服务" },
    { key: "HealthChecking", title: "健康观察" }
  ];
}

export function getSkippedStagesLabel(
  deployMode?: ServiceDeployMode | null
): string {
  return deployMode === "WebDirectory"
    ? "目录发布模式：已跳过停服 / 启服 / 健康观察"
    : "";
}

export function resolveUpgradeActiveStepIndex(
  progress: Pick<UpgradeProgressInfo, "status" | "steps"> | null | undefined,
  stages: UpgradeStageDefinition[]
): number {
  if (!progress || stages.length === 0) return 0;
  if (progress.status === "Succeeded") return stages.length;

  const directIdx = stages.findIndex(s => s.key === progress.status);
  if (directIdx >= 0) return directIdx;

  let maxIdx = 0;
  for (const step of progress.steps || []) {
    const stageName = (step.stage || "").toLowerCase();
    const idx = stages.findIndex(s => s.key.toLowerCase() === stageName);
    if (idx > maxIdx) {
      maxIdx = idx;
    }
  }
  return maxIdx;
}

export function resolveUpgradeStepStatus(
  status?: UpgradeStatus | null
): "process" | "finish" | "error" | "wait" {
  if (!status) return "process";
  if (status === "Succeeded") return "finish";
  if (status === "Failed" || status === "RolledBack") return "error";
  return "process";
}

/** 上传并安全预检 .zip 升级包 */
export const uploadUpgradePackage = (
  serviceId: string,
  file: File,
  onUploadProgress?: (percent: number) => void
) => {
  const formData = new FormData();
  formData.append("file", file);

  return http.request<{ data: UploadedPackageInfo }>(
    "post",
    `/service-upgrade/${serviceId}/upload-package`,
    {
      data: formData,
      timeout: 600000,
      onUploadProgress: evt => {
        if (onUploadProgress && evt.total && evt.total > 0) {
          onUploadProgress(Math.min(100, Math.round((evt.loaded * 100) / evt.total)));
        }
      }
    },
    {
      headers: { "Content-Type": "multipart/form-data" }
    }
  );
};

/** 执行日期备份安全升级 */
export const executeServiceUpgrade = (
  serviceId: string,
  data: ExecuteUpgradePayload
) => {
  return http.request<{ data: ServiceUpgradeLogDetail }>(
    "post",
    `/service-upgrade/${serviceId}/execute`,
    {
      data,
      timeout: 600000
    }
  );
};

/** 查询服务历史日期备份列表 */
export const getServiceBackups = (serviceId: string) => {
  return http.request<{ data: ServiceBackupItem[] }>(
    "get",
    `/service-upgrade/${serviceId}/backups`
  );
};

/** 一键回滚至指定历史日期备份 */
export const rollbackService = (
  serviceId: string,
  data: ExecuteRollbackPayload
) => {
  return http.request<{ data: ServiceUpgradeLogDetail }>(
    "post",
    `/service-upgrade/${serviceId}/rollback`,
    {
      data,
      timeout: 600000
    }
  );
};

/** 分页查询历史升级 / 回滚记录 */
export const getUpgradeLogs = (params?: UpgradeLogQueryParams) => {
  return http.request<{ data: PagedResponse<ServiceUpgradeLogItem> }>(
    "get",
    "/service-upgrade/logs",
    { params }
  );
};

/** 查询单次升级 / 回滚完整明细 */
export const getUpgradeLogDetail = (id: string) => {
  return http.request<{ data: ServiceUpgradeLogDetail }>(
    "get",
    `/service-upgrade/logs/${id}`
  );
};

/** 异步触发安全升级（立即返回 Pending + UpgradeLogId） */
export const executeServiceUpgradeAsync = (
  serviceId: string,
  data: ExecuteUpgradePayload
) => {
  return http.request<{ data: UpgradeAsyncAccepted }>(
    "post",
    `/service-upgrade/${serviceId}/execute-async`,
    { data }
  );
};

/** 异步触发历史备份回滚（立即返回 Pending + UpgradeLogId） */
export const rollbackServiceAsync = (
  serviceId: string,
  data: ExecuteRollbackPayload
) => {
  return http.request<{ data: UpgradeAsyncAccepted }>(
    "post",
    `/service-upgrade/${serviceId}/rollback-async`,
    { data }
  );
};

/** 实时查询升级 / 回滚执行进度与健康观察倒计时 */
export const getUpgradeLogProgress = (id: string) => {
  return http.request<{ data: UpgradeProgressInfo }>(
    "get",
    `/service-upgrade/logs/${id}/progress`
  );
};
