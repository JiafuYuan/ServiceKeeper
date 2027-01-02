<script setup lang="ts">
import { ref, computed, watch, onBeforeUnmount, onDeactivated } from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import type { HealthCheckType, ServiceDeployMode } from "@/api/keeper/service";
import {
  getServiceBackups,
  rollbackServiceAsync,
  getUpgradeLogProgress,
  getUpgradeStageDefinitions,
  getSkippedStagesLabel,
  resolveUpgradeActiveStepIndex,
  resolveUpgradeStepStatus,
  type ServiceBackupItem,
  type UpgradeProgressInfo,
  type UpgradeStatus
} from "@/api/keeper/upgrade";

export interface BackupRollbackServiceTarget {
  id: string;
  serviceName: string;
  deployMode?: ServiceDeployMode;
  displayName?: string;
  currentVersion?: string | null;
  healthCheckType?: HealthCheckType;
  healthCheckSeconds?: number;
}

const props = defineProps<{
  visible: boolean;
  service: BackupRollbackServiceTarget | null;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "completed", progress: UpgradeProgressInfo): void;
}>();

const drawerVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const loading = ref(false);
const loadError = ref("");
const backups = ref<ServiceBackupItem[]>([]);
const restorePreservedFiles = ref(false);
const rollingBackId = ref("");
const rollbackError = ref("");
const progressInfo = ref<UpgradeProgressInfo | null>(null);
const isPolling = ref(false);
let pollTimer: ReturnType<typeof setInterval> | null = null;
let pollInFlight = false;

const isExecuting = computed(
  () =>
    Boolean(rollingBackId.value) ||
    (progressInfo.value !== null && !progressInfo.value.isTerminal)
);

const effectiveDeployMode = computed(
  () =>
    progressInfo.value?.deployMode ??
    props.service?.deployMode ??
    "WindowsService"
);

const effectiveHealthCheckType = computed<HealthCheckType>(
  () =>
    progressInfo.value?.healthCheckType ??
    props.service?.healthCheckType ??
    "None"
);

const stageDefinitions = computed(() =>
  getUpgradeStageDefinitions(
    effectiveDeployMode.value,
    progressInfo.value?.operationType ?? "Rollback",
    effectiveHealthCheckType.value,
    progressInfo.value?.steps
  )
);

const skippedStagesNotice = computed(() =>
  getSkippedStagesLabel(
    effectiveDeployMode.value,
    effectiveHealthCheckType.value,
    progressInfo.value?.steps
  )
);

const activeStepIndex = computed(() =>
  resolveUpgradeActiveStepIndex(progressInfo.value, stageDefinitions.value)
);

const processStepStatus = computed<"process" | "finish" | "error" | "wait">(
  () => resolveUpgradeStepStatus(progressInfo.value?.status)
);

const statusTagMap: Record<
  UpgradeStatus,
  { label: string; type: "success" | "info" | "warning" | "danger" | "primary" }
> = {
  Pending: { label: "准备中", type: "info" },
  Stopping: { label: "停服中", type: "warning" },
  BackingUp: { label: "准备中", type: "primary" },
  Deploying: { label: "还原中", type: "primary" },
  Starting: { label: "启动中", type: "primary" },
  HealthChecking: { label: "健康检查中", type: "primary" },
  Succeeded: { label: "回滚成功", type: "success" },
  Failed: { label: "回滚失败", type: "danger" },
  RolledBack: { label: "已回滚", type: "warning" }
};

