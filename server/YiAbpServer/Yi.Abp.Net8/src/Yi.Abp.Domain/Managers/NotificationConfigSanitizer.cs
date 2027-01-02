using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using MimeKit;
using Volo.Abp;
using Yi.Abp.Domain.Shared.Enums;

namespace Yi.Abp.Domain.Managers
{
    /// <summary>
    /// 通知渠道配置脱敏、密钥保留合并与安全校验器
    /// </summary>
    public static class NotificationConfigSanitizer
    {
        public const string SecretMask = "******";

        private static readonly string[] SensitiveHeaderKeywords =
        [
            "authorization",
            "token",
            "secret",
            "key",
            "password"
        ];

        private static readonly HashSet<string> ValidSecurityModes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Auto",
            "SslOnConnect",
            "StartTls",
            "None"
        };

        private static readonly Regex ValidHeaderNameRegex = new(
            "^[!#$%&'*+\\-.^_`|~0-9A-Za-z]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex UrlBasicAuthRegex = new(
            @"://[^/\s?#]+@",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex SensitiveQueryRegex = new(
            @"([?&](?:sign|access_token|token|key|secret|api_key|apikey|app_secret|client_secret|password|auth)=)[^&\s""']+",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly JsonSerializerOptions ReadJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly JsonSerializerOptions WriteJsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static bool IsSensitiveHeaderName(string? headerName)
        {
            if (string.IsNullOrWhiteSpace(headerName))
            {
                return false;
            }

            foreach (var keyword in SensitiveHeaderKeywords)
            {
                if (headerName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsSecretPlaceholderOrEmpty(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                   string.Equals(value.Trim(), SecretMask, StringComparison.Ordinal);
        }

        /// <summary>
        /// 返回给前端展示前对配置 JSON 中的敏感凭据统一替换为 "******"
        /// </summary>
        public static string SanitizeConfigJson(NotificationChannelTypeEnum channelType, string? configJson)
        {
            if (string.IsNullOrWhiteSpace(configJson))
            {
                return "{}";
            }

            try
            {
                switch (channelType)
                {
                    case NotificationChannelTypeEnum.Smtp:
                    {
                        var cfg = JsonSerializer.Deserialize<SmtpChannelConfig>(configJson, ReadJsonOptions)
                                  ?? new SmtpChannelConfig();
                        if (!string.IsNullOrEmpty(cfg.Password))
                        {
                            cfg.Password = SecretMask;
                        }

                        return JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    }

                    case NotificationChannelTypeEnum.Feishu:
                    case NotificationChannelTypeEnum.DingTalk:
                    case NotificationChannelTypeEnum.WeCom:
                    {
                        var cfg = JsonSerializer.Deserialize<ImWebhookChannelConfig>(configJson, ReadJsonOptions)
                                  ?? new ImWebhookChannelConfig();
                        if (!string.IsNullOrEmpty(cfg.Secret))
                        {
                            cfg.Secret = SecretMask;
                        }

                        return JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    }

                    case NotificationChannelTypeEnum.CustomWebhook:
                    {
                        var cfg = JsonSerializer.Deserialize<CustomWebhookChannelConfig>(configJson, ReadJsonOptions)
                                  ?? new CustomWebhookChannelConfig();
                        if (cfg.Headers != null && cfg.Headers.Count > 0)
                        {
                            var sanitizedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                            foreach (var kv in cfg.Headers)
                            {
                                var val = kv.Value ?? string.Empty;
                                if (IsSensitiveHeaderName(kv.Key) && !string.IsNullOrEmpty(val))
                                {
                                    sanitizedHeaders[kv.Key] = SecretMask;
                                }
                                else
                                {
                                    sanitizedHeaders[kv.Key] = val;
                                }
                            }

                            cfg.Headers = sanitizedHeaders;
                        }

                        return JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    }

                    default:
                        return "{}";
                }
            }
            catch
            {
                // 配置 JSON 损坏时不回传原始明文，防止凭据意外泄露
                return "{}";
            }
        }

        /// <summary>
        /// 创建或编辑通知渠道时，合并保留原有密钥、执行严格参数校验并可选加密敏感字段，返回规范化配置 JSON
        /// </summary>
        public static string MergeAndValidateConfigJson(
            NotificationChannelTypeEnum channelType,
            string? incomingConfigJson,
            NotificationChannelTypeEnum? existingChannelType = null,
            string? existingConfigJson = null,
            INotificationSecretProtector? secretProtector = null)
        {
            if (string.IsNullOrWhiteSpace(incomingConfigJson))
            {
                throw new UserFriendlyException("渠道配置 ConfigJson 不能为空。");
            }

            var canPreserveExisting = existingChannelType.HasValue &&
                                      existingChannelType.Value == channelType &&
                                      !string.IsNullOrWhiteSpace(existingConfigJson);

            switch (channelType)
            {
                case NotificationChannelTypeEnum.Smtp:
                {
                    var incoming = DeserializeRequired<SmtpChannelConfig>(incomingConfigJson, "SMTP");
                    string? preservedProtectedPassword = null;

                    if (canPreserveExisting && IsSecretPlaceholderOrEmpty(incoming.Password))
                    {
                        var existing = TryDeserialize<SmtpChannelConfig>(existingConfigJson);
                        if (existing != null && !string.IsNullOrEmpty(existing.Password))
                        {
                            if (secretProtector != null)
                            {
                                var plainExisting = secretProtector.Unprotect(existing.Password);
                                incoming.Password = plainExisting;
                                preservedProtectedPassword = secretProtector.IsProtected(existing.Password)
                                    ? existing.Password
                                    : null;
                            }
                            else
                            {
                                incoming.Password = existing.Password;
                            }
                        }
                        else
                        {
                            incoming.Password = null;
                        }
                    }
                    else if (string.Equals(incoming.Password?.Trim(), SecretMask, StringComparison.Ordinal))
                    {
                        incoming.Password = null;
                    }

                    var normalized = ValidateAndNormalizeSmtpConfig(incoming);
                    if (secretProtector != null && !string.IsNullOrEmpty(normalized.Password))
                    {
                        normalized.Password = preservedProtectedPassword ?? secretProtector.Protect(normalized.Password);
                    }

                    return JsonSerializer.Serialize(normalized, WriteJsonOptions);
                }

                case NotificationChannelTypeEnum.Feishu:
                case NotificationChannelTypeEnum.DingTalk:
                case NotificationChannelTypeEnum.WeCom:
                {
                    var incoming = DeserializeRequired<ImWebhookChannelConfig>(incomingConfigJson, channelType.ToString());
                    string? preservedProtectedSecret = null;

                    if (canPreserveExisting && IsSecretPlaceholderOrEmpty(incoming.Secret))
                    {
                        var existing = TryDeserialize<ImWebhookChannelConfig>(existingConfigJson);
                        if (existing != null && !string.IsNullOrEmpty(existing.Secret))
                        {
                            if (secretProtector != null)
                            {
                                var plainExisting = secretProtector.Unprotect(existing.Secret);
                                incoming.Secret = plainExisting;
                                preservedProtectedSecret = secretProtector.IsProtected(existing.Secret)
                                    ? existing.Secret
                                    : null;
                            }
                            else
                            {
                                incoming.Secret = existing.Secret;
                            }
                        }
                        else
                        {
                            incoming.Secret = null;
                        }
                    }
                    else if (string.Equals(incoming.Secret?.Trim(), SecretMask, StringComparison.Ordinal))
                    {
                        incoming.Secret = null;
                    }

                    var normalized = ValidateAndNormalizeImWebhookConfig(incoming);
                    if (secretProtector != null && !string.IsNullOrEmpty(normalized.Secret))
                    {
                        normalized.Secret = preservedProtectedSecret ?? secretProtector.Protect(normalized.Secret);
                    }

                    return JsonSerializer.Serialize(normalized, WriteJsonOptions);
                }

                case NotificationChannelTypeEnum.CustomWebhook:
                {
                    var incoming = DeserializeRequired<CustomWebhookChannelConfig>(incomingConfigJson, "CustomWebhook");
                    Dictionary<string, string>? preservedProtectedHeaders = null;

                    if (incoming.Headers != null && incoming.Headers.Count > 0)
                    {
                        Dictionary<string, string>? existingLookup = null;
                        if (canPreserveExisting)
                        {
                            var existing = TryDeserialize<CustomWebhookChannelConfig>(existingConfigJson);
                            if (existing?.Headers != null && existing.Headers.Count > 0)
                            {
                                existingLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                                foreach (var kv in existing.Headers)
                                {
                                    if (!string.IsNullOrWhiteSpace(kv.Key))
                                    {
                                        existingLookup[kv.Key.Trim()] = kv.Value;
                                    }
                                }
                            }
                        }

                        var mergedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                        preservedProtectedHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var kv in incoming.Headers)
                        {
                            var key = kv.Key;
                            var val = kv.Value;
                            if (IsSensitiveHeaderName(key))
                            {
                                if (canPreserveExisting &&
                                    IsSecretPlaceholderOrEmpty(val) &&
                                    existingLookup != null &&
                                    existingLookup.TryGetValue(key.Trim(), out var existingVal))
                                {
                                    if (secretProtector != null && !string.IsNullOrEmpty(existingVal))
                                    {
                                        var plainExisting = secretProtector.Unprotect(existingVal);
                                        mergedHeaders[key] = plainExisting;
                                        if (secretProtector.IsProtected(existingVal))
                                        {
                                            preservedProtectedHeaders[key.Trim()] = existingVal;
                                        }
                                    }
                                    else
                                    {
                                        mergedHeaders[key] = existingVal;
                                    }

                                    continue;
                                }

                                if (string.Equals(val?.Trim(), SecretMask, StringComparison.Ordinal))
                                {
                                    // 新建、切换渠道类型或新增未知敏感 Header 时，绝不将字面量 "******" 落库
                                    continue;
                                }
                            }

                            mergedHeaders[key] = val ?? string.Empty;
                        }

                        incoming.Headers = mergedHeaders;
                    }

                    var normalized = ValidateAndNormalizeCustomWebhookConfig(incoming);
                    if (secretProtector != null && normalized.Headers != null && normalized.Headers.Count > 0)
                    {
                        var protectedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                        foreach (var kv in normalized.Headers)
                        {
                            if (IsSensitiveHeaderName(kv.Key) && !string.IsNullOrEmpty(kv.Value))
                            {
                                protectedHeaders[kv.Key] =
                                    preservedProtectedHeaders != null &&
                                    preservedProtectedHeaders.TryGetValue(kv.Key, out var preservedVal)
                                        ? preservedVal
                                        : secretProtector.Protect(kv.Value);
                            }
                            else
                            {
                                protectedHeaders[kv.Key] = kv.Value;
                            }
                        }

                        normalized.Headers = protectedHeaders;
                    }

                    return JsonSerializer.Serialize(normalized, WriteJsonOptions);
                }

                default:
                    throw new UserFriendlyException($"不支持的通知渠道类型：{channelType}。");
            }
        }

        /// <summary>
        /// 尝试将配置 JSON 中未带 enc:v1: 前缀的明文敏感字段就地加密（供启动兼容迁移幂等调用）。
        /// 非空配置 JSON 反序列化失败时抛出 <see cref="JsonException"/>，由调用方按单行隔离记录警告并跳过。
        /// </summary>
        public static bool TryEncryptPlaintextSecrets(
            NotificationChannelTypeEnum channelType,
            string? configJson,
            INotificationSecretProtector secretProtector,
            out string encryptedConfigJson)
        {
            ArgumentNullException.ThrowIfNull(secretProtector);

            encryptedConfigJson = configJson ?? "{}";
            if (string.IsNullOrWhiteSpace(configJson))
            {
                return false;
            }

            switch (channelType)
            {
                case NotificationChannelTypeEnum.Smtp:
                {
                    var cfg = DeserializeStrict<SmtpChannelConfig>(configJson);
                    if (string.IsNullOrEmpty(cfg.Password) ||
                        secretProtector.IsProtected(cfg.Password))
                    {
                        return false;
                    }

                    cfg.Password = secretProtector.Protect(cfg.Password);
                    encryptedConfigJson = JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    return true;
                }

                case NotificationChannelTypeEnum.Feishu:
                case NotificationChannelTypeEnum.DingTalk:
                case NotificationChannelTypeEnum.WeCom:
                {
                    var cfg = DeserializeStrict<ImWebhookChannelConfig>(configJson);
                    if (string.IsNullOrEmpty(cfg.Secret) ||
                        secretProtector.IsProtected(cfg.Secret))
                    {
                        return false;
                    }

                    cfg.Secret = secretProtector.Protect(cfg.Secret);
                    encryptedConfigJson = JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    return true;
                }

                case NotificationChannelTypeEnum.CustomWebhook:
                {
                    var cfg = DeserializeStrict<CustomWebhookChannelConfig>(configJson);
                    if (cfg.Headers == null || cfg.Headers.Count == 0)
                    {
                        return false;
                    }

                    var changed = false;
                    var updatedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                    foreach (var kv in cfg.Headers)
                    {
                        var val = kv.Value ?? string.Empty;
                        if (IsSensitiveHeaderName(kv.Key) &&
                            !string.IsNullOrEmpty(val) &&
                            !secretProtector.IsProtected(val))
                        {
                            updatedHeaders[kv.Key] = secretProtector.Protect(val);
                            changed = true;
                        }
                        else
                        {
                            updatedHeaders[kv.Key] = val;
                        }
                    }

                    if (!changed)
                    {
                        return false;
                    }

                    cfg.Headers = updatedHeaders;
                    encryptedConfigJson = JsonSerializer.Serialize(cfg, WriteJsonOptions);
                    return true;
                }

                default:
                    return false;
            }
        }

        public static SmtpChannelConfig ParseAndValidateSmtpConfig(string? configJson)
        {
            var cfg = DeserializeRequired<SmtpChannelConfig>(configJson, "SMTP");
            return ValidateAndNormalizeSmtpConfig(cfg);
        }

        public static ImWebhookChannelConfig ParseAndValidateImWebhookConfig(string? configJson)
        {
            var cfg = DeserializeRequired<ImWebhookChannelConfig>(configJson, "Webhook");
            return ValidateAndNormalizeImWebhookConfig(cfg);
        }

        public static CustomWebhookChannelConfig ParseAndValidateCustomWebhookConfig(string? configJson)
        {
            var cfg = DeserializeRequired<CustomWebhookChannelConfig>(configJson, "CustomWebhook");
            return ValidateAndNormalizeCustomWebhookConfig(cfg);
        }

        public static Uri ValidateWebhookUrl(string? rawUrl, string fieldName = "WebhookUrl")
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                throw new UserFriendlyException($"{fieldName} 不能为空。");
            }

            if (ContainsControlChars(rawUrl))
            {
                throw new UserFriendlyException($"{fieldName} 不能包含回车、换行或控制字符。");
            }

            var trimmed = rawUrl.Trim();
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
            {
                throw new UserFriendlyException($"{fieldName} 必须为合法的绝对 URL 地址。");
            }

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException($"{fieldName} 仅允许 http:// 或 https:// 协议。");
            }

            if (string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new UserFriendlyException($"{fieldName} 缺少有效的主机名。");
            }

            return uri;
        }

        public static List<MailboxAddress> ParseAndValidateRecipients(string? rawRecipients)
        {
            if (string.IsNullOrWhiteSpace(rawRecipients))
            {
                throw new UserFriendlyException("收件人邮箱 ToAddresses 不能为空。");
            }

            var parts = rawRecipients
                .Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();

            if (parts.Count == 0)
            {
                throw new UserFriendlyException("请至少填写一个有效的收件人邮箱。");
            }

            var result = new List<MailboxAddress>(parts.Count);
            foreach (var part in parts)
            {
                var mailbox = ParseSingleMailbox(part, "收件人邮箱");
                result.Add(mailbox);
            }

            return result;
        }

        public static MailboxAddress ParseSingleMailbox(string? rawAddress, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(rawAddress))
            {
                throw new UserFriendlyException($"{fieldName}不能为空。");
            }

            if (ContainsControlChars(rawAddress))
            {
                throw new UserFriendlyException($"{fieldName}不能包含控制字符。");
            }

            var trimmed = rawAddress.Trim();
            if (!MailboxAddress.TryParse(trimmed, out var mailbox) ||
                string.IsNullOrWhiteSpace(mailbox.Address))
            {
                throw new UserFriendlyException($"{fieldName}格式不合法：{trimmed}");
            }

            var atIndex = mailbox.Address.IndexOf('@');
            if (atIndex <= 0 || atIndex >= mailbox.Address.Length - 1 || mailbox.Address.LastIndexOf('@') != atIndex)
            {
                throw new UserFriendlyException($"{fieldName}格式不合法：{trimmed}");
            }

            var domainPart = mailbox.Address[(atIndex + 1)..];
            if (string.IsNullOrWhiteSpace(domainPart) || domainPart.StartsWith('.') || domainPart.EndsWith('.'))
            {
                throw new UserFriendlyException($"{fieldName}域名部分不合法：{trimmed}");
            }

            return mailbox;
        }

