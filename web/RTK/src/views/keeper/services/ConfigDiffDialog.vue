<script setup lang="ts">
import { ref, computed, watch } from "vue";
import { ElMessageBox } from "element-plus";
import { message } from "@/utils/message";
import {
  diffConfigFiles,
  restoreConfigBackup,
  type ConfigDiffLine,
  type ConfigDiffResult,
  type RestoreConfigBackupResult
} from "@/api/keeper/config";

interface SideBySideRow {
  leftLineNumber: number | null;
  leftText: string;
  leftType: "Unchanged" | "Removed" | "Empty";
  rightLineNumber: number | null;
  rightText: string;
  rightType: "Unchanged" | "Added" | "Empty";
}

const props = defineProps<{
  visible: boolean;
  serviceId: string;
  serviceName: string;
  mode: "new" | "backup";
  leftRelativePath: string;
  rightRelativePath: string;
  targetRelativePath: string;
  backupRelativePath?: string;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "apply-draft", content: string): void;
  (e: "restored", result: RestoreConfigBackupResult): void;
}>();

const dialogVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const viewMode = ref<"side-by-side" | "unified">("side-by-side");
const loading = ref(false);
const restoring = ref(false);
const errorMsg = ref("");
const diffData = ref<ConfigDiffResult | null>(null);

const leftTitle = computed(() =>
  props.mode === "new"
    ? `当前现网配置 · ${props.leftRelativePath}`
    : `历史备份 · ${props.leftRelativePath}`
);

const rightTitle = computed(() =>
  props.mode === "new"
    ? `新版参考配置 (.new) · ${props.rightRelativePath}`
    : `当前现网配置 · ${props.rightRelativePath}`
);

const dialogTitle = computed(() =>
  props.mode === "new"
    ? `配置对比 (.new 新版参考) · ${props.serviceName}`
    : `配置对比 (.bak 历史备份) · ${props.serviceName}`
);

const sideBySideRows = computed<SideBySideRow[]>(() => {
  const lines = diffData.value?.lines || [];
  const rows: SideBySideRow[] = [];
  let i = 0;

  while (i < lines.length) {
    const line = lines[i];
    if (line.type === "Unchanged") {
      rows.push({
        leftLineNumber: line.leftLineNumber ?? null,
        leftText: line.text,
        leftType: "Unchanged",
        rightLineNumber: line.rightLineNumber ?? null,
        rightText: line.text,
        rightType: "Unchanged"
      });
      i++;
      continue;
    }

    const removedChunk: ConfigDiffLine[] = [];
    const addedChunk: ConfigDiffLine[] = [];
    while (i < lines.length && lines[i].type !== "Unchanged") {
      if (lines[i].type === "Removed") {
        removedChunk.push(lines[i]);
      } else if (lines[i].type === "Added") {
        addedChunk.push(lines[i]);
      }
      i++;
    }

    const pairCount = Math.max(removedChunk.length, addedChunk.length);
    for (let k = 0; k < pairCount; k++) {
      const rem = removedChunk[k];
      const add = addedChunk[k];
      rows.push({
        leftLineNumber: rem?.leftLineNumber ?? null,
        leftText: rem ? rem.text : "",
        leftType: rem ? "Removed" : "Empty",
        rightLineNumber: add?.rightLineNumber ?? null,
        rightText: add ? add.text : "",
        rightType: add ? "Added" : "Empty"
      });
    }
  }

  return rows;
});

function extractErrorMessage(err: any, fallback: string): string {
  return (
    err?.response?.data?.error?.message ||
    err?.response?.data?.message ||
    err?.message ||
    fallback
  );
}

async function loadDiff() {
  if (!props.serviceId || !props.leftRelativePath || !props.rightRelativePath) {
    return;
  }

  loading.value = true;
  errorMsg.value = "";
  diffData.value = null;
  try {
    const res = await diffConfigFiles(
      props.serviceId,
      props.leftRelativePath,
      props.rightRelativePath
    );
    diffData.value = res.data;
  } catch (err: any) {
    errorMsg.value = extractErrorMessage(err, "加载配置差异对比失败");
  } finally {
    loading.value = false;
  }
}

