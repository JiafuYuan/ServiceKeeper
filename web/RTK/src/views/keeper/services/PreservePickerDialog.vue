<script setup lang="ts">
import { ref, computed, watch } from "vue";
import {
  getConfigEntries,
  browseWorkDirectory,
  type ConfigEntryItem
} from "@/api/keeper/config";
import { DEFAULT_PRESERVE_PATTERNS } from "@/api/keeper/service";

const props = defineProps<{
  visible: boolean;
  serviceId?: string;
  workDirectory?: string;
  modelValue: string[];
  title?: string;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "confirm", patterns: string[]): void;
}>();

const dialogVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const loading = ref(false);
const errorMsg = ref("");
const currentSubPath = ref("");
const resolvedWorkDir = ref("");
const isTruncated = ref(false);
const maxEntries = ref(500);
const entries = ref<ConfigEntryItem[]>([]);

const keyword = ref("");
const filterMode = ref<"all" | "dirs" | "sensitive">("all");
const selectedPatterns = ref<string[]>([]);
const customPattern = ref("");

const SENSITIVE_EXTS = [
  ".pfx",
  ".p12",
  ".cer",
  ".crt",
  ".pem",
  ".key",
  ".jks",
  ".json",
  ".config",
  ".xml",
  ".yml",
  ".yaml",
  ".ini",
  ".env",
  ".db",
  ".sqlite",
  ".lic",
  ".license"
];

const QUICK_PRESETS: { label: string; pattern: string }[] = [
  { label: "所有 PFX 证书 (**/*.pfx)", pattern: "**/*.pfx" },
  { label: "所有 CER/CRT 证书 (**/*.cer)", pattern: "**/*.cer" },
  { label: "所有私钥 (**/*.key)", pattern: "**/*.key" },
  { label: "appsettings.json", pattern: "appsettings.json" },
  { label: "appsettings.*.json", pattern: "appsettings.*.json" },
  { label: "logs/**", pattern: "logs/**" },
  { label: "data/**", pattern: "data/**" }
];

const breadcrumbs = computed(() => {
  if (!currentSubPath.value) return [];
  const parts = currentSubPath.value.split("/").filter(Boolean);
  return parts.map((name, idx) => ({
    name,
    path: parts.slice(0, idx + 1).join("/")
  }));
});

function normalizeRel(p: string): string {
  return p
    .trim()
    .replace(/\\/g, "/")
    .replace(/^(\.\/)+/, "")
    .replace(/^\/+|\/+$/g, "");
}

function entryToPattern(entry: ConfigEntryItem): string {
  const rel = normalizeRel(entry.relativePath);
  return entry.isDirectory ? `${rel}/**` : rel;
}

function isExactSelected(entry: ConfigEntryItem): boolean {
  const target = entryToPattern(entry).toLowerCase();
  const relLower = normalizeRel(entry.relativePath).toLowerCase();
  return selectedPatterns.value.some(p => {
    const norm = p.trim().replace(/\\/g, "/").toLowerCase();
    if (norm === target) return true;
    if (entry.isDirectory && (norm === `${relLower}/` || norm === relLower)) {
      return true;
    }
    return false;
  });
}

function globToRegExp(rawPattern: string): RegExp {
  const norm = rawPattern
    .trim()
    .replace(/\\/g, "/")
    .replace(/^(\.\/)+/, "")
    .replace(/^\/+/, "");
  let regexStr = "^";
  let i = 0;
  while (i < norm.length) {
    const ch = norm[i];
    if (ch === "*") {
      if (norm[i + 1] === "*") {
        while (norm[i] === "*") i++;
        if (norm[i] === "/") {
          regexStr += "(?:.*/)?";
          i++;
        } else {
          regexStr += ".*";
        }
      } else {
        regexStr += "[^/]*";
        i++;
      }
    } else if (ch === "?") {
      regexStr += "[^/]";
      i++;
    } else if (".+^$()|[]{}\\".includes(ch)) {
      regexStr += `\\${ch}`;
      i++;
    } else {
      regexStr += ch;
      i++;
    }
  }
  regexStr += "$";
  return new RegExp(regexStr, "i");
}

