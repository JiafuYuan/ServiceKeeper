<script setup lang="ts">
import { ref, computed, watch, onBeforeUnmount, onDeactivated } from "vue";
import { ElMessageBox, type UploadRequestOptions } from "element-plus";
import { message } from "@/utils/message";
import PreservePickerDialog from "./PreservePickerDialog.vue";
import {
  updateManagedServicePreservePatterns,
  type HealthCheckType,
  type ServiceDeployMode
} from "@/api/keeper/service";
import {
  uploadUpgradePackage,
  executeServiceUpgradeAsync,
  getUpgradeLogProgress,
  getUpgradeStageDefinitions,
  getSkippedStagesLabel,
  resolveUpgradeActiveStepIndex,
  resolveUpgradeStepStatus,
  type UploadedPackageInfo,
  type UpgradeProgressInfo,
  type UpgradeStatus
} from "@/api/keeper/upgrade";

export interface UpgradeDrawerServiceTarget {
  id: string;
  serviceName: string;
  deployMode?: ServiceDeployMode;
  displayName?: string;
  currentVersion?: string | null;
  preservePatterns?: string[];
  autoRollbackOnFail?: boolean;
  stopTimeoutSeconds?: number;
  healthCheckSeconds?: number;
  healthCheckType?: HealthCheckType;
}

const props = defineProps<{
  visible: boolean;
  service: UpgradeDrawerServiceTarget | null;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "completed", progress: UpgradeProgressInfo): void;
  (e: "preserve-updated"): void;
  (e: "open-config-diff", payload: { serviceId: string; relativePath: string }): void;
}>();

const drawerVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const pickerVisible = ref(false);
const savingPreserve = ref(false);
const activePreservePatterns = ref<string[]>([]);

const uploading = ref(false);
const uploadProgress = ref(0);
const uploadError = ref("");
const uploadedPkg = ref<UploadedPackageInfo | null>(null);

const targetVersion = ref("");
const stripTopLevelDirectory = ref(false);
const autoRollbackOnFail = ref(true);
const incrementalOverlay = ref(false);
const isWebDirectory = computed(
  () => props.service?.deployMode === "WebDirectory"
);

const submitting = ref(false);
const executeError = ref("");
const activeLogId = ref("");
const progressInfo = ref<UpgradeProgressInfo | null>(null);
const isPolling = ref(false);
let pollTimer: ReturnType<typeof setInterval> | null = null;
let pollInFlight = false;

