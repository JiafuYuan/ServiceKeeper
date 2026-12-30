<script setup lang="ts">
import { ref, computed, watch } from "vue";
import { browseHostFs, type HostFsEntry } from "@/api/keeper/config";

const props = defineProps<{
  visible: boolean;
  mode: "directory" | "executable";
  initialPath?: string;
  title?: string;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "select", fullPath: string): void;
}>();

const dialogVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const loading = ref(false);
const errorMsg = ref("");
const currentPath = ref("");
const parentPath = ref<string | null>(null);
const isDriveList = ref(true);
const isTruncated = ref(false);
const maxEntries = ref(500);
const items = ref<HostFsEntry[]>([]);

const pathInput = ref("");
const keyword = ref("");
const onlyExecutable = ref(true);
const selectedPath = ref("");

const dialogTitle = computed(() => {
  if (props.title) return props.title;
  return props.mode === "directory" ? "选择工作目录" : "选择主程序文件";
});

const filteredItems = computed(() => {
  const kw = keyword.value.trim().toLowerCase();
  return items.value.filter(item => {
    if (props.mode === "executable" && !item.isDirectory && onlyExecutable.value) {
      if (!item.isExecutable) return false;
    }
    if (kw && !item.name.toLowerCase().includes(kw)) return false;
    return true;
  });
});

const canConfirm = computed(() => {
  if (props.mode === "directory") {
    return Boolean(selectedPath.value || currentPath.value);
  }
  return Boolean(selectedPath.value);
});

const confirmTargetPath = computed(() => {
  if (props.mode === "directory") {
    return selectedPath.value || currentPath.value;
  }
  return selectedPath.value;
});

