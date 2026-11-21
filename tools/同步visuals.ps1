# 把「mods\JinMod\visuals.json」（调参用的部署副本）回填到仓库根目录的 visuals.json。
# 仓库根目录那份才是权威：build 时它会覆盖 mods 副本。

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force -Path (Join-Path $game 'mods\JinMod\config') | Out-Null
$root = Split-Path $PSScriptRoot -Parent
$game = $null
foreach ($c in @(
    (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 2868840' -ErrorAction SilentlyContinue).InstallLocation,
    'D:\Steam\steamapps\common\Slay the Spire 2',
    'C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2'
)) {
    if ($c -and (Test-Path (Join-Path $c 'SlayTheSpire2.exe'))) { $game = $c; break }
}
if (-not $game) { Write-Host '找不到游戏目录' -ForegroundColor Red; exit 1 }

$deployed = Join-Path $game 'mods\JinMod\config\visuals.cfg'
$repo = Join-Path $root 'visuals.json'
if (-not (Test-Path $deployed)) { Write-Host "找不到部署副本: $deployed" -ForegroundColor Red; exit 1 }

$backup = Join-Path $root ('visuals.backup-{0:yyyyMMdd-HHmmss}.json' -f (Get-Date))
Copy-Item $repo $backup -Force
Copy-Item $deployed $repo -Force
Write-Host "已回填: $deployed" -ForegroundColor Green
Write-Host "      → $repo" -ForegroundColor Green
Write-Host "旧版本备份: $backup" -ForegroundColor DarkGray
