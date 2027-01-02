<script setup lang="ts">
import {
  ref,
  computed,
  watch,
  onMounted,
  onActivated,
  onDeactivated,
  onBeforeUnmount
} from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import LogViewerDrawer, {
  type LogViewerServiceTarget
} from "@/views/keeper/components/LogViewerDrawer.vue";
import ConfigDrawer, {
  type ConfigDrawerServiceTarget
} from "@/views/keeper/services/ConfigDrawer.vue";
import {
  getMonitorOverview,
  pollMonitorNow,
  probeHealth,
  getRetentionSummary,
  runRetentionCleanup,
  type AppHealthStatus,
  type MonitorOverview,
  type RetentionSummary,
  type ServiceMonitorSnapshot
} from "@/api/keeper/monitor";
import { restartManagedService, type ServiceStatus } from "@/api/keeper/service";

defineOptions({
  name: "KeeperMonitor"
});

const AUTO_REFRESH_MS = 5000;

const loading = ref(false);
const pollingNow = ref(false);
const autoRefresh = ref(true);
const overview = ref<MonitorOverview | null>(null);
const retentionSummary = ref<RetentionSummary | null>(null);
const retentionRunning = ref(false);
const rowLoading = ref<Record<string, boolean>>({});
const probeLoading = ref<Record<string, boolean>>({});

const logDrawerVisible = ref(false);
const logTarget = ref<LogViewerServiceTarget | null>(null);

const configDrawerVisible = ref(false);
const configTarget = ref<ConfigDrawerServiceTarget | null>(null);

let refreshTimer: ReturnType<typeof setInterval> | null = null;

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

const appHealthConfig: Record<
  AppHealthStatus,
  { label: string; type: "success" | "danger" | "info" }
> = {
  Healthy: { label: "健康", type: "success" },
  Unhealthy: { label: "异常", type: "danger" },
  Unknown: { label: "待探测", type: "info" },
  NotConfigured: { label: "未配置", type: "info" }
};

function formatBytes(bytes: number): string {
  if (!bytes || bytes <= 0) return "0 B";
  const units = ["B", "KB", "MB", "GB"];
  let value = bytes;
  let idx = 0;
  while (value >= 1024 && idx < units.length - 1) {
    value /= 1024;
    idx++;
  }
  return `${idx === 0 ? value : value.toFixed(1)} ${units[idx]}`;
}

const summaryCards = computed(() => {
  const o = overview.value;
  return [
    {
      title: "托管服务总数",
      value: o?.totalCount ?? 0,
      color: "#409EFF",
      bg: "#ecf5ff",
      icon: "ri:server-line"
    },
    {
      title: "运行中",
      value: o?.runningCount ?? 0,
      color: "#67C23A",
      bg: "#f0f9eb",
      icon: "ri:checkbox-circle-line"
    },
    {
      title: "已停止",
      value: o?.stoppedCount ?? 0,
      color: "#E6A23C",
      bg: "#fdf6ec",
      icon: "ri:pause-circle-line"
    },
    {
      title: "未安装",
      value: o?.notInstalledCount ?? 0,
      color: "#909399",
      bg: "#f4f4f5",
      icon: "ri:download-cloud-line"
    },
    {
      title: "异常数",
      value: o?.errorCount ?? 0,
      color: (o?.errorCount ?? 0) > 0 ? "#F56C6C" : "#67C23A",
      bg: (o?.errorCount ?? 0) > 0 ? "#fef0f0" : "#f0f9eb",
      icon: "ri:alert-line"
    }
  ];
});

function stopAutoRefresh() {
  if (refreshTimer !== null) {
    clearInterval(refreshTimer);
    refreshTimer = null;
  }
}

function startAutoRefresh() {
  stopAutoRefresh();
  if (!autoRefresh.value) return;
  refreshTimer = setInterval(() => {
    void loadOverview(true);
  }, AUTO_REFRESH_MS);
}

async function loadOverview(silent = false) {
  if (!silent) {
    loading.value = true;
  }
  try {
    const res = await getMonitorOverview();
    overview.value = res.data;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    if (!silent) {
      loading.value = false;
    }
  }
}

async function loadRetentionSummary() {
  try {
    const res = await getRetentionSummary();
    retentionSummary.value = res.data;
  } catch {
    /* 错误已由全局拦截器提示 */
  }
}

