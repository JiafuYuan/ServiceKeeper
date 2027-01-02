<script setup lang="ts">
import { ref, computed } from "vue";
import type { FormInstance, FormRules } from "element-plus";
import { message } from "@/utils/message";
import PreservePickerDialog from "./PreservePickerDialog.vue";
import HostPathPickerDialog from "./HostPathPickerDialog.vue";
import {
  DEFAULT_PRESERVE_PATTERNS,
  detectStartupPrograms,
  type HealthCheckType,
  type ManagedServiceFormModel,
  type ServiceEnvVarItem,
  type ServiceExitAction,
  type ServiceStartMode,
  type StartupProgramCandidate
} from "@/api/keeper/service";

const props = defineProps<{
  formInline: ManagedServiceFormModel;
  disableServiceName?: boolean;
  serviceId?: string;
}>();

const ruleFormRef = ref<FormInstance>();
const formData = ref<ManagedServiceFormModel>(props.formInline);
const newPattern = ref("");
const preservePickerVisible = ref(false);
const hostPickerVisible = ref(false);
const hostPickerMode = ref<"directory" | "executable">("directory");
const isWebDirectory = computed(() => formData.value.deployMode === "WebDirectory");
const healthCheckType = computed<HealthCheckType>(
  () => formData.value.healthCheckType ?? "None"
);
const isHealthCheckEnabled = computed(() => healthCheckType.value !== "None");

if (!formData.value.healthCheckType) {
  formData.value.healthCheckType = "None";
}
if (formData.value.healthCheckTimeoutSeconds == null) {
  formData.value.healthCheckTimeoutSeconds = 5;
}
if (!formData.value.environmentVariables) {
  formData.value.environmentVariables = [];
}
if (!formData.value.startMode) {
  formData.value.startMode = "Auto";
}
if (formData.value.restartDelayMs == null) {
  formData.value.restartDelayMs = 5000;
}
if (formData.value.throttleSeconds == null) {
  formData.value.throttleSeconds = 15;
}
if (!formData.value.exitAction) {
  formData.value.exitAction = "Restart";
}

const detectingStartup = ref(false);
const detectedCandidates = ref<StartupProgramCandidate[]>([]);
const detectStatusHint = ref("");
const detectStatusType = ref<"info" | "success" | "warning">("info");

const SERVICE_NAME_REGEX = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/;
const ENV_KEY_REGEX = /^[A-Za-z_][A-Za-z0-9_.-]{0,127}$/;
const WINDOWS_DRIVE_ABS_PATH_REGEX = /^[A-Za-z]:[\\/]/;
const WINDOWS_UNC_PATH_REGEX = /^\\\\[^\\]+\\[^\\]+/;

const startModeOptions: { label: string; value: ServiceStartMode; desc: string }[] = [
  { label: "自动启动 (Auto)", value: "Auto", desc: "SERVICE_AUTO_START" },
  { label: "延迟自动启动 (DelayedAuto)", value: "DelayedAuto", desc: "SERVICE_DELAYED_AUTO_START" },
  { label: "手动启动 (Demand)", value: "Demand", desc: "SERVICE_DEMAND_START" },
  { label: "已禁用 (Disabled)", value: "Disabled", desc: "SERVICE_DISABLED" }
];

const exitActionOptions: { label: string; value: ServiceExitAction }[] = [
  { label: "自动重启 (Restart)", value: "Restart" },
  { label: "忽略退出 (Ignore)", value: "Ignore" },
  { label: "正常停止 (Exit)", value: "Exit" },
  { label: "强制终止 (Suicide)", value: "Suicide" }
];

const DOTNET_ENV_PRESETS: ServiceEnvVarItem[] = [
  { key: "ASPNETCORE_ENVIRONMENT", value: "Production" },
  { key: "ASPNETCORE_URLS", value: "http://*:5000" }
];

function hasControlChars(value: string): boolean {
  for (let i = 0; i < value.length; i++) {
    const code = value.charCodeAt(i);
    if (code <= 0x1f || code === 0x7f) {
      return true;
    }
  }
  return false;
}

function createPathCharsValidator(fieldLabel: string, required: boolean) {
  return (_rule: unknown, value: string, callback: (error?: Error) => void) => {
    const raw = value ?? "";
    if (!raw.trim()) {
      if (required) {
        callback(new Error(`请输入或选择${fieldLabel}`));
        return;
      }
      if (hasControlChars(raw)) {
        callback(new Error(`${fieldLabel}不能包含控制字符`));
        return;
      }
      callback();
      return;
    }
    if (hasControlChars(raw)) {
      callback(new Error(`${fieldLabel}不能包含控制字符`));
      return;
    }
    if (raw.includes('"')) {
      callback(new Error(`${fieldLabel}不能包含双引号(")`));
      return;
    }
    callback();
  };
}