        public static void ValidateCustomHeaders(Dictionary<string, string>? headers)
        {
            if (headers == null || headers.Count == 0)
            {
                return;
            }

            foreach (var kv in headers)
            {
                var key = kv.Key;
                var val = kv.Value ?? string.Empty;

                if (string.IsNullOrWhiteSpace(key))
                {
                    throw new UserFriendlyException("自定义请求头名称不能为空。");
                }

                if (ContainsControlChars(key) || key.IndexOfAny(['\r', '\n', '\0']) >= 0)
                {
                    throw new UserFriendlyException($"自定义请求头名称包含非法控制字符：{key}");
                }

                var trimmedKey = key.Trim();
                if (!ValidHeaderNameRegex.IsMatch(trimmedKey))
                {
                    throw new UserFriendlyException($"自定义请求头名称不合法：{trimmedKey}");
                }

                if (ContainsControlChars(val) || val.IndexOfAny(['\r', '\n', '\0']) >= 0)
                {
                    throw new UserFriendlyException($"自定义请求头 \"{trimmedKey}\" 的值不能包含回车、换行或控制字符。");
                }
            }
        }

        /// <summary>
        /// 清理错误信息中的密钥与签名查询参数，防止凭据外泄
        /// </summary>
        public static string RedactErrorMessage(string? message, params string?[] secrets)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return string.Empty;
            }

            var sanitized = message;
            if (secrets != null)
            {
                foreach (var secret in secrets)
                {
                    if (!string.IsNullOrEmpty(secret))
                    {
                        sanitized = sanitized.Replace(secret, SecretMask, StringComparison.Ordinal);
                        var escaped = Uri.EscapeDataString(secret);
                        if (!string.Equals(escaped, secret, StringComparison.Ordinal))
                        {
                            sanitized = sanitized.Replace(escaped, SecretMask, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                }
            }

            sanitized = UrlBasicAuthRegex.Replace(sanitized, $"://{SecretMask}@");
            sanitized = SensitiveQueryRegex.Replace(sanitized, $"$1{SecretMask}");
            return sanitized.Length > 1000 ? sanitized[..1000] + "..." : sanitized;
        }

        private static SmtpChannelConfig ValidateAndNormalizeSmtpConfig(SmtpChannelConfig cfg)
        {
            if (string.IsNullOrWhiteSpace(cfg.Host))
            {
                throw new UserFriendlyException("SMTP 服务器地址 Host 不能为空。");
            }

            if (ContainsControlChars(cfg.Host) || cfg.Host.Any(char.IsWhiteSpace))
            {
                throw new UserFriendlyException("SMTP 服务器地址 Host 不能包含空白或控制字符。");
            }

            var port = cfg.Port == 0 ? 465 : cfg.Port;
            if (port is < 1 or > 65535)
            {
                throw new UserFriendlyException("SMTP 端口 Port 必须在 1~65535 之间。");
            }

            var securityMode = string.IsNullOrWhiteSpace(cfg.SecurityMode)
                ? "SslOnConnect"
                : cfg.SecurityMode.Trim();
            var matchedMode = ValidSecurityModes.FirstOrDefault(m =>
                string.Equals(m, securityMode, StringComparison.OrdinalIgnoreCase));
            if (matchedMode == null)
            {
                throw new UserFriendlyException("SMTP 加密模式 SecurityMode 仅支持 Auto / SslOnConnect / StartTls / None。");
            }

            if (ContainsControlChars(cfg.Username))
            {
                throw new UserFriendlyException("SMTP 用户名不能包含控制字符。");
            }

            if (!string.IsNullOrEmpty(cfg.Password) && cfg.Password.IndexOfAny(['\r', '\n', '\0']) >= 0)
            {
                throw new UserFriendlyException("SMTP 密码不能包含回车、换行或空字符。");
            }

            if (ContainsControlChars(cfg.FromName))
            {
                throw new UserFriendlyException("发件人显示名称 FromName 不能包含控制字符。");
            }

            var fromMailbox = ParseSingleMailbox(cfg.FromAddress, "发件人邮箱 FromAddress");
            var recipients = ParseAndValidateRecipients(cfg.ToAddresses);

            return new SmtpChannelConfig
            {
                Host = cfg.Host.Trim(),
                Port = port,
                SecurityMode = matchedMode,
                Username = string.IsNullOrWhiteSpace(cfg.Username) ? null : cfg.Username.Trim(),
                Password = string.IsNullOrEmpty(cfg.Password) ? null : cfg.Password,
                FromAddress = fromMailbox.Address,
                FromName = string.IsNullOrWhiteSpace(cfg.FromName) ? null : cfg.FromName.Trim(),
                ToAddresses = string.Join(", ", recipients.Select(r => r.Address))
            };
        }

        private static ImWebhookChannelConfig ValidateAndNormalizeImWebhookConfig(ImWebhookChannelConfig cfg)
        {
            var uri = ValidateWebhookUrl(cfg.WebhookUrl);
            if (ContainsControlChars(cfg.Secret))
            {
                throw new UserFriendlyException("Webhook 加签密钥 Secret 不能包含控制字符。");
            }

            return new ImWebhookChannelConfig
            {
                WebhookUrl = uri.AbsoluteUri,
                Secret = string.IsNullOrWhiteSpace(cfg.Secret) ? null : cfg.Secret.Trim(),
                AtAll = cfg.AtAll
            };
        }

        private static CustomWebhookChannelConfig ValidateAndNormalizeCustomWebhookConfig(CustomWebhookChannelConfig cfg)
        {
            var uri = ValidateWebhookUrl(cfg.WebhookUrl);

            var method = string.IsNullOrWhiteSpace(cfg.HttpMethod)
                ? "POST"
                : cfg.HttpMethod.Trim().ToUpperInvariant();
            if (method is not ("POST" or "PUT"))
            {
                throw new UserFriendlyException("自定义 Webhook 的 HttpMethod 仅支持 POST 或 PUT。");
            }

            var contentType = string.IsNullOrWhiteSpace(cfg.ContentType)
                ? "application/json"
                : cfg.ContentType.Trim();
            if (ContainsControlChars(contentType) || !MediaTypeHeaderValue.TryParse(contentType, out _))
            {
                throw new UserFriendlyException($"自定义 Webhook 的 ContentType 格式不合法：{contentType}");
            }

            ValidateCustomHeaders(cfg.Headers);

            if (!string.IsNullOrEmpty(cfg.BodyTemplate) && cfg.BodyTemplate.Contains('\0'))
            {
                throw new UserFriendlyException("自定义 Webhook 的 BodyTemplate 不能包含空字符。");
            }

            Dictionary<string, string>? normalizedHeaders = null;
            if (cfg.Headers != null && cfg.Headers.Count > 0)
            {
                normalizedHeaders = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var kv in cfg.Headers)
                {
                    normalizedHeaders[kv.Key.Trim()] = kv.Value ?? string.Empty;
                }
            }

            return new CustomWebhookChannelConfig
            {
                WebhookUrl = uri.AbsoluteUri,
                HttpMethod = method,
                Headers = normalizedHeaders,
                ContentType = contentType,
                BodyTemplate = string.IsNullOrWhiteSpace(cfg.BodyTemplate) ? null : cfg.BodyTemplate
            };
        }

        private static T DeserializeRequired<T>(string? json, string channelLabel) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new UserFriendlyException($"{channelLabel} 渠道配置不能为空。");
            }

            try
            {
                return JsonSerializer.Deserialize<T>(json, ReadJsonOptions)
                       ?? throw new UserFriendlyException($"{channelLabel} 渠道配置 JSON 不能为空对象。");
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"{channelLabel} 渠道配置 JSON 格式不合法：{ex.Message}");
            }
        }

        private static T DeserializeStrict<T>(string json) where T : class
        {
            return JsonSerializer.Deserialize<T>(json, ReadJsonOptions)
                   ?? throw new JsonException($"通知渠道配置 JSON 反序列化结果为空（目标类型：{typeof(T).Name}）。");
        }

        private static T? TryDeserialize<T>(string? json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(json, ReadJsonOptions);
            }
            catch
            {
                return null;
            }
        }

        private static bool ContainsControlChars(string? value)
        {
            return !string.IsNullOrEmpty(value) && value.Any(char.IsControl);
        }
    }
}
