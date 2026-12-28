<script setup lang="ts">
import {
  ref,
  computed,
  watch,
  nextTick,
  onBeforeUnmount,
  onDeactivated
} from "vue";
import { useRenderIcon } from "@/components/ReIcon/src/hooks";
import {
  getServiceLogs,
  type LogStreamType,
  type ServiceLogRead
} from "@/api/keeper/monitor";

export interface LogViewerServiceTarget {
  id: string;
  serviceName: string;
  displayName?: string;
}

const props = defineProps<{
  visible: boolean;
  service: LogViewerServiceTarget | null;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
}>();

const drawerVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const MAX_DISPLAY_LINES = 5000;
const POLL_INTERVAL_MS = 2500;

const activeStream = ref<LogStreamType>("stdout");
const tailLines = ref(200);
const autoPoll = ref(true);
const followBottom = ref(true);
const keyword = ref("");

const loading = ref(false);
const polling = ref(false);
const logMeta = ref<ServiceLogRead | null>(null);
const logLines = ref<string[]>([]);
const nextOffset = ref<number | null>(null);
const truncatedNotice = ref(false);
const loadError = ref("");

const logContainerRef = ref<HTMLDivElement | null>(null);
let pollTimer: ReturnType<typeof setInterval> | null = null;
let requestSeq = 0;

const filteredLines = computed(() => {
  const kw = keyword.value.trim().toLowerCase();
  if (!kw) return logLines.value;
  return logLines.value.filter(line => line.toLowerCase().includes(kw));
});

