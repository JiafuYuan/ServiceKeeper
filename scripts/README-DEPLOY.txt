====================================================================
ServiceKeeper Windows 部署与运维说明
====================================================================

1. 平台简介
--------------------------------------------------------------------
ServiceKeeper 是基于 .NET 8 + Vue 3 + SQLite + NSSM 的 Windows 服务托管平台，提供：
- 托管服务生命周期管理（安装 / 启动 / 停止 / 重启 / 卸载）
- 配置文件在线编辑、白名单保护与备份回滚
- 实时运行状态监控、进程资源指标与日志尾行/增量查看
- 基于日期备份的安全发布升级与自动/手动一键回滚
- 多渠道异常告警通知（SMTP / 飞书 / 钉钉 / 企业微信 / 自定义 Webhook）与防告警风暴

2. 默认访问地址与初始账号
--------------------------------------------------------------------
- 默认监听地址：http://127.0.0.1:19001（可通过 appsettings.json 或 --urls 修改）
- 默认管理员账号：admin
- 默认初始密码：123456（首次登录后请尽快修改密码；首页将自动检测并在仍使用默认密码时弹出安全提醒）

3. 运行期数据目录（均相对程序所在目录，不依赖工作目录）
--------------------------------------------------------------------
- data\servicekeeper.db   : SQLite 主数据库（WAL 模式，首次启动自动建表与初始化菜单）
- data\keys\              : DataProtection 持久化密钥环（Windows 本机 DPAPI 保护，用于静态加密通知渠道密钥）
- logs\                   : ServiceKeeper 自身运行日志（按日滚动）
- backups\<ServiceName>\  : 托管服务日期备份归档（用于一键回滚）
- packages\               : 升级包上传暂存与沙箱目录
- tools\nssm.exe          : 随包内置的 NSSM 工具（后端自动优先探测使用）

  [重要] 跨机迁移提示：
  数据库内的通知渠道密钥（SMTP 密码 / Webhook Secret / 敏感请求头）采用本机 DataProtection +
  Windows DPAPI 静态加密保存（enc:v1:...）。若将 data\servicekeeper.db 迁移到另一台服务器，
  旧密钥环无法在新机器解密；请在新机器启动后进入“通知设置”重新填写并保存各渠道密钥即可恢复。
  打包脚本 build-windows.ps1 默认执行前端类型检查与后端全量单测门禁（如需本地快速跳过可加 -SkipChecks），
  且会自动清理 data\keys\ 与数据库文件，不会将运行期密钥打入发布包。

4. 将 ServiceKeeper 安装为 Windows 服务
--------------------------------------------------------------------
先以普通或管理员 PowerShell 使用 -WhatIf 安全演练（不修改系统服务）：

  .\install-service.ps1 -WhatIf
  .\install-service.ps1 -Mode Nssm -Port 19001 -WhatIf

确认无误后，请“以管理员身份运行” PowerShell 执行安装：

  # 方式 A：原生 Windows Service 模式（推荐，默认）
  .\install-service.ps1 -ServiceName ServiceKeeper -Port 19001 -Mode Native

  # 方式 B：NSSM 守护模式（附加 stdout/stderr 轮转日志）
  .\install-service.ps1 -ServiceName ServiceKeeper -Port 19001 -Mode Nssm

  # 仅安装暂不启动：
  .\install-service.ps1 -ServiceName ServiceKeeper -StartAfterInstall:$false

5. 卸载 ServiceKeeper Windows 服务
--------------------------------------------------------------------
演练预览：

  .\uninstall-service.ps1 -ServiceName ServiceKeeper -WhatIf

以管理员身份执行优雅停止并卸载（自动兼容 Native 与 NSSM 模式，保留 data/backups 数据目录）：

  .\uninstall-service.ps1 -ServiceName ServiceKeeper -StopTimeoutSeconds 30

6. 前台临时运行调试
--------------------------------------------------------------------
  .\Yi.Abp.Web.exe --urls http://127.0.0.1:19001
