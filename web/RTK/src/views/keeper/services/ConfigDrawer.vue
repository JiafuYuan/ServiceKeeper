<script setup lang="ts">
import { ref, computed, watch } from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import {
  getConfigEntries,
  getConfigFile,
  saveConfigFile,
  validateConfigJson,
  restoreConfigBackup,
  type ConfigDirectoryEntries,
  type ConfigEntryItem,
  type ConfigFileDetail,
  type RestoreConfigBackupResult
} from "@/api/keeper/config";
import {
  restartManagedService,
  type ServiceDeployMode
} from "@/api/keeper/service";
import ConfigDiffDialog from "./ConfigDiffDialog.vue";

export interface ConfigDrawerServiceTarget {
  id: string;
  serviceName: string;
  deployMode?: ServiceDeployMode;
  displayName?: string;
  initialFilePath?: string;
  autoDiffNew?: boolean;
}

const props = defineProps<{
  visible: boolean;
  service: ConfigDrawerServiceTarget | null;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "restarted", serviceId: string): void;
}>();

const drawerVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const entriesLoading = ref(false);
const fileLoading = ref(false);
const saving = ref(false);
const validating = ref(false);

const currentSubPath = ref("");
const directoryData = ref<ConfigDirectoryEntries | null>(null);
const directoryError = ref("");

const activeFile = ref<ConfigFileDetail | null>(null);
const editorContent = ref("");
const originalContent = ref("");
const selectedBackupPath = ref("");
const primaryFilePath = ref("");

const validationError = ref("");
const validationSuccess = ref("");
const restoringBackup = ref(false);

const diffDialogVisible = ref(false);
const diffMode = ref<"new" | "backup">("new");
const diffLeftPath = ref("");
const diffRightPath = ref("");
const diffTargetPath = ref("");
const diffBackupPath = ref("");

const isWebDirectory = computed(
  () => props.service?.deployMode === "WebDirectory"
);

const siblingNewFilePath = computed(() => {
  if (
    !activeFile.value ||
    activeFile.value.isBackupFile ||
    isNewReferenceFile(activeFile.value.fileName) ||
    !directoryData.value
  ) {
    return "";
  }
  const expected = `${activeFile.value.relativePath}.new`.toLowerCase();
  const matched = directoryData.value.items.find(
    item => !item.isDirectory && item.relativePath.toLowerCase() === expected
  );
  return matched?.relativePath || "";
});

const effectiveSelectedBackupPath = computed(() => {
  if (activeFile.value?.isBackupFile) {
    return activeFile.value.relativePath;
  }
  if (selectedBackupPath.value) {
    return selectedBackupPath.value;
  }
  return activeFile.value?.backups?.[0]?.relativePath || "";
});

const effectivePrimaryTargetPath = computed(() => {
  if (activeFile.value && !activeFile.value.isBackupFile) {
    return activeFile.value.relativePath;
  }
  return primaryFilePath.value;
});

const isDirty = computed(
  () =>
    activeFile.value !== null &&
    !activeFile.value.isReadOnly &&
    editorContent.value !== originalContent.value
);

const breadcrumbs = computed(() => {
  if (!currentSubPath.value) return [];
  const parts = currentSubPath.value.split("/").filter(Boolean);
  return parts.map((name, idx) => ({
    name,
    path: parts.slice(0, idx + 1).join("/")
  }));
});

function isNewReferenceFile(name?: string | null): boolean {
  return Boolean(name && name.toLowerCase().endsWith(".new"));
}

