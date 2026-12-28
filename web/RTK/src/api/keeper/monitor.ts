import { http } from "@/utils/http";
import type { NssmInfo, ServiceStatus } from "./service";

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
