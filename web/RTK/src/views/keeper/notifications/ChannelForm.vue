<script setup lang="ts">
import { ref, reactive, watch, computed } from "vue";
import type { FormInstance, FormRules } from "element-plus";
import {
  CHANNEL_TYPE_META,
  SUBSCRIBABLE_ALERT_EVENTS,
  type AlertEventType,
  type NotificationChannelItem,
  type NotificationChannelSavePayload,
  type NotificationChannelType
} from "@/api/keeper/notification";

interface HeaderPair {
  key: string;
  value: string;
}

const props = defineProps<{
  visible: boolean;
  editingChannel: NotificationChannelItem | null;
  submitting: boolean;
}>();

const emit = defineEmits<{
  (e: "update:visible", val: boolean): void;
  (e: "submit", payload: NotificationChannelSavePayload): void;
}>();

const formRef = ref<FormInstance>();

const isEditMode = computed(() => Boolean(props.editingChannel?.id));
const dialogTitle = computed(() =>
  isEditMode.value ? "编辑告警通知渠道" : "新增告警通知渠道"
);

const channelTypeOptions: {
  label: string;
  value: NotificationChannelType;
}[] = [
  { label: CHANNEL_TYPE_META.Smtp.label, value: "Smtp" },
  { label: CHANNEL_TYPE_META.Feishu.label, value: "Feishu" },
  { label: CHANNEL_TYPE_META.DingTalk.label, value: "DingTalk" },
  { label: CHANNEL_TYPE_META.WeCom.label, value: "WeCom" },
  { label: CHANNEL_TYPE_META.CustomWebhook.label, value: "CustomWebhook" }
];

const templatePlaceholders = [
  "{{serviceName}}",
  "{{displayName}}",
  "{{eventType}}",
  "{{title}}",
  "{{reason}}",
  "{{occurredAt}}",
  "{{recentErrorLogs}}",
  "{{content}}"
];

const defaultSubscribedEvents: AlertEventType[] = [
  "ServiceStoppedUnexpectedly",
  "RestartFailed",
  "UpgradeFailed",
  "RollbackTriggered",
  "ServiceRecovered"
];

const formState = reactive({
  name: "",
  channelType: "Feishu" as NotificationChannelType,
  isEnabled: true,
  cooldownMinutes: 15,
  subscribedEvents: [...defaultSubscribedEvents] as AlertEventType[],
  // SMTP
  smtpHost: "",
  smtpPort: 465,
  smtpSecurityMode: "SslOnConnect" as
    | "Auto"
    | "SslOnConnect"
    | "StartTls"
    | "None",
  smtpUsername: "",
  smtpPassword: "",
  smtpFromAddress: "",
  smtpFromName: "ServiceKeeper",
  smtpToAddresses: "",
  // IM Webhook
  imWebhookUrl: "",
  imSecret: "",
  imAtAll: false,
  // Custom Webhook
  customWebhookUrl: "",
  customHttpMethod: "POST" as "POST" | "PUT",
  customContentType: "application/json",
  customBodyTemplate: "",
  customHeaders: [] as HeaderPair[]
});

function hasControlChars(val: string): boolean {
  for (let i = 0; i < val.length; i++) {
    const code = val.charCodeAt(i);
    if (code <= 0x1f || code === 0x7f) {
      return true;
    }
  }
  return false;
}

function validateHttpUrl(
  _rule: unknown,
  value: string,
  callback: (err?: Error) => void
) {
  const trimmed = (value ?? "").trim();
  if (!trimmed) {
    callback(new Error("请输入 Webhook URL"));
    return;
  }
  if (hasControlChars(trimmed)) {
    callback(new Error("Webhook URL 不能包含控制字符"));
    return;
  }
  try {
    const parsed = new URL(trimmed);
    if (parsed.protocol !== "http:" && parsed.protocol !== "https:") {
      callback(new Error("仅允许 http:// 或 https:// 协议"));
      return;
    }
  } catch {
    callback(new Error("请输入合法的绝对 URL 地址"));
    return;
  }
  callback();
}

