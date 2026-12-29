<script setup lang="ts">
import { ref, reactive, onMounted, toRaw } from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import { PureTableBar } from "@/components/RePureTableBar";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import type { PaginationProps } from "@pureadmin/table";
import ChannelForm from "./ChannelForm.vue";
import {
  CHANNEL_TYPE_META,
  SUBSCRIBABLE_ALERT_EVENTS,
  getNotificationChannels,
  createNotificationChannel,
  updateNotificationChannel,
  deleteNotificationChannel,
  testNotificationChannel,
  getNotificationRecords,
  type AlertEventType,
  type NotificationChannelItem,
  type NotificationChannelSavePayload,
  type NotificationChannelType,
  type NotificationRecordItem
} from "@/api/keeper/notification";

import AddFill from "@iconify-icons/ri/add-circle-line";
import Refresh from "@iconify-icons/ep/refresh";

defineOptions({
  name: "KeeperNotifications"
});

const activeTab = ref<"channels" | "records">("channels");

// ---- Tab 1: 通知渠道管理 ----
const channelLoading = ref(false);
const channels = ref<NotificationChannelItem[]>([]);
const formVisible = ref(false);
const formSubmitting = ref(false);
const editingChannel = ref<NotificationChannelItem | null>(null);
const rowTestingMap = ref<Record<string, boolean>>({});
const rowTogglingMap = ref<Record<string, boolean>>({});

const channelColumns: TableColumnList = [
  { label: "渠道名称", prop: "name", minWidth: 160 },
  { label: "类型", prop: "channelType", width: 128, slot: "channelType" },
  { label: "状态", prop: "isEnabled", width: 92, slot: "isEnabled" },
  {
    label: "订阅事件",
    prop: "subscribedEvents",
    minWidth: 260,
    slot: "subscribedEvents"
  },
  { label: "冷却(分)", prop: "cooldownMinutes", width: 92, slot: "cooldown" },
  { label: "最近测试", prop: "lastTestTime", width: 185, slot: "lastTest" },
  { label: "操作", fixed: "right", width: 205, slot: "operation" }
];

// ---- Tab 2: 发送历史 ----
const recordSearchRef = ref();
const recordLoading = ref(false);
const records = ref<NotificationRecordItem[]>([]);
const recordDetailVisible = ref(false);
const activeRecord = ref<NotificationRecordItem | null>(null);

const recordQuery = reactive({
  channelId: "",
  eventType: "" as AlertEventType | "",
  resultFilter: "" as "" | "success" | "failed" | "suppressed",
  keyword: "",
  skipCount: 1,
  maxResultCount: 15
});

const recordPagination = reactive<PaginationProps>({
  total: 0,
  pageSize: 15,
  currentPage: 1,
  background: true
});

const eventOptions: { label: string; value: AlertEventType }[] = [
  ...SUBSCRIBABLE_ALERT_EVENTS.map(e => ({ label: e.label, value: e.value })),
  { label: "渠道测试通知", value: "Test" }
];

const recordColumns: TableColumnList = [
  { label: "发送时间", prop: "sentAt", width: 168 },
  { label: "通知渠道", prop: "channelName", minWidth: 160, slot: "channel" },
  { label: "关联服务", prop: "serviceName", width: 140, slot: "serviceName" },
  { label: "事件类型", prop: "eventType", width: 130, slot: "eventType" },
  {
    label: "告警标题",
    prop: "title",
    minWidth: 230,
    showOverflowTooltip: true
  },
  { label: "结果 / 抑制", prop: "isSuccess", width: 120, slot: "result" },
  { label: "耗时", prop: "durationMs", width: 90, slot: "durationMs" },
  { label: "操作", fixed: "right", width: 105, slot: "operation" }
];

function getChannelMeta(type: NotificationChannelType) {
  return (
    CHANNEL_TYPE_META[type] ?? {
      label: type,
      tagType: "info" as const
    }
  );
}

