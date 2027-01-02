<script setup lang="ts">
import { ref, computed, onMounted } from "vue";
import { useRouter } from "vue-router";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import {
  getMonitorOverview,
  getSecurityStatus,
  pollMonitorNow,
  type MonitorOverview,
  type SecurityStatus
} from "@/api/keeper/monitor";
import type { ServiceStatus } from "@/api/keeper/service";

defineOptions({
  name: "Welcome"
});

const router = useRouter();
const loading = ref(false);
const polling = ref(false);
const overview = ref<MonitorOverview | null>(null);
const securityStatus = ref<SecurityStatus | null>(null);

const statusMap: Record<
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

const statsCards = computed(() => {
  const o = overview.value;
  const total = o?.totalCount ?? 0;
  const running = o?.runningCount ?? 0;
  const stoppedOrUninstalled = (o?.stoppedCount ?? 0) + (o?.notInstalledCount ?? 0);
  const errorCount = o?.errorCount ?? 0;

  return [
    {
      title: "托管服务总数",
      value: total,
      sub: "已在 ServiceKeeper 纳管",
      icon: "ri:server-line",
      color: "#409EFF",
      bg: "#ecf5ff",
      to: "/keeper/services"
    },
    {
      title: "运行中服务",
      value: running,
      sub: "实时监控状态为 Running",
      icon: "ri:checkbox-circle-line",
      color: "#67C23A",
      bg: "#f0f9eb",
      to: "/keeper/monitor"
    },
    {
      title: "已停止 / 未安装",
      value: stoppedOrUninstalled,
      sub: `已停止 ${o?.stoppedCount ?? 0} · 未安装 ${o?.notInstalledCount ?? 0}`,
      icon: "ri:pause-circle-line",
      color: "#E6A23C",
      bg: "#fdf6ec",
      to: "/keeper/services"
    },
    {
      title: "异常状态服务",
      value: errorCount,
      sub: errorCount === 0 ? "当前无异常服务" : "请前往运行监控排查日志",
      icon: "ri:alert-line",
      color: errorCount > 0 ? "#F56C6C" : "#67C23A",
      bg: errorCount > 0 ? "#fef0f0" : "#f0f9eb",
      to: "/keeper/monitor"
    }
  ];
});

const statusDistribution = computed(() => {
  const o = overview.value;
  const total = o?.totalCount || 0;
  const pct = (count: number) =>
    total > 0 ? Math.round((count / total) * 100) : 0;

  return [
    {
      label: "运行中",
      count: o?.runningCount ?? 0,
      percent: pct(o?.runningCount ?? 0),
      status: "success" as const
    },
    {
      label: "已停止",
      count: o?.stoppedCount ?? 0,
      percent: pct(o?.stoppedCount ?? 0),
      status: "warning" as const
    },
    {
      label: "未安装",
      count: o?.notInstalledCount ?? 0,
      percent: pct(o?.notInstalledCount ?? 0),
      status: undefined
    },
    {
      label: "异常",
      count: o?.errorCount ?? 0,
      percent: pct(o?.errorCount ?? 0),
      status: "exception" as const
    }
  ];
});

async function loadOverview() {
  loading.value = true;
  try {
    const res = await getMonitorOverview();
    overview.value = res.data;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    loading.value = false;
  }
}

async function handlePollNow() {
  polling.value = true;
  try {
    const res = await pollMonitorNow();
    overview.value = res.data;
  } catch {
    /* 错误已由全局拦截器提示 */
  } finally {
    polling.value = false;
  }
}

async function loadSecurityStatus() {
  try {
    const res = await getSecurityStatus();
    securityStatus.value = res.data;
  } catch {
    /* 安全检查失败时不阻塞首页展示 */
  }
}

function goChangePassword() {
  void router.push({
    path: "/account-settings",
    query: { tab: "accountManagement" }
  });
}

onMounted(() => {
  void loadOverview();
  void loadSecurityStatus();
});
</script>

