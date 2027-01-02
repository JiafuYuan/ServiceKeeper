#Requires -Version 5.1
<#
.SYNOPSIS
    ServiceKeeper Windows 一键单体打包脚本
.DESCRIPTION
    默认执行发版质量门禁（前端 pnpm typecheck 与后端全量 dotnet test，可通过 -SkipChecks 跳过），
    随后构建 Vue3 前端并同步至 Yi.Abp.Web\wwwroot，发布 .NET 8 后端至输出目录，
    自动复制 tools\nssm.exe 与安装/卸载/部署说明脚本，清理意外带入的运行期数据、密钥环与日志目录并校验发布清单。
#>
[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $false,
    [string]$OutputDir = "",
    [switch]$SkipFrontend = $false,
    [switch]$SkipChecks = $false
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$webDir = Join-Path $repoRoot "web\RTK"
$slnFile = Join-Path $repoRoot "server\YiAbpServer\Yi.Abp.Net8\Yi.Abp.sln"
$webProj = Join-Path $repoRoot "server\YiAbpServer\Yi.Abp.Net8\src\Yi.Abp.Web\Yi.Abp.Web.csproj"
$nssmSrc = Join-Path $repoRoot "nssm\nssm.exe"

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $repoRoot "dist\ServiceKeeper"
}
$resolvedOutputDir = [System.IO.Path]::GetFullPath($OutputDir)

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " ServiceKeeper Windows 一键打包构建" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "仓库根目录 : $repoRoot"
Write-Host "构建配置   : $Configuration"
Write-Host "目标运行时 : $Runtime"
Write-Host "独立部署   : $($SelfContained.IsPresent)"
Write-Host "跳过前端   : $($SkipFrontend.IsPresent)"
Write-Host "跳过门禁   : $($SkipChecks.IsPresent)"
Write-Host "输出目录   : $resolvedOutputDir"
Write-Host ""

# 1. 工具链校验
if (-not (Get-Command "dotnet" -ErrorAction SilentlyContinue)) {
    throw "未找到 dotnet CLI，请先安装 .NET 8 SDK。"
}

if (-not $SkipFrontend.IsPresent) {
    if (-not (Get-Command "pnpm" -ErrorAction SilentlyContinue)) {
        throw "未找到 pnpm，请先安装 Node.js 与 pnpm（或传 -SkipFrontend 跳过前端构建）。"
    }
}

if (-not (Test-Path -LiteralPath $slnFile)) {
    throw "未找到后端解决方案文件：$slnFile"
}

if (-not (Test-Path -LiteralPath $webProj)) {
    throw "未找到后端项目文件：$webProj"
}

if (-not (Test-Path -LiteralPath $nssmSrc)) {
    throw "未找到 NSSM 可执行文件：$nssmSrc"
}

# 2. 前端类型检查门禁与构建并同步至 wwwroot
if (-not $SkipFrontend.IsPresent) {
    Push-Location $webDir
    try {
        if (-not $SkipChecks.IsPresent) {
            Write-Host "[1/7] 正在执行前端类型检查门禁（pnpm typecheck）..." -ForegroundColor Yellow
            & pnpm typecheck
            if ($LASTEXITCODE -ne 0) {
                throw "前端类型检查失败（pnpm typecheck 退出码：$LASTEXITCODE），已中止打包。"
            }
        }
        else {
            Write-Host "[1/7] 已跳过前端类型检查门禁（-SkipChecks）。" -ForegroundColor DarkYellow
        }

        Write-Host "[2/7] 正在构建前端并同步至 Yi.Abp.Web\wwwroot ..." -ForegroundColor Yellow
        & pnpm build:wwwroot
        if ($LASTEXITCODE -ne 0) {
            throw "前端构建失败（pnpm build:wwwroot 退出码：$LASTEXITCODE）。"
        }
    }
    finally {
        Pop-Location
    }
}
else {
    Write-Host "[1/7] 已跳过前端类型检查（-SkipFrontend）。" -ForegroundColor DarkYellow
    Write-Host "[2/7] 已跳过前端构建（-SkipFrontend）。" -ForegroundColor DarkYellow
}

# 3. 后端全量单元测试门禁
if (-not $SkipChecks.IsPresent) {
    Write-Host "[3/7] 正在执行后端单元测试门禁（dotnet test -c $Configuration）..." -ForegroundColor Yellow
    & dotnet test $slnFile -c $Configuration
    if ($LASTEXITCODE -ne 0) {
        throw "后端单元测试失败（dotnet test 退出码：$LASTEXITCODE），已中止打包。"
    }
}
else {
    Write-Host "[3/7] 已跳过后端单元测试门禁（-SkipChecks）。" -ForegroundColor DarkYellow
}