function getEventMeta(eventType: AlertEventType): {
  label: string;
  tagType: "danger" | "warning" | "success" | "primary" | "info";
} {
  if (eventType === "Test") {
    return { label: "测试通知", tagType: "primary" };
  }
  const found = SUBSCRIBABLE_ALERT_EVENTS.find(e => e.value === eventType);
  return found
    ? { label: found.label, tagType: found.tagType }
    : { label: eventType, tagType: "info" };
}

function formatDuration(ms?: number | null): string {
  if (ms == null || ms < 0) return "0 ms";
  if (ms < 1000) return `${ms} ms`;
  return `${(ms / 1000).toFixed(2)} s`;
}

async function loadChannels() {
  channelLoading.value = true;
  try {
    const res = await getNotificationChannels();
    channels.value = res.data || [];
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    channelLoading.value = false;
  }
}

function openCreateChannel() {
  editingChannel.value = null;
  formVisible.value = true;
}

function openEditChannel(row: NotificationChannelItem) {
  editingChannel.value = row;
  formVisible.value = true;
}

async function handleSaveChannel(payload: NotificationChannelSavePayload) {
  formSubmitting.value = true;
  try {
    if (editingChannel.value?.id) {
      await updateNotificationChannel(editingChannel.value.id, payload);
      message("通知渠道已更新", { type: "success" });
    } else {
      await createNotificationChannel(payload);
      message("通知渠道已创建", { type: "success" });
    }
    formVisible.value = false;
    await loadChannels();
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    formSubmitting.value = false;
  }
}

async function handleToggleEnabled(row: NotificationChannelItem, nextVal: boolean) {
  rowTogglingMap.value[row.id] = true;
  try {
    await updateNotificationChannel(row.id, {
      name: row.name,
      channelType: row.channelType,
      isEnabled: nextVal,
      configJson: row.configJson,
      subscribedEvents: row.subscribedEvents,
      cooldownMinutes: row.cooldownMinutes
    });
    row.isEnabled = nextVal;
    message(nextVal ? "已启用通知渠道" : "已停用通知渠道", { type: "success" });
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowTogglingMap.value[row.id] = false;
  }
}

async function handleTestChannel(row: NotificationChannelItem) {
  rowTestingMap.value[row.id] = true;
  try {
    const res = await testNotificationChannel(row.id);
    const result = res.data;
    if (result.isSuccess) {
      message(`测试通知发送成功（耗时 ${formatDuration(result.durationMs)}）`, {
        type: "success"
      });
    } else {
      message(`测试通知发送失败：${result.errorMessage || "未知错误"}`, {
        type: "error"
      });
    }
    await loadChannels();
    if (activeTab.value === "records") {
      await loadRecords();
    }
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowTestingMap.value[row.id] = false;
  }
}

async function handleDeleteChannel(row: NotificationChannelItem) {
  try {
    await ElMessageBox.confirm(
      `确认删除通知渠道「${row.name}」吗？删除后将不再通过该渠道发送告警，历史记录仍会保留。`,
      "删除确认",
      {
        type: "warning",
        confirmButtonText: "确认删除",
        cancelButtonText: "取消"
      }
    );
  } catch {
    return;
  }

  try {
    await deleteNotificationChannel(row.id);
    message("通知渠道已删除", { type: "success" });
    await loadChannels();
  } catch {
    /* 错误已由全局拦截器提示 */
  }
}

async function loadRecords() {
  recordLoading.value = true;
  try {
    const raw = toRaw(recordQuery);
    const params: Record<string, any> = {
      skipCount: raw.skipCount,
      maxResultCount: raw.maxResultCount
    };
    if (raw.channelId) params.channelId = raw.channelId;
    if (raw.eventType) params.eventType = raw.eventType;
    if (raw.keyword?.trim()) params.keyword = raw.keyword.trim();

    if (raw.resultFilter === "success") {
      params.isSuccess = true;
      params.isSuppressed = false;
    } else if (raw.resultFilter === "failed") {
      params.isSuccess = false;
      params.isSuppressed = false;
    } else if (raw.resultFilter === "suppressed") {
      params.isSuppressed = true;
    }

    const res = await getNotificationRecords(params);
    records.value = res.data.items || [];
    recordPagination.total = res.data.totalCount || 0;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    recordLoading.value = false;
  }
}