<template>
  <div v-loading="loading" class="p-1">
    <!-- 管理员默认初始密码安全风险横幅 -->
    <el-alert
      v-if="securityStatus?.isUsingDefaultAdminPassword"
      class="mb-4"
      type="warning"
      show-icon
      :closable="false"
      title="检测到管理员账号仍在使用默认初始密码，存在安全风险，请立即修改密码"
    >
      <template #default>
        <div class="flex flex-wrap items-center justify-between gap-2 pt-1">
          <span>
            {{
              securityStatus.message ||
              "检测到管理员账号仍在使用默认初始密码，存在安全风险，请立即修改密码。"
            }}
          </span>
          <el-button type="warning" size="small" @click="goChangePassword">
            立即修改密码
          </el-button>
        </div>
      </template>
    </el-alert>

    <!-- 顶部 NSSM 与后台监控引擎状态横幅 -->
    <el-alert
      v-if="overview"
      class="mb-4"
      :type="overview.nssm.isAvailable ? 'success' : 'warning'"
      show-icon
      :closable="false"
      :title="
        overview.nssm.isAvailable
          ? `ServiceKeeper 就绪 · NSSM ${overview.nssm.version || 'unknown'}（${overview.nssm.source}） · 后台监控引擎${overview.engine.isEngineRunning ? '运行中' : '未运行'}`
          : '未检测到 NSSM 可执行文件'
      "
      :description="
        overview.nssm.isAvailable
          ? `NSSM 路径：${overview.nssm.resolvedPath} ｜ 最近心跳：${overview.engine.lastHeartbeatTime || '初始化中'}（周期 ${overview.engine.intervalSeconds}s）`
          : overview.nssm.message
      "
    />

    <!-- 托管服务统计卡片 -->
    <el-row :gutter="16" class="mb-4">
      <el-col
        v-for="card in statsCards"
        :key="card.title"
        :xs="24"
        :sm="12"
        :lg="6"
        class="mb-3 lg:mb-0"
      >
        <el-card
          shadow="hover"
          class="cursor-pointer transition-all"
          @click="router.push(card.to)"
        >
          <div class="flex items-center justify-between">
            <div>
              <div class="text-sm text-gray-500">{{ card.title }}</div>
              <div class="text-3xl font-bold mt-2 mb-1">{{ card.value }}</div>
              <div class="text-xs text-gray-400">{{ card.sub }}</div>
            </div>
            <div
              class="w-14 h-14 rounded-lg flex items-center justify-center"
              :style="{ backgroundColor: card.bg }"
            >
              <component
                :is="useRenderIcon(card.icon)"
                :style="{ color: card.color, fontSize: '28px' }"
              />
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 监控与 NSSM 状态详情 + 状态分布与快捷入口 -->
    <el-row :gutter="16" class="mb-4">
      <el-col :xs="24" :lg="15" class="mb-4 lg:mb-0">
        <el-card shadow="never" class="h-full">
          <template #header>
            <div class="flex items-center justify-between">
              <span class="font-semibold">运行引擎与状态分布</span>
              <div class="flex items-center gap-2">
                <el-button
                  size="small"
                  :icon="useRenderIcon('ri:pulse-line')"
                  :loading="polling"
                  @click="handlePollNow"
                >
                  立即巡检
                </el-button>
                <el-button
                  size="small"
                  :icon="useRenderIcon('ep:refresh')"
                  @click="loadOverview"
                >
                  刷新概览
                </el-button>
              </div>
            </div>
          </template>

          <el-descriptions
            v-if="overview"
            :column="2"
            border
            size="small"
            class="mb-4"
          >
            <el-descriptions-item label="NSSM 状态">
              <el-tag
                :type="overview.nssm.isAvailable ? 'success' : 'danger'"
                size="small"
              >
                {{ overview.nssm.isAvailable ? "可用" : "未就绪" }}
              </el-tag>
              <span class="ml-2 text-xs text-gray-500">
                {{ overview.nssm.version || "-" }}（{{ overview.nssm.source }}）
              </span>
            </el-descriptions-item>
            <el-descriptions-item label="监控引擎">
              <el-tag
                :type="overview.engine.isEngineRunning ? 'success' : 'danger'"
                size="small"
              >
                {{ overview.engine.isEngineRunning ? "运行中" : "已停止" }}
              </el-tag>
              <span class="ml-2 text-xs text-gray-500">
                周期 {{ overview.engine.intervalSeconds }}s · 已巡检
                {{ overview.engine.totalPollCycles }} 轮
              </span>
            </el-descriptions-item>
            <el-descriptions-item label="最近心跳时间">
              {{ overview.engine.lastHeartbeatTime || "等待首轮心跳" }}
            </el-descriptions-item>
            <el-descriptions-item label="NSSM 路径">
              <span class="font-mono text-xs break-all">
                {{ overview.nssm.resolvedPath || "未找到" }}
              </span>
            </el-descriptions-item>
          </el-descriptions>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div v-for="item in statusDistribution" :key="item.label">
              <div class="flex justify-between text-xs mb-1">
                <span class="text-gray-600">{{ item.label }}</span>
                <span class="font-mono text-gray-500">
                  {{ item.count }} ({{ item.percent }}%)
                </span>
              </div>
              <el-progress
                :percentage="item.percent"
                :status="item.status"
                :stroke-width="8"
                :show-text="false"
              />
            </div>
          </div>
        </el-card>
      </el-col>

      <el-col :xs="24" :lg="9">
        <el-card shadow="never" class="h-full">
          <template #header>
            <span class="font-semibold">快捷入口</span>
          </template>
          <div class="grid grid-cols-2 gap-3">
            <el-button
              type="primary"
              :icon="useRenderIcon('ri:apps-2-line')"
              @click="router.push('/keeper/services')"
            >
              服务管理
            </el-button>
            <el-button
              type="success"
              plain
              :icon="useRenderIcon('ri:pulse-line')"
              @click="router.push('/keeper/monitor')"
            >
              运行监控
            </el-button>
            <el-button
              plain
              :icon="useRenderIcon('ri:admin-line')"
              @click="router.push('/system/user/index')"
            >
              用户权限管理
            </el-button>
            <el-button
              plain
              :icon="useRenderIcon('ri:history-fill')"
              @click="router.push('/system/audit/index')"
            >
              系统操作日志
            </el-button>
          </div>
          <div
            class="mt-4 p-3 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-500 leading-6"
          >
            ServiceKeeper 基于 SQLite（WAL 模式）与 NSSM 构建，支持在线配置文件安全编辑（JSON 校验与自动 .bak 备份）、只读 Windows SCM 进程监控与实时日志流拉取。
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 托管服务实时监控一览 -->
    <el-card shadow="never">
      <template #header>
        <div class="flex items-center justify-between">
          <span class="font-semibold">托管服务实时状态一览</span>
          <div class="flex items-center gap-3">
            <el-button
              link
              type="primary"
              @click="router.push('/keeper/monitor')"
            >
              进入运行监控
            </el-button>
            <el-button
              link
              type="primary"
              @click="router.push('/keeper/services')"
            >
              管理全部服务
            </el-button>
          </div>
        </div>
      </template>
      <el-table
        :data="(overview?.services || []).slice(0, 10)"
        size="small"
        empty-text="暂无托管服务，点击“服务管理”新增第一个托管服务"
      >
        <el-table-column
          prop="serviceName"
          label="服务名"
          min-width="140"
          show-overflow-tooltip
        />
        <el-table-column
          prop="displayName"
          label="展示名"
          min-width="150"
          show-overflow-tooltip
        />
        <el-table-column label="状态" width="100" align="center">
          <template #default="{ row }">
            <el-tag
              size="small"
              :type="statusMap[row.status as ServiceStatus]?.type ?? 'info'"
            >
              {{ statusMap[row.status as ServiceStatus]?.label ?? row.status }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="PID" width="85" align="center">
          <template #default="{ row }">
            <span v-if="row.pid" class="font-mono">{{ row.pid }}</span>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>
        <el-table-column label="内存 (MB)" width="100" align="right">
          <template #default="{ row }">
            <span v-if="row.workingSetMb != null" class="font-mono">
              {{ Number(row.workingSetMb).toFixed(1) }} MB
            </span>
            <span v-else class="text-gray-400">-</span>
          </template>
        </el-table-column>
        <el-table-column
          prop="workDirectory"
          label="工作目录"
          min-width="200"
          show-overflow-tooltip
        />
        <el-table-column label="最后巡检时间" width="165">
          <template #default="{ row }">
            {{ row.lastCheckTime || "尚未巡检" }}
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>
