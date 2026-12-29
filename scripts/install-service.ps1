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
    if ($Value.IndexOfAny([char[]]@("`r", "`n")) -ge 0) {
        return $true
    }
    foreach ($ch in $Value.ToCharArray()) {
        if ([char]::IsControl($ch)) {
            return $true
        }
    }
    return $false
}

function ConvertTo-NativeQuotedArgument {
    param(
        [AllowEmptyString()]
        [string]$Value
    )

    if ($null -eq $Value) {
        return '""'
    }

    # 按 Windows CommandLineToArgvW / CRT 规则转义内嵌双引号与尾部反斜杠，绕开 PS 5.1 / PS 7 序列化差异
    $escaped = [regex]::Replace($Value, '(\\*)"', '$1$1\"')
    $escaped = [regex]::Replace($escaped, '(\\+)$', '$1$1')
    return '"' + $escaped + '"'
}

function Format-NativeArguments {
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$ArgumentList
    )

    $parts = foreach ($arg in $ArgumentList) {
        ConvertTo-NativeQuotedArgument -Value $arg
    }
    return ($parts -join ' ')
}

function Format-ScCreateArguments {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ServiceName,

        [Parameter(Mandatory = $true)]
        [string]$ExePath,

        [Parameter(Mandatory = $true)]
        [string]$ListenUrl,

        [Parameter(Mandatory = $true)]
        [string]$DisplayName
    )

    if (Test-HasControlChars -Value $DisplayName) {
        throw "DisplayName 不能包含换行或控制字符。"
    }

    if (Test-HasControlChars -Value $ExePath) {
        throw "可执行文件路径不能包含换行或控制字符。"
    }

    $binPathValue = "`"$ExePath`" --urls $ListenUrl"
    $quotedBinPath = ConvertTo-NativeQuotedArgument -Value $binPathValue
    $quotedDisplayName = ConvertTo-NativeQuotedArgument -Value $DisplayName
    return "create `"$ServiceName`" binPath= $quotedBinPath DisplayName= $quotedDisplayName start= auto"
}

function Format-ScDescriptionArguments {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ServiceName,

        [AllowEmptyString()]
        [string]$Description
    )

    if (Test-HasControlChars -Value $Description) {
        throw "Description 不能包含换行或控制字符。"
    }

    $quotedDescription = ConvertTo-NativeQuotedArgument -Value $Description
    return "description `"$ServiceName`" $quotedDescription"
}

function Format-ScFailureArguments {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ServiceName
    )

    return "failure `"$ServiceName`" reset= 86400 actions= restart/5000/restart/10000/restart/30000"
}