const executing = computed(
  () =>
    submitting.value ||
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
    progressInfo.value?.operationType ?? "Upgrade",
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

const firstNewConfigFile = computed(() => {
  const skipped = progressInfo.value?.skippedFiles || [];
  const matched = skipped.find(item => Boolean(item.newFileRelativePath));
  return matched?.relativePath || "";
});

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
  Succeeded: { label: "升级成功", type: "success" },
  Failed: { label: "升级失败", type: "danger" },
  RolledBack: { label: "已自动回滚", type: "warning" }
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

function actionLabel(action: string): {
  label: string;
  type: "success" | "warning" | "info" | "primary";
} {
  if (action === "PreservedAndSavedAsNew") {
    return { label: "保留现网并另存 .new", type: "warning" };
  }
  if (action === "PreservedSkipped") {
    return { label: "跳过保护现网", type: "info" };
  }
  if (action === "CreatedMissingPreserved") {
    return { label: "现网缺失已补建", type: "success" };
  }
  return { label: action, type: "primary" };
}

function stopPolling() {
  if (pollTimer !== null) {
    clearInterval(pollTimer);
    pollTimer = null;
  }
  isPolling.value = false;
  pollInFlight = false;
}

async function pollProgressOnce(logId: string) {
  if (pollInFlight || !logId) return;
  pollInFlight = true;
  try {
    const res = await getUpgradeLogProgress(logId);
    const data = res.data;
    progressInfo.value = data;

    if (data.isTerminal) {
      stopPolling();
      if (data.status === "Succeeded") {
        message(`服务「${data.serviceName}」升级成功`, { type: "success" });
      } else if (data.status === "RolledBack") {
        message("升级健康检查未通过，已自动回滚并恢复旧版本运行", {
          type: "warning"
        });
      } else {
        message(data.errorMessage || "升级执行失败，请查看步骤明细", {
          type: "error"
        });
      }
      emit("completed", data);
    }
  } catch (err: any) {
    // 瞬时查询错误不崩溃页面，保留当前进度等待下次轮询或展示提示
    executeError.value = extractErrorMessage(err, "轮询升级进度失败");
  } finally {
    pollInFlight = false;
  }
}

function startPolling(logId: string) {
  stopPolling();
  activeLogId.value = logId;
  isPolling.value = true;
  void pollProgressOnce(logId);
  pollTimer = setInterval(() => {
    void pollProgressOnce(logId);
  }, 1000);
}

function resetState() {
  stopPolling();
  uploading.value = false;
  uploadProgress.value = 0;
  uploadError.value = "";
  uploadedPkg.value = null;
  targetVersion.value = "";
  stripTopLevelDirectory.value = false;
  autoRollbackOnFail.value = props.service?.autoRollbackOnFail ?? true;
  incrementalOverlay.value = false;
  submitting.value = false;
  executeError.value = "";
  activeLogId.value = "";
  progressInfo.value = null;
  activePreservePatterns.value = [...(props.service?.preservePatterns || [])];
}

async function handleSavePreservePatterns(patterns: string[]) {
  if (!props.service) return;
  savingPreserve.value = true;
  try {
    const res = await updateManagedServicePreservePatterns(
      props.service.id,
      patterns
    );
    activePreservePatterns.value = res.data.preservePatterns || [];
    message("升级保留白名单已更新，本次升级将立即生效", { type: "success" });
    emit("preserve-updated");
  } catch (err: any) {
    message(extractErrorMessage(err, "更新保留白名单失败"), { type: "error" });
  } finally {
    savingPreserve.value = false;
  }
}

async function handleUploadRequest(options: UploadRequestOptions) {
  if (!props.service) return;

  const rawFile = options.file as File;
  if (!rawFile.name.toLowerCase().endsWith(".zip")) {
    uploadError.value = "仅支持上传 .zip 格式的升级包文件。";
    return;
  }

  uploading.value = true;
  uploadProgress.value = 0;
  uploadError.value = "";
  uploadedPkg.value = null;
  progressInfo.value = null;
  executeError.value = "";

  try {
    const res = await uploadUpgradePackage(
      props.service.id,
      rawFile,
      percent => {
        uploadProgress.value = percent;
      }
    );
    uploadedPkg.value = res.data;
    uploadProgress.value = 100;
    stripTopLevelDirectory.value = res.data.suggestedStripTopLevel;
    message("升级包上传与安全预检通过", { type: "success" });
  } catch (err: any) {
    uploadError.value = extractErrorMessage(err, "升级包上传或安全预检失败");
    uploadedPkg.value = null;
  } finally {
    uploading.value = false;
  }
}

async function handleExecuteUpgrade() {
  if (!props.service || !uploadedPkg.value) return;

  const versionTip = targetVersion.value.trim()
    ? `目标版本：${targetVersion.value.trim()}，`
    : "";
  const modeTip = incrementalOverlay.value
    ? "【增量覆盖：不删除老目录其他文件】"
    : "【镜像替换：受白名单保护】";
  const flowTip = isWebDirectory.value
    ? effectiveHealthCheckType.value !== "None"
      ? `将依次执行日期备份、目录文件替换${modeTip}与应用级健康观察（跳过停服/启服）。`
      : `将依次执行日期备份与目录文件替换${modeTip}（纯目录发布，跳过停服/启服）。`
    : `将依次执行停服、日期备份、目录文件部署${modeTip}、启动与健康观察。`;
  const rollbackTip = autoRollbackOnFail.value
    ? "失败时将自动回滚至本次日期备份。"
    : "已关闭失败自动回滚，请注意风险。";

  try {
    await ElMessageBox.confirm(
      `确定对「${props.service.serviceName}」执行安全发布吗？${versionTip}${flowTip}${rollbackTip}`,
      "确认开始安全发布",
      {
        confirmButtonText: "确认开始发布",
        cancelButtonText: "取消",
        type: "warning"
      }
    );
  } catch {
    return;
  }

  submitting.value = true;
  executeError.value = "";
  progressInfo.value = null;

  try {
    const res = await executeServiceUpgradeAsync(props.service.id, {
      packageToken: uploadedPkg.value.packageToken,
      targetVersion: targetVersion.value.trim() || undefined,
      stripTopLevelDirectory: stripTopLevelDirectory.value,
      autoRollbackOnFail: autoRollbackOnFail.value,
      incrementalOverlay: incrementalOverlay.value
    });

    const accepted = res.data;
    const svcHealthCheckType: HealthCheckType =
      props.service.healthCheckType ?? "None";
    const initialHealthCheckSeconds =
      isWebDirectory.value && svcHealthCheckType === "None"
        ? 0
        : (props.service.healthCheckSeconds ?? 15);
    progressInfo.value = {
      upgradeLogId: accepted.upgradeLogId,
      serviceId: accepted.serviceId,
      serviceName: accepted.serviceName,
      deployMode: props.service.deployMode ?? "WindowsService",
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

    startPolling(accepted.upgradeLogId);
  } catch (err: any) {
    executeError.value = extractErrorMessage(err, "提交异步升级任务失败");
  } finally {
    submitting.value = false;
  }
}

function handleGoCompareNew(relativePath?: string) {
  if (!props.service) return;
  const targetRel = relativePath || firstNewConfigFile.value;
  if (!targetRel) return;
  emit("open-config-diff", {
    serviceId: props.service.id,
    relativePath: targetRel
  });
}

watch(
  () => [props.visible, props.service?.id] as const,
  ([visible, svcId]) => {
    if (!visible) {
      stopPolling();
      return;
    }
    if (visible && svcId) {
      resetState();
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
    :title="`安全升级 · ${service?.serviceName || ''}${service?.displayName ? ` (${service.displayName})` : ''}`"
    size="760px"
    destroy-on-close
  >
    <div v-if="service" class="flex flex-col gap-4">
      <!-- 服务基本信息 -->
      <el-descriptions :column="2" border size="small">
        <el-descriptions-item label="服务/项目名">
          <span class="font-mono font-medium">{{ service.serviceName }}</span>
          <el-tag
            v-if="isWebDirectory"
            size="small"
            type="primary"
            effect="light"
            class="ml-2"
          >
            Web / 目录发布
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="当前版本">
          {{ service.currentVersion || "-" }}
        </el-descriptions-item>
        <el-descriptions-item v-if="!isWebDirectory" label="停服超时">
          {{ service.stopTimeoutSeconds ?? 30 }} 秒
        </el-descriptions-item>
        <el-descriptions-item
          v-if="
            !isWebDirectory ||
            (service.healthCheckType && service.healthCheckType !== 'None')
          "
          label="健康观察窗口"
        >
          {{ service.healthCheckSeconds ?? 15 }} 秒
          <el-tag
            v-if="service.healthCheckType && service.healthCheckType !== 'None'"
            size="small"
            type="success"
            effect="plain"
            class="ml-1.5"
          >
            {{ service.healthCheckType }} 探活
          </el-tag>
        </el-descriptions-item>
      </el-descriptions>

      <!-- 保留白名单预览与可视化选择 -->
      <div class="border border-gray-200 dark:border-gray-700 rounded p-3">
        <div class="flex items-center justify-between gap-2 mb-2">
          <div class="text-xs font-medium text-gray-600 dark:text-gray-300">
            当前升级保留白名单（不覆盖、不删除线上独有文件如 <code>.pfx</code>，新包同名文件另存为 <code>.new</code>）
          </div>
          <el-button
            size="small"
            type="primary"
            plain
            :loading="savingPreserve"
            :disabled="executing"
            @click="pickerVisible = true"
          >
            从老目录选择
          </el-button>
        </div>
        <div class="flex flex-wrap gap-1.5">
          <el-tag
            v-for="pattern in activePreservePatterns"
            :key="pattern"
            size="small"
            type="success"
            effect="light"
          >
            {{ pattern }}
          </el-tag>
          <span
            v-if="activePreservePatterns.length === 0"
            class="text-xs text-gray-400"
          >
            暂未配置保留白名单（点击右侧「从老目录选择」勾选需保护的目录与文件）
          </span>
        </div>
      </div>

      <PreservePickerDialog
        v-model:visible="pickerVisible"
        :service-id="service.id"
        :model-value="activePreservePatterns"
        title="从老程序目录选择不替换 / 不删除的目录和文件"
        @confirm="handleSavePreservePatterns"
      />

      <!-- 第一步：上传与安全预检 -->
      <div class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3">
        <div class="text-sm font-medium">1. 上传 .zip 升级包并执行安全预检</div>

        <el-upload
          drag
          action=""
          accept=".zip"
          :show-file-list="false"
          :disabled="uploading || executing"
          :http-request="handleUploadRequest"
        >
          <div class="py-2">
            <div class="text-sm text-gray-600 dark:text-gray-300">
              将 <strong>.zip</strong> 升级包拖拽到此处，或 <span class="text-blue-500">点击选择文件</span>
            </div>
            <div class="text-xs text-gray-400 mt-1">
              服务端实时执行 ZipSlip / ZipBomb / 符号链接 / 大小写冲突安全预检并计算 SHA256
            </div>
          </div>
        </el-upload>

        <el-progress
          v-if="uploading || (uploadProgress > 0 && uploadProgress < 100)"
          :percentage="uploadProgress"
          :stroke-width="8"
        />

        <el-alert
          v-if="uploadError"
          type="error"
          show-icon
          :title="uploadError"
          @close="uploadError = ''"
        />

        <div
          v-if="uploadedPkg"
          class="bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
        >
          <div class="flex items-center justify-between gap-2">
            <span class="font-medium text-green-700 dark:text-green-300">
              预检通过：{{ uploadedPkg.fileName }}
            </span>
            <el-tag size="small" type="success">
              {{ formatSize(uploadedPkg.sizeBytes) }} · {{ uploadedPkg.entryCount }} 条目
            </el-tag>
          </div>
          <div class="text-gray-600 dark:text-gray-300 break-all">
            SHA256：<code class="font-mono">{{ uploadedPkg.sha256 }}</code>
          </div>
          <div class="flex flex-wrap items-center gap-1 mt-0.5">
            <span class="text-gray-500">顶层条目预览：</span>
            <el-tag
              v-for="entry in uploadedPkg.topLevelEntries.slice(0, 12)"
              :key="entry"
              size="small"
              effect="plain"
            >
              {{ entry }}
            </el-tag>
            <span
              v-if="uploadedPkg.topLevelEntries.length > 12"
              class="text-gray-400"
            >
              等共 {{ uploadedPkg.topLevelEntries.length }} 项
            </span>
          </div>
          <div
            v-if="uploadedPkg.suggestedStripTopLevel"
            class="text-amber-600 dark:text-amber-400 mt-0.5"
          >
            提示：检测到压缩包所有文件包裹在单一顶层目录「{{ uploadedPkg.topLevelEntries[0] }}」下，已自动建议开启顶层目录剥离。
          </div>
        </div>
      </div>

      <!-- 第二步：升级参数 -->
      <div class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3">
        <div class="text-sm font-medium">2. 配置升级参数</div>
        <el-form label-width="140px" size="small">
          <el-form-item label="目标版本号">
            <el-input
              v-model="targetVersion"
              placeholder="例如 v2.1.0（可选，升级成功后更新服务当前版本）"
              maxlength="64"
              clearable
              :disabled="executing"
            />
          </el-form-item>
          <el-form-item label="文件替换方式">
            <el-radio-group v-model="incrementalOverlay" :disabled="executing">
              <el-radio-button :value="false">镜像替换（推荐）</el-radio-button>
              <el-radio-button :value="true">仅增量覆盖</el-radio-button>
            </el-radio-group>
            <div class="text-xs text-gray-400 mt-1 w-full">
              {{
                incrementalOverlay
                  ? "只覆盖/新增压缩包内的文件，绝不删除老目录中的其他文件（适合局部补丁/增量更新）"
                  : "按新包完整同步目录，清理旧文件但严格保护上方保留白名单中的目录与文件"
              }}
            </div>
          </el-form-item>
          <el-form-item label="剥离单层顶层目录">
            <el-switch
              v-model="stripTopLevelDirectory"
              :disabled="executing"
            />
            <span class="text-xs text-gray-400 ml-2">
              仅当包内全部内容位于唯一顶层文件夹下时剥离该层
            </span>
          </el-form-item>
          <el-form-item label="失败自动回滚">
            <el-switch
              v-model="autoRollbackOnFail"
              :disabled="executing"
            />
            <span class="text-xs text-gray-400 ml-2">
              启动失败或健康观察期崩溃时自动使用本次日期备份恢复
            </span>
          </el-form-item>
        </el-form>

        <div class="flex items-center justify-between gap-2">
          <span v-if="isPolling" class="text-xs text-blue-500">
            后台任务执行中（每秒自动刷新进度，关闭抽屉不会中断升级）
          </span>
          <span v-else />
          <el-button
            type="primary"
            :loading="executing"
            :disabled="!uploadedPkg || uploading || executing"
            @click="handleExecuteUpgrade"
          >
            {{ executing ? "升级执行中..." : "开始安全升级" }}
          </el-button>
        </div>

        <el-alert
          v-if="executeError"
          type="error"
          show-icon
          :title="executeError"
          @close="executeError = ''"
        />
      </div>

      <!-- 第三步：实时 6 阶段进度与执行结果 -->
      <div
        v-if="progressInfo"
        class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
      >
        <div class="flex flex-wrap items-center justify-between gap-2">
          <div class="flex flex-wrap items-center gap-2">
            <div class="text-sm font-medium">3. 实时执行进度与结果</div>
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
            <el-tag
              v-if="progressInfo.autoRolledBack"
              size="small"
              type="warning"
            >
              已触发自动回滚
            </el-tag>
            <span class="text-xs text-gray-500">
              耗时 {{ formatDuration(progressInfo.durationMs) }}
            </span>
          </div>
        </div>

        <!-- 6 阶段可视化进度条 -->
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

        <!-- 终态结果卡片 -->
        <el-alert
          v-if="progressInfo.isTerminal"
          :type="
            progressInfo.status === 'Succeeded'
              ? 'success'
              : progressInfo.autoRolledBack
                ? 'warning'
                : 'error'
          "
          show-icon
          :closable="false"
          :title="
            progressInfo.status === 'Succeeded'
              ? `升级已完成（总耗时 ${formatDuration(progressInfo.durationMs)}）`
              : progressInfo.autoRolledBack
                ? '升级未通过健康检查，已自动回滚至本次日期备份并恢复运行'
                : '升级执行失败'
          "
          :description="progressInfo.errorMessage || undefined"
        />

        <div
          v-if="progressInfo.isTerminal && firstNewConfigFile"
          class="flex items-center justify-between gap-2 px-3 py-2 rounded bg-amber-50 dark:bg-amber-900/20 border border-amber-200 dark:border-amber-800 text-xs"
        >
          <span class="text-amber-700 dark:text-amber-300">
            检测到保留配置文件已另存新版参考（<code>.new</code>），建议对比并按需合并新配置项。
          </span>
          <el-button
            type="warning"
            size="small"
            @click="handleGoCompareNew()"
          >
            前往配置对比 .new
          </el-button>
        </div>

        <div v-if="progressInfo.backupPath" class="text-xs text-gray-500 break-all">
          本次日期备份目录：<code class="font-mono">{{ progressInfo.backupPath }}</code>
        </div>

        <!-- 实时步骤时间轴 -->
        <div>
          <div class="text-xs font-medium text-gray-500 mb-2">阶段步骤时间轴</div>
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
          <div v-else class="text-xs text-gray-400">正在等待后台执行器写入首条步骤...</div>
        </div>

        <!-- 保留文件与 .new 清单 -->
        <div v-if="progressInfo.isTerminal || progressInfo.skippedFiles.length > 0">
          <div class="text-xs font-medium text-gray-500 mb-2">
            保留白名单跳过与 .new 参考清单（共 {{ progressInfo.skippedFiles.length }} 项）
          </div>
          <el-table
            v-if="progressInfo.skippedFiles.length > 0"
            :data="progressInfo.skippedFiles"
            size="small"
            border
          >
            <el-table-column label="现网保留文件" prop="relativePath" min-width="165" />
            <el-table-column label="处理动作" width="155">
              <template #default="{ row }">
                <el-tag :type="actionLabel(row.action).type" size="small">
                  {{ actionLabel(row.action).label }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="新版本参考文件 (.new)" prop="newFileRelativePath" min-width="175">
              <template #default="{ row }">
                <div v-if="row.newFileRelativePath" class="flex items-center justify-between gap-2">
                  <code class="font-mono text-xs truncate">
                    {{ row.newFileRelativePath }}
                  </code>
                  <el-button
                    v-if="progressInfo.isTerminal"
                    link
                    type="primary"
                    size="small"
                    @click="handleGoCompareNew(row.relativePath)"
                  >
                    对比
                  </el-button>
                </div>
                <span v-else class="text-gray-400">-</span>
              </template>
            </el-table-column>
          </el-table>
          <div v-else class="text-xs text-gray-400">
            本次升级包未命中需要保留跳过的现网文件。
          </div>
        </div>
      </div>
    </div>
  </el-drawer>
</template>
