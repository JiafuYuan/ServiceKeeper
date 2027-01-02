# ServiceKeeper

Windows 服务托管、运行监控、安全升级与多渠道告警平台（.NET 8 + ABP / SqlSugar + SQLite + Vue 3 Pure Admin + NSSM）。

## 核心功能

- **托管服务管理（M1）**：基于 NSSM 管理任意 Windows 后台程序，支持安装、启动、停止、重启、卸载与状态巡检；严格校验服务名与路径边界。
- **配置编辑与实时监控（M2）**：按服务保留白名单在线编辑与回滚配置文件；内置后台监控引擎定期探测服务状态、PID、内存占用与实时 `stdout`/`stderr` 日志。
- **日期备份安全升级与回滚（M3）**：ZIP 升级包安全预检（防 ZipSlip/ZipBomb）、停服解文件锁守护、自动日期备份、保留配置保护与 `.new` 对比、健康观察失败自动回滚及历史备份一键回滚。
- **多渠道告警与防风暴（M4）**：支持 **SMTP 邮件（MailKit）**、**飞书**、**钉钉**、**企业微信** 与 **通用自定义 Webhook** 5 类通知渠道；覆盖服务异常停止、重启失败、升级成功/失败、触发回滚、异常恢复 6 类事件，自动附带最近 20 行错误日志，具备边沿冷却防风暴、主动维护窗口防误报与敏感密钥自动脱敏。
- **Windows 单体打包部署（M4）**：一键编译前后端并打包为可独立交付的 Windows 目录（内置 `wwwroot` 静态资源与 `tools\nssm.exe`），提供支持 `-WhatIf` 干跑的原生 / NSSM Windows Service 安装与卸载脚本。

## 默认账号与运行目录

- **默认地址**：`http://127.0.0.1:19001`
- **默认管理员账号**：`admin` / `123456`（首次登录建议及时修改）
- **运行期目录**（自动锚定至 `Yi.Abp.Web.exe` 所在目录，兼容 Windows Service）：
  - `data/servicekeeper.db`：SQLite 数据库（首次启动自动 CodeFirst 建表与幂等种子初始化）
  - `data/keys/`：ASP.NET Core DataProtection 持久化密钥环（Windows 下通过本机 DPAPI 保护，用于静态加密数据库内的通知渠道凭据；跨机迁移数据库时由于本机 DPAPI 密钥无法跨机解密，请在迁移后的通知设置页面重新填写并保存密钥）
  - `logs/`：ServiceKeeper 自身运行日志
  - `backups/`：各托管服务日期备份归档
  - `packages/`：升级包沙箱与暂存目录
  - `tools/nssm.exe`：内置 NSSM 执行器

## Windows 一键打包

在仓库根目录执行（默认强制执行前端 `pnpm typecheck` 与后端全量 `dotnet test` 发版质量门禁，任一失败立即中止构建，且自动剔除 `data\keys\` 与数据库等运行期文件）：

```powershell
# 默认框架依赖发布至 dist\ServiceKeeper（含完整质量门禁，需目标机安装 .NET 8 ASP.NET Core Runtime）
.\scripts\build-windows.ps1

# 独立发布（内置 .NET 运行时，目标机免安装 .NET）
.\scripts\build-windows.ps1 -SelfContained

# 指定输出目录或跳过前端编译
.\scripts\build-windows.ps1 -OutputDir "D:\Release\ServiceKeeper" -SkipFrontend

# 仅本地快速调试时显式跳过质量门禁（正式发版不建议跳过）
.\scripts\build-windows.ps1 -SkipChecks
```

## Windows Service 安装与卸载

进入打包产物目录（例如 `dist\ServiceKeeper`）后执行：

```powershell
# 1. 安全干跑演练（-WhatIf 不修改任何系统服务）
.\install-service.ps1 -Mode Native -Port 19001 -WhatIf
.\install-service.ps1 -Mode Nssm -Port 19001 -WhatIf
.\uninstall-service.ps1 -ServiceName ServiceKeeper -WhatIf

# 2. 以管理员身份安装为 Windows Service
.\install-service.ps1 -ServiceName ServiceKeeper -Port 19001 -Mode Native
# 或使用 NSSM 模式：
.\install-service.ps1 -ServiceName ServiceKeeper -Port 19001 -Mode Nssm

# 3. 以管理员身份优雅停止并卸载服务（保留 data/ 与 backups/）
.\uninstall-service.ps1 -ServiceName ServiceKeeper -StopTimeoutSeconds 30
```

## 本地开发与测试

```powershell
# 前端类型检查、构建并同步至后端 wwwroot
cd web\RTK
pnpm install
pnpm typecheck
pnpm build:wwwroot

# 后端构建与全量单元测试
dotnet build server\YiAbpServer\Yi.Abp.Net8\Yi.Abp.sln
dotnet test server\YiAbpServer\Yi.Abp.Net8\Yi.Abp.sln --no-build
```