# 4. 执行 dotnet publish
Write-Host "[4/7] 正在发布 .NET 8 后端至 $resolvedOutputDir ..." -ForegroundColor Yellow
if (Test-Path -LiteralPath $resolvedOutputDir) {
    Remove-Item -LiteralPath $resolvedOutputDir -Recurse -Force
}
New-Item -ItemType Directory -Path $resolvedOutputDir -Force | Out-Null

$selfContainedFlag = if ($SelfContained.IsPresent) { "true" } else { "false" }
$publishArgs = @(
    "publish",
    $webProj,
    "-c", $Configuration,
    "-r", $Runtime,
    "--self-contained", $selfContainedFlag,
    "-o", $resolvedOutputDir
)

& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish 失败（退出码：$LASTEXITCODE）。"
}

# 5. 复制 tools\nssm.exe 与部署运维脚本
Write-Host "[5/7] 正在复制 tools\nssm.exe 与服务部署脚本 ..." -ForegroundColor Yellow
$toolsDir = Join-Path $resolvedOutputDir "tools"
New-Item -ItemType Directory -Path $toolsDir -Force | Out-Null
Copy-Item -LiteralPath $nssmSrc -Destination (Join-Path $toolsDir "nssm.exe") -Force

$scriptsToCopy = @(
    "install-service.ps1",
    "uninstall-service.ps1",
    "README-DEPLOY.txt"
)
foreach ($scriptName in $scriptsToCopy) {
    $srcPath = Join-Path $PSScriptRoot $scriptName
    if (-not (Test-Path -LiteralPath $srcPath)) {
        throw "缺少部署脚本文件：$srcPath"
    }
    Copy-Item -LiteralPath $srcPath -Destination (Join-Path $resolvedOutputDir $scriptName) -Force
}

# 6. 清理意外带入的运行期数据、密钥环与日志目录
Write-Host "[6/7] 正在清理发布目录中意外带入的运行期临时文件与密钥环 ..." -ForegroundColor Yellow
$dataDir = Join-Path $resolvedOutputDir "data"
if (Test-Path -LiteralPath $dataDir) {
    $keysDir = Join-Path $dataDir "keys"
    if (Test-Path -LiteralPath $keysDir) {
        Remove-Item -LiteralPath $keysDir -Recurse -Force
    }

    Get-ChildItem -LiteralPath $dataDir -Filter "*.db*" -File -ErrorAction SilentlyContinue | Remove-Item -Force
}

foreach ($runtimeDirName in @("logs", "backups", "packages", "iotHublogs")) {
    $runtimeDir = Join-Path $resolvedOutputDir $runtimeDirName
    if (Test-Path -LiteralPath $runtimeDir) {
        Remove-Item -LiteralPath $runtimeDir -Recurse -Force
    }
}

# 7. 校验关键发布产物清单
Write-Host "[7/7] 正在校验发布目录关键产物清单 ..." -ForegroundColor Yellow
$requiredFiles = @(
    "Yi.Abp.Web.exe",
    "appsettings.json",
    "wwwroot\index.html",
    "tools\nssm.exe",
    "install-service.ps1",
    "uninstall-service.ps1",
    "README-DEPLOY.txt"
)

$missingFiles = @()
foreach ($relPath in $requiredFiles) {
    $fullPath = Join-Path $resolvedOutputDir $relPath
    if (Test-Path -LiteralPath $fullPath) {
        $item = Get-Item -LiteralPath $fullPath
        Write-Host ("  [OK] {0,-28} ({1:N0} bytes)" -f $relPath, $item.Length) -ForegroundColor Green
    }
    else {
        Write-Host ("  [MISSING] {0}" -f $relPath) -ForegroundColor Red
        $missingFiles += $relPath
    }
}

if ($missingFiles.Count -gt 0) {
    throw "发布产物校验失败，缺失关键文件：$($missingFiles -join ', ')"
}

# 确认不包含任何残留 SQLite 数据库文件或运行期 DataProtection 密钥环
$leakedDbFiles = @(Get-ChildItem -LiteralPath $resolvedOutputDir -Recurse -File -Filter "*.db*" -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -like "*\data\*" })
if ($leakedDbFiles.Count -gt 0) {
    throw "发布目录 data\ 下存在残留数据库文件：$($leakedDbFiles.FullName -join ', ')"
}

$leakedKeysDir = Join-Path $resolvedOutputDir "data\keys"
if (Test-Path -LiteralPath $leakedKeysDir) {
    throw "发布目录 data\keys\ 存在残留运行期密钥环，已中止打包：$leakedKeysDir"
}

$allFiles = @(Get-ChildItem -LiteralPath $resolvedOutputDir -Recurse -File)
$totalBytes = ($allFiles | Measure-Object -Property Length -Sum).Sum
$totalMb = [Math]::Round(($totalBytes / 1MB), 2)

Write-Host ""
Write-Host "打包完成！" -ForegroundColor Green
Write-Host "输出目录 : $resolvedOutputDir"
Write-Host "文件总数 : $($allFiles.Count)"
Write-Host "总计大小 : $totalMb MB"
