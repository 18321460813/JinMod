# 打包测试包：编译 → 收集文件 → 生成 dist\JinMod-<版本>.zip
# 用法：双击根目录的 打包.cmd，或执行 powershell -ExecutionPolicy Bypass -File tools\打包.ps1

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

Write-Host "=== 如月琴恩 Mod 打包 ===" -ForegroundColor Cyan
Write-Host ""

# ---------- 1. 定位游戏目录 ----------
$game = $null
$reg = $null
try {
    $reg = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 2868840' -ErrorAction SilentlyContinue).InstallLocation
} catch { }
$candidates = @(
    $reg,
    'D:\Steam\steamapps\common\Slay the Spire 2',
    'C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2'
) | Where-Object { $_ -and (Test-Path $_) }

foreach ($c in $candidates) {
    if (Test-Path (Join-Path $c 'SlayTheSpire2.exe')) { $game = $c; break }
}
if (-not $game) {
    Write-Host "找不到游戏目录，请在 tools\打包.ps1 里手动填写 `$game" -ForegroundColor Red
    Read-Host "按回车关闭"; exit 1
}
Write-Host "游戏目录: $game"

# ---------- 2. 关闭游戏 ----------
$proc = Get-Process SlayTheSpire2 -ErrorAction SilentlyContinue
if ($proc) {
    Write-Host "检测到游戏正在运行，先关闭..." -ForegroundColor Yellow
    Stop-Process -Id $proc.Id -Force
    Start-Sleep -Seconds 2
}

# ---------- 3. 编译 ----------
Write-Host ""
Write-Host "[1/3] 编译中..." -ForegroundColor Yellow
Set-Location $root
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$build = & dotnet build 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "编译失败：" -ForegroundColor Red
    $build | Select-String -Pattern "error" | ForEach-Object { Write-Host $_.Line.Trim() -ForegroundColor Red }
    Read-Host "按回车关闭"; exit 1
}
Write-Host "编译成功" -ForegroundColor Green

# ---------- 4. 读取版本号 ----------
$manifest = Join-Path $root 'JinMod.json'
$version = (Get-Content $manifest -Raw -Encoding UTF8 | ConvertFrom-Json).version
if (-not $version) { $version = 'v0.0.0' }
Write-Host "版本: $version"

# ---------- 5. 收集文件 ----------
Write-Host ""
Write-Host "[2/3] 收集文件..." -ForegroundColor Yellow
$dist = Join-Path $root 'dist'
if (-not (Test-Path $dist)) { New-Item -ItemType Directory -Path $dist | Out-Null }

$stage = Join-Path $dist '_stage'
$modDir = Join-Path $stage 'JinMod'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $modDir | Out-Null

$modsInGame = Join-Path $game 'mods\JinMod'
$required = @('JinMod.json', 'JinMod.dll', 'JinMod.pck')
foreach ($f in $required) {
    $src = Join-Path $modsInGame $f
    if (-not (Test-Path $src)) {
        Write-Host "缺少文件: $src（编译没有把文件拷到 mods 目录？）" -ForegroundColor Red
        Read-Host "按回车关闭"; exit 1
    }
    Copy-Item $src (Join-Path $modDir $f)
    Write-Host "  + $f"
}

# 可选：调试符号（放进去方便看堆栈，删掉也不影响）
$pdb = Join-Path $modsInGame 'JinMod.pdb'
if (Test-Path $pdb) { Copy-Item $pdb (Join-Path $modDir 'JinMod.pdb'); Write-Host "  + JinMod.pdb（可选）" }

# 立绘/演出参数（位置微调等），有就一起打包到 config 子目录
# 注意：配置必须是 .cfg 而不是 .json —— 游戏会把 mod 目录下任何 .json 当成 mod 清单解析并报错
$cfgDir = Join-Path $modDir 'config'
if (-not (Test-Path $cfgDir)) { New-Item -ItemType Directory -Path $cfgDir | Out-Null }
$cfg = Join-Path $modsInGame 'config\visuals.cfg'
if (Test-Path $cfg) {
    Copy-Item $cfg (Join-Path $cfgDir 'visuals.cfg')
    Write-Host "  + config\visuals.cfg"
} else {
    $legacy = Join-Path $modsInGame 'visuals.json'
    if (Test-Path $legacy) { Copy-Item $legacy (Join-Path $cfgDir 'visuals.cfg'); Write-Host "  + config\visuals.cfg（由旧 visuals.json 转换）" }
}

# 测试说明
$readme = Join-Path $dist '测试说明.txt'
if (Test-Path $readme) {
    Copy-Item $readme (Join-Path $stage '测试说明.txt')
    Write-Host "  + 测试说明.txt"
}

# ---------- 6. 压缩 ----------
Write-Host ""
Write-Host "[3/3] 压缩..." -ForegroundColor Yellow
$zip = Join-Path $dist "JinMod-$version.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -Force
Remove-Item $stage -Recurse -Force

$size = [math]::Round((Get-Item $zip).Length / 1KB, 1)
Write-Host ""
Write-Host "=== 打包完成 ===" -ForegroundColor Green
Write-Host "文件: $zip"
Write-Host "大小: $size KB"
Write-Host ""
Write-Host "把这个 zip 发给测试者即可。对方需要先装 BaseLib。" -ForegroundColor DarkGray
Write-Host "（改版本号：编辑根目录 JinMod.json 里的 version 字段）" -ForegroundColor DarkGray
Read-Host "按回车关闭"