function formatSize(bytes: number): string {
  if (!bytes || bytes <= 0) return "0 B";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function extractErrorMessage(err: any, fallback: string): string {
  return (
    err?.response?.data?.error?.message ||
    err?.response?.data?.message ||
    err?.message ||
    fallback
  );
}

async function loadEntries(subPath = "") {
  if (!props.service) return;
  entriesLoading.value = true;
  directoryError.value = "";
  try {
    const res = await getConfigEntries(props.service.id, subPath);
    directoryData.value = res.data;
    currentSubPath.value = res.data.currentSubPath;
  } catch (err: any) {
    directoryData.value = null;
    directoryError.value = extractErrorMessage(err, "加载工作目录失败");
  } finally {
    entriesLoading.value = false;
  }
}

async function openFile(
  relativePath: string,
  isSwitchingBackup = false,
  forceDiscardDirty = false
) {
  if (!props.service) return;

  if (isDirty.value && !forceDiscardDirty) {
    try {
      await ElMessageBox.confirm(
        "当前文件存在未保存修改，切换文件将丢弃未保存内容，是否继续？",
        "未保存提醒",
        {
          confirmButtonText: "放弃修改并切换",
          cancelButtonText: "取消",
          type: "warning"
        }
      );
    } catch {
      selectedBackupPath.value = activeFile.value?.isBackupFile
        ? activeFile.value.relativePath
        : "";
      return;
    }
  }

  fileLoading.value = true;
  validationError.value = "";
  validationSuccess.value = "";
  try {
    const res = await getConfigFile(props.service.id, relativePath);
    activeFile.value = res.data;
    editorContent.value = res.data.content;
    originalContent.value = res.data.content;
    if (!res.data.isBackupFile) {
      primaryFilePath.value = res.data.relativePath;
      selectedBackupPath.value = "";
    } else if (!isSwitchingBackup) {
      selectedBackupPath.value = res.data.relativePath;
    }
  } catch {
    /* 错误已由全局拦截器提示，保持现有状态不抛出未捕获异常 */
  } finally {
    fileLoading.value = false;
  }
}

function handleEntryClick(entry: ConfigEntryItem) {
  if (entry.isDirectory) {
    void loadEntries(entry.relativePath);
    return;
  }

  if (!entry.isEditable && !entry.isBackupFile) {
    message("该文件为二进制文件或超过 2 MB 上限，不支持在线查看编辑。", {
      type: "warning"
    });
    return;
  }

  void openFile(entry.relativePath);
}

function handleBackupSelect(val: string) {
  if (!val) {
    if (primaryFilePath.value) {
      void openFile(primaryFilePath.value, true);
    }
    return;
  }
  void openFile(val, true);
}

function openDiffWithNew() {
  if (!activeFile.value || !siblingNewFilePath.value) return;
  diffMode.value = "new";
  diffLeftPath.value = activeFile.value.relativePath;
  diffRightPath.value = siblingNewFilePath.value;
  diffTargetPath.value = activeFile.value.relativePath;
  diffBackupPath.value = "";
  diffDialogVisible.value = true;
}

function openDiffWithBackup(backupRelPath?: string) {
  const target = effectivePrimaryTargetPath.value;
  const bak = backupRelPath || effectiveSelectedBackupPath.value;
  if (!target || !bak) {
    message("请先选择一个历史 .bak 备份文件", { type: "warning" });
    return;
  }
  diffMode.value = "backup";
  diffLeftPath.value = bak;
  diffRightPath.value = target;
  diffTargetPath.value = target;
  diffBackupPath.value = bak;
  diffDialogVisible.value = true;
}

function handleApplyNewDraftFromDiff(newContent: string) {
  if (!activeFile.value || activeFile.value.isReadOnly) return;
  editorContent.value = newContent;
  validationError.value = "";
  validationSuccess.value =
    "已将 .new 新版内容载入编辑草稿（尚未落盘），请检查无误后点击「保存配置」。";
  message("已载入新版内容到编辑器草稿，确认后请点击保存", { type: "info" });
}

async function promptRestartAfterChange(
  actionSummary: string,
  serviceIsRunning: boolean,
  suggestRestart: boolean
) {
  if (!props.service || isWebDirectory.value || !serviceIsRunning || !suggestRestart) {
    message(actionSummary, { type: "success" });
    return;
  }

  try {
    await ElMessageBox.confirm(
      `${actionSummary}，是否立即重启服务「${props.service.serviceName}」使其生效？`,
      "配置已更新",
      {
        confirmButtonText: "立即重启",
        cancelButtonText: "稍后手动重启",
        type: "success"
      }
    );

    try {
      const restartRes = await restartManagedService(props.service.id);
      message(restartRes.data.message || "服务重启完成", {
        type: restartRes.data.isSuccess ? "success" : "error"
      });
      emit("restarted", props.service.id);
    } catch {
      /* 重启错误已由全局拦截器提示 */
    }
  } catch {
    /* 用户选择稍后手动重启 */
  }
}

async function handleBackupRestored(result: RestoreConfigBackupResult) {
  const bakNote = result.newBackupRelativePath
    ? `，还原前已自动备份当前现网至 ${result.newBackupRelativePath}`
    : "";

  // 磁盘文件已还原，先同步清理脏标记并强制重载磁盘最新内容，避免误弹“未保存提醒”弹窗
  originalContent.value = editorContent.value;
  await loadEntries(currentSubPath.value);
  await openFile(result.targetRelativePath, true, true);
  selectedBackupPath.value = "";
  validationError.value = "";
  validationSuccess.value = `已从 ${result.restoredFromBackup} 还原 ${result.targetRelativePath}${bakNote}`;

  await promptRestartAfterChange(
    `已从历史备份还原配置${bakNote}`,
    result.serviceIsRunning,
    result.suggestRestart
  );
}

async function handleQuickRestoreBackup() {
  const target = effectivePrimaryTargetPath.value;
  const bak = effectiveSelectedBackupPath.value;
  if (!props.service || !target || !bak) {
    message("请先选择要还原的历史 .bak 备份", { type: "warning" });
    return;
  }

  try {
    await ElMessageBox.confirm(
      `确定将「${target}」一键还原为备份「${bak}」吗？还原前系统会自动为当前现网配置生成新的时间戳 .bak 备份。`,
      "确认一键还原备份",
      {
        confirmButtonText: "确认还原",
        cancelButtonText: "取消",
        type: "warning"
      }
    );
  } catch {
    return;
  }

  restoringBackup.value = true;
  try {
    const res = await restoreConfigBackup(props.service.id, {
      targetRelativePath: target,
      backupRelativePath: bak
    });
    await handleBackupRestored(res.data);
  } catch (err: any) {
    validationError.value = extractErrorMessage(err, "还原历史备份失败");
  } finally {
    restoringBackup.value = false;
  }
}

async function handleValidateJson() {
  if (!props.service || !activeFile.value) return;
  validating.value = true;
  validationError.value = "";
  validationSuccess.value = "";
  try {
    const res = await validateConfigJson(props.service.id, editorContent.value);
    if (res.data.isValid) {
      validationSuccess.value = "JSON 语法校验通过。";
    } else {
      const pos = res.data.lineNumber
        ? `第 ${res.data.lineNumber} 行，第 ${res.data.bytePositionInLine ?? 0} 字节`
        : "语法错误";
      validationError.value = `JSON 校验失败（${pos}）：${res.data.errorMessage || "格式不合法"}`;
    }
  } catch (err: any) {
    validationError.value = extractErrorMessage(err, "JSON 校验请求失败");
  } finally {
    validating.value = false;
  }
}

function handleFormatJson() {
  validationError.value = "";
  validationSuccess.value = "";
  try {
    const parsed = JSON.parse(editorContent.value);
    editorContent.value = JSON.stringify(parsed, null, 2);
    validationSuccess.value = "已格式化 JSON。";
  } catch (err: any) {
    validationError.value = `无法格式化（请先修复 JSON 语法错误，含注释的 JSON 请手动调整）：${err?.message || ""}`;
  }
}

async function handleSave() {
  if (!props.service || !activeFile.value || activeFile.value.isReadOnly) {
    return;
  }

  saving.value = true;
  validationError.value = "";
  validationSuccess.value = "";

  try {
    const res = await saveConfigFile(props.service.id, {
      relativePath: activeFile.value.relativePath,
      content: editorContent.value
    });

    const saved = res.data;
    originalContent.value = editorContent.value;
    validationSuccess.value = saved.backupRelativePath
      ? `配置已保存并生成备份：${saved.backupRelativePath}`
      : "配置已保存。";

    // 重新刷新当前目录与文件元数据（使最新 .bak 立即显示在历史备份列表中）
    await Promise.all([
      loadEntries(currentSubPath.value),
      refreshCurrentFileMetadata(activeFile.value.relativePath)
    ]);

    if (saved.serviceIsRunning && saved.suggestRestart) {
      const backupText = saved.backupRelativePath
        ? `并生成备份 ${saved.backupRelativePath}`
        : "";
      try {
        await ElMessageBox.confirm(
          `配置已保存${backupText}，是否立即重启服务「${props.service.serviceName}」使其生效？`,
          "配置已保存",
          {
            confirmButtonText: "立即重启",
            cancelButtonText: "稍后手动重启",
            type: "success"
          }
        );

        try {
          const restartRes = await restartManagedService(props.service.id);
          message(restartRes.data.message || "服务重启完成", {
            type: restartRes.data.isSuccess ? "success" : "error"
          });
          emit("restarted", props.service.id);
        } catch {
          /* 重启错误已由全局拦截器提示 */
        }
      } catch {
        /* 用户选择“稍后手动重启” */
      }
    } else {
      const bakTip = saved.backupRelativePath
        ? `，已自动备份至 ${saved.backupRelativePath}`
        : "";
      message(`配置已保存${bakTip}`, { type: "success" });
    }
  } catch (err: any) {
    validationError.value = extractErrorMessage(err, "保存配置文件失败");
  } finally {
    saving.value = false;
  }
}

async function refreshCurrentFileMetadata(relativePath: string) {
  if (!props.service) return;
  try {
    const res = await getConfigFile(props.service.id, relativePath);
    activeFile.value = res.data;
    originalContent.value = res.data.content;
    editorContent.value = res.data.content;
  } catch {
    /* 忽略二次刷新异常 */
  }
}

function handleEditorKeydown(e: KeyboardEvent) {
  if (e.key === "Tab" && !activeFile.value?.isReadOnly) {
    e.preventDefault();
    const target = e.target as HTMLTextAreaElement;
    const start = target.selectionStart;
    const end = target.selectionEnd;
    editorContent.value =
      editorContent.value.substring(0, start) +
      "  " +
      editorContent.value.substring(end);
    requestAnimationFrame(() => {
      target.selectionStart = target.selectionEnd = start + 2;
    });
  } else if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "s") {
    e.preventDefault();
    if (!saving.value && activeFile.value && !activeFile.value.isReadOnly) {
      void handleSave();
    }
  }
}

