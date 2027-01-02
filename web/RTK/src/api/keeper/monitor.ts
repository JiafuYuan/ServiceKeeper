import { http } from "@/utils/http";
import type {
  HealthCheckType,
  NssmInfo,
  ServiceDeployMode,
  ServiceStatus
} from "./service";

export type AppHealthStatus = "NotConfigured" | "Unknown" | "Healthy" | "Unhealthy";

export interface MonitorEngineStatus {
  isEngineRunning: boolean;
  intervalSeconds: number;
  startedAt?: string | null;
  lastHeartbeatTime?: string | null;
  lastPollCompletedTime?: string | null;
  totalPollCycles: number;
  lastEngineError?: string | null;
}

export interface ServiceMonitorSnapshot {
  serviceId: string;
  serviceName: string;
  displayName: string;
  deployMode: ServiceDeployMode;
  workDirectory: string;
  currentVersion?: string | null;
  monitorEnabled: boolean;
  status: ServiceStatus;
  previousStatus?: ServiceStatus | null;
  pid?: number | null;
  isProcessAlive: boolean;
  workingSetMb?: number | null;
  processStartTime?: string | null;
  lastCheckTime?: string | null;
  lastStatusChangedTime?: string | null;
  lastError?: string | null;
  monitorHeartbeatTime?: string | null;
  healthCheckType: HealthCheckType;
  appHealthStatus: AppHealthStatus;
  appHealthLatencyMs?: number | null;
  appHealthMessage?: string | null;
  appHealthCheckedAt?: string | null;
}

export interface AppHealthProbeResult {
  serviceId: string;
  serviceName: string;
  healthCheckType: HealthCheckType;
  enabled: boolean;
  isHealthy: boolean;
  appHealthStatus: AppHealthStatus;
  latencyMs: number;
  statusCode?: number | null;
  message: string;
  checkedAt: string;
}

export interface RetentionPolicy {
  enabled: boolean;
  cleanupIntervalHours: number;
  maxBackupsPerService: number;
  minBackupsToKeep: number;
  backupRetentionDays: number;
  upgradeLogRetentionDays: number;
  notificationRecordRetentionDays: number;
}

export interface RetentionCleanupRun {
  executedAt: string;
  durationMs: number;
  isSuccess: boolean;
  deletedBackupCount: number;
  freedBytes: number;
  skippedLockedServiceCount: number;
  deletedUpgradeLogCount: number;
  deletedNotificationRecordCount: number;
  errorMessage?: string | null;
}

export interface RetentionSummary {
  policy: RetentionPolicy;
  lastRun?: RetentionCleanupRun | null;
}

export interface MonitorOverview {
  totalCount: number;
  runningCount: number;
  stoppedCount: number;
  notInstalledCount: number;
  errorCount: number;
  otherCount: number;
  engine: MonitorEngineStatus;
  nssm: NssmInfo;
  services: ServiceMonitorSnapshot[];
}

export type LogStreamType = "stdout" | "stderr";

export interface ServiceLogRead {
  serviceId: string;
  serviceName: string;
  stream: LogStreamType;
  filePath: string;
  fileExists: boolean;
  content: string;
  lines: string[];
  fileLength: number;
  nextOffset: number;
  truncated: boolean;
  hasMore: boolean;
  encoding: string;
  lastModifiedTime?: string | null;
}

export interface SecurityStatus {
  isUsingDefaultAdminPassword: boolean;
  checkedUserName: string;
  message?: string | null;
}

/** 获取运行监控总览与全部服务快照 */
export const getMonitorOverview = () => {
  return http.request<{ data: MonitorOverview }>(
    "get",
    "/service-monitor/overview"
  );
};

/** 获取单个托管服务的实时监控快照 */
export const getServiceMonitorSnapshot = (serviceId: string) => {
  return http.request<{ data: ServiceMonitorSnapshot }>(
    "get",
    `/service-monitor/${serviceId}/snapshot`
  );
};

/** 手动触发一轮全量巡检 */
export const pollMonitorNow = () => {
  return http.request<{ data: MonitorOverview }>(
    "post",
    "/service-monitor/poll-now"
  );
};

/** 读取服务 stdout / stderr 日志（支持尾行 tail 与增量 offset 拉取） */
export const getServiceLogs = (
  serviceId: string,
  params: {
    stream?: LogStreamType;
    tailLines?: number;
    offset?: number;
  } = {}
) => {
  return http.request<{ data: ServiceLogRead }>(
    "get",
    `/service-monitor/${serviceId}/logs`,
    { params }
  );
};

/** 按需立即执行单服务应用级健康检查探活 */
export const probeHealth = (serviceId: string) => {
  return http.request<{ data: AppHealthProbeResult }>(
    "post",
    `/service-monitor/${serviceId}/probe-health`
  );
};

/** 获取当前生效的轮转清理配置与最近一次清理摘要 */
export const getRetentionSummary = () => {
  return http.request<{ data: RetentionSummary }>(
    "get",
    "/service-monitor/retention-summary"
  );
};

/** 手动触发一次备份与审计日志轮转清理 */
export const runRetentionCleanup = () => {
  return http.request<{ data: RetentionCleanupRun }>(
    "post",
    "/service-monitor/run-retention-cleanup"
  );
};

/** 检查管理员账号是否仍使用默认初始密码 */
export const getSecurityStatus = () => {
  return http.request<{ data: SecurityStatus }>(
    "get",
    "/service-monitor/security-status"
  );
};