const formRules = computed<FormRules>(() => {
  const rules: FormRules = {
    name: [
      { required: true, message: "请输入渠道名称", trigger: "blur" },
      { max: 128, message: "渠道名称不能超过 128 个字符", trigger: "blur" }
    ],
    channelType: [
      { required: true, message: "请选择通知渠道类型", trigger: "change" }
    ],
    cooldownMinutes: [
      { required: true, message: "请填写冷却分钟数", trigger: "change" }
    ]
  };

  if (formState.channelType === "Smtp") {
    rules.smtpHost = [
      { required: true, message: "请输入 SMTP 服务器地址", trigger: "blur" }
    ];
    rules.smtpPort = [
      { required: true, message: "请输入 SMTP 端口", trigger: "change" }
    ];
    rules.smtpFromAddress = [
      { required: true, message: "请输入发件人邮箱", trigger: "blur" }
    ];
    rules.smtpToAddresses = [
      {
        required: true,
        message: "请输入收件人邮箱（多个用逗号或分号分隔）",
        trigger: "blur"
      }
    ];
  } else if (
    formState.channelType === "Feishu" ||
    formState.channelType === "DingTalk" ||
    formState.channelType === "WeCom"
  ) {
    rules.imWebhookUrl = [
      { required: true, validator: validateHttpUrl, trigger: "blur" }
    ];
  } else if (formState.channelType === "CustomWebhook") {
    rules.customWebhookUrl = [
      { required: true, validator: validateHttpUrl, trigger: "blur" }
    ];
    rules.customContentType = [
      { required: true, message: "请输入 Content-Type", trigger: "blur" }
    ];
  }

  return rules;
});

function resetConfigFields() {
  formState.smtpHost = "";
  formState.smtpPort = 465;
  formState.smtpSecurityMode = "SslOnConnect";
  formState.smtpUsername = "";
  formState.smtpPassword = "";
  formState.smtpFromAddress = "";
  formState.smtpFromName = "ServiceKeeper";
  formState.smtpToAddresses = "";

  formState.imWebhookUrl = "";
  formState.imSecret = "";
  formState.imAtAll = false;

  formState.customWebhookUrl = "";
  formState.customHttpMethod = "POST";
  formState.customContentType = "application/json";
  formState.customBodyTemplate = "";
  formState.customHeaders = [];
}

function populateFromChannel(channel: NotificationChannelItem | null) {
  resetConfigFields();

  if (!channel) {
    formState.name = "";
    formState.channelType = "Feishu";
    formState.isEnabled = true;
    formState.cooldownMinutes = 15;
    formState.subscribedEvents = [...defaultSubscribedEvents];
    return;
  }

  formState.name = channel.name;
  formState.channelType = channel.channelType;
  formState.isEnabled = channel.isEnabled;
  formState.cooldownMinutes = channel.cooldownMinutes;
  formState.subscribedEvents = [...(channel.subscribedEvents || [])];

  try {
    const parsed = JSON.parse(channel.configJson || "{}") as Record<
      string,
      any
    >;
    if (channel.channelType === "Smtp") {
      formState.smtpHost = parsed.host ?? "";
      formState.smtpPort = Number(parsed.port) || 465;
      formState.smtpSecurityMode = parsed.securityMode ?? "SslOnConnect";
      formState.smtpUsername = parsed.username ?? "";
      formState.smtpPassword = parsed.password ?? "";
      formState.smtpFromAddress = parsed.fromAddress ?? "";
      formState.smtpFromName = parsed.fromName ?? "";
      formState.smtpToAddresses = Array.isArray(parsed.toAddresses)
        ? parsed.toAddresses.join(", ")
        : (parsed.toAddresses ?? "");
    } else if (
      channel.channelType === "Feishu" ||
      channel.channelType === "DingTalk" ||
      channel.channelType === "WeCom"
    ) {
      formState.imWebhookUrl = parsed.webhookUrl ?? "";
      formState.imSecret = parsed.secret ?? "";
      formState.imAtAll = Boolean(parsed.atAll);
    } else if (channel.channelType === "CustomWebhook") {
      formState.customWebhookUrl = parsed.webhookUrl ?? "";
      formState.customHttpMethod =
        String(parsed.httpMethod ?? "POST").toUpperCase() === "PUT"
          ? "PUT"
          : "POST";
      formState.customContentType = parsed.contentType ?? "application/json";
      formState.customBodyTemplate = parsed.bodyTemplate ?? "";
      const rawHeaders = parsed.headers as Record<string, string> | undefined;
      formState.customHeaders = rawHeaders
        ? Object.entries(rawHeaders).map(([key, value]) => ({
            key,
            value: String(value ?? "")
          }))
        : [];
    }
  } catch {
    /* 配置解析失败保持默认值 */
  }
}

