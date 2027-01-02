<script setup lang="ts">
import {
  ref,
  reactive,
  computed,
  watch,
  onMounted,
  onBeforeUnmount,
  onDeactivated,
  toRaw
} from "vue";
import { message } from "@/utils/message";
import { PureTableBar } from "@/components/RePureTableBar";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import type { PaginationProps } from "@pureadmin/table";
import {
  getManagedServiceList,
  type ManagedServiceItem
} from "@/api/keeper/service";
import {
  getUpgradeLogs,
  getUpgradeLogDetail,
  getUpgradeLogProgress,
  isTerminalUpgradeStatus,
  getUpgradeStageDefinitions,
  getSkippedStagesLabel,
  resolveUpgradeActiveStepIndex,
  resolveUpgradeStepStatus,
  type ServiceUpgradeLogItem,
  type ServiceUpgradeLogDetail,
  type UpgradeProgressInfo,
  type UpgradeOperationType,
  type UpgradeStatus
} from "@/api/keeper/upgrade";
import UpgradeDrawer, {
  type UpgradeDrawerServiceTarget
} from "@/views/keeper/services/UpgradeDrawer.vue";
import BackupRollbackDrawer, {
  type BackupRollbackServiceTarget
} from "@/views/keeper/services/BackupRollbackDrawer.vue";
import ConfigDrawer, {
  type ConfigDrawerServiceTarget
} from "@/views/keeper/services/ConfigDrawer.vue";

import Refresh from "@iconify-icons/ep/refresh";

defineOptions({
  name: "KeeperUpgrades"
});

const searchFormRef = ref();
const loading = ref(false);
const services = ref<ManagedServiceItem[]>([]);
const dataList = ref<ServiceUpgradeLogItem[]>([]);

const detailDrawerVisible = ref(false);
const detailLoading = ref(false);
const activeDetail = ref<ServiceUpgradeLogDetail | null>(null);
const activeProgress = ref<UpgradeProgressInfo | null>(null);
const detailPolling = ref(false);
let detailPollTimer: ReturnType<typeof setInterval> | null = null;
let detailPollInFlight = false;

const upgradeDrawerVisible = ref(false);
const upgradeTarget = ref<UpgradeDrawerServiceTarget | null>(null);

const rollbackDrawerVisible = ref(false);
const rollbackTarget = ref<BackupRollbackServiceTarget | null>(null);

const configDrawerVisible = ref(false);
const configTarget = ref<ConfigDrawerServiceTarget | null>(null);

const detailDeployMode = computed(() => {
  if (activeProgress.value?.deployMode) {
    return activeProgress.value.deployMode;
  }
  const svcId = activeDetail.value?.serviceId;
  return (
    services.value.find(s => s.id === svcId)?.deployMode ?? "WindowsService"
  );
});

const detailHealthCheckType = computed(() => {
  if (activeProgress.value?.healthCheckType) {
    return activeProgress.value.healthCheckType;
  }
  const svcId = activeDetail.value?.serviceId;
  return services.value.find(s => s.id === svcId)?.healthCheckType ?? "None";
});

const detailSteps = computed(
  () => activeProgress.value?.steps ?? activeDetail.value?.steps ?? []
);

const detailOperationType = computed<UpgradeOperationType>(
  () =>
    activeProgress.value?.operationType ??
    activeDetail.value?.operationType ??
    "Upgrade"
);

const detailStageDefinitions = computed(() =>
  getUpgradeStageDefinitions(
    detailDeployMode.value,
    detailOperationType.value,
    detailHealthCheckType.value,
    detailSteps.value
  )
);

const detailSkippedStagesNotice = computed(() =>
  getSkippedStagesLabel(
    detailDeployMode.value,
    detailHealthCheckType.value,
    detailSteps.value
  )
);

const detailActiveStepIndex = computed(() =>
  resolveUpgradeActiveStepIndex(
    activeProgress.value ?? activeDetail.value,
    detailStageDefinitions.value
  )
);

