<script setup lang="ts">
import { ref, computed, watch } from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import {
  getServiceBackups,
  rollbackService,
  type ServiceBackupItem,
  type ServiceUpgradeLogDetail,
  type UpgradeStatus
} from "@/api/keeper/upgrade";

export interface BackupRollbackServiceTarget {
  id: string;
  serviceName: string;
  displayName?: string;
  currentVersion?: string | null;
}

const props = defineProps<{
  visible: boolean;
  service: BackupRollbackServiceTarget | null;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "completed", detail: ServiceUpgradeLogDetail): void;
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
const rollbackResult = ref<ServiceUpgradeLogDetail | null>(null);

const statusTagMap: Record<
  UpgradeStatus,
  { label: string; type: "success" | "info" | "warning" | "danger" | "primary" }
> = {
  Pending: { label: "准备中", type: "info" },
  Stopping: { label: "停服中", type: "warning" },
  BackingUp: { label: "备份中", type: "primary" },
  Deploying: { label: "部署中", type: "primary" },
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
  if (!props.service || !backup.hasValidArchive) return;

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
  rollbackResult.value = null;

  try {
    const res = await rollbackService(props.service.id, {
      backupId: backup.backupId,
      restorePreservedFiles: restorePreservedFiles.value
    });
    rollbackResult.value = res.data;

    if (res.data.status === "Succeeded") {
      message(`服务「${props.service.serviceName}」已成功回滚至 ${backup.backupId}`, {
        type: "success"
      });
    } else {
      message(res.data.errorMessage || "回滚执行失败，请查看步骤明细", {
        type: "error"
      });
    }

    emit("completed", res.data);
  } catch (err: any) {
    rollbackError.value = extractErrorMessage(err, "执行历史备份回滚失败");
  } finally {
    rollingBackId.value = "";
  }
}

watch(
  () => [props.visible, props.service?.id] as const,
  ([visible, svcId]) => {
    if (visible && svcId) {
      restorePreservedFiles.value = false;
      rollbackError.value = "";
      rollbackResult.value = null;
      void loadBackups();
    }
  }
);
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
          </div>
          <el-checkbox
            v-model="restorePreservedFiles"
            :disabled="Boolean(rollingBackId)"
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
              :disabled="!row.hasValidArchive || (Boolean(rollingBackId) && rollingBackId !== row.backupId)"
              :loading="rollingBackId === row.backupId"
              @click="handleRollback(row)"
            >
              一键回滚
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 回滚执行结果 -->
      <div
        v-if="rollbackResult"
        class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
      >
        <div class="flex items-center justify-between gap-2">
          <div class="text-sm font-medium">回滚执行结果</div>
          <div class="flex items-center gap-2">
            <el-tag
              :type="statusTagMap[rollbackResult.status]?.type ?? 'info'"
              size="small"
            >
              {{ statusTagMap[rollbackResult.status]?.label ?? rollbackResult.status }}
            </el-tag>
            <span class="text-xs text-gray-500">
              耗时 {{ formatDuration(rollbackResult.durationMs) }}
            </span>
          </div>
        </div>

        <el-alert
          v-if="rollbackResult.errorMessage"
          type="error"
          show-icon
          :closable="false"
          :title="rollbackResult.errorMessage"
        />

        <el-timeline>
          <el-timeline-item
            v-for="(step, idx) in rollbackResult.steps"
            :key="idx"
            :type="step.isSuccess ? 'success' : 'danger'"
            :timestamp="`${step.startedAt} · ${formatDuration(step.durationMs)}`"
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

        <div v-if="rollbackResult.skippedFiles.length > 0">
          <div class="text-xs font-medium text-gray-500 mb-1.5">
            保留文件保护明细（共 {{ rollbackResult.skippedFiles.length }} 项）
          </div>
          <el-table :data="rollbackResult.skippedFiles" size="small" border>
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
