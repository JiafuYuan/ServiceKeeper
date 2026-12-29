#Requires -Version 5.1
<#
.SYNOPSIS
    将 ServiceKeeper 自身安装为 Windows Service（支持 Native 原生托管与 NSSM 托管两种模式）
.DESCRIPTION
    基于脚本所在目录（$PSScriptRoot）自动定位 Yi.Abp.Web.exe 与 tools\nssm.exe，不依赖当前工作目录。
    支持 -WhatIf 干跑演练（非管理员也可使用 -WhatIf 预览将执行的安装命令）。
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$ServiceName = "ServiceKeeper",
    [string]$DisplayName = "ServiceKeeper 服务托管平台",
    [string]$Description = "ServiceKeeper Windows 服务托管、运行监控与安全升级管理平台",
    [int]$Port = 19001,
    [ValidateSet("Native", "Nssm")]
    [string]$Mode = "Native",
    [switch]$StartAfterInstall = $true
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Test-IsAdministrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Test-HasControlChars {
    param([string]$Value)
    if ([string]::IsNullOrEmpty($Value)) {
        return $false
    }
    foreach ($ch in $Value.ToCharArray()) {
        if ([char]::IsControl($ch)) {
            return $true
        }
    }
    return $false
}

# 1. 参数安全校验
$serviceNameRegex = '^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$'
if ([string]::IsNullOrWhiteSpace($ServiceName) -or
    ($ServiceName -notmatch $serviceNameRegex) -or
    $ServiceName.Contains("..")) {
    throw "服务名 '$ServiceName' 不合法：须以字母或数字开头，仅允许字母、数字、下划线(_)、点(.)、连字符(-)，长度 2~64 位，且不能包含连续点号(..)。"
}

if ($Port -lt 1 -or $Port -gt 65535) {
    throw "端口号 Port ($Port) 不合法，必须在 1~65535 之间。"
}

if (Test-HasControlChars -Value $DisplayName) {
    throw "DisplayName 不能包含控制字符。"
}

if (Test-HasControlChars -Value $Description) {
    throw "Description 不能包含控制字符。"
}

# 2. 锚定脚本所在目录（绝不依赖当前工作目录）
$baseDir = $PSScriptRoot
$exePath = Join-Path $baseDir "Yi.Abp.Web.exe"
$nssmPath = Join-Path $baseDir "tools\nssm.exe"
$logsDir = Join-Path $baseDir "logs"
$listenUrl = "http://*:$Port"

Write-Host "ServiceKeeper 服务安装参数：" -ForegroundColor Cyan
Write-Host "  服务名称 : $ServiceName"
Write-Host "  展示名称 : $DisplayName"
Write-Host "  安装模式 : $Mode"
Write-Host "  监听端口 : $Port ($listenUrl)"
Write-Host "  程序目录 : $baseDir"
Write-Host "  安装后启 : $($StartAfterInstall.IsPresent)"

# 3. 管理员权限检查（-WhatIf 允许非管理员安全演练）
$isAdmin = Test-IsAdministrator
if (-not $isAdmin) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 当前不是管理员权限，演练模式将继续展示将要执行的安装步骤；实际安装请以管理员身份运行 PowerShell。"
    }
    else {
        throw "安装 Windows Service 需要管理员权限，请以 [管理员身份运行] PowerShell 后重试。"
    }
}

# 4. 关键程序文件检查
if (-not (Test-Path -LiteralPath $exePath)) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 未在 '$baseDir' 找到 Yi.Abp.Web.exe（当前可能处于源码目录演练），将继续展示将要执行的命令。"
    }
    else {
        throw "未找到 ServiceKeeper 主程序：$exePath。请先执行 build-windows.ps1 并在发布目录中运行本脚本。"
    }
}

if ($Mode -eq "Nssm" -and -not (Test-Path -LiteralPath $nssmPath)) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 未在 '$baseDir' 找到 tools\nssm.exe（当前可能处于源码目录演练），将继续展示将要执行的命令。"
    }
    else {
        throw "NSSM 模式缺少可执行文件：$nssmPath。"
    }
}