watch(
  () => [props.visible, props.service?.id, props.service?.initialFilePath] as const,
  async ([visible, svcId, initialFilePath]) => {
    if (visible && svcId) {
      currentSubPath.value = "";
      directoryData.value = null;
      directoryError.value = "";
      activeFile.value = null;
      editorContent.value = "";
      originalContent.value = "";
      selectedBackupPath.value = "";
      primaryFilePath.value = "";
      validationError.value = "";
      validationSuccess.value = "";
      diffDialogVisible.value = false;

      if (initialFilePath) {
        const normalized = initialFilePath.replace(/\\/g, "/").replace(/^\/+/, "");
        const lastSlash = normalized.lastIndexOf("/");
        const parentSub = lastSlash > 0 ? normalized.slice(0, lastSlash) : "";
        await loadEntries(parentSub);
        await openFile(normalized);
        if (props.service?.autoDiffNew && siblingNewFilePath.value) {
          openDiffWithNew();
        }
      } else {
        await loadEntries("");
      }
    }
  }
);
</script>

<template>
  <el-drawer
    v-model="drawerVisible"
    :title="`配置管理 · ${service?.serviceName || ''}${service?.displayName ? ` (${service.displayName})` : ''}`"
    size="84%"
    destroy-on-close
  >
    <div class="flex h-full gap-4 overflow-hidden">
      <!-- 左侧：目录浏览器 -->
      <div
        class="w-[340px] shrink-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
      >
        <div
          class="px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between gap-2"
        >
          <div class="text-xs font-medium truncate" :title="directoryData?.workDirectory">
            工作目录文件树
          </div>
          <el-button
            size="small"
            link
            type="primary"
            :icon="useRenderIcon('ep:refresh')"
            :loading="entriesLoading"
            @click="loadEntries(currentSubPath)"
          >
            刷新
          </el-button>
        </div>

        <!-- 面包屑导航 -->
        <div
          class="px-3 py-1.5 bg-white dark:bg-gray-900 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center gap-1 text-xs"
        >
          <el-button
            link
            type="primary"
            size="small"
            @click="loadEntries('')"
          >
            根目录
          </el-button>
          <template v-for="crumb in breadcrumbs" :key="crumb.path">
            <span class="text-gray-400">/</span>
            <el-button
              link
              type="primary"
              size="small"
              @click="loadEntries(crumb.path)"
            >
              {{ crumb.name }}
            </el-button>
          </template>
        </div>

        <el-alert
          v-if="directoryData?.isTruncated"
          type="warning"
          show-icon
          :closable="false"
          :title="`当前目录超过 ${directoryData.maxEntries} 项，仅显示前 ${directoryData.maxEntries} 项`"
        />

        <div v-loading="entriesLoading" class="flex-1 overflow-auto p-1.5">
          <el-alert
            v-if="directoryError"
            type="error"
            show-icon
            :closable="false"
            :title="directoryError"
          />

          <div
            v-else-if="directoryData && directoryData.items.length === 0"
            class="py-12 text-center text-xs text-gray-400"
          >
            当前目录为空
          </div>

          <div v-else class="flex flex-col gap-0.5">
            <div
              v-for="item in directoryData?.items || []"
              :key="item.relativePath"
              class="flex items-center justify-between gap-2 px-2 py-1.5 rounded cursor-pointer text-xs transition-colors"
              :class="[
                activeFile?.relativePath === item.relativePath
                  ? 'bg-blue-50 dark:bg-blue-900/40 text-blue-600 font-medium'
                  : 'hover:bg-gray-100 dark:hover:bg-gray-800'
              ]"
              @click="handleEntryClick(item)"
            >
              <div class="flex items-center gap-1.5 min-w-0 flex-1">
                <component
                  :is="
                    useRenderIcon(
                      item.isDirectory
                        ? 'ri:folder-3-line'
                        : item.isBackupFile
                          ? 'ri:history-line'
                          : 'ri:file-code-line'
                    )
                  "
                  class="shrink-0 text-sm"
                  :class="
                    item.isDirectory
                      ? 'text-amber-500'
                      : item.isBackupFile
                        ? 'text-orange-400'
                        : 'text-blue-500'
                  "
                />
                <span class="truncate" :title="item.name">{{ item.name }}</span>
              </div>

              <div class="flex items-center gap-1 shrink-0">
                <el-tag
                  v-if="item.isPreserved"
                  size="small"
                  type="success"
                  effect="light"
                >
                  升级保留
                </el-tag>
                <el-tag
                  v-if="!item.isDirectory && isNewReferenceFile(item.name)"
                  size="small"
                  type="primary"
                  effect="plain"
                >
                  新版本参考
                </el-tag>
                <el-tag
                  v-if="item.isBackupFile"
                  size="small"
                  type="warning"
                  effect="plain"
                >
                  .bak
                </el-tag>
                <span
                  v-if="!item.isDirectory"
                  class="text-[11px] text-gray-400 w-[52px] text-right"
                >
                  {{ formatSize(item.sizeBytes) }}
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 右侧：在线代码编辑与备份预览 -->
      <div
        v-loading="fileLoading"
        class="flex-1 min-w-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
      >
        <template v-if="!activeFile">
          <div class="flex-1 flex flex-col items-center justify-center text-gray-400 gap-2 p-6">
            <div class="text-sm text-gray-500">请从左侧选择要查看或编辑的配置文件</div>
            <div class="text-xs text-gray-400">
              支持 .json 强制语法校验、保存前自动生成时间戳 .bak 备份与原子安全落盘；.bak 文件仅只读预览
            </div>
          </div>
        </template>

        <template v-else>
          <!-- 文件操作工具栏 -->
          <div
            class="px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center justify-between gap-2"
          >
            <div class="flex flex-wrap items-center gap-2 min-w-0">
              <span class="font-mono text-xs font-semibold truncate">
                {{ activeFile.relativePath }}
              </span>
              <el-tag v-if="activeFile.isPreserved" size="small" type="success">
                升级保留
              </el-tag>
              <el-tag
                v-if="isNewReferenceFile(activeFile.fileName)"
                size="small"
                type="primary"
                effect="plain"
              >
                新版本参考
              </el-tag>
              <el-tag v-if="activeFile.isBackupFile" size="small" type="warning">
                备份只读预览
              </el-tag>
              <el-tag v-if="isDirty" size="small" type="danger" effect="plain">
                未保存
              </el-tag>
              <el-tag size="small" type="info" effect="plain">
                {{ activeFile.encoding }}
              </el-tag>
              <span class="text-xs text-gray-400">
                修改于 {{ activeFile.lastModifiedTime }}
              </span>
            </div>

            <div class="flex flex-wrap items-center gap-2">
              <!-- 同目录存在 .new 新版参考文件时高亮展示对比入口 -->
              <el-button
                v-if="siblingNewFilePath"
                type="warning"
                size="small"
                @click="openDiffWithNew"
              >
                对比 .new 新版配置
              </el-button>

              <!-- 历史 .bak 备份切换预览 + Diff + 一键还原 -->
              <el-select
                v-if="activeFile.backups.length > 0"
                v-model="selectedBackupPath"
                size="small"
                clearable
                placeholder="历史 .bak 备份预览"
                class="!w-[230px]"
                @change="handleBackupSelect"
              >
                <el-option
                  v-for="bak in activeFile.backups"
                  :key="bak.relativePath"
                  :label="bak.fileName"
                  :value="bak.relativePath"
                />
              </el-select>

              <el-button
                v-if="effectiveSelectedBackupPath && effectivePrimaryTargetPath"
                size="small"
                type="primary"
                plain
                @click="openDiffWithBackup()"
              >
                与当前对比 (Diff)
              </el-button>

              <el-button
                v-if="effectiveSelectedBackupPath && effectivePrimaryTargetPath"
                size="small"
                type="warning"
                plain
                :loading="restoringBackup"
                @click="handleQuickRestoreBackup"
              >
                一键还原此备份
              </el-button>

              <el-button
                v-if="activeFile.isBackupFile && primaryFilePath"
                size="small"
                @click="openFile(primaryFilePath, true)"
              >
                返回主文件
              </el-button>

              <el-button
                v-if="activeFile.isJson && !activeFile.isReadOnly"
                size="small"
                @click="handleFormatJson"
              >
                格式化 JSON
              </el-button>

              <el-button
                v-if="activeFile.isJson"
                size="small"
                :loading="validating"
                @click="handleValidateJson"
              >
                校验 JSON
              </el-button>

              <el-button
                type="primary"
                size="small"
                :loading="saving"
                :disabled="activeFile.isReadOnly"
                @click="handleSave"
              >
                保存配置
              </el-button>
            </div>
          </div>

          <el-alert
            v-if="validationError"
            type="error"
            show-icon
            :title="validationError"
            @close="validationError = ''"
          />
          <el-alert
            v-else-if="validationSuccess"
            type="success"
            show-icon
            :title="validationSuccess"
            @close="validationSuccess = ''"
          />

          <!-- 等宽代码编辑区 -->
          <textarea
            v-model="editorContent"
            :readonly="activeFile.isReadOnly"
            spellcheck="false"
            class="flex-1 w-full resize-none border-0 outline-none p-3 font-mono text-xs leading-5 bg-[#1e1e1e] text-[#d4d4d4]"
            :class="{ 'opacity-85 cursor-default': activeFile.isReadOnly }"
            @keydown="handleEditorKeydown"
          />

          <div
            class="px-3 py-1.5 bg-gray-50 dark:bg-gray-800 border-t border-gray-200 dark:border-gray-700 flex items-center justify-between text-[11px] text-gray-500"
          >
            <span>SHA256: <code class="font-mono">{{ activeFile.sha256.slice(0, 16) }}...</code></span>
            <span>大小：{{ formatSize(activeFile.sizeBytes) }} · Ctrl+S 快速保存</span>
          </div>
        </template>
      </div>
    </div>

    <ConfigDiffDialog
      v-if="service"
      v-model:visible="diffDialogVisible"
      :service-id="service.id"
      :service-name="service.serviceName"
      :mode="diffMode"
      :left-relative-path="diffLeftPath"
      :right-relative-path="diffRightPath"
      :target-relative-path="diffTargetPath"
      :backup-relative-path="diffBackupPath"
      @apply-draft="handleApplyNewDraftFromDiff"
      @restored="handleBackupRestored"
    />
  </el-drawer>
</template>