async function handleRunRetentionCleanup() {
  try {
    await ElMessageBox.confirm(
      "确定立即执行一次备份与审计日志轮转清理吗？正在升级/回滚中的服务备份及至少 1 份最新备份将被自动保护。",
      "确认执行轮转清理",
      {
        confirmButtonText: "立即清理",
        cancelButtonText: "取消",
        type: "warning"
      }
    );
  } catch {
    return;
  }

  retentionRunning.value = true;
  try {
    const res = await runRetentionCleanup();
    const run = res.data;
    if (run.isSuccess) {
      message(
        `轮转清理完成：删除备份 ${run.deletedBackupCount} 份（释放 ${formatBytes(run.freedBytes)}），清理升级日志 ${run.deletedUpgradeLogCount} 条、通知记录 ${run.deletedNotificationRecordCount} 条`,
        { type: "success" }
      );
    } else {
      message(`轮转清理未完全成功：${run.errorMessage || "未知错误"}`, {
        type: "error"
      });
    }
    await loadRetentionSummary();
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    retentionRunning.value = false;
  }
}

async function handleProbeHealth(row: ServiceMonitorSnapshot) {
  probeLoading.value[row.serviceId] = true;
  try {
    const res = await probeHealth(row.serviceId);
    const data = res.data;
    message(
      `「${row.serviceName}」探活${data.isHealthy ? "健康" : "异常"}（${data.latencyMs}ms）：${data.message}`,
      { type: data.isHealthy ? "success" : "error" }
    );
    await loadOverview(true);
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    probeLoading.value[row.serviceId] = false;
  }
}

async function handlePollNow() {
  pollingNow.value = true;
  try {
    const res = await pollMonitorNow();
    overview.value = res.data;
    message("全量监控巡检已完成", { type: "success" });
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    pollingNow.value = false;
  }
}

function openLogs(row: ServiceMonitorSnapshot) {
  logTarget.value = {
    id: row.serviceId,
    serviceName: row.serviceName,
    displayName: row.displayName
  };
  logDrawerVisible.value = true;
}

function openConfig(row: ServiceMonitorSnapshot) {
  configTarget.value = {
    id: row.serviceId,
    serviceName: row.serviceName,
    displayName: row.displayName
  };
  configDrawerVisible.value = true;
}

async function handleRestart(row: ServiceMonitorSnapshot) {
  try {
    await ElMessageBox.confirm(
      `确定重启服务「${row.serviceName}」吗？`,
      "确认重启服务",
      {
        confirmButtonText: "确认重启",
        cancelButtonText: "取消",
        type: "warning"
      }
    );
  } catch {
    return;
  }

  rowLoading.value[row.serviceId] = true;
  try {
    const res = await restartManagedService(row.serviceId);
    message(res.data.message || "重启操作已完成", {
      type: res.data.isSuccess ? "success" : "error"
    });
    await loadOverview(true);
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    rowLoading.value[row.serviceId] = false;
  }
}

watch(autoRefresh, val => {
  if (val) {
    startAutoRefresh();
  } else {
    stopAutoRefresh();
  }
});

onMounted(() => {
  void loadOverview();
  void loadRetentionSummary();
  startAutoRefresh();
});

onActivated(() => {
  void loadOverview(true);
  void loadRetentionSummary();
  startAutoRefresh();
});

onDeactivated(() => {
  stopAutoRefresh();
});

onBeforeUnmount(() => {
  stopAutoRefresh();
});
</script>

