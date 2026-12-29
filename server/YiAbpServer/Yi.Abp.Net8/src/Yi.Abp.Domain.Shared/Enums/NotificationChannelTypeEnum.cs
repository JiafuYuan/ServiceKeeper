namespace Yi.Abp.Domain.Shared.Enums
{
    /// <summary>
    /// 告警通知渠道类型
    /// </summary>
    public enum NotificationChannelTypeEnum
    {
        /// <summary>
        /// SMTP 邮件
        /// </summary>
        Smtp = 1,

        /// <summary>
        /// 飞书群机器人 Webhook
        /// </summary>
        Feishu = 2,

        /// <summary>
        /// 钉钉群机器人 Webhook
        /// </summary>
        DingTalk = 3,

        /// <summary>
        /// 企业微信群机器人 Webhook
        /// </summary>
        WeCom = 4,

        /// <summary>
        /// 通用自定义 Webhook
        /// </summary>
        CustomWebhook = 5
    }
}
