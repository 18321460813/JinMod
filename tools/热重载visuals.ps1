# 把仓库根目录的 visuals.json 直接拷到 mods\JinMod\（不编译），
# 然后在游戏里输 jinreload 就能应用新参数。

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

$src = Join-Path $root 'visuals.json'
$dst = Join-Path $game 'mods\JinMod\config\visuals.cfg'
Copy-Item $src $dst -Force
Write-Host "已拷贝: visuals.json → mods\JinMod\" -ForegroundColor Green
Write-Host "现在回游戏输 jinreload（不用重新编译）" -ForegroundColor Cyan