function matchesSinglePattern(
  relPath: string,
  isDirectory: boolean,
  rawPattern: string
): boolean {
  const normPath = normalizeRel(relPath);
  if (!normPath) return false;
  let pattern = rawPattern
    .trim()
    .replace(/\\/g, "/")
    .replace(/^(\.\/)+/, "")
    .replace(/^\/+/, "");
  if (!pattern) return false;

  if (pattern.endsWith("/")) {
    const dirPrefix = pattern.slice(0, -1);
    if (isDirectory && globToRegExp(dirPrefix).test(normPath)) return true;
    return globToRegExp(`${dirPrefix}/**`).test(normPath);
  }

  if (pattern.endsWith("/**")) {
    const dirPrefix = pattern.slice(0, -3);
    if (isDirectory && dirPrefix && globToRegExp(dirPrefix).test(normPath)) {
      return true;
    }
  }

  return globToRegExp(pattern).test(normPath);
}

function getCoveringPattern(entry: ConfigEntryItem): string | null {
  for (const p of selectedPatterns.value) {
    if (matchesSinglePattern(entry.relativePath, entry.isDirectory, p)) {
      return p;
    }
  }
  return null;
}

const filteredEntries = computed(() => {
  const kw = keyword.value.trim().toLowerCase();
  return entries.value.filter(item => {
    if (filterMode.value === "dirs" && !item.isDirectory) return false;
    if (filterMode.value === "sensitive") {
      if (item.isDirectory) return true;
      const lowerName = item.name.toLowerCase();
      if (!SENSITIVE_EXTS.some(ext => lowerName.endsWith(ext))) return false;
    }
    if (kw && !item.name.toLowerCase().includes(kw)) return false;
    return true;
  });
});

