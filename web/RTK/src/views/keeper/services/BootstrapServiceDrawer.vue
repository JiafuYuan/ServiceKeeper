<script setup lang="ts">
import { ref, reactive, computed, watch } from "vue";
import type { FormInstance, FormRules, UploadRequestOptions } from "element-plus";
import { message } from "@/utils/message";
import HostPathPickerDialog from "./HostPathPickerDialog.vue";
import {
  DEFAULT_PRESERVE_PATTERNS,
  uploadBootstrapPackage,
  createServiceFromPackage,
  type BootstrapUploadedPackage,
  type CreateServiceFromPackagePayload,
  type ManagedServiceItem,
  type StartupProgramCandidate
} from "@/api/keeper/service";

const props = defineProps<{
  visible: boolean;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "created", service: ManagedServiceItem): void;
}>();

const drawerVisible = computed({
  get: () => props.visible,
  set: val => emit("update:visible", val)
});

const formRef = ref<FormInstance>();
const uploading = ref(false);
const uploadProgress = ref(0);
const uploadError = ref("");
const uploadedPkg = ref<BootstrapUploadedPackage | null>(null);

const submitting = ref(false);
const submitError = ref("");
const newPattern = ref("");
const hostPickerVisible = ref(false);
const selectedCandidateKey = ref("");

const formData = reactive<CreateServiceFromPackagePayload>({
  packageToken: "",
  stripTopLevelDirectory: false,
  serviceName: "",
  deployMode: "WindowsService",
  displayName: "",
  description: "",
  workDirectory: "",
  executablePath: "",
  arguments: "",
  stdoutLogPath: "",
  stderrLogPath: "",
  preservePatterns: [...DEFAULT_PRESERVE_PATTERNS],
  stopTimeoutSeconds: 30,
  healthCheckSeconds: 15,
  autoRollbackOnFail: true,
  monitorEnabled: true,
  currentVersion: ""
});

const isWebDirectory = computed(() => formData.deployMode === "WebDirectory");

const activeCandidates = computed<StartupProgramCandidate[]>(() => {
  if (!uploadedPkg.value) return [];
  return formData.stripTopLevelDirectory
    ? uploadedPkg.value.candidatesWhenStripped || []
    : uploadedPkg.value.candidates || [];
});

const SERVICE_NAME_REGEX = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/;
const WINDOWS_DRIVE_ABS_PATH_REGEX = /^[A-Za-z]:[\\/]/;
const WINDOWS_UNC_PATH_REGEX = /^\\\\[^\\]+\\[^\\]+/;

function hasControlChars(value: string): boolean {
  for (let i = 0; i < value.length; i++) {
    const code = value.charCodeAt(i);
    if (code <= 0x1f || code === 0x7f) {
      return true;
    }
  }
  return false;
}

