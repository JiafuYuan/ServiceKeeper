<script setup lang="ts">
import { ref, reactive, onMounted, h, toRaw } from "vue";
import { ElMessageBox } from "element-plus";
import { deviceDetection } from "@pureadmin/utils";
import { message } from "@/utils/message";
import { addDialog } from "@/components/ReDialog";
import { PureTableBar } from "@/components/RePureTableBar";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import type { PaginationProps } from "@pureadmin/table";
import ServiceForm from "./form.vue";
import BootstrapServiceDrawer from "./BootstrapServiceDrawer.vue";
import ConfigDrawer, {
  type ConfigDrawerServiceTarget
} from "./ConfigDrawer.vue";
import UpgradeDrawer, {
  type UpgradeDrawerServiceTarget
} from "./UpgradeDrawer.vue";
import BackupRollbackDrawer, {
  type BackupRollbackServiceTarget
} from "./BackupRollbackDrawer.vue";
import LogViewerDrawer, {
  type LogViewerServiceTarget
} from "@/views/keeper/components/LogViewerDrawer.vue";
import {
  DEFAULT_PRESERVE_PATTERNS,
  getManagedServiceList,
  createManagedService,
  updateManagedService,
  deleteManagedService,
  getNssmInfo,
  installManagedService,
  startManagedService,
  stopManagedService,
  restartManagedService,
  uninstallManagedService,
  syncNssmConfig,
  refreshManagedServiceStatus,
  type ManagedServiceItem,
  type ManagedServiceFormModel,
  type NssmInfo,
  type ServiceStatus
} from "@/api/keeper/service";
import { probeHealth } from "@/api/keeper/monitor";

import AddFill from "@iconify-icons/ri/add-circle-line";
import Refresh from "@iconify-icons/ep/refresh";

defineOptions({
  name: "KeeperServices"
});

const searchFormRef = ref();
const formRef = ref();
const loading = ref(false);
const nssmLoading = ref(false);
const nssmInfo = ref<NssmInfo | null>(null);
const dataList = ref<ManagedServiceItem[]>([]);
const rowActionLoading = ref<Record<string, boolean>>({});
const bootstrapDrawerVisible = ref(false);
const configDrawerVisible = ref(false);
const configTarget = ref<ConfigDrawerServiceTarget | null>(null);
const upgradeDrawerVisible = ref(false);
const upgradeTarget = ref<UpgradeDrawerServiceTarget | null>(null);
const rollbackDrawerVisible = ref(false);
const rollbackTarget = ref<BackupRollbackServiceTarget | null>(null);
const logDrawerVisible = ref(false);
const logTarget = ref<LogViewerServiceTarget | null>(null);