const formRules: FormRules = {
  serviceName: [
    { required: true, message: "请输入 Windows 服务名", trigger: "blur" },
    {
      validator: (_rule, value: string, callback) => {
        const trimmed = (value ?? "").trim();
        if (!trimmed) {
          callback();
          return;
        }
        if (!SERVICE_NAME_REGEX.test(trimmed) || trimmed.includes("..")) {
          callback(
            new Error(
              "须以字母或数字开头，仅允许字母/数字/_ . -，长度 2~64 位，不可含连续点号(..)"
            )
          );
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ],
  displayName: [
    { required: true, message: "请输入服务展示名称", trigger: "blur" }
  ],
  workDirectory: [
    { required: true, message: "请选择或输入工作目录", trigger: "blur" },
    {
      validator: (_rule, value: string, callback) => {
        const raw = value ?? "";
        if (!raw.trim()) {
          callback(new Error("请选择或输入工作目录"));
          return;
        }
        if (hasControlChars(raw)) {
          callback(new Error("工作目录不能包含控制字符"));
          return;
        }
        const trimmed = raw.trim();
        if (trimmed.includes('"')) {
          callback(new Error('工作目录不能包含双引号(")'));
          return;
        }
        if (
          !WINDOWS_DRIVE_ABS_PATH_REGEX.test(trimmed) &&
          !WINDOWS_UNC_PATH_REGEX.test(trimmed)
        ) {
          callback(
            new Error("工作目录必须为 Windows 绝对路径（例如 D:\\Apps\\MyService）")
          );
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ],
  executablePath: [
    {
      validator: (_rule, value: string, callback) => {
        if (isWebDirectory.value) {
          callback();
          return;
        }
        createPathCharsValidator("主程序路径", true)(_rule, value, callback);
      },
      trigger: "blur"
    }
  ],
  stdoutLogPath: [
    {
      validator: createPathCharsValidator("标准输出日志路径", false),
      trigger: "blur"
    }
  ],
  stderrLogPath: [
    {
      validator: createPathCharsValidator("标准错误日志路径", false),
      trigger: "blur"
    }
  ],
  stopTimeoutSeconds: [
    { required: true, message: "请输入停服超时秒数", trigger: "blur" },
    {
      type: "number",
      min: 1,
      max: 600,
      message: "停服超时范围 1 ~ 600 秒",
      trigger: "blur"
    }
  ],
  healthCheckSeconds: [
    { required: true, message: "请输入健康观察秒数", trigger: "blur" },
    {
      type: "number",
      min: 1,
      max: 300,
      message: "健康观察时间范围 1 ~ 300 秒",
      trigger: "blur"
    }
  ],
  healthCheckUrl: [
    {
      validator: (_rule, value: string, callback) => {
        if (healthCheckType.value !== "Http") {
          callback();
          return;
        }
        const raw = value ?? "";
        if (!raw.trim()) {
          callback(new Error("HTTP 探活模式下必须填写探活 URL"));
          return;
        }
        if (hasControlChars(raw)) {
          callback(new Error("探活 URL 不能包含控制字符"));
          return;
        }
        const trimmed = raw.trim();
        if (/\s/.test(trimmed)) {
          callback(new Error("探活 URL 不能包含空白字符"));
          return;
        }
        if (trimmed.length > 500) {
          callback(new Error("探活 URL 长度不能超过 500 字符"));
          return;
        }
        try {
          const parsed = new URL(trimmed);
          if (parsed.protocol !== "http:" && parsed.protocol !== "https:") {
            callback(new Error("仅允许 http:// 或 https:// 协议"));
            return;
          }
        } catch {
          callback(new Error("请输入合法的绝对 URL（如 http://127.0.0.1:5000/health）"));
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ],
  healthCheckTcpHost: [
    {
      validator: (_rule, value: string, callback) => {
        if (healthCheckType.value !== "Tcp") {
          callback();
          return;
        }
        const raw = value ?? "";
        if (!raw.trim()) {
          callback();
          return;
        }
        if (hasControlChars(raw) || /\s/.test(raw.trim())) {
          callback(new Error("TCP 探活主机不能包含空白或控制字符"));
          return;
        }
        if (raw.trim().length > 128) {
          callback(new Error("TCP 探活主机长度不能超过 128 字符"));
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ],
  healthCheckTcpPort: [
    {
      validator: (_rule, value: number | null | undefined, callback) => {
        if (healthCheckType.value !== "Tcp") {
          callback();
          return;
        }
        if (value == null || !Number.isInteger(value) || value < 1 || value > 65535) {
          callback(new Error("TCP 探活端口必填，范围 1 ~ 65535"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  healthCheckTimeoutSeconds: [
    {
      validator: (_rule, value: number | undefined, callback) => {
        if (!isHealthCheckEnabled.value) {
          callback();
          return;
        }
        if (value == null || value < 1 || value > 30) {
          callback(new Error("单次探活超时范围 1 ~ 30 秒"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  healthCheckExpectedStatusCode: [
    {
      validator: (_rule, value: number | null | undefined, callback) => {
        if (healthCheckType.value !== "Http" || value == null) {
          callback();
          return;
        }
        if (!Number.isInteger(value) || value < 100 || value > 599) {
          callback(new Error("预期 HTTP 状态码范围 100 ~ 599（留空默认任意 2xx）"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  maxBackupsToKeep: [
    {
      validator: (_rule, value: number | null | undefined, callback) => {
        if (value == null) {
          callback();
          return;
        }
        if (!Number.isInteger(value) || value < 1 || value > 1000) {
          callback(new Error("保留备份上限范围 1 ~ 1000（留空继承全局配置）"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  restartDelayMs: [
    {
      validator: (_rule, value: number | undefined, callback) => {
        if (isWebDirectory.value) {
          callback();
          return;
        }
        if (value == null || value < 0 || value > 300000) {
          callback(new Error("重启退避延迟范围 0 ~ 300000 毫秒"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  throttleSeconds: [
    {
      validator: (_rule, value: number | undefined, callback) => {
        if (isWebDirectory.value) {
          callback();
          return;
        }
        if (value == null || value < 0 || value > 3600) {
          callback(new Error("异常节流秒数范围 0 ~ 3600 秒"));
          return;
        }
        callback();
      },
      trigger: ["blur", "change"]
    }
  ],
  environmentVariables: [
    {
      validator: (_rule, value: ServiceEnvVarItem[] | undefined, callback) => {
        if (isWebDirectory.value || !value || value.length === 0) {
          callback();
          return;
        }
        if (value.length > 100) {
          callback(new Error("单服务环境变量数量不能超过 100 条"));
          return;
        }
        const seen = new Set<string>();
        for (let i = 0; i < value.length; i++) {
          const item = value[i];
          const key = item.key ?? "";
          const val = item.value ?? "";
          if (!key || !ENV_KEY_REGEX.test(key)) {
            callback(
              new Error(
                `第 ${i + 1} 条环境变量名「${key || "(空)"}」格式不合法：须以字母或下划线开头，仅允许字母/数字/_ . -，不含等号或空格`
              )
            );
            return;
          }
          const lower = key.toLowerCase();
          if (seen.has(lower)) {
            callback(
              new Error(`环境变量名「${key}」重复（不区分大小写）`)
            );
            return;
          }
          seen.add(lower);
          if (val.length > 4096) {
            callback(new Error(`环境变量「${key}」的值长度不能超过 4096 字符`));
            return;
          }
          if (hasControlChars(val)) {
            callback(new Error(`环境变量「${key}」的值不能包含换行或控制字符`));
            return;
          }
        }
        callback();
      },
      trigger: "change"
    }
  ]
};

const defaultStdoutHint = computed(() => {
  const dir = (formData.value.workDirectory || "<工作目录>").replace(
    /[\\/]+$/,
    ""
  );
  return `${dir}\\logs\\stdout.log`;
});

const defaultStderrHint = computed(() => {
  const dir = (formData.value.workDirectory || "<工作目录>").replace(
    /[\\/]+$/,
    ""
  );
  return `${dir}\\logs\\stderr.log`;
});

const hostPickerInitialPath = computed(() => {
  if (hostPickerMode.value === "directory") {
    return formData.value.workDirectory?.trim() || "";
  }
  if (formData.value.workDirectory?.trim()) {
    return formData.value.workDirectory.trim();
  }
  const exe = formData.value.executablePath?.trim() || "";
  const lastSep = Math.max(exe.lastIndexOf("\\"), exe.lastIndexOf("/"));
  return lastSep > 0 ? exe.slice(0, lastSep) : "";
});

function openHostPicker(mode: "directory" | "executable") {
  hostPickerMode.value = mode;
  hostPickerVisible.value = true;
}

function handleHostPathSelected(selectedPath: string) {
  if (hostPickerMode.value === "directory") {
    formData.value.workDirectory = selectedPath;
    detectedCandidates.value = [];
    detectStatusHint.value = "";
    ruleFormRef.value?.clearValidate("workDirectory");
  } else {
    formData.value.executablePath = selectedPath;
    ruleFormRef.value?.clearValidate("executablePath");
    // 若尚未填写工作目录，自动回填所选程序所在目录
    if (!formData.value.workDirectory?.trim()) {
      const lastSep = Math.max(
        selectedPath.lastIndexOf("\\"),
        selectedPath.lastIndexOf("/")
      );
      if (lastSep > 0) {
        const parentDir = selectedPath.slice(0, lastSep);
        formData.value.workDirectory = /^[A-Za-z]:$/.test(parentDir)
          ? `${parentDir}\\`
          : parentDir;
        ruleFormRef.value?.clearValidate("workDirectory");
      }
    }
  }
}

function startupKindLabel(kind: string): {
  label: string;
  type: "success" | "primary" | "info";
} {
  if (kind === "DotNetAppHost") {
    return { label: ".NET AppHost", type: "success" };
  }
  if (kind === "DotNetDll") {
    return { label: ".NET DLL", type: "primary" };
  }
  return { label: "Native EXE", type: "info" };
}

function applyStartupCandidate(candidate: StartupProgramCandidate) {
  formData.value.executablePath = candidate.executablePath;
  formData.value.arguments = candidate.arguments || "";
  ruleFormRef.value?.clearValidate("executablePath");
  message(`已填入启动程序：${candidate.executablePath}${candidate.arguments ? ` ${candidate.arguments}` : ""}`, {
    type: "success"
  });
}

async function handleDetectStartup() {
  const dir = formData.value.workDirectory?.trim();
  if (!dir) {
    message("请先选择或填写「工作目录」后再自动识别启动程序", {
      type: "warning"
    });
    return;
  }

  detectingStartup.value = true;
  detectStatusHint.value = "";
  try {
    const res = await detectStartupPrograms(dir);
    const data = res.data;
    if (!data.directoryExists) {
      detectedCandidates.value = [];
      detectStatusType.value = "warning";
      detectStatusHint.value = `目录不存在：${data.workDirectory}`;
      return;
    }

    detectedCandidates.value = data.candidates || [];
    if (detectedCandidates.value.length === 0) {
      detectStatusType.value = "warning";
      detectStatusHint.value = `已扫描 ${data.scannedFileCount} 个文件，未识别到常见可执行程序，请手动填写或选择主程序。`;
      return;
    }

    detectStatusType.value = "success";
    const truncTip = data.isTruncated ? "（已达 2000 文件扫描上限，仅展示前序候选）" : "";
    detectStatusHint.value = `已扫描 ${data.scannedFileCount} 个文件，识别到 ${detectedCandidates.value.length} 个候选启动程序${truncTip}，点击下方条目即可一键填充。`;
  } catch (err: any) {
    detectedCandidates.value = [];
    detectStatusType.value = "warning";
    detectStatusHint.value =
      err?.response?.data?.error?.message ||
      err?.response?.data?.message ||
      err?.message ||
      "扫描工作目录失败";
  } finally {
    detectingStartup.value = false;
  }
}

function handleAddPattern() {
  const value = newPattern.value.trim();
  if (!value) return;
  if (!formData.value.preservePatterns.includes(value)) {
    formData.value.preservePatterns.push(value);
  }
  newPattern.value = "";
}

function handleRemovePattern(pattern: string) {
  formData.value.preservePatterns = formData.value.preservePatterns.filter(
    item => item !== pattern
  );
}

function handleResetPatterns() {
  formData.value.preservePatterns = [...DEFAULT_PRESERVE_PATTERNS];
}

function handleOpenPreservePicker() {
  if (!props.serviceId && !formData.value.workDirectory?.trim()) {
    message("请先选择或填写「工作目录」，再从程序目录中选择不替换的文件或文件夹", {
      type: "warning"
    });
    return;
  }
  preservePickerVisible.value = true;
}

function handlePreservePickerConfirm(patterns: string[]) {
  formData.value.preservePatterns = patterns;
}

function handleHealthCheckTypeChange(nextType: HealthCheckType) {
  if (nextType === "Tcp" && !formData.value.healthCheckTcpHost?.trim()) {
    formData.value.healthCheckTcpHost = "127.0.0.1";
  }
  if (nextType !== "None" && !formData.value.healthCheckTimeoutSeconds) {
    formData.value.healthCheckTimeoutSeconds = 5;
  }
  ruleFormRef.value?.clearValidate([
    "healthCheckUrl",
    "healthCheckTcpHost",
    "healthCheckTcpPort",
    "healthCheckTimeoutSeconds",
    "healthCheckExpectedStatusCode"
  ]);
}

function handleAddEnvVar() {
  if (!formData.value.environmentVariables) {
    formData.value.environmentVariables = [];
  }
  if (formData.value.environmentVariables.length >= 100) {
    message("单服务环境变量上限为 100 条", { type: "warning" });
    return;
  }
  formData.value.environmentVariables.push({ key: "", value: "" });
}

function handleRemoveEnvVar(index: number) {
  formData.value.environmentVariables?.splice(index, 1);
  ruleFormRef.value?.validateField("environmentVariables").catch(() => {});
}

function handleAddEnvPreset(preset: ServiceEnvVarItem) {
  if (!formData.value.environmentVariables) {
    formData.value.environmentVariables = [];
  }
  const exists = formData.value.environmentVariables.some(
    item => item.key.trim().toLowerCase() === preset.key.toLowerCase()
  );
  if (exists) {
    message(`环境变量「${preset.key}」已存在`, { type: "warning" });
    return;
  }
  if (formData.value.environmentVariables.length >= 100) {
    message("单服务环境变量上限为 100 条", { type: "warning" });
    return;
  }
  formData.value.environmentVariables.push({
    key: preset.key,
    value: preset.value
  });
  ruleFormRef.value?.validateField("environmentVariables").catch(() => {});
}

function getRef() {
  return ruleFormRef.value;
}

defineExpose({ getRef });
</script>

<template>
  <el-form
    ref="ruleFormRef"
    :model="formData"
    :rules="formRules"
    label-width="108px"
    class="keeper-service-form"
  >
    <!-- 区块 1：基础信息 -->
    <div class="form-section">
      <div class="section-header">
        <span class="section-title">基础信息</span>
        <span class="section-sub">选择托管模式与基础标识</span>
      </div>

      <el-form-item label="托管模式" prop="deployMode">
        <el-radio-group
          v-model="formData.deployMode"
          :disabled="disableServiceName"
        >
          <el-radio-button value="WindowsService">
            Windows 服务 (NSSM)
          </el-radio-button>
          <el-radio-button value="WebDirectory">
            Web / 目录发布 (仅替换文件)
          </el-radio-button>
        </el-radio-group>
        <span class="text-xs text-gray-400 ml-3">
          {{ isWebDirectory ? "适用于前端静态站点 / IIS / Nginx 目录，发布时仅备份并替换文件，无需启停服务" : "基于 NSSM 托管后台程序，支持安装、启停、监控与完整升级" }}
        </span>
      </el-form-item>

      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item prop="serviceName">
            <template #label>
              <span class="inline-flex items-center gap-1">
                <span>服务名</span>
                <el-tooltip
                  content="2~64 位，须以字母或数字开头，仅允许字母/数字/_ . -，不可含连续点号(..)；已安装服务不可改名"
                  placement="top"
                >
                  <span class="help-dot">?</span>
                </el-tooltip>
              </span>
            </template>
            <el-input
              v-model="formData.serviceName"
              placeholder="例如：SatelliteIoT"
              :disabled="disableServiceName"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="展示名称" prop="displayName">
            <el-input
              v-model="formData.displayName"
              placeholder="例如：卫星物联网平台服务"
              clearable
            />
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item label="当前版本" prop="currentVersion">
            <el-input
              v-model="formData.currentVersion"
              placeholder="例如：v1.0.0（可选）"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="服务描述" prop="description">
            <el-input
              v-model="formData.description"
              placeholder="简述该服务职责（可选）"
              clearable
            />
          </el-form-item>
        </el-col>
      </el-row>
    </div>

    <!-- 区块 2：进程与路径配置 -->
    <div class="form-section">
      <div class="section-header">
        <span class="section-title">
          {{ isWebDirectory ? "发布目录配置" : "进程与路径配置" }}
        </span>
        <span class="section-sub">
          {{ isWebDirectory ? "选择需要发布替换文件的目标目录" : "支持直接浏览服务器目录并选择可执行程序" }}
        </span>
      </div>

      <el-form-item
        :label="isWebDirectory ? '目标发布目录' : '工作目录'"
        prop="workDirectory"
      >
        <div class="w-full flex flex-col gap-2">
          <div class="flex gap-2">
            <el-input
              v-model="formData.workDirectory"
              :placeholder="isWebDirectory ? '例如：D:\\WebSites\\MyPortal' : '例如：D:\\Publish\\SatelliteIoT'"
              clearable
              class="flex-1"
            >
              <template #append>
                <el-button @click="openHostPicker('directory')">
                  选择目录
                </el-button>
              </template>
            </el-input>
            <el-button
              v-if="!isWebDirectory"
              type="primary"
              plain
              :loading="detectingStartup"
              @click="handleDetectStartup"
            >
              自动识别启动程序
            </el-button>
          </div>

          <div
            v-if="!isWebDirectory && (detectStatusHint || detectedCandidates.length > 0)"
            class="rounded border border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/60 p-2.5 text-xs flex flex-col gap-2"
          >
            <div
              class="flex items-center justify-between gap-2"
              :class="
                detectStatusType === 'success'
                  ? 'text-green-600 dark:text-green-400'
                  : 'text-amber-600 dark:text-amber-400'
              "
            >
              <span>{{ detectStatusHint }}</span>
              <el-button
                link
                size="small"
                type="info"
                @click="
                  detectedCandidates = [];
                  detectStatusHint = '';
                "
              >
                收起
              </el-button>
            </div>
            <div
              v-if="detectedCandidates.length > 0"
              class="flex flex-col gap-1.5 max-h-[168px] overflow-auto"
            >
              <div
                v-for="cand in detectedCandidates"
                :key="`${cand.kind}:${cand.relativePath}`"
                class="flex items-center justify-between gap-2 px-2.5 py-1.5 rounded border border-gray-200 dark:border-gray-700 hover:border-blue-400 hover:bg-blue-50/50 dark:hover:bg-blue-900/20 cursor-pointer transition-colors"
                @click="applyStartupCandidate(cand)"
              >
                <div class="min-w-0 flex-1">
                  <div class="flex flex-wrap items-center gap-1.5">
                    <el-tag
                      v-if="cand.isRecommended"
                      size="small"
                      type="success"
                      effect="dark"
                    >
                      推荐
                    </el-tag>
                    <el-tag
                      size="small"
                      :type="startupKindLabel(cand.kind).type"
                      effect="plain"
                    >
                      {{ startupKindLabel(cand.kind).label }}
                    </el-tag>
                    <code class="font-mono font-medium truncate">
                      {{ cand.executablePath }}
                    </code>
                    <code
                      v-if="cand.arguments"
                      class="font-mono text-blue-600 dark:text-blue-400 truncate"
                    >
                      {{ cand.arguments }}
                    </code>
                  </div>
                  <div class="text-[11px] text-gray-400 mt-0.5 truncate">
                    {{ cand.reason }}
                  </div>
                </div>
                <el-button link type="primary" size="small">填入</el-button>
              </div>
            </div>
          </div>
        </div>
      </el-form-item>

      <template v-if="!isWebDirectory">
        <el-form-item label="主程序路径" prop="executablePath">
          <el-input
            v-model="formData.executablePath"
            placeholder="绝对路径或相对工作目录路径，例如：D:\Publish\SatelliteIoT\App.exe"
            clearable
          >
            <template #append>
              <el-button @click="openHostPicker('executable')">
                选择程序
              </el-button>
            </template>
          </el-input>
        </el-form-item>

        <el-form-item label="启动参数" prop="arguments">
          <el-input
            v-model="formData.arguments"
            placeholder="可选，例如：--urls http://0.0.0.0:5000"
            clearable
          />
        </el-form-item>

        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="标准输出日志" prop="stdoutLogPath">
              <el-input
                v-model="formData.stdoutLogPath"
                :placeholder="`默认：${defaultStdoutHint}`"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="标准错误日志" prop="stderrLogPath">
              <el-input
                v-model="formData.stderrLogPath"
                :placeholder="`默认：${defaultStderrHint}`"
                clearable
              />
            </el-form-item>
          </el-col>
        </el-row>
        <div class="text-xs text-gray-400 pl-[108px] -mt-2">
          留空时自动落盘到 <code class="font-mono">&lt;工作目录&gt;\logs\stdout.log</code> 与 <code class="font-mono">stderr.log</code>（默认开启 10MB 轮转）。
        </div>
      </template>
    </div>

    <!-- 区块 3：升级保护与运行策略 -->
    <div class="form-section mb-0">
      <div class="section-header">
        <span class="section-title">升级保护与运行策略</span>
        <span class="section-sub">保护线上独有文件（如 .pfx 证书、配置与数据目录）不被替换或删除</span>
      </div>

      <el-form-item label="升级保留白名单">
        <div class="w-full">
          <div class="flex flex-wrap items-center gap-2 mb-2">
            <el-button
              size="small"
              type="primary"
              @click="handleOpenPreservePicker"
            >
              从程序目录选择
            </el-button>
            <el-button size="small" plain @click="handleResetPatterns">
              恢复默认
            </el-button>
          </div>

          <div
            class="flex flex-wrap gap-1.5 mb-2 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40 min-h-[36px] items-center"
          >
            <el-tag
              v-for="pattern in formData.preservePatterns"
              :key="pattern"
              size="small"
              closable
              @close="handleRemovePattern(pattern)"
            >
              {{ pattern }}
            </el-tag>
            <span
              v-if="!formData.preservePatterns.length"
              class="text-xs text-gray-400"
            >
              暂无保留规则
            </span>
          </div>

          <div class="flex gap-2">
            <el-input
              v-model="newPattern"
              size="small"
              placeholder="可选：手动补充通配规则，例如 **/*.pfx、config/*.json，按回车添加"
              @keyup.enter.prevent="handleAddPattern"
            />
            <el-button size="small" plain @click="handleAddPattern">
              添加
            </el-button>
          </div>
        </div>
      </el-form-item>

      <el-row :gutter="16">
        <el-col v-if="!isWebDirectory" :span="12">
          <el-form-item label="停服超时(秒)" prop="stopTimeoutSeconds">
            <el-input-number
              v-model="formData.stopTimeoutSeconds"
              :min="1"
              :max="600"
              controls-position="right"
              class="!w-full"
            />
          </el-form-item>
        </el-col>
        <el-col v-if="!isWebDirectory || isHealthCheckEnabled" :span="12">
          <el-form-item label="健康观察(秒)" prop="healthCheckSeconds">
            <el-input-number
              v-model="formData.healthCheckSeconds"
              :min="1"
              :max="300"
              controls-position="right"
              class="!w-full"
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item prop="maxBackupsToKeep">
            <template #label>
              <span class="inline-flex items-center gap-1">
                <span>保留备份上限</span>
                <el-tooltip
                  content="单服务日期备份最大保留份数（1~1000），留空时继承全局 Retention.MaxBackupsPerService 配置"
                  placement="top"
                >
                  <span class="help-dot">?</span>
                </el-tooltip>
              </span>
            </template>
            <el-input-number
              v-model="formData.maxBackupsToKeep"
              :min="1"
              :max="1000"
              :value-on-clear="null"
              placeholder="留空继承全局"
              controls-position="right"
              class="!w-full"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item label="失败自动回滚" prop="autoRollbackOnFail" class="!mb-0">
            <el-switch
              v-model="formData.autoRollbackOnFail"
              inline-prompt
              active-text="开启"
              inactive-text="关闭"
            />
          </el-form-item>
        </el-col>
        <el-col v-if="!isWebDirectory || isHealthCheckEnabled" :span="12">
          <el-form-item label="启用巡检监控" prop="monitorEnabled" class="!mb-0">
            <el-switch
              v-model="formData.monitorEnabled"
              inline-prompt
              active-text="开启"
              inactive-text="关闭"
            />
          </el-form-item>
        </el-col>
      </el-row>
    </div>

    <!-- 区块 4：应用级健康检查 -->
    <div class="form-section" :class="{ 'mb-0': isWebDirectory }">
      <div class="section-header">
        <span class="section-title">应用级健康检查</span>
        <span class="section-sub">
          升级观察期与运行监控将额外探测 HTTP 接口或 TCP 端口，未通过将触发自动回滚
        </span>
      </div>

      <el-form-item label="探活方式" prop="healthCheckType">
        <el-radio-group
          v-model="formData.healthCheckType"
          @change="val => handleHealthCheckTypeChange(val as HealthCheckType)"
        >
          <el-radio-button value="None">关闭</el-radio-button>
          <el-radio-button value="Http">HTTP 探活</el-radio-button>
          <el-radio-button value="Tcp">TCP 探活</el-radio-button>
        </el-radio-group>
      </el-form-item>

      <template v-if="healthCheckType === 'Http'">
        <el-form-item label="探活 URL" prop="healthCheckUrl">
          <el-input
            v-model="formData.healthCheckUrl"
            placeholder="例如：http://127.0.0.1:5000/health（仅支持 http:// 或 https://）"
            clearable
          />
        </el-form-item>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="单次超时(秒)" prop="healthCheckTimeoutSeconds" class="!mb-0">
              <el-input-number
                v-model="formData.healthCheckTimeoutSeconds"
                :min="1"
                :max="30"
                controls-position="right"
                class="!w-full"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="预期状态码" prop="healthCheckExpectedStatusCode" class="!mb-0">
              <el-input-number
                v-model="formData.healthCheckExpectedStatusCode"
                :min="100"
                :max="599"
                :value-on-clear="null"
                placeholder="留空默认任意 2xx"
                controls-position="right"
                class="!w-full"
              />
            </el-form-item>
          </el-col>
        </el-row>
      </template>

      <template v-else-if="healthCheckType === 'Tcp'">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="探活主机" prop="healthCheckTcpHost">
              <el-input
                v-model="formData.healthCheckTcpHost"
                placeholder="默认 127.0.0.1"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="探活端口" prop="healthCheckTcpPort">
              <el-input-number
                v-model="formData.healthCheckTcpPort"
                :min="1"
                :max="65535"
                :value-on-clear="null"
                placeholder="1 ~ 65535"
                controls-position="right"
                class="!w-full"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="单次超时(秒)" prop="healthCheckTimeoutSeconds" class="!mb-0">
              <el-input-number
                v-model="formData.healthCheckTimeoutSeconds"
                :min="1"
                :max="30"
                controls-position="right"
                class="!w-full"
              />
            </el-form-item>
          </el-col>
        </el-row>
      </template>
    </div>

    <!-- 区块 5：NSSM 高级运行参数（仅 Windows 服务模式显示） -->
    <div v-if="!isWebDirectory" class="form-section mb-0">
      <div class="section-header">
        <span class="section-title">NSSM 高级运行参数</span>
        <span class="section-sub">
          安装时自动写入 NSSM；已安装服务修改后请在列表执行「同步 NSSM 配置」并重启生效
        </span>
      </div>

      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item label="启动类型" prop="startMode">
            <el-select v-model="formData.startMode" class="!w-full">
              <el-option
                v-for="opt in startModeOptions"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="崩溃退出动作" prop="exitAction">
            <el-select v-model="formData.exitAction" class="!w-full">
              <el-option
                v-for="opt in exitActionOptions"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item prop="restartDelayMs">
            <template #label>
              <span class="inline-flex items-center gap-1">
                <span>重启延迟(ms)</span>
                <el-tooltip
                  content="对应 NSSM AppRestartDelay，进程崩溃退出后等待多少毫秒再自动拉起（0~300000）"
                  placement="top"
                >
                  <span class="help-dot">?</span>
                </el-tooltip>
              </span>
            </template>
            <el-input-number
              v-model="formData.restartDelayMs"
              :min="0"
              :max="300000"
              :step="1000"
              controls-position="right"
              class="!w-full"
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item prop="throttleSeconds">
            <template #label>
              <span class="inline-flex items-center gap-1">
                <span>异常节流(秒)</span>
                <el-tooltip
                  content="对应 NSSM AppThrottle（后端自动换算毫秒），进程持续运行不满此时长即崩溃将触发指数退避（0~3600）"
                  placement="top"
                >
                  <span class="help-dot">?</span>
                </el-tooltip>
              </span>
            </template>
            <el-input-number
              v-model="formData.throttleSeconds"
              :min="0"
              :max="3600"
              controls-position="right"
              class="!w-full"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <el-form-item label="环境变量" prop="environmentVariables" class="!mb-0">
        <div class="w-full">
          <div class="flex flex-wrap items-center gap-2 mb-2">
            <el-button size="small" type="primary" plain @click="handleAddEnvVar">
              + 添加环境变量
            </el-button>
            <el-button
              v-for="preset in DOTNET_ENV_PRESETS"
              :key="preset.key"
              size="small"
              plain
              @click="handleAddEnvPreset(preset)"
            >
              + {{ preset.key }}={{ preset.value }}
            </el-button>
          </div>

          <div
            v-if="!formData.environmentVariables?.length"
            class="text-xs text-gray-400 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40"
          >
            暂未配置进程专属环境变量（对应 NSSM AppEnvironmentExtra，上限 100 条）
          </div>

          <div v-else class="flex flex-col gap-2">
            <div
              v-for="(item, idx) in formData.environmentVariables"
              :key="idx"
              class="flex items-center gap-2"
            >
              <el-input
                v-model="item.key"
                size="small"
                placeholder="变量名（如 ASPNETCORE_ENVIRONMENT）"
                class="!w-[240px]"
                @input="ruleFormRef?.validateField('environmentVariables').catch(() => {})"
              />
              <span class="text-gray-400 font-mono">=</span>
              <el-input
                v-model="item.value"
                size="small"
                placeholder="变量值（不含换行/控制字符）"
                class="flex-1"
                @input="ruleFormRef?.validateField('environmentVariables').catch(() => {})"
              />
              <el-button
                link
                type="danger"
                size="small"
                @click="handleRemoveEnvVar(idx)"
              >
                删除
              </el-button>
            </div>
          </div>
        </div>
      </el-form-item>
    </div>

    <HostPathPickerDialog
      v-model:visible="hostPickerVisible"
      :mode="hostPickerMode"
      :initial-path="hostPickerInitialPath"
      @select="handleHostPathSelected"
    />

    <PreservePickerDialog
      v-model:visible="preservePickerVisible"
      :service-id="props.serviceId"
      :work-directory="formData.workDirectory"
      :model-value="formData.preservePatterns"
      @confirm="handlePreservePickerConfirm"
    />
  </el-form>
</template>

<style scoped lang="scss">
.keeper-service-form {
  .form-section {
    padding: 14px 16px 12px;
    margin-bottom: 14px;
    background-color: var(--el-fill-color-lighter);
    border: 1px solid var(--el-border-color-lighter);
    border-radius: 8px;
  }

  .section-header {
    display: flex;
    align-items: baseline;
    justify-content: space-between;
    gap: 8px;
    padding-bottom: 10px;
    margin-bottom: 14px;
    border-bottom: 1px solid var(--el-border-color-extra-light);
  }

  .section-title {
    font-size: 13px;
    font-weight: 600;
    color: var(--el-text-color-primary);
  }

  .section-sub {
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }

  .help-dot {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 15px;
    height: 15px;
    font-size: 11px;
    color: var(--el-text-color-secondary);
    cursor: help;
    border: 1px solid var(--el-border-color);
    border-radius: 50%;
  }

  :deep(.el-form-item) {
    margin-bottom: 16px;
  }

  :deep(.el-input-group__append) {
    padding: 0 12px;
    background-color: var(--el-fill-color-light);

    .el-button {
      margin: 0;
      font-weight: 500;
      color: var(--el-color-primary);
    }
  }
}
</style>