function formatBytes(bytes: number): string {
  if (!bytes || bytes <= 0) return "0 B";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function stopPolling() {
  if (pollTimer !== null) {
    clearInterval(pollTimer);
    pollTimer = null;
  }
}

function startPolling() {
  stopPolling();
  if (!drawerVisible.value || !autoPoll.value || !props.service) {
    return;
  }
  pollTimer = setInterval(() => {
    void pollIncremental();
  }, POLL_INTERVAL_MS);
}

async function scrollToBottomIfNeeded() {
  if (!followBottom.value) return;
  await nextTick();
  const el = logContainerRef.value;
  if (el) {
    el.scrollTop = el.scrollHeight;
  }
}

async function loadInitialTail() {
  if (!props.service) return;
  const seq = ++requestSeq;
  loading.value = true;
  loadError.value = "";
  truncatedNotice.value = false;

  try {
    const res = await getServiceLogs(props.service.id, {
      stream: activeStream.value,
      tailLines: tailLines.value
    });
    if (seq !== requestSeq) return;

    const data = res.data;
    logMeta.value = data;
    logLines.value = data.fileExists ? [...data.lines] : [];
    nextOffset.value = data.fileExists ? data.nextOffset : 0;
    await scrollToBottomIfNeeded();
  } catch (err: any) {
    if (seq !== requestSeq) return;
    loadError.value =
      err?.response?.data?.error?.message ||
      err?.response?.data?.message ||
      err?.message ||
      "加载日志失败";
  } finally {
    if (seq === requestSeq) {
      loading.value = false;
    }
  }
}

async function pollIncremental() {
  if (
    !drawerVisible.value ||
    !props.service ||
    loading.value ||
    polling.value
  ) {
    return;
  }

  const seq = requestSeq;
  polling.value = true;
  try {
    const useOffset =
      logMeta.value?.fileExists && nextOffset.value !== null
        ? nextOffset.value
        : undefined;

    const res = await getServiceLogs(props.service.id, {
      stream: activeStream.value,
      tailLines: tailLines.value,
      offset: useOffset
    });
    if (seq !== requestSeq) return;

    const data = res.data;
    logMeta.value = data;
    loadError.value = "";

    if (!data.fileExists) {
      nextOffset.value = 0;
      return;
    }

    if (data.truncated) {
      truncatedNotice.value = true;
      logLines.value = [...data.lines];
    } else if (data.lines.length > 0) {
      if (useOffset === undefined) {
        logLines.value = [...data.lines];
      } else {
        logLines.value = [...logLines.value, ...data.lines];
        if (logLines.value.length > MAX_DISPLAY_LINES) {
          logLines.value = logLines.value.slice(
            logLines.value.length - MAX_DISPLAY_LINES
          );
        }
      }
    }

    nextOffset.value = data.nextOffset;
    if (data.lines.length > 0 || data.truncated) {
      await scrollToBottomIfNeeded();
    }
  } catch (err: any) {
    if (seq !== requestSeq) return;
    loadError.value =
      err?.response?.data?.error?.message ||
      err?.response?.data?.message ||
      err?.message ||
      "增量拉取日志失败";
  } finally {
    polling.value = false;
  }
}

function handleClearScreen() {
  logLines.value = [];
  truncatedNotice.value = false;
}

function handleStreamChange() {
  logLines.value = [];
  nextOffset.value = null;
  void loadInitialTail();
}

watch(
  () => [props.visible, props.service?.id] as const,
  ([visible, svcId]) => {
    if (visible && svcId) {
      activeStream.value = "stdout";
      keyword.value = "";
      logLines.value = [];
      logMeta.value = null;
      nextOffset.value = null;
      void loadInitialTail().then(() => {
        startPolling();
      });
    } else {
      requestSeq++;
      stopPolling();
    }
  }
);

watch(autoPoll, val => {
  if (val && drawerVisible.value) {
    startPolling();
  } else {
    stopPolling();
  }
});

onBeforeUnmount(() => {
  requestSeq++;
  stopPolling();
});

onDeactivated(() => {
  stopPolling();
});
</script>

<template>
  <el-drawer
    v-model="drawerVisible"
    :title="`实时日志 · ${service?.serviceName || ''}${service?.displayName ? ` (${service.displayName})` : ''}`"
    size="72%"
    destroy-on-close
  >
    <div class="flex flex-col h-full gap-3">
      <!-- 顶部控制栏 -->
      <div class="flex flex-wrap items-center justify-between gap-2">
        <div class="flex flex-wrap items-center gap-2">
          <el-radio-group
            v-model="activeStream"
            size="small"
            @change="handleStreamChange"
          >
            <el-radio-button value="stdout">标准输出 (stdout)</el-radio-button>
            <el-radio-button value="stderr">错误输出 (stderr)</el-radio-button>
          </el-radio-group>

          <el-select
            v-model="tailLines"
            size="small"
            class="!w-[125px]"
            @change="loadInitialTail"
          >
            <el-option :value="100" label="最近 100 行" />
            <el-option :value="200" label="最近 200 行" />
            <el-option :value="500" label="最近 500 行" />
            <el-option :value="1000" label="最近 1000 行" />
          </el-select>

          <el-input
            v-model="keyword"
            size="small"
            clearable
            placeholder="关键词过滤..."
            class="!w-[200px]"
          />
        </div>

        <div class="flex flex-wrap items-center gap-3">
          <div class="flex items-center gap-1.5 text-xs text-gray-600">
            <span>自动轮询</span>
            <el-switch v-model="autoPoll" size="small" />
          </div>

          <div class="flex items-center gap-1.5 text-xs text-gray-600">
            <span>跟随底部</span>
            <el-switch v-model="followBottom" size="small" />
          </div>

          <el-button
            size="small"
            :icon="useRenderIcon('ep:refresh')"
            :loading="loading"
            @click="loadInitialTail"
          >
            重载尾行
          </el-button>

          <el-button
            size="small"
            :icon="useRenderIcon('ri:delete-bin-line')"
            @click="handleClearScreen"
          >
            清屏
          </el-button>
        </div>
      </div>

      <!-- 日志元信息条 -->
      <div
        v-if="logMeta"
        class="flex flex-wrap items-center justify-between gap-2 px-3 py-2 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-600 dark:text-gray-300 border border-gray-200 dark:border-gray-700"
      >
        <div class="flex items-center gap-2 min-w-0">
          <el-tag
            size="small"
            :type="logMeta.fileExists ? 'success' : 'info'"
          >
            {{ logMeta.fileExists ? "文件存在" : "暂无日志文件" }}
          </el-tag>
          <span class="font-mono break-all">{{ logMeta.filePath }}</span>
        </div>
        <div class="flex flex-wrap items-center gap-3 shrink-0">
          <span>大小：{{ formatBytes(logMeta.fileLength) }}</span>
          <span>编码：{{ logMeta.encoding }}</span>
          <span>已显示：{{ filteredLines.length }} / {{ logLines.length }} 行</span>
          <span v-if="logMeta.lastModifiedTime">
            更新：{{ logMeta.lastModifiedTime }}
          </span>
        </div>
      </div>

      <el-alert
        v-if="truncatedNotice"
        type="info"
        show-icon
        title="检测到日志文件发生轮转或截断，已自动重置读取偏移并拉取最新日志。"
        @close="truncatedNotice = false"
      />

      <el-alert
        v-if="loadError"
        type="error"
        show-icon
        :title="loadError"
        :closable="false"
      />

      <!-- 日志展示终端区 -->
      <div
        ref="logContainerRef"
        v-loading="loading"
        class="flex-1 min-h-[380px] overflow-auto rounded border border-gray-800 bg-[#14171f] text-[#e5e7eb] font-mono text-xs leading-5 p-3"
      >
        <template v-if="logMeta && !logMeta.fileExists">
          <div class="h-full flex flex-col items-center justify-center text-gray-400 gap-2">
            <div class="text-sm font-sans text-gray-300">
              当前暂无 {{ activeStream }} 日志文件
            </div>
            <div class="text-xs font-sans text-gray-500">
              服务尚未运行输出日志，或尚未生成该路径文件：{{ logMeta.filePath }}
            </div>
          </div>
        </template>

        <template v-else-if="filteredLines.length === 0">
          <div class="h-full flex items-center justify-center text-gray-500 font-sans">
            {{ keyword.trim() ? "没有匹配当前关键词的日志行" : "日志文件当前为空" }}
          </div>
        </template>

        <template v-else>
          <div
            v-for="(line, idx) in filteredLines"
            :key="idx"
            class="whitespace-pre-wrap break-all hover:bg-white/5 px-1 rounded"
          >
            <span class="inline-block w-10 text-right pr-2 select-none text-gray-500">
              {{ idx + 1 }}
            </span>
            <span>{{ line }}</span>
          </div>
        </template>
      </div>
    </div>
  </el-drawer>
</template>