const detailStepStatus = computed<"process" | "finish" | "error" | "wait">(() =>
  resolveUpgradeStepStatus(
    activeProgress.value?.status ?? activeDetail.value?.status
  )
);

const queryForm = reactive({
  serviceId: "",
  operationType: "" as UpgradeOperationType | "",
  status: "" as UpgradeStatus | "",
  keyword: "",
  skipCount: 1,
  maxResultCount: 15
});

const pagination = reactive<PaginationProps>({
  total: 0,
  pageSize: 15,
  currentPage: 1,
  background: true
});

const statusConfig: Record<
  UpgradeStatus,
  { label: string; type: "success" | "info" | "warning" | "danger" | "primary" }
> = {
  Pending: { label: "准备中", type: "info" },
  Stopping: { label: "停服中", type: "warning" },
  BackingUp: { label: "备份中", type: "primary" },
  Deploying: { label: "部署中", type: "primary" },
  Starting: { label: "启动中", type: "primary" },
  HealthChecking: { label: "健康检查中", type: "primary" },
  Succeeded: { label: "成功", type: "success" },
  Failed: { label: "失败", type: "danger" },
  RolledBack: { label: "已自动回滚", type: "warning" }
};

const statusOptions: { label: string; value: UpgradeStatus }[] = [
  { label: "成功", value: "Succeeded" },
  { label: "已自动回滚", value: "RolledBack" },
  { label: "失败", value: "Failed" },
  { label: "准备中", value: "Pending" },
  { label: "停服中", value: "Stopping" },
  { label: "备份中", value: "BackingUp" },
  { label: "部署中", value: "Deploying" },
  { label: "启动中", value: "Starting" },
  { label: "健康检查中", value: "HealthChecking" }
];

const columns: TableColumnList = [
  { label: "执行时间", prop: "startedAt", width: 168 },
  { label: "服务名", prop: "serviceName", minWidth: 140, slot: "serviceName" },
  { label: "操作类型", prop: "operationType", width: 96, slot: "operationType" },
  { label: "目标版本", prop: "targetVersion", width: 110, slot: "targetVersion" },
  { label: "升级包 / 大小", prop: "packageFileName", minWidth: 200, slot: "packageInfo" },
  { label: "状态", prop: "status", width: 110, slot: "status" },
  { label: "跳过保留数", prop: "skippedFileCount", width: 100, slot: "skippedCount" },
  { label: "自动回滚", prop: "autoRolledBack", width: 95, slot: "autoRolledBack" },
  { label: "耗时", prop: "durationMs", width: 95, slot: "durationMs" },
  { label: "操作人", prop: "operatorName", width: 100 },
  { label: "操作", fixed: "right", width: 170, slot: "operation" }
];

