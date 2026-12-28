<script setup lang="ts">
import { ref, computed, onMounted } from "vue";
import { useRouter } from "vue-router";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import {
  getNssmInfo,
  getManagedServiceList,
  type NssmInfo,
  type ManagedServiceItem,
  type ServiceStatus
} from "@/api/keeper/service";

defineOptions({
  name: "Welcome"
});

const router = useRouter();
const loading = ref(false);
const nssmInfo = ref<NssmInfo | null>(null);
const services = ref<ManagedServiceItem[]>([]);
const totalCount = ref(0);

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

const runningCount = computed(
  () => services.value.filter(s => s.lastKnownStatus === "Running").length
);
const stoppedOrUninstalledCount = computed(
  () =>
    services.value.filter(
      s =>
        s.lastKnownStatus === "Stopped" || s.lastKnownStatus === "NotInstalled"
    ).length
);
const errorCount = computed(
  () => services.value.filter(s => s.lastKnownStatus === "Error").length
);

const statsCards = computed(() => [
  {
    title: "托管服务总数",
    value: totalCount.value,
    sub: "已在 ServiceKeeper 纳管",
    icon: "ri:server-line",
    color: "#409EFF",
    bg: "#ecf5ff"
  },
  {
    title: "运行中服务",
    value: runningCount.value,
    sub: "状态为 Running",
    icon: "ri:checkbox-circle-line",
    color: "#67C23A",
    bg: "#f0f9eb"
  },
  {
    title: "已停止 / 未安装",
    value: stoppedOrUninstalledCount.value,
    sub: "可前往服务管理执行安装或启动",
    icon: "ri:pause-circle-line",
    color: "#E6A23C",
    bg: "#fdf6ec"
  },
  {
    title: "异常状态服务",
    value: errorCount.value,
    sub: errorCount.value === 0 ? "当前无异常服务" : "请及时排查服务日志",
    icon: "ri:alert-line",
    color: errorCount.value > 0 ? "#F56C6C" : "#67C23A",
    bg: errorCount.value > 0 ? "#fef0f0" : "#f0f9eb"
  }
]);

async function loadOverview() {
  loading.value = true;
  try {
    const [nssmRes, listRes] = await Promise.all([
      getNssmInfo(),
      getManagedServiceList({ skipCount: 1, maxResultCount: 100 })
    ]);
    nssmInfo.value = nssmRes.data;
    services.value = listRes.data.items;
    totalCount.value = listRes.data.totalCount;
  } finally {
    loading.value = false;
  }
}

onMounted(() => {
  loadOverview();
});
</script>

<template>
  <div v-loading="loading" class="p-1">
    <!-- 顶部欢迎与 NSSM 状态栏 -->
    <el-alert
      v-if="nssmInfo"
      class="mb-4"
      :type="nssmInfo.isAvailable ? 'success' : 'warning'"
      show-icon
      :closable="false"
      :title="
        nssmInfo.isAvailable
          ? `ServiceKeeper 就绪 · NSSM ${nssmInfo.version || 'unknown'}（来源：${nssmInfo.source}）`
          : '未检测到 NSSM 可执行文件'
      "
      :description="
        nssmInfo.isAvailable
          ? `当前 NSSM 路径：${nssmInfo.resolvedPath}`
          : nssmInfo.message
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
          @click="router.push('/keeper/services')"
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

    <!-- NSSM 环境详情与快捷入口 -->
    <el-row :gutter="16" class="mb-4">
      <el-col :xs="24" :lg="15" class="mb-4 lg:mb-0">
        <el-card shadow="never">
          <template #header>
            <div class="flex items-center justify-between">
              <span class="font-semibold">NSSM 托管引擎状态</span>
              <el-button
                size="small"
                :icon="useRenderIcon('ep:refresh')"
                @click="loadOverview"
              >
                刷新概览
              </el-button>
            </div>
          </template>
          <el-descriptions v-if="nssmInfo" :column="2" border size="small">
            <el-descriptions-item label="探测状态">
              <el-tag
                :type="nssmInfo.isAvailable ? 'success' : 'danger'"
                size="small"
              >
                {{ nssmInfo.isAvailable ? "可用" : "未就绪" }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="NSSM 版本">
              {{ nssmInfo.version || "-" }}
            </el-descriptions-item>
            <el-descriptions-item label="探测来源">
              <el-tag size="small" effect="plain">{{ nssmInfo.source }}</el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="路径详情">
              <span class="font-mono text-xs break-all">
                {{ nssmInfo.resolvedPath || "未找到" }}
              </span>
            </el-descriptions-item>
          </el-descriptions>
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
              进入服务管理
            </el-button>
            <el-button
              plain
              :icon="useRenderIcon('ep:refresh')"
              @click="loadOverview"
            >
              重新探测环境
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
          <div class="mt-4 p-3 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-500 leading-6">
            ServiceKeeper 基于 SQLite（WAL 模式）与 NSSM 构建，支持作为 Windows
            Service 零外部依赖运行。
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 托管服务一览 -->
    <el-card shadow="never">
      <template #header>
        <div class="flex items-center justify-between">
          <span class="font-semibold">托管服务一览</span>
          <el-button
            link
            type="primary"
            @click="router.push('/keeper/services')"
          >
            管理全部服务
          </el-button>
        </div>
      </template>
      <el-table
        :data="services.slice(0, 10)"
        size="small"
        empty-text="暂无托管服务，点击“进入服务管理”新增第一个托管服务"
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
              :type="statusMap[row.lastKnownStatus as ServiceStatus]?.type ?? 'info'"
            >
              {{ statusMap[row.lastKnownStatus as ServiceStatus]?.label ?? row.lastKnownStatus }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="workDirectory"
          label="工作目录"
          min-width="200"
          show-overflow-tooltip
        />
        <el-table-column
          prop="currentVersion"
          label="版本"
          width="110"
        >
          <template #default="{ row }">
            {{ row.currentVersion || "-" }}
          </template>
        </el-table-column>
        <el-table-column
          prop="lastCheckTime"
          label="最后巡检时间"
          width="165"
        >
          <template #default="{ row }">
            {{ row.lastCheckTime || "尚未巡检" }}
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>