function formatSize(bytes: number): string {
  if (!bytes || bytes <= 0) return "0 B";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function addPatternUnique(pattern: string) {
  const trimmed = pattern.trim();
  if (!trimmed) return;
  const exists = selectedPatterns.value.some(
    p => p.toLowerCase() === trimmed.toLowerCase()
  );
  if (!exists) {
    selectedPatterns.value.push(trimmed);
  }
}

function removePattern(pattern: string) {
  selectedPatterns.value = selectedPatterns.value.filter(
    p => p.toLowerCase() !== pattern.toLowerCase()
  );
}

function toggleEntry(entry: ConfigEntryItem, checked: boolean) {
  const rule = entryToPattern(entry);
  const relLower = normalizeRel(entry.relativePath).toLowerCase();
  if (checked) {
    addPatternUnique(rule);
  } else {
    selectedPatterns.value = selectedPatterns.value.filter(p => {
      const norm = p.trim().replace(/\\/g, "/").toLowerCase();
      if (norm === rule.toLowerCase()) return false;
      if (entry.isDirectory && (norm === `${relLower}/` || norm === relLower)) {
        return false;
      }
      return true;
    });
  }
}

function isPresetSelected(pattern: string): boolean {
  return selectedPatterns.value.some(
    p => p.toLowerCase() === pattern.toLowerCase()
  );
}

function togglePreset(pattern: string) {
  if (isPresetSelected(pattern)) {
    removePattern(pattern);
  } else {
    addPatternUnique(pattern);
  }
}

function handleAddCustomPattern() {
  const value = customPattern.value.trim();
  if (!value) return;
  addPatternUnique(value);
  customPattern.value = "";
}

function handleResetDefault() {
  selectedPatterns.value = [...DEFAULT_PRESERVE_PATTERNS];
}

function handleClearAll() {
  selectedPatterns.value = [];
}

async function loadDirectory(subPath = "") {
  const workDir = props.workDirectory?.trim() || "";
  if (!props.serviceId && !workDir) {
    errorMsg.value = "请先填写有效的工作目录（绝对路径），再从目录中选择文件。";
    entries.value = [];
    return;
  }

  loading.value = true;
  errorMsg.value = "";
  try {
    const res = props.serviceId
      ? await getConfigEntries(props.serviceId, subPath)
      : await browseWorkDirectory(workDir, subPath);
    entries.value = res.data.items || [];
    currentSubPath.value = res.data.currentSubPath || "";
    resolvedWorkDir.value = res.data.workDirectory || workDir;
    isTruncated.value = res.data.isTruncated;
    maxEntries.value = res.data.maxEntries;
  } catch (err: any) {
    errorMsg.value =
      err?.response?.data?.error?.message ||
      err?.response?.data?.message ||
      err?.message ||
      "读取程序目录失败，请确认工作目录路径存在且有权限访问。";
    entries.value = [];
  } finally {
    loading.value = false;
  }
}

function goUpDirectory() {
  if (!currentSubPath.value) return;
  const parts = currentSubPath.value.split("/").filter(Boolean);
  parts.pop();
  loadDirectory(parts.join("/"));
}

function handleConfirm() {
  emit("confirm", [...selectedPatterns.value]);
  dialogVisible.value = false;
}

watch(
  () => props.visible,
  visible => {
    if (visible) {
      selectedPatterns.value = [...(props.modelValue || [])];
      keyword.value = "";
      filterMode.value = "all";
      customPattern.value = "";
      currentSubPath.value = "";
      loadDirectory("");
    }
  }
);
</script>

<template>
  <el-dialog
    v-model="dialogVisible"
    :title="title || '从程序目录选择不替换 / 不删除的目录和文件'"
    width="960px"
    top="5vh"
    destroy-on-close
    append-to-body
  >
    <el-alert
      type="info"
      :closable="false"
      show-icon
      class="mb-3"
    >
      <template #title>
        勾选的目录（自动添加 <code>/**</code>）与文件在更新程序时会被严格保护：既不会被新包覆盖，也不会因新包缺少该文件（如线上 <code>.pfx</code> 证书、上传目录等）而被删除。
      </template>
    </el-alert>

    <div class="grid grid-cols-12 gap-3" style="height: 490px">
      <!-- 左侧：实时浏览老程序目录 -->
      <div
        class="col-span-7 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
      >
        <div
          class="px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-col gap-2"
        >
          <div class="flex items-center justify-between gap-2 text-xs">
            <div class="flex items-center gap-1 flex-wrap min-w-0">
              <el-button
                size="small"
                link
                type="primary"
                @click="loadDirectory('')"
              >
                根目录
              </el-button>
              <template v-for="crumb in breadcrumbs" :key="crumb.path">
                <span class="text-gray-400">/</span>
                <el-button
                  size="small"
                  link
                  type="primary"
                  @click="loadDirectory(crumb.path)"
                >
                  {{ crumb.name }}
                </el-button>
              </template>
            </div>
            <div class="flex items-center gap-1 shrink-0">
              <el-button
                size="small"
                plain
                :disabled="!currentSubPath || loading"
                @click="goUpDirectory"
              >
                上一级
              </el-button>
              <el-button
                size="small"
                plain
                :loading="loading"
                @click="loadDirectory(currentSubPath)"
              >
                刷新
              </el-button>
            </div>
          </div>

          <div class="flex items-center gap-2">
            <el-input
              v-model="keyword"
              size="small"
              placeholder="筛选当前目录文件名..."
              clearable
              class="flex-1"
            />
            <el-radio-group v-model="filterMode" size="small">
              <el-radio-button value="all">全部</el-radio-button>
              <el-radio-button value="dirs">仅目录</el-radio-button>
              <el-radio-button value="sensitive">配置/证书</el-radio-button>
            </el-radio-group>
          </div>

          <div
            v-if="resolvedWorkDir"
            class="text-[11px] text-gray-400 font-mono truncate"
            :title="resolvedWorkDir"
          >
            目录：{{ resolvedWorkDir }}
          </div>
        </div>

        <el-alert
          v-if="errorMsg"
          type="error"
          :title="errorMsg"
          :closable="false"
          show-icon
          class="m-2"
        />

        <el-alert
          v-else-if="isTruncated"
          type="warning"
          :title="`当前目录条目超过 ${maxEntries} 项，仅显示前 ${maxEntries} 项；可点击子目录深入选择或使用右侧通配规则。`"
          :closable="false"
          class="m-2"
        />

        <div v-loading="loading" class="flex-1 overflow-auto">
          <div
            v-if="!loading && !errorMsg && !filteredEntries.length"
            class="text-center text-xs text-gray-400 py-12"
          >
            当前目录下暂无匹配条目
          </div>

          <div
            v-for="item in filteredEntries"
            :key="item.relativePath"
            class="flex items-center justify-between px-3 py-1.5 border-b border-gray-100 dark:border-gray-800 hover:bg-gray-50 dark:hover:bg-gray-800/60 text-xs"
          >
            <div class="flex items-center gap-2 min-w-0 flex-1">
              <el-checkbox
                :model-value="isExactSelected(item)"
                @change="val => toggleEntry(item, Boolean(val))"
              />
              <span
                v-if="item.isDirectory"
                class="cursor-pointer text-primary hover:underline font-medium truncate"
                :title="`点击进入目录：${item.relativePath}`"
                @click="loadDirectory(item.relativePath)"
              >
                📁 {{ item.name }}
              </span>
              <span
                v-else
                class="truncate text-gray-700 dark:text-gray-200"
                :title="item.relativePath"
              >
                📄 {{ item.name }}
              </span>
            </div>

            <div class="flex items-center gap-2 shrink-0 ml-2">
              <el-tag
                v-if="getCoveringPattern(item)"
                size="small"
                type="success"
                effect="light"
                :title="`命中规则：${getCoveringPattern(item)}`"
              >
                已保护
              </el-tag>
              <span class="text-gray-400 w-[64px] text-right">
                {{ item.isDirectory ? "目录" : formatSize(item.sizeBytes) }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- 右侧：已选规则与快捷规则 -->
      <div
        class="col-span-5 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
      >
        <div
          class="px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between"
        >
          <span class="text-xs font-medium">
            已选保留规则（{{ selectedPatterns.length }} 项）
          </span>
          <div class="flex gap-1">
            <el-button size="small" link type="primary" @click="handleResetDefault">
              恢复默认
            </el-button>
            <el-button size="small" link type="danger" @click="handleClearAll">
              清空
            </el-button>
          </div>
        </div>

        <!-- 快捷保护常用线上文件 -->
        <div class="p-2.5 border-b border-gray-200 dark:border-gray-700">
          <div class="text-[11px] text-gray-500 mb-1.5">
            快捷勾选常用线上独有文件 / 证书：
          </div>
          <div class="flex flex-wrap gap-1.5">
            <el-tag
              v-for="preset in QUICK_PRESETS"
              :key="preset.pattern"
              size="small"
              :type="isPresetSelected(preset.pattern) ? 'success' : 'info'"
              :effect="isPresetSelected(preset.pattern) ? 'dark' : 'plain'"
              class="cursor-pointer select-none"
              @click="togglePreset(preset.pattern)"
            >
              {{ isPresetSelected(preset.pattern) ? "✓ " : "+ " }}{{ preset.label }}
            </el-tag>
          </div>
        </div>

        <!-- 已选列表 -->
        <div class="flex-1 overflow-auto p-2.5">
          <div
            v-if="!selectedPatterns.length"
            class="text-center text-xs text-gray-400 py-8"
          >
            暂未选择任何保留规则，升级时将完全按新包替换目录内容
          </div>
          <div v-else class="flex flex-col gap-1.5">
            <div
              v-for="pattern in selectedPatterns"
              :key="pattern"
              class="flex items-center justify-between px-2 py-1 rounded bg-gray-50 dark:bg-gray-800 text-xs"
            >
              <span class="font-mono truncate" :title="pattern">
                {{ pattern }}
              </span>
              <el-button
                size="small"
                link
                type="danger"
                @click="removePattern(pattern)"
              >
                移除
              </el-button>
            </div>
          </div>
        </div>

        <!-- 可选手动补充通配符 -->
        <div
          class="p-2.5 border-t border-gray-200 dark:border-gray-700 flex gap-2"
        >
          <el-input
            v-model="customPattern"
            size="small"
            placeholder="可选：手动补充通配符（如 **/*.pfx）"
            @keyup.enter.prevent="handleAddCustomPattern"
          />
          <el-button size="small" type="primary" plain @click="handleAddCustomPattern">
            添加
          </el-button>
        </div>
      </div>
    </div>

    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">
        确认应用（{{ selectedPatterns.length }} 项规则）
      </el-button>
    </template>
  </el-dialog>
</template>