<template>
  <div class="main">
    <!-- 监控引擎状态与操作栏 -->
    <el-card shadow="never" class="mb-3">
      <div class="flex flex-wrap items-center justify-between gap-3">
        <div class="flex flex-wrap items-center gap-3">
          <div class="flex items-center gap-2">
            <span
              class="inline-block w-2.5 h-2.5 rounded-full"
              :class="
                overview?.engine.isEngineRunning
                  ? 'bg-green-500 animate-pulse'
                  : 'bg-red-500'
              "
            />
            <span class="font-semibold text-sm">
              后台监控引擎：{{ overview?.engine.isEngineRunning ? "运行中" : "未运行" }}
            </span>
          </div>
          <el-tag size="small" effect="plain">
            周期 {{ overview?.engine.intervalSeconds ?? 10 }}s
          </el-tag>
          <span class="text-xs text-gray-500">
            最近心跳：{{ overview?.engine.lastHeartbeatTime || "等待首轮心跳" }}
          </span>
          <span class="text-xs text-gray-500">
            累计巡检：{{ overview?.engine.totalPollCycles ?? 0 }} 轮
          </span>
          <el-tag
            v-if="overview?.nssm"
            size="small"
            :type="overview.nssm.isAvailable ? 'success' : 'danger'"
          >
            NSSM {{ overview.nssm.isAvailable ? overview.nssm.version || "可用" : "未就绪" }}
          </el-tag>
        </div>

        <div class="flex flex-wrap items-center gap-3">
          <div class="flex items-center gap-1.5 text-xs text-gray-600">
            <span>自动刷新 (5s)</span>
            <el-switch v-model="autoRefresh" size="small" />
          </div>

          <el-button
            size="small"
            :icon="useRenderIcon('ep:refresh')"
            :loading="loading"
            @click="loadOverview()"
          >
            刷新快照
          </el-button>

          <el-button
            type="primary"
            size="small"
            :icon="useRenderIcon('ri:pulse-line')"
            :loading="pollingNow"
            @click="handlePollNow"
          >
            立即巡检
          </el-button>
        </div>
      </div>
    </el-card>

    <!-- 汇总卡片 -->
    <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 mb-3">
      <el-card
        v-for="card in summaryCards"
        :key="card.title"
        shadow="hover"
      >
        <div class="flex items-center justify-between">
          <div>
            <div class="text-xs text-gray-500">{{ card.title }}</div>
            <div class="text-2xl font-bold mt-1">{{ card.value }}</div>
          </div>
          <div
            class="w-10 h-10 rounded-lg flex items-center justify-center"
            :style="{ backgroundColor: card.bg }"
          >
            <component
              :is="useRenderIcon(card.icon)"
              :style="{ color: card.color, fontSize: '20px' }"
            />
          </div>
        </div>
      </el-card>
    </div>

    <!-- 轮转清理策略与状态卡片 -->
    <el-card v-if="retentionSummary" shadow="never" class="mb-3">
      <div class="flex flex-wrap items-center justify-between gap-3">
        <div class="flex flex-wrap items-center gap-x-4 gap-y-1.5 text-xs">
          <div class="flex items-center gap-2">
            <span class="font-semibold text-sm text-gray-800 dark:text-gray-100">
              轮转清理策略
            </span>
            <el-tag
              size="small"
              :type="retentionSummary.policy.enabled ? 'success' : 'info'"
              effect="light"
            >
              {{ retentionSummary.policy.enabled ? "已启用" : "已关闭" }}
            </el-tag>
          </div>
          <span class="text-gray-500">
            周期：每 {{ retentionSummary.policy.cleanupIntervalHours }} 小时
          </span>
          <span class="text-gray-500">
            备份保留：{{
              retentionSummary.policy.maxBackupsPerService > 0
                ? `最多 ${retentionSummary.policy.maxBackupsPerService} 份`
                : "不限份数"
            }}（至少保留 {{ retentionSummary.policy.minBackupsToKeep }} 份）/
            {{
              retentionSummary.policy.backupRetentionDays > 0
                ? `${retentionSummary.policy.backupRetentionDays} 天`
                : "不限天数"
            }}
          </span>
          <span class="text-gray-500">
            审计留存：升级日志
            {{
              retentionSummary.policy.upgradeLogRetentionDays > 0
                ? `${retentionSummary.policy.upgradeLogRetentionDays} 天`
                : "永久"
            }}
            · 通知记录
            {{
              retentionSummary.policy.notificationRecordRetentionDays > 0
                ? `${retentionSummary.policy.notificationRecordRetentionDays} 天`
                : "永久"
            }}
          </span>
        </div>

        <div class="flex flex-wrap items-center gap-3 text-xs">
          <span v-if="retentionSummary.lastRun" class="text-gray-500">
            上次清理：{{ retentionSummary.lastRun.executedAt }} ·
            <el-tag
              size="small"
              :type="retentionSummary.lastRun.isSuccess ? 'success' : 'danger'"
              effect="plain"
            >
              {{ retentionSummary.lastRun.isSuccess ? "成功" : "异常" }}
            </el-tag>
            删备份 {{ retentionSummary.lastRun.deletedBackupCount }} 份（{{
              formatBytes(retentionSummary.lastRun.freedBytes)
            }}），清日志 {{ retentionSummary.lastRun.deletedUpgradeLogCount }} 条，清通知
            {{ retentionSummary.lastRun.deletedNotificationRecordCount }} 条
          </span>
          <span v-else class="text-gray-400">尚未执行过轮转清理</span>

          <el-button
            size="small"
            type="warning"
            plain
            :loading="retentionRunning"
            @click="handleRunRetentionCleanup"
          >
            立即执行清理
          </el-button>
        </div>
      </div>
    </el-card>

    <!-- 托管服务实时监控列表 -->
    <el-card shadow="never">
      <template #header>
        <div class="flex items-center justify-between">
          <span class="font-semibold">托管服务实时状态快照</span>
          <span class="text-xs text-gray-400">
            只读探测 Windows SCM 与进程内存，零写入权限需求
          </span>
        </div>
      </template>

      <el-table
        v-loading="loading"
        :data="overview?.services || []"
        row-key="serviceId"
        size="small"
        empty-text="暂无托管服务，请先在服务管理中添加服务"
      >
        <el-table-column label="服务名 / 展示名" min-width="180">
          <template #default="{ row }">
            <div class="font-mono font-medium">{{ row.serviceName }}</div>
            <div class="text-xs text-gray-400 truncate">{{ row.displayName }}</div>
          </template>
        </el-table-column>

        <el-table-column label="巡检" width="80" align="center">
          <template #default="{ row }">
            <el-tag
              size="small"
              :type="row.monitorEnabled ? 'success' : 'info'"
              effect="plain"
            >
              {{ row.monitorEnabled ? "开启" : "关闭" }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column label="当前状态" width="110" align="center">
          <template #default="{ row }">
            <el-tooltip
              v-if="row.lastError"
              :content="row.lastError"
              placement="top"
            >
              <el-tag
                size="small"
                :type="statusConfig[row.status as ServiceStatus]?.type ?? 'info'"
              >
                {{ statusConfig[row.status as ServiceStatus]?.label ?? row.status }}
              </el-tag>
            </el-tooltip>
            <el-tag
              v-else
              size="small"
              :type="statusConfig[row.status as ServiceStatus]?.type ?? 'info'"
            >
              {{ statusConfig[row.status as ServiceStatus]?.label ?? row.status }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column label="应用探活" min-width="195">
          <template #default="{ row }">
            <div class="flex items-center gap-1.5 flex-wrap">
              <template v-if="row.healthCheckType && row.healthCheckType !== 'None'">
                <el-tooltip
                  :content="
                    [
                      row.appHealthMessage || '尚未执行应用级探活',
                      row.appHealthCheckedAt ? `探活时间：${row.appHealthCheckedAt}` : ''
                    ]
                      .filter(Boolean)
                      .join(' · ')
                  "
                  placement="top"
                >
                  <el-tag
                    size="small"
                    :type="
                      appHealthConfig[row.appHealthStatus as AppHealthStatus]?.type ??
                      'info'
                    "
                  >
                    {{ row.healthCheckType }} ·
                    {{
                      appHealthConfig[row.appHealthStatus as AppHealthStatus]?.label ??
                      row.appHealthStatus
                    }}
                  </el-tag>
                </el-tooltip>
                <span
                  v-if="row.appHealthLatencyMs != null"
                  class="text-xs font-mono text-gray-500"
                >
                  {{ row.appHealthLatencyMs }}ms
                </span>
                <el-button
                  link
                  type="primary"
                  size="small"
                  :loading="probeLoading[row.serviceId]"
                  @click="handleProbeHealth(row)"
                >
                  立即探活
                </el-button>
              </template>
              <el-tag v-else size="small" type="info" effect="plain">
                未配置
              </el-tag>
            </div>
          </template>
        </el-table-column>

        <el-table-column label="PID" width="90" align="center">
          <template #default="{ row }">
            <span v-if="row.pid" class="font-mono">{{ row.pid }}</span>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>

        <el-table-column label="进程存活" width="95" align="center">
          <template #default="{ row }">
            <el-tag
              v-if="row.pid"
              size="small"
              :type="row.isProcessAlive ? 'success' : 'danger'"
              effect="light"
            >
              {{ row.isProcessAlive ? "存活" : "已退出" }}
            </el-tag>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>

        <el-table-column label="内存 (MB)" width="105" align="right">
          <template #default="{ row }">
            <span v-if="row.workingSetMb != null" class="font-mono">
              {{ Number(row.workingSetMb).toFixed(1) }} MB
            </span>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>

        <el-table-column label="最后巡检时间" width="165">
          <template #default="{ row }">
            <span class="text-xs text-gray-500">
              {{ row.lastCheckTime || "尚未巡检" }}
            </span>
          </template>
        </el-table-column>

        <el-table-column label="最后状态变更" width="165">
          <template #default="{ row }">
            <span class="text-xs text-gray-500">
              {{ row.lastStatusChangedTime || "-" }}
            </span>
          </template>
        </el-table-column>

        <el-table-column label="快捷操作" fixed="right" width="215">
          <template #default="{ row }">
            <div class="flex items-center gap-1">
              <el-button
                link
                type="primary"
                size="small"
                @click="openLogs(row)"
              >
                查看日志
              </el-button>
              <el-button
                link
                type="primary"
                size="small"
                @click="openConfig(row)"
              >
                配置编辑
              </el-button>
              <el-button
                link
                type="warning"
                size="small"
                :loading="rowLoading[row.serviceId]"
                :disabled="!overview?.nssm.isAvailable"
                @click="handleRestart(row)"
              >
                重启
              </el-button>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 实时日志抽屉 -->
    <LogViewerDrawer v-model:visible="logDrawerVisible" :service="logTarget" />

    <!-- 配置编辑抽屉 -->
    <ConfigDrawer
      v-model:visible="configDrawerVisible"
      :service="configTarget"
      @restarted="loadOverview(true)"
    />
  </div>
</template>