function formatSize(bytes?: number | null): string {
  if (!bytes || bytes <= 0) return "0 B";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function formatDuration(ms?: number | null): string {
  if (ms == null || ms < 0) return "0 ms";
  if (ms < 1000) return `${ms} ms`;
  return `${(ms / 1000).toFixed(2)} s`;
}

function extractErrorMessage(err: any, fallback: string): string {
  return (
    err?.response?.data?.error?.message ||
    err?.response?.data?.message ||
    err?.message ||
    fallback
  );
}

function stopPolling() {
  if (pollTimer !== null) {
    clearInterval(pollTimer);
    pollTimer = null;
  }
  isPolling.value = false;
  pollInFlight = false;
}

async function pollProgressOnce(logId: string, backupId: string) {
  if (pollInFlight || !logId) return;
  pollInFlight = true;
  try {
    const res = await getUpgradeLogProgress(logId);
    const data = res.data;
    progressInfo.value = data;

    if (data.isTerminal) {
      stopPolling();
      rollingBackId.value = "";
      if (data.status === "Succeeded") {
        message(`服务「${data.serviceName}」已成功回滚至 ${backupId}`, {
          type: "success"
        });
      } else {
        message(data.errorMessage || "回滚执行失败，请查看步骤明细", {
          type: "error"
        });
      }
      emit("completed", data);
    }
  } catch (err: any) {
    rollbackError.value = extractErrorMessage(err, "轮询回滚进度失败");
  } finally {
    pollInFlight = false;
  }
}

function startPolling(logId: string, backupId: string) {
  stopPolling();
  isPolling.value = true;
  void pollProgressOnce(logId, backupId);
  pollTimer = setInterval(() => {
    void pollProgressOnce(logId, backupId);
  }, 1000);
}

async function loadBackups() {
  if (!props.service) return;
  loading.value = true;
  loadError.value = "";
  try {
    const res = await getServiceBackups(props.service.id);
    backups.value = res.data || [];
  } catch (err: any) {
    backups.value = [];
    loadError.value = extractErrorMessage(err, "获取历史日期备份列表失败");
  } finally {
    loading.value = false;
  }
}

async function handleRollback(backup: ServiceBackupItem) {
  if (!props.service || !backup.hasValidArchive || isExecuting.value) return;

  const preserveDesc = restorePreservedFiles.value
    ? "注意：您已勾选「同时还原保留配置文件」，备份中的配置将覆盖当前现网配置！"
    : "默认不覆盖现网保留白名单配置文件（如 appsettings.json / logs / data）。";

  try {
    await ElMessageBox.confirm(
      `确定将服务「${props.service.serviceName}」一键回滚到历史备份「${backup.backupId}」（原版本：${backup.version || "未记录"}）吗？${preserveDesc}`,
      "确认一键回滚",
      {
        confirmButtonText: "确认一键回滚",
        cancelButtonText: "取消",
        type: restorePreservedFiles.value ? "error" : "warning"
      }
    );
  } catch {
    return;
  }

  rollingBackId.value = backup.backupId;
  rollbackError.value = "";
  progressInfo.value = null;

  try {
    const res = await rollbackServiceAsync(props.service.id, {
      backupId: backup.backupId,
      restorePreservedFiles: restorePreservedFiles.value
    });
    const accepted = res.data;
    const svcDeployMode = props.service.deployMode ?? "WindowsService";
    const svcHealthCheckType: HealthCheckType =
      props.service.healthCheckType ?? "None";
    const initialHealthCheckSeconds =
      svcDeployMode === "WebDirectory" && svcHealthCheckType === "None"
        ? 0
        : (props.service.healthCheckSeconds ?? 15);
    progressInfo.value = {
      upgradeLogId: accepted.upgradeLogId,
      serviceId: accepted.serviceId,
      serviceName: accepted.serviceName,
      deployMode: svcDeployMode,
      healthCheckType: svcHealthCheckType,
      operationType: accepted.operationType,
      status: accepted.status,
      isTerminal: false,
      currentStageIndex: 0,
      totalStages: stageDefinitions.value.length,
      healthCheckSeconds: initialHealthCheckSeconds,
      healthCheckRemainingSeconds: null,
      autoRolledBack: false,
      durationMs: 0,
      startedAt: accepted.startedAt,
      steps: [],
      skippedFiles: []
    };

    startPolling(accepted.upgradeLogId, backup.backupId);
  } catch (err: any) {
    rollbackError.value = extractErrorMessage(err, "提交异步回滚任务失败");
    rollingBackId.value = "";
  }
}

watch(
  () => [props.visible, props.service?.id] as const,
  ([visible, svcId]) => {
    if (!visible) {
      stopPolling();
      return;
    }
    if (visible && svcId) {
      stopPolling();
      restorePreservedFiles.value = false;
      rollingBackId.value = "";
      rollbackError.value = "";
      progressInfo.value = null;
      void loadBackups();
    }
  }
);

onBeforeUnmount(() => {
  stopPolling();
});

onDeactivated(() => {
  stopPolling();
});
</script>

<template>
  <el-drawer
    v-model="drawerVisible"
    :title="`历史备份回滚 · ${service?.serviceName || ''}${service?.displayName ? ` (${service.displayName})` : ''}`"
    size="780px"
    destroy-on-close
  >
    <div v-if="service" class="flex flex-col gap-4">
      <!-- 顶部配置与刷新 -->
      <div
        class="flex flex-wrap items-center justify-between gap-2 p-3 rounded border border-gray-200 dark:border-gray-700 bg-gray-50 dark:bg-gray-800/50"
      >
        <div class="flex flex-col gap-1">
          <div class="text-xs text-gray-500">
            备份存储目录：<code class="font-mono">backups/{{ service.serviceName }}/&lt;yyyy-MM-dd_HHmmss&gt;/</code>
            <span
              v-if="
                service.deployMode !== 'WebDirectory' ||
                (service.healthCheckType && service.healthCheckType !== 'None')
              "
              class="ml-2"
            >
              · 健康观察窗口 {{ service.healthCheckSeconds ?? 15 }} 秒
              <el-tag
                v-if="service.healthCheckType && service.healthCheckType !== 'None'"
                size="small"
                type="success"
                effect="plain"
                class="ml-1"
              >
                {{ service.healthCheckType }} 探活
              </el-tag>
            </span>
          </div>
          <el-checkbox
            v-model="restorePreservedFiles"
            :disabled="isExecuting"
          >
            <span class="text-xs">
              同时还原保留配置文件（默认不还原以保护现网 appsettings / logs / data）
            </span>
          </el-checkbox>
        </div>

        <el-button
          size="small"
          :icon="useRenderIcon('ep:refresh')"
          :loading="loading"
          @click="loadBackups"
        >
          刷新备份列表
        </el-button>
      </div>

      <el-alert
        v-if="loadError"
        type="error"
        show-icon
        :title="loadError"
        @close="loadError = ''"
      />

      <el-alert
        v-if="rollbackError"
        type="error"
        show-icon
        :title="rollbackError"
        @close="rollbackError = ''"
      />

      <!-- 历史日期备份列表 -->
      <el-table
        v-loading="loading"
        :data="backups"
        border
        size="small"
        empty-text="暂无历史日期备份，首次执行升级时将自动生成"
      >
        <el-table-column label="备份标识 (日期时间)" prop="backupId" min-width="180">
          <template #default="{ row }">
            <div class="font-mono font-medium">{{ row.backupId }}</div>
            <div class="text-[11px] text-gray-400 truncate" :title="row.relativePath">
              {{ row.relativePath }}
            </div>
          </template>
        </el-table-column>
        <el-table-column label="备份时间" prop="createdAt" width="165" />
        <el-table-column label="原版本" prop="version" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.version" size="small" effect="plain">
              {{ row.version }}
            </el-tag>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>
        <el-table-column label="大小 / 文件数" width="125">
          <template #default="{ row }">
            <div>{{ formatSize(row.archiveSizeBytes) }}</div>
            <div class="text-[11px] text-gray-400">{{ row.fileCount }} 个文件</div>
          </template>
        </el-table-column>
        <el-table-column label="归档状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.hasValidArchive ? 'success' : 'danger'" size="small">
              {{ row.hasValidArchive ? "可用" : "缺失" }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="105" fixed="right">
          <template #default="{ row }">
            <el-button
              type="warning"
              size="small"
              link
              :disabled="!row.hasValidArchive || (isExecuting && rollingBackId !== row.backupId)"
              :loading="rollingBackId === row.backupId"
              @click="handleRollback(row)"
            >
              一键回滚
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 实时回滚进度与结果 -->
      <div
        v-if="progressInfo"
        class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
      >
        <div class="flex flex-wrap items-center justify-between gap-2">
          <div class="flex flex-wrap items-center gap-2">
            <div class="text-sm font-medium">
              实时回滚进度
              <span v-if="isPolling" class="text-xs font-normal text-blue-500 ml-2">
                （每秒自动刷新，关闭抽屉后后台继续执行）
              </span>
            </div>
            <el-tag
              v-if="skippedStagesNotice"
              size="small"
              type="info"
              effect="plain"
            >
              {{ skippedStagesNotice }}
            </el-tag>
          </div>
          <div class="flex flex-wrap items-center gap-2">
            <el-tag
              :type="statusTagMap[progressInfo.status]?.type ?? 'info'"
              size="small"
            >
              {{ statusTagMap[progressInfo.status]?.label ?? progressInfo.status }}
            </el-tag>
            <el-tag
              v-if="
                progressInfo.status === 'HealthChecking' &&
                progressInfo.healthCheckRemainingSeconds != null
              "
              type="warning"
              effect="dark"
              size="small"
            >
              健康观察倒计时：{{ progressInfo.healthCheckRemainingSeconds }}s / {{ progressInfo.healthCheckSeconds }}s
            </el-tag>
            <span class="text-xs text-gray-500">
              耗时 {{ formatDuration(progressInfo.durationMs) }}
            </span>
          </div>
        </div>

        <el-steps
          :active="activeStepIndex"
          :process-status="processStepStatus"
          finish-status="success"
          align-center
          simple
        >
          <el-step
            v-for="stage in stageDefinitions"
            :key="stage.key"
            :title="stage.title"
          />
        </el-steps>

        <el-alert
          v-if="progressInfo.isTerminal"
          :type="progressInfo.status === 'Succeeded' ? 'success' : 'error'"
          show-icon
          :closable="false"
          :title="
            progressInfo.status === 'Succeeded'
              ? `回滚成功（总耗时 ${formatDuration(progressInfo.durationMs)}）`
              : '回滚执行失败'
          "
          :description="progressInfo.errorMessage || undefined"
        />

        <el-timeline v-if="progressInfo.steps.length > 0">
          <el-timeline-item
            v-for="(step, idx) in progressInfo.steps"
            :key="idx"
            :type="
              step.isCompleted === false
                ? 'primary'
                : step.isSuccess
                  ? 'success'
                  : 'danger'
            "
            :timestamp="`${step.startedAt} · ${formatDuration(step.durationMs)}`"
          >
            <div class="text-xs font-medium">
              <span>{{ step.stepName }}</span>
              <el-tag size="small" effect="plain" class="ml-1.5">
                {{ step.stage }}
              </el-tag>
              <el-tag
                v-if="step.isCompleted === false"
                size="small"
                type="primary"
                effect="light"
                class="ml-1.5"
              >
                执行中
              </el-tag>
            </div>
            <div class="text-xs text-gray-500 mt-0.5 break-all">
              {{ step.message }}
            </div>
          </el-timeline-item>
        </el-timeline>

        <div v-if="progressInfo.skippedFiles.length > 0">
          <div class="text-xs font-medium text-gray-500 mb-1.5">
            保留文件保护明细（共 {{ progressInfo.skippedFiles.length }} 项）
          </div>
          <el-table :data="progressInfo.skippedFiles" size="small" border>
            <el-table-column label="文件路径" prop="relativePath" min-width="200" />
            <el-table-column label="处理方式" prop="action" width="160">
              <template #default="{ row }">
                <el-tag size="small" type="info">
                  {{ row.action === "PreservedSkipped" ? "已跳过保护现网" : row.action }}
                </el-tag>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </el-drawer>
</template>