function handleApplyNewDraft() {
  if (!diffData.value) return;
  emit("apply-draft", diffData.value.rightContent);
  dialogVisible.value = false;
}

async function handleRestoreBackup() {
  const backupPath = props.backupRelativePath || props.leftRelativePath;
  if (!props.serviceId || !props.targetRelativePath || !backupPath) return;

  try {
    await ElMessageBox.confirm(
      `确定将「${props.targetRelativePath}」一键还原为备份「${backupPath}」吗？还原前系统会自动为当前现网配置生成新的时间戳 .bak 备份。`,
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

  restoring.value = true;
  try {
    const res = await restoreConfigBackup(props.serviceId, {
      targetRelativePath: props.targetRelativePath,
      backupRelativePath: backupPath
    });
    emit("restored", res.data);
    dialogVisible.value = false;
  } catch (err: any) {
    message(extractErrorMessage(err, "还原历史备份失败"), { type: "error" });
  } finally {
    restoring.value = false;
  }
}

watch(
  () =>
    [
      props.visible,
      props.serviceId,
      props.leftRelativePath,
      props.rightRelativePath
    ] as const,
  ([visible]) => {
    if (visible) {
      void loadDiff();
    }
  }
);
</script>

<template>
  <el-dialog
    v-model="dialogVisible"
    :title="dialogTitle"
    width="88%"
    top="4vh"
    destroy-on-close
    append-to-body
  >
    <div class="flex flex-col gap-3">
      <!-- 顶部统计与视图切换栏 -->
      <div class="flex flex-wrap items-center justify-between gap-2">
        <div class="flex flex-wrap items-center gap-2 text-xs">
          <el-tag v-if="diffData" type="success" size="small">
            +{{ diffData.addedLineCount }} 新增
          </el-tag>
          <el-tag v-if="diffData" type="danger" size="small">
            -{{ diffData.removedLineCount }} 删除
          </el-tag>
          <el-tag
            v-if="diffData && diffData.addedLineCount === 0 && diffData.removedLineCount === 0"
            type="info"
            size="small"
          >
            内容完全一致
          </el-tag>
          <el-tag
            v-if="diffData"
            type="info"
            effect="plain"
            size="small"
          >
            编码：{{ diffData.leftEncoding }} / {{ diffData.rightEncoding }}
          </el-tag>
        </div>

        <div class="flex flex-wrap items-center gap-2">
          <el-radio-group v-model="viewMode" size="small">
            <el-radio-button value="side-by-side">左右并排对比</el-radio-button>
            <el-radio-button value="unified">行内对比</el-radio-button>
          </el-radio-group>

          <el-button
            v-if="mode === 'new' && diffData"
            type="primary"
            size="small"
            @click="handleApplyNewDraft"
          >
            载入新版内容到编辑器
          </el-button>

          <el-button
            v-if="mode === 'backup' && diffData"
            type="warning"
            size="small"
            :loading="restoring"
            @click="handleRestoreBackup"
          >
            一键还原此备份
          </el-button>
        </div>
      </div>

      <el-alert
        v-if="diffData?.isFallbackDiff"
        type="info"
        show-icon
        :closable="false"
        title="文件行数较大，已自动切换为轻量线性逐行对比以保证响应性能。"
      />

      <el-alert
        v-if="errorMsg"
        type="error"
        show-icon
        :closable="false"
        :title="errorMsg"
      />

      <!-- Diff 内容区 -->
      <div
        v-loading="loading"
        class="diff-viewport border border-gray-200 dark:border-gray-700 rounded overflow-auto bg-[#1e1e1e] text-[#d4d4d4] font-mono text-xs"
      >
        <template v-if="diffData">
          <!-- 左右并排模式 -->
          <div v-if="viewMode === 'side-by-side'" class="min-w-[820px]">
            <div
              class="grid grid-cols-2 sticky top-0 z-10 bg-[#252526] border-b border-[#3c3c3c] text-[11px] font-sans"
            >
              <div class="px-3 py-1.5 border-r border-[#3c3c3c] truncate text-gray-300">
                {{ leftTitle }}
              </div>
              <div class="px-3 py-1.5 truncate text-gray-300">
                {{ rightTitle }}
              </div>
            </div>

            <div
              v-for="(row, idx) in sideBySideRows"
              :key="idx"
              class="grid grid-cols-2 border-b border-[#2a2a2a] leading-5"
            >
              <!-- 左列 -->
              <div
                class="flex border-r border-[#3c3c3c] min-w-0"
                :class="{
                  'diff-line-removed': row.leftType === 'Removed',
                  'diff-line-empty': row.leftType === 'Empty'
                }"
              >
                <span class="diff-gutter">
                  {{ row.leftLineNumber ?? "" }}
                </span>
                <span class="diff-sign">
                  {{ row.leftType === "Removed" ? "-" : "" }}
                </span>
                <span class="diff-code">{{ row.leftText }}</span>
              </div>

              <!-- 右列 -->
              <div
                class="flex min-w-0"
                :class="{
                  'diff-line-added': row.rightType === 'Added',
                  'diff-line-empty': row.rightType === 'Empty'
                }"
              >
                <span class="diff-gutter">
                  {{ row.rightLineNumber ?? "" }}
                </span>
                <span class="diff-sign">
                  {{ row.rightType === "Added" ? "+" : "" }}
                </span>
                <span class="diff-code">{{ row.rightText }}</span>
              </div>
            </div>
          </div>

          <!-- 行内 Unified 模式 -->
          <div v-else class="min-w-[640px]">
            <div
              class="px-3 py-1.5 sticky top-0 z-10 bg-[#252526] border-b border-[#3c3c3c] text-[11px] font-sans text-gray-300 flex items-center justify-between"
            >
              <span>{{ leftTitle }} → {{ rightTitle }}</span>
            </div>
            <div
              v-for="(line, idx) in diffData.lines"
              :key="idx"
              class="flex border-b border-[#2a2a2a] leading-5"
              :class="{
                'diff-line-added': line.type === 'Added',
                'diff-line-removed': line.type === 'Removed'
              }"
            >
              <span class="diff-gutter">{{ line.leftLineNumber ?? "" }}</span>
              <span class="diff-gutter border-r border-[#3c3c3c]">
                {{ line.rightLineNumber ?? "" }}
              </span>
              <span class="diff-sign">
                {{ line.type === "Added" ? "+" : line.type === "Removed" ? "-" : " " }}
              </span>
              <span class="diff-code">{{ line.text }}</span>
            </div>
          </div>
        </template>
      </div>
    </div>
  </el-dialog>
</template>

<style scoped lang="scss">
.diff-viewport {
  height: 68vh;
  min-height: 360px;
}

.diff-gutter {
  display: inline-block;
  width: 44px;
  padding: 0 6px;
  color: #858585;
  text-align: right;
  user-select: none;
  flex-shrink: 0;
}

.diff-sign {
  display: inline-block;
  width: 18px;
  text-align: center;
  user-select: none;
  flex-shrink: 0;
  font-weight: 600;
}

.diff-code {
  flex: 1;
  min-width: 0;
  padding-right: 10px;
  white-space: pre-wrap;
  word-break: break-all;
}

.diff-line-added {
  background-color: rgba(46, 160, 67, 0.22);

  .diff-sign {
    color: #3fb950;
  }
}

.diff-line-removed {
  background-color: rgba(248, 81, 73, 0.22);

  .diff-sign {
    color: #f85149;
  }
}

.diff-line-empty {
  background-color: rgba(110, 118, 129, 0.08);
}
</style>
