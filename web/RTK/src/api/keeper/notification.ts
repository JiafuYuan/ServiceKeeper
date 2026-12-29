import { http } from "@/utils/http";
import type { PagedResponse } from "@/api/keeper/service";

export type NotificationChannelType =
  | "Smtp"
  | "Feishu"
  | "DingTalk"
  | "WeCom"
  | "CustomWebhook";

export type AlertEventType =
  | "ServiceStoppedUnexpectedly"
  | "RestartFailed"
  | "UpgradeSucceeded"
  | "UpgradeFailed"
  | "RollbackTriggered"
  | "ServiceRecovered"
  | "Test";

export const SUBSCRIBABLE_ALERT_EVENTS: {
  value: Exclude<AlertEventType, "Test">;
  label: string;
  tagType: "danger" | "warning" | "success" | "primary" | "info";
}[] = [
  {
    value: "ServiceStoppedUnexpectedly",
    label: "服务异常停止",
    tagType: "danger"
  },
  { value: "RestartFailed", label: "服务重启失败", tagType: "danger" },
  { value: "UpgradeSucceeded", label: "升级成功", tagType: "success" },
  { value: "UpgradeFailed", label: "升级/回滚失败", tagType: "danger" },
  { value: "RollbackTriggered", label: "触发回滚", tagType: "warning" },
  { value: "ServiceRecovered", label: "服务恢复运行", tagType: "success" }
];

export const CHANNEL_TYPE_META: Record<
  NotificationChannelType,
  {
    label: string;
    tagType: "primary" | "success" | "warning" | "info" | "danger";
  }
> = {
  Smtp: { label: "SMTP 邮件", tagType: "primary" },
  Feishu: { label: "飞书机器人", tagType: "info" },
  DingTalk: { label: "钉钉机器人", tagType: "warning" },
  WeCom: { label: "企业微信", tagType: "success" },
  CustomWebhook: { label: "自定义 Webhook", tagType: "danger" }
};

export interface SmtpChannelConfigModel {
  host: string;
  port: number;
  securityMode: "Auto" | "SslOnConnect" | "StartTls" | "None";
  username: string;
  password: string;
  fromAddress: string;
  fromName: string;
  toAddresses: string;
}

export interface ImWebhookChannelConfigModel {
  webhookUrl: string;
  secret: string;
  atAll: boolean;
}

export interface CustomWebhookChannelConfigModel {
  webhookUrl: string;
  httpMethod: "POST" | "PUT";
  headers?: Record<string, string>;
  contentType: string;
  bodyTemplate: string;
}

export interface NotificationChannelItem {
  id: string;
  name: string;
  channelType: NotificationChannelType;
  isEnabled: boolean;
  configJson: string;
  subscribedEvents: AlertEventType[];
  cooldownMinutes: number;
  lastTestTime?: string | null;
  lastTestSuccess?: boolean | null;
  creationTime: string;
  lastModificationTime?: string | null;
}

export interface NotificationChannelSavePayload {
  name: string;
  channelType: NotificationChannelType;
  isEnabled: boolean;
  configJson: string;
  subscribedEvents: AlertEventType[];
  cooldownMinutes: number;
}

export interface NotificationTestResult {
  recordId: string;
  channelId: string;
  channelName: string;
  channelType: NotificationChannelType;
  isSuccess: boolean;
  errorMessage?: string | null;
  sentAt: string;
  durationMs: number;
}

export interface NotificationRecordItem {
  id: string;
  channelId: string;
  channelName: string;
  channelType: NotificationChannelType;
  serviceId?: string | null;
  serviceName?: string | null;
  eventType: AlertEventType;
  title: string;
  content: string;
  isSuccess: boolean;
  isSuppressed: boolean;
  errorMessage?: string | null;
  sentAt: string;
  durationMs: number;
}

export interface NotificationRecordQueryParams {
  channelId?: string;
  eventType?: AlertEventType | "";
  isSuccess?: boolean;
  isSuppressed?: boolean;
  keyword?: string;
  skipCount?: number;
  maxResultCount?: number;
}

/** 获取全部通知渠道列表（敏感字段已脱敏） */
export const getNotificationChannels = () => {
  return http.request<{ data: NotificationChannelItem[] }>(
    "get",
    "/notification/channels"
  );
};

/** 获取单个通知渠道详情 */
export const getNotificationChannel = (id: string) => {
  return http.request<{ data: NotificationChannelItem }>(
    "get",
    `/notification/channels/${id}`
  );
};

/** 新增通知渠道 */
export const createNotificationChannel = (
  data: NotificationChannelSavePayload
) => {
  return http.request<{ data: NotificationChannelItem }>(
    "post",
    "/notification/channels",
    { data }
  );
};

/** 更新通知渠道（敏感字段留空或保持 ****** 保留原密钥） */
export const updateNotificationChannel = (
  id: string,
  data: NotificationChannelSavePayload
) => {
  return http.request<{ data: NotificationChannelItem }>(
    "put",
    `/notification/channels/${id}`,
    { data }
  );
};

/** 删除通知渠道 */
export const deleteNotificationChannel = (id: string) => {
  return http.request<void>("delete", `/notification/channels/${id}`);
};

/** 发送测试通知 */
export const testNotificationChannel = (id: string) => {
  return http.request<{ data: NotificationTestResult }>(
    "post",
    `/notification/channels/${id}/test`,
    { timeout: 30000 }
  );
};

/** 分页查询通知发送历史 */
export const getNotificationRecords = (
  params?: NotificationRecordQueryParams
) => {
  return http.request<{ data: PagedResponse<NotificationRecordItem> }>(
    "get",
    "/notification/records",
    { params }
  );
};