function resetRecordSearch() {
  recordSearchRef.value?.resetFields();
  recordQuery.channelId = "";
  recordQuery.eventType = "";
  recordQuery.resultFilter = "";
  recordQuery.keyword = "";
  recordQuery.skipCount = 1;
  recordPagination.currentPage = 1;
  void loadRecords();
}

function handleRecordSizeChange(val: number) {
  recordQuery.maxResultCount = val;
  recordPagination.pageSize = val;
  void loadRecords();
}

function handleRecordCurrentChange(val: number) {
  recordQuery.skipCount = val;
  recordPagination.currentPage = val;
  void loadRecords();
}

function openRecordDetail(row: NotificationRecordItem) {
  activeRecord.value = row;
  recordDetailVisible.value = true;
}

function handleTabChange(tabName: string | number) {
  if (tabName === "records") {
    void loadRecords();
  } else {
    void loadChannels();
  }
}

onMounted(() => {
  void loadChannels();
  void loadRecords();
});
</script>

<template>
  <div class="main">
    <el-card shadow="never" class="mb-2">
      <el-tabs v-model="activeTab" @tab-change="handleTabChange">
        <!-- Tab 1: 通知渠道管理 -->
        <el-tab-pane label="通知渠道管理" name="channels">
          <PureTableBar
            title="告警通知渠道"
            :columns="channelColumns"
            @refresh="loadChannels"
          >
            <template #buttons>
              <el-button
                type="primary"
                :icon="useRenderIcon(AddFill)"
                @click="openCreateChannel"
              >
                新增通知渠道
              </el-button>
            </template>

            <template v-slot="{ size, dynamicColumns }">
              <pure-table
                row-key="id"
                align-whole="left"
                table-layout="auto"
                :loading="channelLoading"
                :size="size"
                :data="channels"
                :columns="dynamicColumns"
                :header-cell-style="{
                  background: 'var(--el-fill-color-light)',
                  color: 'var(--el-text-color-primary)'
                }"
              >
                <template #channelType="{ row }">
                  <el-tag
                    :type="getChannelMeta(row.channelType).tagType"
                    size="small"
                    effect="light"
                  >
                    {{ getChannelMeta(row.channelType).label }}
                  </el-tag>
                </template>

                <template #isEnabled="{ row }">
                  <el-switch
                    :model-value="row.isEnabled"
                    :loading="Boolean(rowTogglingMap[row.id])"
                    size="small"
                    @change="val => handleToggleEnabled(row, Boolean(val))"
                  />
                </template>

                <template #subscribedEvents="{ row }">
                  <div
                    v-if="row.subscribedEvents && row.subscribedEvents.length > 0"
                    class="flex flex-wrap gap-1"
                  >
                    <el-tag
                      v-for="evt in row.subscribedEvents"
                      :key="evt"
                      :type="getEventMeta(evt).tagType"
                      size="small"
                      effect="plain"
                    >
                      {{ getEventMeta(evt).label }}
                    </el-tag>
                  </div>
                  <span v-else class="text-xs text-gray-400">未勾选事件</span>
                </template>

                <template #cooldown="{ row }">
                  <span v-if="row.cooldownMinutes > 0" class="text-xs">
                    {{ row.cooldownMinutes }} 分钟
                  </span>
                  <el-tag v-else size="small" type="info" effect="plain">
                    不冷却
                  </el-tag>
                </template>

                <template #lastTest="{ row }">
                  <div v-if="row.lastTestTime" class="flex flex-col gap-0.5">
                    <div>
                      <el-tag
                        :type="row.lastTestSuccess ? 'success' : 'danger'"
                        size="small"
                      >
                        {{ row.lastTestSuccess ? "测试成功" : "测试失败" }}
                      </el-tag>
                    </div>
                    <div class="text-[11px] text-gray-400">
                      {{ row.lastTestTime }}
                    </div>
                  </div>
                  <span v-else class="text-xs text-gray-400">尚未测试</span>
                </template>

                <template #operation="{ row }">
                  <div class="flex items-center gap-2">
                    <el-button
                      link
                      type="success"
                      size="small"
                      :loading="Boolean(rowTestingMap[row.id])"
                      @click="handleTestChannel(row)"
                    >
                      测试通知
                    </el-button>
                    <el-button
                      link
                      type="primary"
                      size="small"
                      @click="openEditChannel(row)"
                    >
                      编辑
                    </el-button>
                    <el-button
                      link
                      type="danger"
                      size="small"
                      @click="handleDeleteChannel(row)"
                    >
                      删除
                    </el-button>
                  </div>
                </template>
              </pure-table>
            </template>
          </PureTableBar>
        </el-tab-pane>

        <!-- Tab 2: 发送历史 -->
        <el-tab-pane label="发送历史" name="records">
          <el-form
            ref="recordSearchRef"
            :inline="true"
            :model="recordQuery"
            class="search-form bg-bg_color w-full pl-2 pt-[8px] overflow-auto"
          >
            <el-form-item label="渠道" prop="channelId">
              <el-select
                v-model="recordQuery.channelId"
                placeholder="全部渠道"
                clearable
                filterable
                class="!w-[180px]"
              >
                <el-option
                  v-for="ch in channels"
                  :key="ch.id"
                  :label="ch.name"
                  :value="ch.id"
                />
              </el-select>
            </el-form-item>

            <el-form-item label="事件类型" prop="eventType">
              <el-select
                v-model="recordQuery.eventType"
                placeholder="全部事件"
                clearable
                class="!w-[155px]"
              >
                <el-option
                  v-for="evt in eventOptions"
                  :key="evt.value"
                  :label="evt.label"
                  :value="evt.value"
                />
              </el-select>
            </el-form-item>

            <el-form-item label="结果状态" prop="resultFilter">
              <el-select
                v-model="recordQuery.resultFilter"
                placeholder="全部状态"
                clearable
                class="!w-[130px]"
              >
                <el-option label="发送成功" value="success" />
                <el-option label="发送失败" value="failed" />
                <el-option label="防风暴抑制" value="suppressed" />
              </el-select>
            </el-form-item>

            <el-form-item label="关键词" prop="keyword">
              <el-input
                v-model="recordQuery.keyword"
                placeholder="服务名 / 标题 / 错误信息"
                clearable
                class="!w-[200px]"
                @keyup.enter="loadRecords"
              />
            </el-form-item>

            <el-form-item>
              <el-button
                type="primary"
                :icon="useRenderIcon('ri:search-line')"
                :loading="recordLoading"
                @click="loadRecords"
              >
                搜索
              </el-button>
              <el-button
                :icon="useRenderIcon(Refresh)"
                @click="resetRecordSearch"
              >
                重置
              </el-button>
            </el-form-item>
          </el-form>

          <PureTableBar
            title="告警通知发送历史"
            :columns="recordColumns"
            @refresh="loadRecords"
          >
            <template v-slot="{ size, dynamicColumns }">
              <pure-table
                row-key="id"
                align-whole="left"
                table-layout="auto"
                :loading="recordLoading"
                :size="size"
                :data="records"
                :columns="dynamicColumns"
                :pagination="recordPagination"
                :paginationSmall="size === 'small'"
                :header-cell-style="{
                  background: 'var(--el-fill-color-light)',
                  color: 'var(--el-text-color-primary)'
                }"
                @page-size-change="handleRecordSizeChange"
                @page-current-change="handleRecordCurrentChange"
              >
                <template #channel="{ row }">
                  <div class="flex items-center gap-1.5">
                    <span>{{ row.channelName }}</span>
                    <el-tag
                      :type="getChannelMeta(row.channelType).tagType"
                      size="small"
                      effect="plain"
                    >
                      {{ getChannelMeta(row.channelType).label }}
                    </el-tag>
                  </div>
                </template>

                <template #serviceName="{ row }">
                  <span v-if="row.serviceName" class="font-mono text-xs">
                    {{ row.serviceName }}
                  </span>
                  <span v-else class="text-gray-400">-</span>
                </template>

                <template #eventType="{ row }">
                  <el-tag
                    :type="getEventMeta(row.eventType).tagType"
                    size="small"
                    effect="light"
                  >
                    {{ getEventMeta(row.eventType).label }}
                  </el-tag>
                </template>

                <template #result="{ row }">
                  <el-tag v-if="row.isSuppressed" type="warning" size="small">
                    冷却已抑制
                  </el-tag>
                  <el-tag
                    v-else-if="row.isSuccess"
                    type="success"
                    size="small"
                  >
                    发送成功
                  </el-tag>
                  <el-tag v-else type="danger" size="small">发送失败</el-tag>
                </template>

                <template #durationMs="{ row }">
                  <span class="text-xs">{{ formatDuration(row.durationMs) }}</span>
                </template>

                <template #operation="{ row }">
                  <el-button
                    link
                    type="primary"
                    size="small"
                    @click="openRecordDetail(row)"
                  >
                    查看正文
                  </el-button>
                </template>
              </pure-table>
            </template>
          </PureTableBar>
        </el-tab-pane>
      </el-tabs>
    </el-card>

    <!-- 渠道新增/编辑弹窗 -->
    <ChannelForm
      v-model:visible="formVisible"
      :editing-channel="editingChannel"
      :submitting="formSubmitting"
      @submit="handleSaveChannel"
    />

    <!-- 发送正文与错误详情弹窗 -->
    <el-dialog
      v-model="recordDetailVisible"
      title="告警通知发送详情"
      width="760px"
      destroy-on-close
    >
      <div v-if="activeRecord" class="flex flex-col gap-3">
        <el-descriptions :column="2" border size="small">
          <el-descriptions-item label="通知渠道">
            {{ activeRecord.channelName }}（{{ getChannelMeta(activeRecord.channelType).label }}）
          </el-descriptions-item>
          <el-descriptions-item label="事件类型">
            <el-tag
              :type="getEventMeta(activeRecord.eventType).tagType"
              size="small"
            >
              {{ getEventMeta(activeRecord.eventType).label }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="关联服务">
            <span class="font-mono">{{ activeRecord.serviceName || "-" }}</span>
          </el-descriptions-item>
          <el-descriptions-item label="发送结果">
            <el-tag v-if="activeRecord.isSuppressed" type="warning" size="small">
              防风暴冷却抑制
            </el-tag>
            <el-tag
              v-else-if="activeRecord.isSuccess"
              type="success"
              size="small"
            >
              发送成功
            </el-tag>
            <el-tag v-else type="danger" size="small">发送失败</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="发送时间">
            {{ activeRecord.sentAt }}
          </el-descriptions-item>
          <el-descriptions-item label="发送耗时">
            {{ formatDuration(activeRecord.durationMs) }}
          </el-descriptions-item>
          <el-descriptions-item label="告警标题" :span="2">
            {{ activeRecord.title }}
          </el-descriptions-item>
        </el-descriptions>

        <el-alert
          v-if="activeRecord.errorMessage"
          :type="activeRecord.isSuppressed ? 'warning' : 'error'"
          :title="activeRecord.isSuppressed ? '冷却抑制说明' : '发送失败原因'"
          :description="activeRecord.errorMessage"
          show-icon
          :closable="false"
        />

        <div>
          <div class="text-xs font-medium text-gray-600 mb-1.5">
            完整告警正文（含最近 20 行错误日志）
          </div>
          <pre
            class="bg-gray-900 text-gray-100 text-xs p-3 rounded overflow-auto max-h-[360px] whitespace-pre-wrap break-all font-mono"
          >{{ activeRecord.content }}</pre>
        </div>
      </div>

      <template #footer>
        <el-button type="primary" @click="recordDetailVisible = false">
          关闭
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>