function formatSize(bytes: number): string {
  if (!bytes || bytes <= 0) return "0 B";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

async function loadPath(targetPath = "") {
  loading.value = true;
  errorMsg.value = "";
  try {
    const res = await browseHostFs(targetPath, props.mode);
    currentPath.value = res.data.currentPath || "";
    parentPath.value = res.data.parentPath ?? null;
    isDriveList.value = res.data.isDriveList;
    isTruncated.value = res.data.isTruncated;
    maxEntries.value = res.data.maxEntries;
    items.value = res.data.items || [];
    pathInput.value = currentPath.value;
    selectedPath.value = "";
    keyword.value = "";
  } catch (err: any) {
    // 若传入的初始路径不存在，自动回退到磁盘列表而非空白报错
    if (targetPath && targetPath === props.initialPath?.trim()) {
      await loadPath("");
      return;
    }
    errorMsg.value =
      err?.response?.data?.error?.message ||
      err?.response?.data?.message ||
      err?.message ||
      "读取目录失败";
  } finally {
    loading.value = false;
  }
}

function handleGoUp() {
  if (isDriveList.value) return;
  loadPath(parentPath.value || "");
}

function handleJumpPath() {
  loadPath(pathInput.value.trim());
}

function handleRowClick(item: HostFsEntry) {
  if (props.mode === "directory") {
    if (item.isDirectory) {
      selectedPath.value = item.fullPath;
    }
  } else {
    if (!item.isDirectory) {
      selectedPath.value = item.fullPath;
    }
  }
}

function handleRowDblClick(item: HostFsEntry) {
  if (item.isDirectory) {
    loadPath(item.fullPath);
  } else if (props.mode === "executable") {
    selectedPath.value = item.fullPath;
    handleConfirm();
  }
}

function handleConfirm() {
  const target = confirmTargetPath.value;
  if (!target) return;
  emit("select", target);
  dialogVisible.value = false;
}

watch(
  () => props.visible,
  visible => {
    if (visible) {
      onlyExecutable.value = true;
      selectedPath.value = "";
      keyword.value = "";
      const init = props.initialPath?.trim() || "";
      loadPath(init);
    }
  }
);
</script>

<template>
  <el-dialog
    v-model="dialogVisible"
    :title="dialogTitle"
    width="760px"
    top="7vh"
    destroy-on-close
    append-to-body
  >
    <!-- 顶部路径导航栏 -->
    <div class="flex items-center gap-2 mb-3">
      <el-button
        size="small"
        plain
        :disabled="isDriveList || loading"
        @click="loadPath('')"
      >
        此电脑
      </el-button>
      <el-button
        size="small"
        plain
        :disabled="isDriveList || loading"
        @click="handleGoUp"
      >
        上一级
      </el-button>
      <el-input
        v-model="pathInput"
        size="small"
        placeholder="输入路径后按回车跳转，例如 D:\Publish"
        clearable
        class="flex-1 font-mono"
        @keyup.enter="handleJumpPath"
      />
      <el-button size="small" type="primary" plain :loading="loading" @click="handleJumpPath">
        跳转
      </el-button>
    </div>

    <!-- 过滤工具栏 -->
    <div class="flex items-center justify-between gap-3 mb-2">
      <el-input
        v-model="keyword"
        size="small"
        placeholder="按名称筛选当前目录..."
        clearable
        class="!w-[260px]"
      />
      <div class="flex items-center gap-3 text-xs text-gray-500">
        <el-checkbox
          v-if="mode === 'executable' && !isDriveList"
          v-model="onlyExecutable"
          size="small"
        >
          仅显示可执行程序 (.exe/.bat/.cmd/.ps1)
        </el-checkbox>
        <span>
          {{ mode === "directory" ? "双击进入目录，单击选中或直接选择当前目录" : "双击目录进入，双击或选中程序文件" }}
        </span>
      </div>
    </div>

    <el-alert
      v-if="errorMsg"
      type="error"
      :title="errorMsg"
      :closable="false"
      show-icon
      class="mb-2"
    />

    <el-alert
      v-else-if="isTruncated"
      type="warning"
      :title="`当前目录条目超过 ${maxEntries} 项，仅显示前 ${maxEntries} 项（已优先置顶目录与可执行程序）。`"
      :closable="false"
      class="mb-2"
    />

    <!-- 文件/目录列表 -->
    <div
      v-loading="loading"
      class="border border-gray-200 dark:border-gray-700 rounded overflow-auto"
      style="height: 360px"
    >
      <div
        v-if="!loading && !filteredItems.length"
        class="text-center text-xs text-gray-400 py-14"
      >
        {{ isDriveList ? "未探测到可用磁盘驱动器" : "当前目录下暂无匹配项" }}
      </div>

      <div
        v-for="item in filteredItems"
        :key="item.fullPath"
        class="flex items-center justify-between px-3 py-2 border-b border-gray-100 dark:border-gray-800 cursor-pointer select-none text-xs transition-colors"
        :class="[
          selectedPath === item.fullPath
            ? 'bg-blue-50 dark:bg-blue-900/30 text-primary font-medium'
            : 'hover:bg-gray-50 dark:hover:bg-gray-800/60'
        ]"
        @click="handleRowClick(item)"
        @dblclick="handleRowDblClick(item)"
      >
        <div class="flex items-center gap-2 min-w-0 flex-1">
          <span class="text-sm leading-none">
            {{ item.isDrive ? "💿" : item.isDirectory ? "📁" : item.isExecutable ? "⚙️" : "📄" }}
          </span>
          <span class="truncate" :title="item.fullPath">{{ item.name }}</span>
          <el-tag
            v-if="item.isExecutable"
            size="small"
            type="success"
            effect="light"
          >
            可执行
          </el-tag>
          <span
            v-if="item.description"
            class="text-gray-400 truncate"
          >
            {{ item.description }}
          </span>
        </div>

        <div class="flex items-center gap-2 shrink-0 ml-2">
          <el-button
            v-if="item.isDirectory"
            size="small"
            link
            type="primary"
            @click.stop="loadPath(item.fullPath)"
          >
            进入
          </el-button>
          <span v-else class="text-gray-400 w-[70px] text-right">
            {{ formatSize(item.sizeBytes) }}
          </span>
        </div>
      </div>
    </div>

    <!-- 底部当前选中预览 -->
    <div
      class="mt-3 px-3 py-2 rounded bg-gray-50 dark:bg-gray-800 text-xs flex items-center gap-2"
    >
      <span class="text-gray-500 shrink-0">
        {{ mode === "directory" ? "将选用目录：" : "将选用程序：" }}
      </span>
      <span class="font-mono text-gray-800 dark:text-gray-200 truncate">
        {{ confirmTargetPath || "（请从上方列表中选择）" }}
      </span>
    </div>

    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button
        type="primary"
        :disabled="!canConfirm"
        @click="handleConfirm"
      >
        {{ mode === "directory" && !selectedPath && currentPath ? "选择当前目录" : "确定选择" }}
      </el-button>
    </template>
  </el-dialog>
</template>