watch(
  () => [props.visible, props.editingChannel] as const,
  ([visible]) => {
    if (visible) {
      populateFromChannel(props.editingChannel);
      formRef.value?.clearValidate();
    }
  },
  { immediate: true }
);

function handleChannelTypeChange() {
  formRef.value?.clearValidate();
}

function addCustomHeader() {
  formState.customHeaders.push({ key: "", value: "" });
}

function removeCustomHeader(index: number) {
  formState.customHeaders.splice(index, 1);
}

function insertPlaceholder(token: string) {
  formState.customBodyTemplate = `${formState.customBodyTemplate}${token}`;
}

function selectAllEvents() {
  formState.subscribedEvents = SUBSCRIBABLE_ALERT_EVENTS.map(e => e.value);
}

function buildConfigJson(): string {
  if (formState.channelType === "Smtp") {
    return JSON.stringify({
      host: formState.smtpHost.trim(),
      port: formState.smtpPort,
      securityMode: formState.smtpSecurityMode,
      username: formState.smtpUsername.trim(),
      password: formState.smtpPassword,
      fromAddress: formState.smtpFromAddress.trim(),
      fromName: formState.smtpFromName.trim(),
      toAddresses: formState.smtpToAddresses.trim()
    });
  }

  if (
    formState.channelType === "Feishu" ||
    formState.channelType === "DingTalk" ||
    formState.channelType === "WeCom"
  ) {
    return JSON.stringify({
      webhookUrl: formState.imWebhookUrl.trim(),
      secret: formState.imSecret.trim(),
      atAll: formState.imAtAll
    });
  }

  const headersObj: Record<string, string> = {};
  for (const item of formState.customHeaders) {
    const k = item.key.trim();
    if (k) {
      headersObj[k] = item.value;
    }
  }

  return JSON.stringify({
    webhookUrl: formState.customWebhookUrl.trim(),
    httpMethod: formState.customHttpMethod,
    contentType: formState.customContentType.trim() || "application/json",
    headers: Object.keys(headersObj).length > 0 ? headersObj : undefined,
    bodyTemplate: formState.customBodyTemplate || undefined
  });
}

async function handleSubmit() {
  if (!formRef.value) return;
  try {
    await formRef.value.validate();
  } catch {
    return;
  }

  const payload: NotificationChannelSavePayload = {
    name: formState.name.trim(),
    channelType: formState.channelType,
    isEnabled: formState.isEnabled,
    cooldownMinutes: formState.cooldownMinutes,
    subscribedEvents: [...formState.subscribedEvents],
    configJson: buildConfigJson()
  };

  emit("submit", payload);
}

function handleClose() {
  emit("update:visible", false);
}
</script>