function Format-ScStartArguments {
    param(
        [Parameter(Mandatory = $true)]
        [string]$ServiceName
    )

    return "start `"$ServiceName`""
}

function Invoke-NativeCommand {
    param(
        [Parameter(Mandatory = $true)]
        [string]$FilePath,

        [Parameter(Mandatory = $true)]
        [string]$Arguments
    )

    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $FilePath
    $psi.Arguments = $Arguments
    $psi.UseShellExecute = $false
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.CreateNoWindow = $true

    $process = New-Object System.Diagnostics.Process
    $process.StartInfo = $psi
    try {
        if (-not $process.Start()) {
            throw "无法启动原生进程：$FilePath"
        }

        $stderrTask = $process.StandardError.ReadToEndAsync()
        $stdout = $process.StandardOutput.ReadToEnd()
        $stderr = $stderrTask.GetAwaiter().GetResult()
        $process.WaitForExit()

        return [PSCustomObject]@{
            ExitCode = $process.ExitCode
            StdOut   = $stdout
            StdErr   = $stderr
        }
    }
    finally {
        $process.Dispose()
    }
}

function Format-NativeErrorDetail {
    param([PSCustomObject]$Result)
    $details = @($Result.StdOut, $Result.StdErr) |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) } |
        ForEach-Object { $_.Trim() }
    if ($details.Count -gt 0) {
        return "：" + ($details -join " | ")
    }
    return ""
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
    throw "DisplayName 不能包含换行或控制字符。"
}

if (Test-HasControlChars -Value $Description) {
    throw "Description 不能包含换行或控制字符。"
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

# 6. 执行安装（所有变更均受 ShouldProcess / -WhatIf 保护，原生命令统一经 ProcessStartInfo 执行）
if ($Mode -eq "Native") {
    $createArgs = Format-ScCreateArguments -ServiceName $ServiceName -ExePath $exePath -ListenUrl $listenUrl -DisplayName $DisplayName
    if ($PSCmdlet.ShouldProcess($ServiceName, "sc.exe $createArgs")) {
        $createResult = Invoke-NativeCommand -FilePath "sc.exe" -Arguments $createArgs
        if ($createResult.ExitCode -ne 0) {
            throw "sc.exe create 失败（退出码：$($createResult.ExitCode)）$(Format-NativeErrorDetail -Result $createResult)"
        }
    }

    $descArgs = Format-ScDescriptionArguments -ServiceName $ServiceName -Description $Description
    if ($PSCmdlet.ShouldProcess($ServiceName, "sc.exe $descArgs")) {
        $descResult = Invoke-NativeCommand -FilePath "sc.exe" -Arguments $descArgs
        if ($descResult.ExitCode -ne 0) {
            Write-Warning "设置服务描述返回非零退出码：$($descResult.ExitCode)$(Format-NativeErrorDetail -Result $descResult)"
        }
    }

    $failureArgs = Format-ScFailureArguments -ServiceName $ServiceName
    if ($PSCmdlet.ShouldProcess($ServiceName, "sc.exe $failureArgs")) {
        $failureResult = Invoke-NativeCommand -FilePath "sc.exe" -Arguments $failureArgs
        if ($failureResult.ExitCode -ne 0) {
            Write-Warning "配置服务异常自动恢复策略返回非零退出码：$($failureResult.ExitCode)$(Format-NativeErrorDetail -Result $failureResult)"
        }
    }

    if ($StartAfterInstall.IsPresent) {
        $startArgs = Format-ScStartArguments -ServiceName $ServiceName
        if ($PSCmdlet.ShouldProcess($ServiceName, "sc.exe $startArgs")) {
            $startResult = Invoke-NativeCommand -FilePath "sc.exe" -Arguments $startArgs
            if ($startResult.ExitCode -ne 0) {
                throw "sc.exe start 失败（退出码：$($startResult.ExitCode)）$(Format-NativeErrorDetail -Result $startResult)"
            }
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

    $nssmInstallArgs = Format-NativeArguments -ArgumentList @("install", $ServiceName, $exePath, "--urls", $listenUrl)
    if ($PSCmdlet.ShouldProcess($ServiceName, "`"$nssmPath`" $nssmInstallArgs")) {
        $installResult = Invoke-NativeCommand -FilePath $nssmPath -Arguments $nssmInstallArgs
        if ($installResult.ExitCode -ne 0) {
            throw "nssm install 失败（退出码：$($installResult.ExitCode)）$(Format-NativeErrorDetail -Result $installResult)"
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
        $setArgs = Format-NativeArguments -ArgumentList @("set", $ServiceName, $propName, $propValue)
        if ($PSCmdlet.ShouldProcess($ServiceName, "`"$nssmPath`" $setArgs")) {
            $setResult = Invoke-NativeCommand -FilePath $nssmPath -Arguments $setArgs
            if ($setResult.ExitCode -ne 0) {
                throw "nssm set $propName 失败（退出码：$($setResult.ExitCode)）$(Format-NativeErrorDetail -Result $setResult)"
            }
        }
    }

    if ($StartAfterInstall.IsPresent) {
        $nssmStartArgs = Format-NativeArguments -ArgumentList @("start", $ServiceName)
        if ($PSCmdlet.ShouldProcess($ServiceName, "`"$nssmPath`" $nssmStartArgs")) {
            $startResult = Invoke-NativeCommand -FilePath $nssmPath -Arguments $nssmStartArgs
            if ($startResult.ExitCode -ne 0) {
                throw "nssm start 失败（退出码：$($startResult.ExitCode)）$(Format-NativeErrorDetail -Result $startResult)"
            }
        }
    }
}

if (-not $WhatIfPreference) {
    Write-Host ""
    Write-Host "ServiceKeeper 服务 '$ServiceName' 安装完成！请访问 http://127.0.0.1:$Port" -ForegroundColor Green
}