const formRules: FormRules = {
  serviceName: [
    { required: true, message: "请输入服务名", trigger: "blur" },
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
    { required: true, message: "请输入目标工作目录", trigger: "blur" },
    {
      validator: (_rule, value: string, callback) => {
        const raw = value ?? "";
        if (!raw.trim()) {
          callback(new Error("请输入目标工作目录"));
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
            new Error("工作目录必须为 Windows 绝对路径（例如 D:\\Services\\MyApp）")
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
        const raw = value ?? "";
        if (!raw.trim()) {
          callback(new Error("请选择候选启动程序或手动输入主程序路径"));
          return;
        }
        if (hasControlChars(raw)) {
          callback(new Error("主程序路径不能包含控制字符"));
          return;
        }
        if (raw.includes('"')) {
          callback(new Error('主程序路径不能包含双引号(")'));
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ]
};

function formatSize(bytes?: number | null): string {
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

function candidateKey(c: StartupProgramCandidate): string {
  return `${c.kind}:${c.relativePath}`;
}

function selectCandidate(c: StartupProgramCandidate) {
  selectedCandidateKey.value = candidateKey(c);
  formData.executablePath = c.executablePath;
  formData.arguments = c.arguments || "";
  formRef.value?.clearValidate("executablePath");
}

function applyRecommendedCandidate(list: StartupProgramCandidate[]) {
  if (!list.length) {
    selectedCandidateKey.value = "";
    return;
  }
  const recommended = list.find(c => c.isRecommended) || list[0];
  selectCandidate(recommended);
}

function resetState() {
  uploading.value = false;
  uploadProgress.value = 0;
  uploadError.value = "";
  uploadedPkg.value = null;
  submitting.value = false;
  submitError.value = "";
  newPattern.value = "";
  selectedCandidateKey.value = "";

  formData.packageToken = "";
  formData.stripTopLevelDirectory = false;
  formData.serviceName = "";
  formData.deployMode = "WindowsService";
  formData.displayName = "";
  formData.description = "";
  formData.workDirectory = "";
  formData.executablePath = "";
  formData.arguments = "";
  formData.stdoutLogPath = "";
  formData.stderrLogPath = "";
  formData.preservePatterns = [...DEFAULT_PRESERVE_PATTERNS];
  formData.stopTimeoutSeconds = 30;
  formData.healthCheckSeconds = 15;
  formData.autoRollbackOnFail = true;
  formData.monitorEnabled = true;
  formData.currentVersion = "";
  formRef.value?.clearValidate();
}

async function handleUploadRequest(options: UploadRequestOptions) {
  const rawFile = options.file as File;
  if (!rawFile.name.toLowerCase().endsWith(".zip")) {
    uploadError.value = "仅支持上传 .zip 格式的压缩包文件。";
    return;
  }

  uploading.value = true;
  uploadProgress.value = 0;
  uploadError.value = "";
  submitError.value = "";
  uploadedPkg.value = null;

  try {
    const res = await uploadBootstrapPackage(rawFile, percent => {
      uploadProgress.value = percent;
    });
    const pkg = res.data;
    uploadedPkg.value = pkg;
    uploadProgress.value = 100;
    formData.packageToken = pkg.packageToken;
    formData.stripTopLevelDirectory = pkg.suggestedStripTopLevel;

    const initialCandidates = pkg.suggestedStripTopLevel
      ? pkg.candidatesWhenStripped
      : pkg.candidates;
    if (!isWebDirectory.value) {
      applyRecommendedCandidate(initialCandidates || []);
    }

    // 若尚未填写服务名，基于压缩包名给出合法默认建议
    if (!formData.serviceName.trim()) {
      const base = pkg.fileName
        .replace(/\.zip$/i, "")
        .replace(/[^A-Za-z0-9_.-]+/g, "-")
        .replace(/^[^A-Za-z0-9]+/, "")
        .replace(/\.{2,}/g, ".")
        .slice(0, 48);
      if (base.length >= 2 && SERVICE_NAME_REGEX.test(base)) {
        formData.serviceName = base;
        if (!formData.displayName.trim()) {
          formData.displayName = base;
        }
      }
    }

    message("压缩包上传与安全预检通过", { type: "success" });
  } catch (err: any) {
    uploadError.value = extractErrorMessage(err, "压缩包上传或安全预检失败");
    uploadedPkg.value = null;
    formData.packageToken = "";
  } finally {
    uploading.value = false;
  }
}

watch(
  () => formData.stripTopLevelDirectory,
  () => {
    if (!uploadedPkg.value || isWebDirectory.value) return;
    applyRecommendedCandidate(activeCandidates.value);
  }
);

function handleHostPathSelected(selectedPath: string) {
  formData.workDirectory = selectedPath;
  formRef.value?.clearValidate("workDirectory");
}

function handleAddPattern() {
  const val = newPattern.value.trim();
  if (!val) return;
  if (!formData.preservePatterns.includes(val)) {
    formData.preservePatterns.push(val);
  }
  newPattern.value = "";
}

function handleRemovePattern(pattern: string) {
  formData.preservePatterns = formData.preservePatterns.filter(p => p !== pattern);
}

function handleResetPatterns() {
  formData.preservePatterns = [...DEFAULT_PRESERVE_PATTERNS];
}

async function handleSubmit() {
  if (!uploadedPkg.value || !formData.packageToken) {
    message("请先上传 .zip 程序压缩包并完成预检", { type: "warning" });
    return;
  }

  const valid = await formRef.value
    ?.validate()
    .then(() => true)
    .catch(() => false);
  if (!valid) return;

  submitting.value = true;
  submitError.value = "";
  try {
    const payload: CreateServiceFromPackagePayload = {
      ...formData,
      serviceName: formData.serviceName.trim(),
      displayName: formData.displayName.trim(),
      workDirectory: formData.workDirectory.trim(),
      executablePath: isWebDirectory.value ? "" : formData.executablePath.trim(),
      arguments: isWebDirectory.value ? "" : (formData.arguments || "").trim(),
      description: (formData.description || "").trim() || undefined,
      currentVersion: (formData.currentVersion || "").trim() || undefined,
      stdoutLogPath: (formData.stdoutLogPath || "").trim() || undefined,
      stderrLogPath: (formData.stderrLogPath || "").trim() || undefined,
      preservePatterns: [...formData.preservePatterns]
    };
    const res = await createServiceFromPackage(payload);
    const successText = isWebDirectory.value
      ? `已解压部署 Web 站点目录并完成建档「${res.data.displayName}」（Web / 目录发布模式，无需安装 Windows 服务）`
      : `已解压部署并创建托管服务「${res.data.displayName}」（尚未注册 Windows 服务，可在列表点击安装）`;
    message(successText, { type: "success" });
    emit("created", res.data);
    drawerVisible.value = false;
  } catch (err: any) {
    submitError.value = extractErrorMessage(err, "压缩包解压建服失败");
  } finally {
    submitting.value = false;
  }
}

watch(
  () => props.visible,
  visible => {
    if (visible) {
      resetState();
    }
  }
);
</script>

<template>
  <el-drawer
    v-model="drawerVisible"
    title="上传压缩包一键建服"
    size="780px"
    destroy-on-close
  >
    <div class="flex flex-col gap-4">
      <!-- 第一步：上传与预检 -->
      <div class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3">
        <div class="text-sm font-medium">1. 上传程序压缩包 (.zip)</div>

        <el-upload
          drag
          action=""
          accept=".zip"
          :show-file-list="false"
          :disabled="uploading || submitting"
          :http-request="handleUploadRequest"
        >
          <div class="py-2">
            <div class="text-sm text-gray-600 dark:text-gray-300">
              将程序 <strong>.zip</strong> 压缩包拖拽到此处，或
              <span class="text-blue-500">点击选择文件</span>
            </div>
            <div class="text-xs text-gray-400 mt-1">
              服务端自动执行安全预检并分析 .NET AppHost / .NET DLL / EXE 启动候选（仅解压与建档，不会自动安装 Windows 服务）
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
          <div class="flex flex-wrap items-center gap-1">
            <span class="text-gray-500">顶层条目：</span>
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

          <div class="flex items-center justify-between pt-1 border-t border-green-200/60 dark:border-green-800/60">
            <div class="flex items-center gap-2">
              <span class="text-gray-600 dark:text-gray-300">剥离单一顶层目录：</span>
              <el-switch
                v-model="formData.stripTopLevelDirectory"
                :disabled="submitting || !uploadedPkg.suggestedStripTopLevel"
              />
            </div>
            <span class="text-[11px] text-gray-500">
              {{
                uploadedPkg.suggestedStripTopLevel
                  ? `检测到唯一顶层目录「${uploadedPkg.topLevelEntries[0]}」，已默认建议开启`
                  : "包内无单一顶层包裹目录，无需剥离"
              }}
            </span>
          </div>
        </div>
      </div>

      <!-- 第二步：候选启动程序与建服配置 -->
      <div class="border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3">
        <div class="text-sm font-medium">2. 配置服务信息与启动程序</div>

        <el-form
          ref="formRef"
          :model="formData"
          :rules="formRules"
          label-width="115px"
          size="small"
        >
          <el-form-item label="托管模式" prop="deployMode">
            <el-radio-group v-model="formData.deployMode" :disabled="submitting">
              <el-radio-button value="WindowsService">
                Windows 服务 (NSSM)
              </el-radio-button>
              <el-radio-button value="WebDirectory">
                Web / 目录发布
              </el-radio-button>
            </el-radio-group>
          </el-form-item>

          <!-- 候选启动程序列表（Windows 服务模式） -->
          <el-form-item
            v-if="!isWebDirectory && uploadedPkg"
            label="自动识别候选"
          >
            <div class="w-full flex flex-col gap-1.5">
              <div
                v-if="activeCandidates.length === 0"
                class="text-xs text-amber-600 dark:text-amber-400"
              >
                未在压缩包中识别到常见启动程序，请在下方手动填写主程序路径。
              </div>
              <div
                v-for="cand in activeCandidates"
                :key="candidateKey(cand)"
                class="flex items-center justify-between gap-2 px-2.5 py-1.5 rounded border cursor-pointer text-xs transition-colors"
                :class="
                  selectedCandidateKey === candidateKey(cand)
                    ? 'border-blue-500 bg-blue-50/70 dark:bg-blue-900/30'
                    : 'border-gray-200 dark:border-gray-700 hover:border-blue-300'
                "
                @click="selectCandidate(cand)"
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
                    <code class="font-mono font-medium">{{ cand.executablePath }}</code>
                    <code
                      v-if="cand.arguments"
                      class="font-mono text-blue-600 dark:text-blue-400"
                    >
                      {{ cand.arguments }}
                    </code>
                  </div>
                  <div class="text-[11px] text-gray-400 mt-0.5 truncate">
                    {{ cand.reason }}
                  </div>
                </div>
                <el-tag
                  v-if="selectedCandidateKey === candidateKey(cand)"
                  size="small"
                  type="primary"
                >
                  已选用
                </el-tag>
              </div>
            </div>
          </el-form-item>

          <el-row :gutter="12">
            <el-col :span="12">
              <el-form-item label="服务名" prop="serviceName">
                <el-input
                  v-model="formData.serviceName"
                  placeholder="例如：OrderApi"
                  :disabled="submitting"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="展示名称" prop="displayName">
                <el-input
                  v-model="formData.displayName"
                  placeholder="例如：订单接口服务"
                  :disabled="submitting"
                  clearable
                />
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item
            :label="isWebDirectory ? '目标发布目录' : '目标工作目录'"
            prop="workDirectory"
          >
            <el-input
              v-model="formData.workDirectory"
              placeholder="必须为新建目录或空目录（例如 D:\Services\OrderApi）"
              :disabled="submitting"
              clearable
            >
              <template #append>
                <el-button
                  :disabled="submitting"
                  @click="hostPickerVisible = true"
                >
                  浏览目录
                </el-button>
              </template>
            </el-input>
            <div class="text-[11px] text-gray-400 mt-0.5">
              安全限制：若目录已存在则必须为空目录，防止误覆盖宿主机已有程序。
            </div>
          </el-form-item>

          <template v-if="!isWebDirectory">
            <el-form-item label="主程序路径" prop="executablePath">
              <el-input
                v-model="formData.executablePath"
                placeholder="相对工作目录或绝对路径，如 OrderApi.exe 或 dotnet.exe"
                :disabled="submitting"
                clearable
              />
            </el-form-item>

            <el-form-item label="启动参数" prop="arguments">
              <el-input
                v-model="formData.arguments"
                placeholder="可选，例如 OrderApi.dll 或 --urls http://0.0.0.0:5000"
                :disabled="submitting"
                clearable
              />
            </el-form-item>
          </template>

          <el-row :gutter="12">
            <el-col :span="12">
              <el-form-item label="初始版本号" prop="currentVersion">
                <el-input
                  v-model="formData.currentVersion"
                  placeholder="例如 v1.0.0（可选）"
                  :disabled="submitting"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="服务描述" prop="description">
                <el-input
                  v-model="formData.description"
                  placeholder="可选"
                  :disabled="submitting"
                  clearable
                />
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item label="升级保留白名单">
            <div class="w-full flex flex-col gap-1.5">
              <div
                class="flex flex-wrap gap-1.5 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 min-h-[34px] items-center"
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
                  placeholder="补充规则如 **/*.pfx，回车添加"
                  :disabled="submitting"
                  @keyup.enter.prevent="handleAddPattern"
                />
                <el-button plain :disabled="submitting" @click="handleAddPattern">
                  添加
                </el-button>
                <el-button plain :disabled="submitting" @click="handleResetPatterns">
                  默认
                </el-button>
              </div>
            </div>
          </el-form-item>

          <el-row v-if="!isWebDirectory" :gutter="12">
            <el-col :span="12">
              <el-form-item label="停服超时(秒)">
                <el-input-number
                  v-model="formData.stopTimeoutSeconds"
                  :min="1"
                  :max="600"
                  :disabled="submitting"
                  class="!w-full"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="健康观察(秒)">
                <el-input-number
                  v-model="formData.healthCheckSeconds"
                  :min="1"
                  :max="300"
                  :disabled="submitting"
                  class="!w-full"
                />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="12">
            <el-col :span="12">
              <el-form-item label="失败自动回滚">
                <el-switch
                  v-model="formData.autoRollbackOnFail"
                  :disabled="submitting"
                />
              </el-form-item>
            </el-col>
            <el-col v-if="!isWebDirectory" :span="12">
              <el-form-item label="启用巡检监控">
                <el-switch
                  v-model="formData.monitorEnabled"
                  :disabled="submitting"
                />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>

        <el-alert
          v-if="submitError"
          type="error"
          show-icon
          :title="submitError"
          @close="submitError = ''"
        />

        <div class="flex justify-end gap-2 pt-2 border-t border-gray-200 dark:border-gray-700">
          <el-button :disabled="submitting" @click="drawerVisible = false">
            取消
          </el-button>
          <el-button
            type="primary"
            :loading="submitting"
            :disabled="!uploadedPkg || uploading"
            @click="handleSubmit"
          >
            一键解压并建服
          </el-button>
        </div>
      </div>
    </div>

    <HostPathPickerDialog
      v-model:visible="hostPickerVisible"
      mode="directory"
      :initial-path="formData.workDirectory"
      @select="handleHostPathSelected"
    />
  </el-drawer>
</template>