# 5. 检查目标服务是否已存在（纯只读查询）
$existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($null -ne $existingService) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 系统已存在名为 '$ServiceName' 的服务（当前状态：$($existingService.Status)），实际安装前须先运行 uninstall-service.ps1。"
    }
    else {
        throw "Windows 服务 '$ServiceName' 已存在（当前状态：$($existingService.Status)），请先运行 uninstall-service.ps1 卸载后再安装。"
    }
}

# 6. 执行安装（所有变更均受 ShouldProcess / -WhatIf 保护）
if ($Mode -eq "Native") {
    $binPathValue = "`"$exePath`" --urls $listenUrl"
    $createAction = "sc.exe create $ServiceName binPath= $binPathValue DisplayName= `"$DisplayName`" start= auto"
    if ($PSCmdlet.ShouldProcess($ServiceName, $createAction)) {
        & sc.exe create $ServiceName "binPath=" $binPathValue "DisplayName=" $DisplayName "start=" "auto"
        if ($LASTEXITCODE -ne 0) {
            throw "sc.exe create 失败（退出码：$LASTEXITCODE）。"
        }
    }

    $descAction = "sc.exe description $ServiceName `"$Description`""
    if ($PSCmdlet.ShouldProcess($ServiceName, $descAction)) {
        & sc.exe description $ServiceName $Description
        if ($LASTEXITCODE -ne 0) {
            Write-Warning "设置服务描述返回非零退出码：$LASTEXITCODE"
        }
    }

    $failureAction = "sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/10000/restart/30000"
    if ($PSCmdlet.ShouldProcess($ServiceName, $failureAction)) {
        & sc.exe failure $ServiceName "reset=" "86400" "actions=" "restart/5000/restart/10000/restart/30000"
        if ($LASTEXITCODE -ne 0) {
            Write-Warning "配置服务异常自动恢复策略返回非零退出码：$LASTEXITCODE"
        }
    }

    if ($StartAfterInstall.IsPresent) {
        if ($PSCmdlet.ShouldProcess($ServiceName, "Start-Service -Name $ServiceName")) {
            Start-Service -Name $ServiceName
        }
    }
}
else {
    if (-not (Test-Path -LiteralPath $logsDir)) {
        if ($PSCmdlet.ShouldProcess($logsDir, "创建日志目录 $logsDir")) {
            New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
        }
    }

    $stdoutLog = Join-Path $logsDir "service-stdout.log"
    $stderrLog = Join-Path $logsDir "service-stderr.log"

    $nssmInstallAction = "`"$nssmPath`" install $ServiceName `"$exePath`" --urls $listenUrl"
    if ($PSCmdlet.ShouldProcess($ServiceName, $nssmInstallAction)) {
        & $nssmPath install $ServiceName $exePath "--urls" $listenUrl
        if ($LASTEXITCODE -ne 0) {
            throw "nssm install 失败（退出码：$LASTEXITCODE）。"
        }
    }

    $nssmSettings = @(
        @("AppDirectory", $baseDir),
        @("DisplayName", $DisplayName),
        @("Description", $Description),
        @("Start", "SERVICE_AUTO_START"),
        @("AppStdout", $stdoutLog),
        @("AppStderr", $stderrLog),
        @("AppRotateFiles", "1"),
        @("AppRotateOnline", "1"),
        @("AppRotateBytes", "10485760")
    )

    foreach ($setting in $nssmSettings) {
        $propName = $setting[0]
        $propValue = $setting[1]
        $setAction = "`"$nssmPath`" set $ServiceName $propName `"$propValue`""
        if ($PSCmdlet.ShouldProcess($ServiceName, $setAction)) {
            & $nssmPath set $ServiceName $propName $propValue
            if ($LASTEXITCODE -ne 0) {
                throw "nssm set $propName 失败（退出码：$LASTEXITCODE）。"
            }
        }
    }

    if ($StartAfterInstall.IsPresent) {
        $nssmStartAction = "`"$nssmPath`" start $ServiceName"
        if ($PSCmdlet.ShouldProcess($ServiceName, $nssmStartAction)) {
            & $nssmPath start $ServiceName
            if ($LASTEXITCODE -ne 0) {
                throw "nssm start 失败（退出码：$LASTEXITCODE）。"
            }
        }
    }
}

if (-not $WhatIfPreference) {
    Write-Host ""
    Write-Host "ServiceKeeper 服务 '$ServiceName' 安装完成！请访问 http://127.0.0.1:$Port" -ForegroundColor Green
}
