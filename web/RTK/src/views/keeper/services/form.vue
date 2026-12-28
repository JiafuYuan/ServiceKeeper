<script setup lang="ts">
import { ref, computed } from "vue";
import type { FormInstance, FormRules } from "element-plus";
import {
  DEFAULT_PRESERVE_PATTERNS,
  type ManagedServiceFormModel
} from "@/api/keeper/service";

const props = defineProps<{
  formInline: ManagedServiceFormModel;
  disableServiceName?: boolean;
}>();

const ruleFormRef = ref<FormInstance>();
const formData = ref<ManagedServiceFormModel>(props.formInline);
const newPattern = ref("");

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

function createPathCharsValidator(fieldLabel: string, required: boolean) {
  return (_rule: unknown, value: string, callback: (error?: Error) => void) => {
    const raw = value ?? "";
    if (!raw.trim()) {
      if (required) {
        callback(new Error(`请输入${fieldLabel}`));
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
              "须以字母或数字开头，仅允许字母、数字、下划线(_)、点(.)、连字符(-)，长度 2~64 位，且不能包含连续点号(..)"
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
    { required: true, message: "请输入工作目录（AppDirectory）", trigger: "blur" },
    {
      validator: (_rule, value: string, callback) => {
        const raw = value ?? "";
        if (!raw.trim()) {
          callback(new Error("请输入工作目录（AppDirectory）"));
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
            new Error(
              "工作目录必须为 Windows 绝对路径（例如 D:\\Apps\\MyService 或 \\\\server\\share）"
            )
          );
          return;
        }
        callback();
      },
      trigger: "blur"
    }
  ],
  executablePath: [
    { required: true, message: "请输入主程序路径", trigger: "blur" },
    {
      validator: createPathCharsValidator("主程序路径", true),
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
  ]
};

const defaultStdoutHint = computed(() => {
  const dir = (formData.value.workDirectory || "<WorkDirectory>").replace(
    /[\\/]+$/,
    ""
  );
  return `${dir}\\logs\\stdout.log`;
});

const defaultStderrHint = computed(() => {
  const dir = (formData.value.workDirectory || "<WorkDirectory>").replace(
    /[\\/]+$/,
    ""
  );
  return `${dir}\\logs\\stderr.log`;
});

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
    label-width="115px"
  >
    <el-row :gutter="16">
      <el-col :span="12">
        <el-form-item label="服务名" prop="serviceName">
          <el-input
            v-model="formData.serviceName"
            placeholder="例如：MyApp.Worker"
            :disabled="disableServiceName"
            clearable
          />
          <div class="text-xs text-gray-400 mt-1 leading-4">
            格式：2~64 位，须以字母或数字开头，仅支持字母/数字/_ . -，不可含连续点号(..)（已安装服务不可改名）
          </div>
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="展示名称" prop="displayName">
          <el-input
            v-model="formData.displayName"
            placeholder="例如：订单处理后台服务"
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
            placeholder="简述该服务职责"
            clearable
          />
        </el-form-item>
      </el-col>
    </el-row>

    <el-divider content-position="left">进程与路径配置</el-divider>

    <el-form-item label="工作目录" prop="workDirectory">
      <el-input
        v-model="formData.workDirectory"
        placeholder="例如：D:\Services\OrderWorker"
        clearable
      />
      <div class="text-xs text-gray-400 mt-1 leading-4">
        请输入 Windows 绝对路径，例如 D:\Apps\MyService（支持盘符路径或 UNC 路径 \\server\share）
      </div>
    </el-form-item>

    <el-form-item label="主程序路径" prop="executablePath">
      <el-input
        v-model="formData.executablePath"
        placeholder="绝对路径或相对工作目录路径，例如：OrderWorker.exe 或 D:\Services\OrderWorker\OrderWorker.exe"
        clearable
      />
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
            :placeholder="`留空默认：${defaultStdoutHint}`"
            clearable
          />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="标准错误日志" prop="stderrLogPath">
          <el-input
            v-model="formData.stderrLogPath"
            :placeholder="`留空默认：${defaultStderrHint}`"
            clearable
          />
        </el-form-item>
      </el-col>
    </el-row>
    <div class="text-xs text-gray-400 mb-3 pl-[115px]">
      默认开启 NSSM 日志轮转（10MB），未填写时自动落盘到
      <code class="font-mono">&lt;WorkDirectory&gt;\logs\stdout.log</code> 与
      <code class="font-mono">stderr.log</code>。
    </div>

    <el-divider content-position="left">升级与监控策略</el-divider>

    <el-form-item label="升级保留白名单">
      <div class="w-full">
        <div class="flex flex-wrap gap-2 mb-2">
          <el-tag
            v-for="pattern in formData.preservePatterns"
            :key="pattern"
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
            placeholder="输入通配路径，例如：config/*.json，按回车添加"
            @keyup.enter.prevent="handleAddPattern"
          />
          <el-button size="small" type="primary" plain @click="handleAddPattern">
            添加
          </el-button>
          <el-button size="small" plain @click="handleResetPatterns">
            恢复默认
          </el-button>
        </div>
      </div>
    </el-form-item>

    <el-row :gutter="16">
      <el-col :span="12">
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
      <el-col :span="12">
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
    </el-row>

    <el-row :gutter="16">
      <el-col :span="12">
        <el-form-item label="失败自动回滚" prop="autoRollbackOnFail">
          <el-switch
            v-model="formData.autoRollbackOnFail"
            inline-prompt
            active-text="开启"
            inactive-text="关闭"
          />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="启用巡检监控" prop="monitorEnabled">
          <el-switch
            v-model="formData.monitorEnabled"
            inline-prompt
            active-text="开启"
            inactive-text="关闭"
          />
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>