const queryForm = reactive({
  keyword: "",
  status: "" as ServiceStatus | "",
  monitorEnabled: undefined as boolean | undefined,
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
  ServiceStatus,
  { label: string; type: "success" | "info" | "warning" | "danger" | "primary" }
> = {
  Unknown: { label: "未知", type: "info" },
  NotInstalled: { label: "未安装", type: "info" },
  Stopped: { label: "已停止", type: "warning" },
  Starting: { label: "启动中", type: "primary" },
  Running: { label: "运行中", type: "success" },
  Stopping: { label: "停止中", type: "warning" },
  Paused: { label: "已暂停", type: "warning" },
  Error: { label: "异常", type: "danger" }
};

const statusOptions: { label: string; value: ServiceStatus }[] = [
  { label: "运行中", value: "Running" },
  { label: "已停止", value: "Stopped" },
  { label: "未安装", value: "NotInstalled" },
  { label: "启动中", value: "Starting" },
  { label: "停止中", value: "Stopping" },
  { label: "已暂停", value: "Paused" },
  { label: "异常", value: "Error" },
  { label: "未知", value: "Unknown" }
];

const columns: TableColumnList = [
  { label: "服务名", prop: "serviceName", minWidth: 150, slot: "serviceName" },
  { label: "展示名", prop: "displayName", minWidth: 150, showOverflowTooltip: true },
  { label: "状态", prop: "lastKnownStatus", width: 100, slot: "status" },
  { label: "工作目录", prop: "workDirectory", minWidth: 200, showOverflowTooltip: true },
  { label: "主程序", prop: "executablePath", minWidth: 170, showOverflowTooltip: true },
  { label: "当前版本", prop: "currentVersion", width: 110, slot: "currentVersion" },
  { label: "最后巡检时间", prop: "lastCheckTime", width: 165, slot: "lastCheckTime" },
  { label: "操作", fixed: "right", width: 560, slot: "operation" }
];

async function loadNssmInfo() {
  nssmLoading.value = true;
  try {
    const res = await getNssmInfo();
    nssmInfo.value = res.data;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    nssmLoading.value = false;
  }
}

async function onSearch() {
  loading.value = true;
  try {
    const params: Record<string, any> = { ...toRaw(queryForm) };
    if (!params.keyword) delete params.keyword;
    if (!params.status) delete params.status;
    if (params.monitorEnabled === undefined || params.monitorEnabled === "") {
      delete params.monitorEnabled;
    }
    const res = await getManagedServiceList(params);
    dataList.value = res.data.items;
    pagination.total = res.data.totalCount;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    loading.value = false;
  }
}

function resetSearch() {
  searchFormRef.value?.resetFields();
  queryForm.keyword = "";
  queryForm.status = "";
  queryForm.monitorEnabled = undefined;
  queryForm.skipCount = 1;
  pagination.currentPage = 1;
  onSearch();
}

function handleSizeChange(val: number) {
  queryForm.maxResultCount = val;
  pagination.pageSize = val;
  onSearch();
}

function handleCurrentChange(val: number) {
  queryForm.skipCount = val;
  pagination.currentPage = val;
  onSearch();
}

const INSTALLED_STATUSES: ServiceStatus[] = [
  "Stopped",
  "Starting",
  "Running",
  "Stopping",
  "Paused"
];

function isServiceInstalled(row: ManagedServiceItem): boolean {
  return INSTALLED_STATUSES.includes(row.lastKnownStatus);
}

function canInstall(row: ManagedServiceItem): boolean {
  return (
    Boolean(nssmInfo.value?.isAvailable) &&
    !isServiceInstalled(row)
  );
}

function canStart(row: ManagedServiceItem): boolean {
  return (
    Boolean(nssmInfo.value?.isAvailable) &&
    (row.lastKnownStatus === "Stopped" || row.lastKnownStatus === "Paused")
  );
}

function canStop(row: ManagedServiceItem): boolean {
  return (
    Boolean(nssmInfo.value?.isAvailable) &&
    (row.lastKnownStatus === "Running" || row.lastKnownStatus === "Paused")
  );
}

function canRestart(row: ManagedServiceItem): boolean {
  return (
    Boolean(nssmInfo.value?.isAvailable) &&
    (row.lastKnownStatus === "Running" || row.lastKnownStatus === "Paused")
  );
}

function canUninstall(row: ManagedServiceItem): boolean {
  return (
    Boolean(nssmInfo.value?.isAvailable) &&
    (row.lastKnownStatus === "Stopped" ||
      row.lastKnownStatus === "Running" ||
      row.lastKnownStatus === "Paused")
  );
}

function canSyncNssmConfig(row: ManagedServiceItem): boolean {
  return (
    row.deployMode !== "WebDirectory" &&
    Boolean(nssmInfo.value?.isAvailable) &&
    isServiceInstalled(row)
  );
}

function hasAppHealthCheck(row: ManagedServiceItem): boolean {
  return Boolean(row.healthCheckType && row.healthCheckType !== "None");
}

function canDelete(row: ManagedServiceItem): boolean {
  if (row.deployMode === "WebDirectory") return true;
  return !isServiceInstalled(row);
}

function openDialog(mode: "新增" | "编辑" = "新增", row?: ManagedServiceItem) {
  const isEditInstalled =
    mode === "编辑" &&
    row != null &&
    INSTALLED_STATUSES.includes(row.lastKnownStatus);

  const formModel: ManagedServiceFormModel = {
    serviceName: row?.serviceName ?? "",
    deployMode: row?.deployMode ?? "WindowsService",
    displayName: row?.displayName ?? "",
    description: row?.description ?? "",
    workDirectory: row?.workDirectory ?? "",
    executablePath: row?.executablePath ?? "",
    arguments: row?.arguments ?? "",
    stdoutLogPath: row?.stdoutLogPath ?? "",
    stderrLogPath: row?.stderrLogPath ?? "",
    preservePatterns: row?.preservePatterns?.length
      ? [...row.preservePatterns]
      : [...DEFAULT_PRESERVE_PATTERNS],
    stopTimeoutSeconds: row?.stopTimeoutSeconds ?? 30,
    healthCheckSeconds: row?.healthCheckSeconds ?? 15,
    autoRollbackOnFail: row?.autoRollbackOnFail ?? true,
    monitorEnabled: row?.monitorEnabled ?? true,
    healthCheckType: row?.healthCheckType ?? "None",
    healthCheckUrl: row?.healthCheckUrl ?? "",
    healthCheckTcpHost: row?.healthCheckTcpHost ?? "127.0.0.1",
    healthCheckTcpPort: row?.healthCheckTcpPort ?? null,
    healthCheckTimeoutSeconds: row?.healthCheckTimeoutSeconds ?? 5,
    healthCheckExpectedStatusCode: row?.healthCheckExpectedStatusCode ?? null,
    maxBackupsToKeep: row?.maxBackupsToKeep ?? null,
    environmentVariables: row?.environmentVariables?.length
      ? row.environmentVariables.map(item => ({ ...item }))
      : [],
    startMode: row?.startMode ?? "Auto",
    restartDelayMs: row?.restartDelayMs ?? 5000,
    throttleSeconds: row?.throttleSeconds ?? 15,
    exitAction: row?.exitAction ?? "Restart",
    currentVersion: row?.currentVersion ?? ""
  };

  addDialog({
    title: `${mode}托管服务`,
    props: {
      formInline: formModel,
      disableServiceName: isEditInstalled,
      serviceId: row?.id
    },
    width: "780px",
    draggable: true,
    fullscreen: deviceDetection(),
    fullscreenIcon: true,
    closeOnClickModal: false,
    contentRenderer: () =>
      h(ServiceForm, {
        ref: formRef,
        formInline: formModel,
        disableServiceName: isEditInstalled,
        serviceId: row?.id
      }),
    beforeSure: (done, { options }) => {
      const formInstance = formRef.value?.getRef();
      const curData = options.props.formInline as ManagedServiceFormModel;
      formInstance?.validate(async (valid: boolean) => {
        if (!valid) return;
        try {
          if (mode === "新增") {
            await createManagedService(curData);
            message(`托管服务「${curData.displayName}」已创建`, {
              type: "success"
            });
          } else if (row) {
            await updateManagedService(row.id, curData);
            message(`托管服务「${curData.displayName}」已更新`, {
              type: "success"
            });
          }
          done();
          onSearch();
        } catch {
          /* 错误已由全局拦截器 Toast 提示，保持弹窗打开便于用户修正 */
        }
      });
    }
  });
}

async function runControlAction(
  row: ManagedServiceItem,
  actionLabel: string,
  executor: () => Promise<{ data: { isSuccess: boolean; message: string } }>,
  confirmMessage?: string,
  confirmType: "warning" | "error" | "info" = "warning"
) {
  if (confirmMessage) {
    try {
      await ElMessageBox.confirm(confirmMessage, `确认${actionLabel}`, {
        confirmButtonText: `确认${actionLabel}`,
        cancelButtonText: "取消",
        type: confirmType
      });
    } catch {
      return;
    }
  }

  rowActionLoading.value[row.id] = true;
  try {
    const res = await executor();
    message(res.data.message || `${actionLabel}完成`, {
      type: res.data.isSuccess ? "success" : "error"
    });
    await onSearch();
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowActionLoading.value[row.id] = false;
  }
}

function openConfigDrawer(
  row: ManagedServiceItem,
  initialFilePath?: string,
  autoDiffNew = false
) {
  configTarget.value = {
    id: row.id,
    serviceName: row.serviceName,
    deployMode: row.deployMode,
    displayName: row.displayName,
    initialFilePath,
    autoDiffNew
  };
  configDrawerVisible.value = true;
}

function handleOpenConfigDiffFromUpgrade(payload: {
  serviceId: string;
  relativePath: string;
}) {
  const row = dataList.value.find(item => item.id === payload.serviceId);
  if (!row) {
    configTarget.value = {
      id: payload.serviceId,
      serviceName: upgradeTarget.value?.serviceName || "",
      deployMode: upgradeTarget.value?.deployMode,
      displayName: upgradeTarget.value?.displayName,
      initialFilePath: payload.relativePath,
      autoDiffNew: true
    };
    upgradeDrawerVisible.value = false;
    configDrawerVisible.value = true;
    return;
  }
  upgradeDrawerVisible.value = false;
  openConfigDrawer(row, payload.relativePath, true);
}

function openUpgradeDrawer(row: ManagedServiceItem) {
  upgradeTarget.value = {
    id: row.id,
    serviceName: row.serviceName,
    deployMode: row.deployMode,
    displayName: row.displayName,
    currentVersion: row.currentVersion,
    preservePatterns: row.preservePatterns,
    autoRollbackOnFail: row.autoRollbackOnFail,
    stopTimeoutSeconds: row.stopTimeoutSeconds,
    healthCheckSeconds: row.healthCheckSeconds,
    healthCheckType: row.healthCheckType
  };
  upgradeDrawerVisible.value = true;
}

function openRollbackDrawer(row: ManagedServiceItem) {
  rollbackTarget.value = {
    id: row.id,
    serviceName: row.serviceName,
    deployMode: row.deployMode,
    displayName: row.displayName,
    currentVersion: row.currentVersion,
    healthCheckType: row.healthCheckType,
    healthCheckSeconds: row.healthCheckSeconds
  };
  rollbackDrawerVisible.value = true;
}

function openLogDrawer(row: ManagedServiceItem) {
  logTarget.value = {
    id: row.id,
    serviceName: row.serviceName,
    displayName: row.displayName
  };
  logDrawerVisible.value = true;
}

function handleInstall(row: ManagedServiceItem) {
  runControlAction(
    row,
    "安装服务",
    () => installManagedService(row.id),
    `确定将「${row.serviceName}」通过 NSSM 注册为 Windows 服务吗？`,
    "warning"
  );
}

function handleStart(row: ManagedServiceItem) {
  runControlAction(row, "启动服务", () => startManagedService(row.id));
}

function handleStop(row: ManagedServiceItem) {
  runControlAction(
    row,
    "停止服务",
    () => stopManagedService(row.id),
    `确定停止运行中的服务「${row.serviceName}」吗？`,
    "warning"
  );
}

function handleRestart(row: ManagedServiceItem) {
  runControlAction(
    row,
    "重启服务",
    () => restartManagedService(row.id),
    `确定重启服务「${row.serviceName}」吗？`,
    "warning"
  );
}

function handleUninstall(row: ManagedServiceItem) {
  runControlAction(
    row,
    "卸载服务",
    () => uninstallManagedService(row.id),
    `高风险操作：确定从 Windows 服务管理器中卸载「${row.serviceName}」吗？此操作不会删除程序目录文件。`,
    "error"
  );
}

function handleSyncNssmConfig(row: ManagedServiceItem) {
  runControlAction(
    row,
    "同步 NSSM 配置",
    () => syncNssmConfig(row.id),
    `确定将「${row.serviceName}」当前的启动参数、环境变量、启动类型与重启退避策略同步至 NSSM 吗？同步完成后需重启服务生效。`,
    "warning"
  );
}

async function handleProbeHealth(row: ManagedServiceItem) {
  rowActionLoading.value[row.id] = true;
  try {
    const res = await probeHealth(row.id);
    const data = res.data;
    message(
      `「${row.serviceName}」探活${data.isHealthy ? "正常" : "异常"}（${data.latencyMs}ms）：${data.message}`,
      { type: data.isHealthy ? "success" : "error" }
    );
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowActionLoading.value[row.id] = false;
  }
}

async function handleRefreshStatus(row: ManagedServiceItem) {
  rowActionLoading.value[row.id] = true;
  try {
    const res = await refreshManagedServiceStatus(row.id);
    const label = statusConfig[res.data.lastKnownStatus]?.label ?? res.data.lastKnownStatus;
    message(`「${row.serviceName}」最新状态：${label}`, { type: "info" });
    await onSearch();
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowActionLoading.value[row.id] = false;
  }
}

async function handleDelete(row: ManagedServiceItem) {
  try {
    await ElMessageBox.confirm(
      `确定删除托管服务记录「${row.serviceName}」吗？（不会自动卸载 Windows 服务，请先确认已停止并卸载）`,
      "确认删除",
      {
        confirmButtonText: "删除",
        cancelButtonText: "取消",
        type: "error"
      }
    );
  } catch {
    return;
  }
  rowActionLoading.value[row.id] = true;
  try {
    await deleteManagedService(row.id);
    message(`已删除「${row.serviceName}」`, { type: "success" });
    await onSearch();
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowActionLoading.value[row.id] = false;
  }
}

onMounted(() => {
  loadNssmInfo();
  onSearch();
});
</script>

<template>
  <div class="main">
    <!-- 顶部 NSSM 环境状态提示条 -->
    <el-alert
      v-if="nssmInfo"
      :type="nssmInfo.isAvailable ? 'success' : 'error'"
      show-icon
      :closable="false"
      class="mb-3"
    >
      <template #title>
        <div class="flex flex-wrap items-center justify-between gap-2 w-full">
          <span>
            <template v-if="nssmInfo.isAvailable">
              NSSM 运行环境就绪 · 版本 {{ nssmInfo.version || "unknown" }} · 来源：{{ nssmInfo.source }}
            </template>
            <template v-else>
              未探测到 NSSM 可执行文件，当前无法执行安装 / 启停 / 卸载控制操作
            </template>
          </span>
          <el-button
            size="small"
            link
            type="primary"
            :loading="nssmLoading"
            @click="loadNssmInfo"
          >
            重新探测
          </el-button>
        </div>
      </template>
      <div class="text-xs mt-1 break-all">
        <template v-if="nssmInfo.isAvailable">
          路径：<code class="font-mono">{{ nssmInfo.resolvedPath }}</code>
        </template>
        <template v-else>
          {{ nssmInfo.message }}
        </template>
      </div>
    </el-alert>

    <!-- 搜索栏 -->
    <el-form
      ref="searchFormRef"
      :inline="true"
      :model="queryForm"
      class="search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
    >
      <el-form-item label="关键词" prop="keyword">
        <el-input
          v-model="queryForm.keyword"
          placeholder="服务名 / 展示名 / 目录"
          clearable
          class="!w-[220px]"
          @keyup.enter="onSearch"
        />
      </el-form-item>
      <el-form-item label="服务状态" prop="status">
        <el-select
          v-model="queryForm.status"
          placeholder="全部状态"
          clearable
          class="!w-[140px]"
        >
          <el-option
            v-for="item in statusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="巡检监控" prop="monitorEnabled">
        <el-select
          v-model="queryForm.monitorEnabled"
          placeholder="全部"
          clearable
          class="!w-[110px]"
        >
          <el-option label="已开启" :value="true" />
          <el-option label="已关闭" :value="false" />
        </el-select>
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

    <!-- 托管服务表格 -->
    <PureTableBar title="托管服务列表" :columns="columns" @refresh="onSearch">
      <template #buttons>
        <el-button
          type="success"
          plain
          :icon="useRenderIcon('ri:file-zip-line')"
          @click="bootstrapDrawerVisible = true"
        >
          上传压缩包一键建服
        </el-button>
        <el-button
          type="primary"
          :icon="useRenderIcon(AddFill)"
          @click="openDialog('新增')"
        >
          新增托管服务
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
            <div class="flex items-center gap-1.5">
              <span class="font-mono font-medium">{{ row.serviceName }}</span>
              <el-tag
                v-if="row.deployMode === 'WebDirectory'"
                size="small"
                type="primary"
                effect="plain"
              >
                Web目录
              </el-tag>
            </div>
            <div v-if="row.description" class="text-xs text-gray-400 truncate">
              {{ row.description }}
            </div>
          </template>

          <template #status="{ row }">
            <el-tag
              v-if="row.deployMode === 'WebDirectory'"
              type="primary"
              effect="light"
              size="small"
            >
              目录发布
            </el-tag>
            <el-tag
              v-else
              :type="statusConfig[row.lastKnownStatus as ServiceStatus]?.type ?? 'info'"
              size="small"
            >
              {{ statusConfig[row.lastKnownStatus as ServiceStatus]?.label ?? row.lastKnownStatus }}
            </el-tag>
          </template>

          <template #currentVersion="{ row }">
            <el-tag v-if="row.currentVersion" size="small" effect="plain">
              {{ row.currentVersion }}
            </el-tag>
            <span v-else class="text-gray-400">-</span>
          </template>

          <template #lastCheckTime="{ row }">
            <span class="text-xs text-gray-500">
              {{ row.lastCheckTime || "尚未巡检" }}
            </span>
          </template>

          <template #operation="{ row }">
            <div class="flex flex-wrap items-center gap-1">
              <template v-if="row.deployMode !== 'WebDirectory'">
                <el-button
                  link
                  type="primary"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canInstall(row)"
                  :title="isServiceInstalled(row) ? '服务已安装' : '注册为 Windows 服务'"
                  @click="handleInstall(row)"
                >
                  安装
                </el-button>
                <el-button
                  link
                  type="success"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canStart(row)"
                  :title="canStart(row) ? '启动服务' : '仅已安装且已停止/暂停的服务可启动'"
                  @click="handleStart(row)"
                >
                  启动
                </el-button>
                <el-button
                  link
                  type="warning"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canStop(row)"
                  :title="canStop(row) ? '停止服务' : '仅运行中或已暂停的服务可停止'"
                  @click="handleStop(row)"
                >
                  停止
                </el-button>
                <el-button
                  link
                  type="primary"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canRestart(row)"
                  :title="canRestart(row) ? '重启服务' : '仅运行中或已暂停的服务可重启'"
                  @click="handleRestart(row)"
                >
                  重启
                </el-button>
                <el-button
                  link
                  type="danger"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canUninstall(row)"
                  :title="canUninstall(row) ? '卸载 Windows 服务' : '仅已安装的服务可卸载'"
                  @click="handleUninstall(row)"
                >
                  卸载
                </el-button>
                <el-button
                  v-if="isServiceInstalled(row)"
                  link
                  type="primary"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  :disabled="!canSyncNssmConfig(row)"
                  title="将当前启动参数、环境变量与重启退避策略同步写入 NSSM"
                  @click="handleSyncNssmConfig(row)"
                >
                  同步 NSSM 配置
                </el-button>
                <el-button
                  link
                  type="info"
                  size="small"
                  :loading="rowActionLoading[row.id]"
                  @click="handleRefreshStatus(row)"
                >
                  刷新状态
                </el-button>
              </template>
              <el-button
                v-if="hasAppHealthCheck(row)"
                link
                type="success"
                size="small"
                :loading="rowActionLoading[row.id]"
                title="立即执行一次应用级健康检查探活"
                @click="handleProbeHealth(row)"
              >
                探活
              </el-button>
              <el-button
                link
                type="primary"
                size="small"
                @click="openConfigDrawer(row)"
              >
                {{ row.deployMode === "WebDirectory" ? "目录文件" : "配置管理" }}
              </el-button>
              <el-button
                link
                type="success"
                size="small"
                @click="openUpgradeDrawer(row)"
              >
                {{ row.deployMode === "WebDirectory" ? "发布" : "升级" }}
              </el-button>
              <el-button
                link
                type="warning"
                size="small"
                @click="openRollbackDrawer(row)"
              >
                备份回滚
              </el-button>
              <el-button
                v-if="row.deployMode !== 'WebDirectory'"
                link
                type="primary"
                size="small"
                @click="openLogDrawer(row)"
              >
                实时日志
              </el-button>
              <el-button
                link
                type="primary"
                size="small"
                @click="openDialog('编辑', row)"
              >
                编辑
              </el-button>
              <el-button
                link
                type="danger"
                size="small"
                :loading="rowActionLoading[row.id]"
                :disabled="!canDelete(row)"
                :title="canDelete(row) ? '删除托管记录' : '请先卸载 Windows 服务后再删除记录'"
                @click="handleDelete(row)"
              >
                删除
              </el-button>
            </div>
          </template>
        </pure-table>
      </template>
    </PureTableBar>

    <!-- 上传压缩包一键建服抽屉 -->
    <BootstrapServiceDrawer
      v-model:visible="bootstrapDrawerVisible"
      @created="onSearch"
    />

    <!-- 在线配置管理抽屉 -->
    <ConfigDrawer
      v-model:visible="configDrawerVisible"
      :service="configTarget"
      @restarted="onSearch"
    />

    <!-- 安全升级抽屉 -->
    <UpgradeDrawer
      v-model:visible="upgradeDrawerVisible"
      :service="upgradeTarget"
      @completed="onSearch"
      @preserve-updated="onSearch"
      @open-config-diff="handleOpenConfigDiffFromUpgrade"
    />

    <!-- 历史备份回滚抽屉 -->
    <BackupRollbackDrawer
      v-model:visible="rollbackDrawerVisible"
      :service="rollbackTarget"
      @completed="onSearch"
    />

    <!-- 实时日志查看抽屉 -->
    <LogViewerDrawer v-model:visible="logDrawerVisible" :service="logTarget" />
  </div>
</template>
