#Requires -Version 5.1
<#
.SYNOPSIS
    优雅停止并卸载 ServiceKeeper Windows Service（自动兼容原生 sc.exe 与 NSSM 托管服务）
.DESCRIPTION
    基于脚本所在目录（$PSScriptRoot）定位 tools\nssm.exe，不依赖当前工作目录。
    支持 -WhatIf 干跑演练（非管理员也可使用 -WhatIf 预览将执行的停止与卸载步骤）。
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$ServiceName = "ServiceKeeper",
    [int]$StopTimeoutSeconds = 30
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Test-IsAdministrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Test-IsNssmManagedService {
    param([string]$Name)
    $regPath = "HKLM:\SYSTEM\CurrentControlSet\Services\$Name"
    if (-not (Test-Path -LiteralPath $regPath)) {
        return $false
    }

    try {
        $props = Get-ItemProperty -LiteralPath $regPath -ErrorAction SilentlyContinue
        if ($null -ne $props -and $props.PSObject.Properties.Name -contains "ImagePath") {
            if ([string]$props.ImagePath -match 'nssm\.exe') {
                return $true
            }
        }

        $paramsPath = Join-Path $regPath "Parameters"
        if (Test-Path -LiteralPath $paramsPath) {
            $paramProps = Get-ItemProperty -LiteralPath $paramsPath -ErrorAction SilentlyContinue
            if ($null -ne $paramProps -and $paramProps.PSObject.Properties.Name -contains "Application") {
                return $true
            }
        }
    }
    catch {
        return $false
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

if ($StopTimeoutSeconds -lt 1 -or $StopTimeoutSeconds -gt 600) {
    throw "停止等待超时 StopTimeoutSeconds ($StopTimeoutSeconds) 必须在 1~600 秒之间。"
}

# 2. 锚定脚本所在目录
$baseDir = $PSScriptRoot
$nssmPath = Join-Path $baseDir "tools\nssm.exe"

Write-Host "ServiceKeeper 服务卸载参数：" -ForegroundColor Cyan
Write-Host "  服务名称   : $ServiceName"
Write-Host "  停服超时   : $StopTimeoutSeconds 秒"
Write-Host "  脚本目录   : $baseDir"

# 3. 管理员权限检查（-WhatIf 允许非管理员安全演练）
$isAdmin = Test-IsAdministrator
if (-not $isAdmin) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 当前不是管理员权限，演练模式将继续展示将要执行的卸载步骤；实际卸载请以管理员身份运行 PowerShell。"
    }
    else {
        throw "卸载 Windows Service 需要管理员权限，请以 [管理员身份运行] PowerShell 后重试。"
    }
}

# 4. 检查服务存在性与托管类型（纯只读查询）
$svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($null -eq $svc) {
    if ($WhatIfPreference) {
        Write-Warning "[WhatIf] 本机当前未安装名为 '$ServiceName' 的服务，下面展示已安装时的标准停止与卸载动作预览："
        [void]$PSCmdlet.ShouldProcess($ServiceName, "停止运行中的服务并等待最多 $StopTimeoutSeconds 秒退出")
        if (Test-Path -LiteralPath $nssmPath) {
            [void]$PSCmdlet.ShouldProcess($ServiceName, "若是 NSSM 托管则执行 `"$nssmPath`" remove $ServiceName confirm，否则执行 sc.exe delete $ServiceName")
        }
        else {
            [void]$PSCmdlet.ShouldProcess($ServiceName, "sc.exe delete $ServiceName")
        }
        return
    }

    Write-Host "服务 '$ServiceName' 当前未安装，无需卸载。" -ForegroundColor Yellow
    return
}

$isNssm = Test-IsNssmManagedService -Name $ServiceName
$useNssmTool = $isNssm -and (Test-Path -LiteralPath $nssmPath)
Write-Host "  托管类型   : $(if ($isNssm) { 'NSSM' } else { 'Native Windows Service' })"

# 5. 优雅停止服务并等待退出
if ($svc.Status -ne [System.ServiceProcess.ServiceControllerStatus]::Stopped) {
    $stopAction = if ($useNssmTool) {
        "`"$nssmPath`" stop $ServiceName 并等待最多 $StopTimeoutSeconds 秒退出"
    }
    else {
        "Stop-Service -Name $ServiceName 并等待最多 $StopTimeoutSeconds 秒退出"
    }

    if ($PSCmdlet.ShouldProcess($ServiceName, $stopAction)) {
        if ($useNssmTool) {
            & $nssmPath stop $ServiceName | Out-Null
        }
        else {
            Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
        }

        $deadline = (Get-Date).AddSeconds($StopTimeoutSeconds)
        do {
            Start-Sleep -Milliseconds 500
            $svc.Refresh()
        } while ($svc.Status -ne [System.ServiceProcess.ServiceControllerStatus]::Stopped -and (Get-Date) -lt $deadline)

        if ($svc.Status -ne [System.ServiceProcess.ServiceControllerStatus]::Stopped) {
            Write-Warning "服务 '$ServiceName' 在 $StopTimeoutSeconds 秒内未完全进入 Stopped 状态（当前：$($svc.Status)），将继续执行删除操作。"
        }
    }
}

# 6. 删除 Windows 服务注册项
if ($useNssmTool) {
    $removeAction = "`"$nssmPath`" remove $ServiceName confirm"
    if ($PSCmdlet.ShouldProcess($ServiceName, $removeAction)) {
        & $nssmPath remove $ServiceName confirm
        if ($LASTEXITCODE -ne 0) {
            throw "nssm remove 失败（退出码：$LASTEXITCODE）。"
        }
    }
}
else {
    $deleteAction = "sc.exe delete $ServiceName"
    if ($PSCmdlet.ShouldProcess($ServiceName, $deleteAction)) {
        & sc.exe delete $ServiceName
        if ($LASTEXITCODE -ne 0) {
            throw "sc.exe delete 失败（退出码：$LASTEXITCODE）。"
        }
    }
}

if (-not $WhatIfPreference) {
    Write-Host ""
    Write-Host "ServiceKeeper 服务 '$ServiceName' 已成功卸载。" -ForegroundColor Green
}