<template>
  <el-dialog
    :model-value="visible"
    :title="dialogTitle"
    width="720px"
    destroy-on-close
    @update:model-value="val => emit('update:visible', val)"
  >
    <el-form
      ref="formRef"
      :model="formState"
      :rules="formRules"
      label-width="120px"
      class="pr-2"
    >
      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item label="渠道名称" prop="name">
            <el-input
              v-model="formState.name"
              placeholder="如：运维值班飞书群"
              maxlength="128"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="渠道类型" prop="channelType">
            <el-select
              v-model="formState.channelType"
              class="w-full"
              @change="handleChannelTypeChange"
            >
              <el-option
                v-for="opt in channelTypeOptions"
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
          <el-form-item label="启用状态" prop="isEnabled">
            <el-switch
              v-model="formState.isEnabled"
              active-text="启用"
              inactive-text="停用"
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="防风暴冷却(分)" prop="cooldownMinutes">
            <el-input-number
              v-model="formState.cooldownMinutes"
              :min="0"
              :max="1440"
              :step="5"
              class="w-full"
            />
            <div class="text-[11px] text-gray-400 leading-tight mt-1">
              同一服务同类故障冷却期（0 表示不冷却，默认 15 分钟）
            </div>
          </el-form-item>
        </el-col>
      </el-row>

      <el-form-item label="订阅告警事件" prop="subscribedEvents">
        <div class="w-full">
          <el-checkbox-group v-model="formState.subscribedEvents">
            <el-checkbox
              v-for="evt in SUBSCRIBABLE_ALERT_EVENTS"
              :key="evt.value"
              :value="evt.value"
            >
              {{ evt.label }}
            </el-checkbox>
          </el-checkbox-group>
          <div class="mt-1">
            <el-button link type="primary" size="small" @click="selectAllEvents">
              全选 6 类事件
            </el-button>
          </div>
        </div>
      </el-form-item>

      <el-divider content-position="left">渠道连接参数</el-divider>

      <!-- SMTP 配置 -->
      <template v-if="formState.channelType === 'Smtp'">
        <el-row :gutter="16">
          <el-col :span="14">
            <el-form-item label="SMTP 主机" prop="smtpHost">
              <el-input
                v-model="formState.smtpHost"
                placeholder="如：smtp.exmail.qq.com"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item label="端口" prop="smtpPort" label-width="68px">
              <el-input-number
                v-model="formState.smtpPort"
                :min="1"
                :max="65535"
                class="w-full"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="加密方式" prop="smtpSecurityMode">
              <el-select v-model="formState.smtpSecurityMode" class="w-full">
                <el-option label="SSL/TLS 直连 (SslOnConnect)" value="SslOnConnect" />
                <el-option label="STARTTLS 升级 (StartTls)" value="StartTls" />
                <el-option label="自动协商 (Auto)" value="Auto" />
                <el-option label="不加密 (None)" value="None" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="发件人名称" prop="smtpFromName">
              <el-input
                v-model="formState.smtpFromName"
                placeholder="如：ServiceKeeper 告警"
                clearable
              />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="认证用户名" prop="smtpUsername">
              <el-input
                v-model="formState.smtpUsername"
                placeholder="SMTP 登录账号（可选）"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="密码 / 授权码" prop="smtpPassword">
              <el-input
                v-model="formState.smtpPassword"
                type="password"
                show-password
                placeholder="留空或保持 ****** 不修改原密钥"
              />
              <div
                v-if="isEditMode"
                class="text-[11px] text-amber-600 leading-tight mt-1"
              >
                留空或保持掩码（******）不修改原密钥
              </div>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item label="发件人邮箱" prop="smtpFromAddress">
          <el-input
            v-model="formState.smtpFromAddress"
            placeholder="alerts@example.com"
            clearable
          />
        </el-form-item>

        <el-form-item label="收件人邮箱" prop="smtpToAddresses">
          <el-input
            v-model="formState.smtpToAddresses"
            type="textarea"
            :rows="2"
            placeholder="多个收件人请用逗号(,)或分号(;)分隔，例如：ops@example.com, dev@example.com"
          />
        </el-form-item>
      </template>

      <!-- 飞书 / 钉钉 / 企业微信配置 -->
      <template
        v-else-if="
          formState.channelType === 'Feishu' ||
          formState.channelType === 'DingTalk' ||
          formState.channelType === 'WeCom'
        "
      >
        <el-form-item label="Webhook URL" prop="imWebhookUrl">
          <el-input
            v-model="formState.imWebhookUrl"
            placeholder="https://open.feishu.cn/open-apis/bot/v2/hook/..."
            clearable
          />
        </el-form-item>

        <el-form-item
          v-if="formState.channelType !== 'WeCom'"
          label="加签密钥 Secret"
          prop="imSecret"
        >
          <el-input
            v-model="formState.imSecret"
            type="password"
            show-password
            placeholder="可选；开启机器人签名校验时填写（留空或保持 ****** 不修改原密钥）"
          />
          <div
            v-if="isEditMode"
            class="text-[11px] text-amber-600 leading-tight mt-1"
          >
            留空或保持掩码（******）不修改原密钥
          </div>
        </el-form-item>

        <el-form-item label="@所有人" prop="imAtAll">
          <el-switch
            v-model="formState.imAtAll"
            active-text="开启 @all"
            inactive-text="关闭"
          />
        </el-form-item>
      </template>

      <!-- 通用自定义 Webhook 配置 -->
      <template v-else>
        <el-row :gutter="16">
          <el-col :span="17">
            <el-form-item label="Webhook URL" prop="customWebhookUrl">
              <el-input
                v-model="formState.customWebhookUrl"
                placeholder="https://hooks.example.com/alerts"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="7">
            <el-form-item label="方法" prop="customHttpMethod" label-width="56px">
              <el-select v-model="formState.customHttpMethod" class="w-full">
                <el-option label="POST" value="POST" />
                <el-option label="PUT" value="PUT" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item label="Content-Type" prop="customContentType">
          <el-input
            v-model="formState.customContentType"
            placeholder="application/json"
            clearable
          />
        </el-form-item>

        <el-form-item label="自定义请求头">
          <div class="w-full flex flex-col gap-2">
            <div
              v-for="(pair, idx) in formState.customHeaders"
              :key="idx"
              class="flex items-center gap-2"
            >
              <el-input
                v-model="pair.key"
                placeholder="Header 名称（如 Authorization）"
                class="w-[210px]"
              />
              <el-input
                v-model="pair.value"
                placeholder="Header 值（敏感头留空或保持 ****** 不修改原值）"
                class="flex-1"
              />
              <el-button
                type="danger"
                link
                @click="removeCustomHeader(idx)"
              >
                删除
              </el-button>
            </div>
            <div>
              <el-button size="small" plain @click="addCustomHeader">
                + 添加请求头
              </el-button>
              <span
                v-if="isEditMode"
                class="ml-2 text-[11px] text-amber-600"
              >
                含 Authorization/Token/Secret/Key/Password 的请求头留空或保持 ****** 不修改原密钥
              </span>
            </div>
          </div>
        </el-form-item>

        <el-form-item label="Body 模板">
          <div class="w-full">
            <el-input
              v-model="formState.customBodyTemplate"
              type="textarea"
              :rows="4"
              placeholder='留空将发送标准 JSON；支持模板如 {"service":"{{serviceName}}","title":"{{title}}","logs":"{{recentErrorLogs}}"}'
            />
            <div class="mt-1.5 flex flex-wrap items-center gap-1">
              <span class="text-[11px] text-gray-500">点击插入占位符：</span>
              <el-tag
                v-for="token in templatePlaceholders"
                :key="token"
                size="small"
                effect="plain"
                class="cursor-pointer font-mono"
                @click="insertPlaceholder(token)"
              >
                {{ token }}
              </el-tag>
            </div>
          </div>
        </el-form-item>
      </template>
    </el-form>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" :loading="submitting" @click="handleSubmit">
        保存渠道
      </el-button>
    </template>
  </el-dialog>
</template>