function formatSize(bytes?: number | null): string {
  if (!bytes || bytes <= 0) return "-";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function formatDuration(ms?: number | null): string {
  if (ms == null || ms < 0) return "0 ms";
  if (ms < 1000) return `${ms} ms`;
  return `${(ms / 1000).toFixed(2)} s`;
}

function skippedActionTag(action: string): {
  label: string;
  type: "success" | "warning" | "info" | "primary";
} {
  if (action === "PreservedAndSavedAsNew") {
    return { label: "已保留并另存 .new", type: "warning" };
  }
  if (action === "PreservedSkipped") {
    return { label: "已跳过保护现网", type: "info" };
  }
  if (action === "CreatedMissingPreserved") {
    return { label: "现网缺失已补建", type: "success" };
  }
  return { label: action, type: "primary" };
}

async function loadServices() {
  try {
    const res = await getManagedServiceList({
      skipCount: 1,
      maxResultCount: 200
    });
    services.value = res.data.items || [];
  } catch {
    /* 错误已由全局拦截器提示 */
  }
}

async function onSearch() {
  loading.value = true;
  try {
    const params: Record<string, any> = { ...toRaw(queryForm) };
    if (!params.serviceId) delete params.serviceId;
    if (!params.operationType) delete params.operationType;
    if (!params.status) delete params.status;
    if (!params.keyword) delete params.keyword;

    const res = await getUpgradeLogs(params);
    dataList.value = res.data.items || [];
    pagination.total = res.data.totalCount || 0;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    loading.value = false;
  }
}

function resetSearch() {
  searchFormRef.value?.resetFields();
  queryForm.serviceId = "";
  queryForm.operationType = "";
  queryForm.status = "";
  queryForm.keyword = "";
  queryForm.skipCount = 1;
  pagination.currentPage = 1;
  void onSearch();
}

function handleSizeChange(val: number) {
  queryForm.maxResultCount = val;
  pagination.pageSize = val;
  void onSearch();
}

function handleCurrentChange(val: number) {
  queryForm.skipCount = val;
  pagination.currentPage = val;
  void onSearch();
}

function stopDetailPolling() {
  if (detailPollTimer !== null) {
    clearInterval(detailPollTimer);
    detailPollTimer = null;
  }
  detailPolling.value = false;
  detailPollInFlight = false;
}

async function pollDetailProgressOnce(logId: string) {
  if (detailPollInFlight || !logId) return;
  detailPollInFlight = true;
  try {
    const res = await getUpgradeLogProgress(logId);
    const prog = res.data;
    activeProgress.value = prog;
    if (activeDetail.value && activeDetail.value.id === logId) {
      activeDetail.value = {
        ...activeDetail.value,
        status: prog.status,
        backupPath: prog.backupPath ?? activeDetail.value.backupPath,
        autoRolledBack: prog.autoRolledBack,
        errorMessage: prog.errorMessage,
        durationMs: prog.durationMs,
        finishedAt: prog.finishedAt,
        steps: prog.steps,
        skippedFiles: prog.skippedFiles,
        skippedFileCount: prog.skippedFiles.length
      };
    }

    if (prog.isTerminal) {
      stopDetailPolling();
      try {
        const finalDetail = await getUpgradeLogDetail(logId);
        activeDetail.value = finalDetail.data;
      } catch {
        /* 保留当前进度数据 */
      }
      void onSearch();
    }
  } catch {
    /* 轮询单次异常不中断，待用户手动关闭或下轮恢复 */
  } finally {
    detailPollInFlight = false;
  }
}

function startDetailPolling(logId: string) {
  stopDetailPolling();
  detailPolling.value = true;
  void pollDetailProgressOnce(logId);
  detailPollTimer = setInterval(() => {
    void pollDetailProgressOnce(logId);
  }, 1000);
}

async function openDetailDrawer(row: ServiceUpgradeLogItem) {
  stopDetailPolling();
  detailDrawerVisible.value = true;
  detailLoading.value = true;
  activeDetail.value = null;
  activeProgress.value = null;
  try {
    const res = await getUpgradeLogDetail(row.id);
    activeDetail.value = res.data;

    if (!isTerminalUpgradeStatus(res.data.status)) {
      startDetailPolling(row.id);
    } else {
      try {
        const progRes = await getUpgradeLogProgress(row.id);
        activeProgress.value = progRes.data;
      } catch {
        /* 历史记录进度查询失败不影响明细展示 */
      }
    }
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    detailLoading.value = false;
  }
}

function resolveSelectedService(serviceId?: string): ManagedServiceItem | null {
  const id = serviceId || queryForm.serviceId;
  if (id) {
    return services.value.find(s => s.id === id) ?? null;
  }
  return services.value.length === 1 ? services.value[0] : null;
}

function openQuickUpgrade(serviceId?: string) {
  const svc = resolveSelectedService(serviceId);
  if (!svc) {
    message("请先在筛选栏中选择一个托管服务", { type: "warning" });
    return;
  }
  upgradeTarget.value = {
    id: svc.id,
    serviceName: svc.serviceName,
    deployMode: svc.deployMode,
    displayName: svc.displayName,
    currentVersion: svc.currentVersion,
    preservePatterns: svc.preservePatterns,
    autoRollbackOnFail: svc.autoRollbackOnFail,
    stopTimeoutSeconds: svc.stopTimeoutSeconds,
    healthCheckSeconds: svc.healthCheckSeconds,
    healthCheckType: svc.healthCheckType
  };
  upgradeDrawerVisible.value = true;
}

function openQuickRollback(serviceId?: string) {
  const svc = resolveSelectedService(serviceId);
  if (!svc) {
    message("请先在筛选栏中选择一个托管服务", { type: "warning" });
    return;
  }
  rollbackTarget.value = {
    id: svc.id,
    serviceName: svc.serviceName,
    deployMode: svc.deployMode,
    displayName: svc.displayName,
    currentVersion: svc.currentVersion,
    healthCheckType: svc.healthCheckType,
    healthCheckSeconds: svc.healthCheckSeconds
  };
  rollbackDrawerVisible.value = true;
}

function handleOpenConfigDiff(payload: {
  serviceId: string;
  relativePath: string;
}) {
  const svc = services.value.find(s => s.id === payload.serviceId);
  upgradeDrawerVisible.value = false;
  detailDrawerVisible.value = false;
  configTarget.value = {
    id: payload.serviceId,
    serviceName: svc?.serviceName || activeDetail.value?.serviceName || "",
    deployMode: svc?.deployMode,
    displayName: svc?.displayName,
    initialFilePath: payload.relativePath,
    autoDiffNew: true
  };
  configDrawerVisible.value = true;
}

function handleActionCompleted() {
  void loadServices();
  void onSearch();
}

watch(detailDrawerVisible, visible => {
  if (!visible) {
    stopDetailPolling();
  }
});

onMounted(() => {
  void loadServices();
  void onSearch();
});

onBeforeUnmount(() => {
  stopDetailPolling();
});

onDeactivated(() => {
  stopDetailPolling();
});
</script>

<template>
  <div class="main">
    <!-- 筛选区 -->
    <el-form
      ref="searchFormRef"
      :inline="true"
      :model="queryForm"
      class="search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
    >
      <el-form-item label="托管服务" prop="serviceId">
        <el-select
          v-model="queryForm.serviceId"
          placeholder="全部服务"
          clearable
          filterable
          class="!w-[200px]"
        >
          <el-option
            v-for="svc in services"
            :key="svc.id"
            :label="`${svc.serviceName} (${svc.displayName})`"
            :value="svc.id"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="操作类型" prop="operationType">
        <el-select
          v-model="queryForm.operationType"
          placeholder="全部类型"
          clearable
          class="!w-[120px]"
        >
          <el-option label="安全升级" value="Upgrade" />
          <el-option label="备份回滚" value="Rollback" />
        </el-select>
      </el-form-item>

      <el-form-item label="状态" prop="status">
        <el-select
          v-model="queryForm.status"
          placeholder="全部状态"
          clearable
          class="!w-[130px]"
        >
          <el-option
            v-for="item in statusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="关键词" prop="keyword">
        <el-input
          v-model="queryForm.keyword"
          placeholder="服务名 / 包名 / 版本 / 操作人"
          clearable
          class="!w-[220px]"
          @keyup.enter="onSearch"
        />
      </el-form-item>

      <el-form-item>
        <el-button
          type="primary"
          :icon="useRenderIcon('ri:search-line')"
          :loading="loading"
          @click="onSearch"
        >
          搜索
        </el-button>
        <el-button :icon="useRenderIcon(Refresh)" @click="resetSearch">
          重置
        </el-button>
      </el-form-item>
    </el-form>

    <!-- 升级与回滚历史分页表格 -->
    <PureTableBar title="升级与回滚中心" :columns="columns" @refresh="onSearch">
      <template #buttons>
        <el-button
          type="primary"
          :icon="useRenderIcon('ri:upload-cloud-2-line')"
          @click="openQuickUpgrade()"
        >
          发起安全升级
        </el-button>
        <el-button
          type="warning"
          :icon="useRenderIcon('ri:history-line')"
          @click="openQuickRollback()"
        >
          历史备份回滚
        </el-button>
      </template>

      <template v-slot="{ size, dynamicColumns }">
        <pure-table
          row-key="id"
          adaptive
          :adaptiveConfig="{ offsetBottom: 108 }"
          align-whole="left"
          table-layout="auto"
          :loading="loading"
          :size="size"
          :data="dataList"
          :columns="dynamicColumns"
          :pagination="pagination"
          :paginationSmall="size === 'small'"
          :header-cell-style="{
            background: 'var(--el-fill-color-light)',
            color: 'var(--el-text-color-primary)'
          }"
          @page-size-change="handleSizeChange"
          @page-current-change="handleCurrentChange"
        >
          <template #serviceName="{ row }">
            <span class="font-mono font-medium">{{ row.serviceName }}</span>
          </template>

          <template #operationType="{ row }">
            <el-tag
              :type="row.operationType === 'Rollback' ? 'warning' : 'primary'"
              size="small"
              effect="light"
            >
              {{ row.operationType === "Rollback" ? "备份回滚" : "安全升级" }}
            </el-tag>
          </template>

          <template #targetVersion="{ row }">
            <el-tag v-if="row.targetVersion" size="small" effect="plain">
              {{ row.targetVersion }}
            </el-tag>
            <span v-else class="text-gray-400">-</span>
          </template>

          <template #packageInfo="{ row }">
            <div class="truncate" :title="row.packageFileName || '-'">
              {{ row.packageFileName || "-" }}
            </div>
            <div class="text-[11px] text-gray-400">
              {{ formatSize(row.packageSizeBytes) }}
            </div>
          </template>

          <template #status="{ row }">
            <el-tag
              :type="statusConfig[row.status as UpgradeStatus]?.type ?? 'info'"
              :effect="isTerminalUpgradeStatus(row.status) ? 'light' : 'dark'"
              size="small"
            >
              <span
                v-if="!isTerminalUpgradeStatus(row.status)"
                class="inline-block w-1.5 h-1.5 rounded-full bg-white animate-pulse mr-1 align-middle"
              />
              {{ statusConfig[row.status as UpgradeStatus]?.label ?? row.status }}
            </el-tag>
          </template>

          <template #skippedCount="{ row }">
            <el-tag
              v-if="row.skippedFileCount > 0"
              size="small"
              type="warning"
              effect="plain"
            >
              {{ row.skippedFileCount }} 项
            </el-tag>
            <span v-else class="text-gray-400">0</span>
          </template>

          <template #autoRolledBack="{ row }">
            <el-tag v-if="row.autoRolledBack" size="small" type="warning">
              是
            </el-tag>
            <span v-else class="text-gray-400">否</span>
          </template>

          <template #durationMs="{ row }">
            <span class="text-xs">{{ formatDuration(row.durationMs) }}</span>
          </template>

          <template #operation="{ row }">
            <div class="flex items-center gap-2">
              <el-button
                link
                :type="isTerminalUpgradeStatus(row.status) ? 'primary' : 'success'"
                size="small"
                @click="openDetailDrawer(row)"
              >
                {{ isTerminalUpgradeStatus(row.status) ? "查看明细" : "查看实时进度" }}
              </el-button>
              <el-button
                link
                type="warning"
                size="small"
                @click="openQuickRollback(row.serviceId)"
              >
                回滚备份
              </el-button>
            </div>
          </template>
        </pure-table>
      </template>
    </PureTableBar>

    <!-- 升级/回滚明细抽屉 -->
    <el-drawer
      v-model="detailDrawerVisible"
      title="升级 / 回滚执行明细"
      size="760px"
      destroy-on-close
    >
      <div v-loading="detailLoading" class="flex flex-col gap-4 min-h-[240px]">
        <template v-if="activeDetail">
          <!-- 实时进度条与健康观察倒计时 -->
          <div
            v-if="activeProgress"
            class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-2.5"
          >
            <div class="flex flex-wrap items-center justify-between gap-2 text-xs">
              <div class="flex flex-wrap items-center gap-2">
                <span class="font-medium">
                  执行阶段进度
                  <span v-if="detailPolling" class="text-blue-500 font-normal ml-1">
                    （每 1 秒自动刷新，抵达终态自动停止）
                  </span>
                </span>
                <el-tag
                  v-if="detailSkippedStagesNotice"
                  size="small"
                  type="info"
                  effect="plain"
                >
                  {{ detailSkippedStagesNotice }}
                </el-tag>
              </div>
              <el-tag
                v-if="
                  activeProgress.status === 'HealthChecking' &&
                  activeProgress.healthCheckRemainingSeconds != null
                "
                type="warning"
                effect="dark"
                size="small"
              >
                健康观察倒计时：{{ activeProgress.healthCheckRemainingSeconds }}s / {{ activeProgress.healthCheckSeconds }}s
              </el-tag>
            </div>
            <el-steps
              :active="detailActiveStepIndex"
              :process-status="detailStepStatus"
              finish-status="success"
              align-center
              simple
            >
              <el-step
                v-for="stage in detailStageDefinitions"
                :key="stage.key"
                :title="stage.title"
              />
            </el-steps>
          </div>

          <el-descriptions :column="2" border size="small">
            <el-descriptions-item label="服务名">
              <span class="font-mono font-medium">{{ activeDetail.serviceName }}</span>
            </el-descriptions-item>
            <el-descriptions-item label="操作类型">
              <el-tag
                :type="activeDetail.operationType === 'Rollback' ? 'warning' : 'primary'"
                size="small"
              >
                {{ activeDetail.operationType === "Rollback" ? "备份回滚" : "安全升级" }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="执行状态">
              <el-tag
                :type="statusConfig[activeDetail.status]?.type ?? 'info'"
                size="small"
              >
                {{ statusConfig[activeDetail.status]?.label ?? activeDetail.status }}
              </el-tag>
              <el-tag
                v-if="activeDetail.autoRolledBack"
                size="small"
                type="warning"
                class="ml-1.5"
              >
                自动回滚已恢复
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="目标版本">
              {{ activeDetail.targetVersion || "-" }}
            </el-descriptions-item>
            <el-descriptions-item label="升级包名称">
              {{ activeDetail.packageFileName || "-" }}
            </el-descriptions-item>
            <el-descriptions-item label="升级包大小">
              {{ formatSize(activeDetail.packageSizeBytes) }}
            </el-descriptions-item>
            <el-descriptions-item label="开始时间">
              {{ activeDetail.startedAt }}
            </el-descriptions-item>
            <el-descriptions-item label="结束时间 / 耗时">
              {{ activeDetail.finishedAt || "-" }}（{{ formatDuration(activeDetail.durationMs) }}）
            </el-descriptions-item>
            <el-descriptions-item label="操作人">
              {{ activeDetail.operatorName || "-" }}
            </el-descriptions-item>
            <el-descriptions-item label="跳过保留文件数">
              {{ activeDetail.skippedFiles.length }} 项
            </el-descriptions-item>
            <el-descriptions-item label="SHA256" :span="2">
              <code class="font-mono text-xs break-all">
                {{ activeDetail.packageSha256 || "-" }}
              </code>
            </el-descriptions-item>
            <el-descriptions-item label="备份目录路径" :span="2">
              <code class="font-mono text-xs break-all">
                {{ activeDetail.backupPath || "-" }}
              </code>
            </el-descriptions-item>
          </el-descriptions>

          <el-alert
            v-if="activeDetail.errorMessage"
            :type="activeDetail.autoRolledBack ? 'warning' : 'error'"
            show-icon
            :closable="false"
            title="错误 / 回滚原因"
            :description="activeDetail.errorMessage"
          />

          <!-- 步骤时间轴 -->
          <div>
            <div class="text-sm font-medium mb-2">执行步骤时间轴</div>
            <el-timeline v-if="activeDetail.steps.length > 0">
              <el-timeline-item
                v-for="(step, idx) in activeDetail.steps"
                :key="idx"
                :type="
                  step.isCompleted === false
                    ? 'primary'
                    : step.isSuccess
                      ? 'success'
                      : 'danger'
                "
                :timestamp="`${step.startedAt}${step.finishedAt ? ` ~ ${step.finishedAt}` : ' (执行中)'} · ${formatDuration(step.durationMs)}`"
              >
                <div class="text-xs font-medium">
                  <span>{{ step.stepName }}</span>
                  <el-tag size="small" effect="plain" class="ml-1.5">
                    {{ step.stage }}
                  </el-tag>
                </div>
                <div class="text-xs text-gray-500 mt-0.5 break-all">
                  {{ step.message }}
                </div>
              </el-timeline-item>
            </el-timeline>
            <div v-else class="text-xs text-gray-400">暂无步骤记录</div>
          </div>

          <!-- 保留文件跳过与 .new 对比清单 -->
          <div>
            <div class="text-sm font-medium mb-2">
              保留白名单跳过与 .new 对比清单（共 {{ activeDetail.skippedFiles.length }} 项）
            </div>
            <el-table
              v-if="activeDetail.skippedFiles.length > 0"
              :data="activeDetail.skippedFiles"
              border
              size="small"
            >
              <el-table-column label="现网保留文件" prop="relativePath" min-width="200">
                <template #default="{ row }">
                  <code class="font-mono text-xs">{{ row.relativePath }}</code>
                </template>
              </el-table-column>
              <el-table-column label="处理动作" width="165">
                <template #default="{ row }">
                  <el-tag :type="skippedActionTag(row.action).type" size="small">
                    {{ skippedActionTag(row.action).label }}
                  </el-tag>
                </template>
              </el-table-column>
              <el-table-column label=".new 参考文件路径" prop="newFileRelativePath" min-width="200">
                <template #default="{ row }">
                  <div
                    v-if="row.newFileRelativePath"
                    class="flex items-center justify-between gap-2"
                  >
                    <code class="font-mono text-xs text-blue-600 truncate">
                      {{ row.newFileRelativePath }}
                    </code>
                    <el-button
                      link
                      type="primary"
                      size="small"
                      @click="
                        handleOpenConfigDiff({
                          serviceId: activeDetail.serviceId,
                          relativePath: row.relativePath
                        })
                      "
                    >
                      对比 .new
                    </el-button>
                  </div>
                  <span v-else class="text-gray-400">-</span>
                </template>
              </el-table-column>
            </el-table>
            <div v-else class="text-xs text-gray-400">
              本次执行未触发保留文件跳过或 .new 另存。
            </div>
          </div>
        </template>
      </div>
    </el-drawer>

    <!-- 快捷升级抽屉 -->
    <UpgradeDrawer
      v-model:visible="upgradeDrawerVisible"
      :service="upgradeTarget"
      @completed="handleActionCompleted"
      @open-config-diff="handleOpenConfigDiff"
    />

    <!-- 快捷历史备份回滚抽屉 -->
    <BackupRollbackDrawer
      v-model:visible="rollbackDrawerVisible"
      :service="rollbackTarget"
      @completed="handleActionCompleted"
    />

    <!-- 配置管理与 .new 对比抽屉 -->
    <ConfigDrawer
      v-model:visible="configDrawerVisible"
      :service="configTarget"
      @restarted="handleActionCompleted"
    />
  </div>
</template>
