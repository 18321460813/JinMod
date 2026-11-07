# 打包「素材包」：给合作开发动作的人
# 用法：双击根目录的 打包素材.cmd，或执行 powershell -ExecutionPolicy Bypass -File tools\打包素材.ps1

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

Write-Host "=== 如月琴恩 Mod 素材包 ===" -ForegroundColor Cyan
Write-Host ""

# ---------- 1. 版本号 ----------
$manifest = Join-Path $root 'JinMod.json'
$version = (Get-Content $manifest -Raw -Encoding UTF8 | ConvertFrom-Json).version
if (-not $version) { $version = 'v0.0.0' }
Write-Host "版本: $version"

# ---------- 2. 准备目录 ----------
$dist = Join-Path $root 'dist'
if (-not (Test-Path $dist)) { New-Item -ItemType Directory -Path $dist | Out-Null }

$stage = Join-Path $dist '_stage_assets'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
$pkg = Join-Path $stage "JinMod-素材-$version"
New-Item -ItemType Directory -Force -Path $pkg | Out-Null

function Copy-Dir($src, $dstRel, $label) {
    if (-not (Test-Path $src)) { Write-Host "  跳过（不存在）: $label" -ForegroundColor DarkGray; return }
    $dst = Join-Path $pkg $dstRel
    New-Item -ItemType Directory -Force -Path $dst | Out-Null
    Copy-Item (Join-Path $src '*') $dst -Recurse -Force
    $n = (Get-ChildItem $dst -Recurse -File | Measure-Object).Count
    Write-Host "  + $dstRel  ($n 个文件)"
}

Write-Host ""
Write-Host "[1/3] 收集素材..." -ForegroundColor Yellow

# 成品帧 + 元数据
Copy-Dir (Join-Path $root 'JinMod\images\charui\anim') 'anim' '成品帧'

# 原始解包素材
$ref = Join-Path $root 'art_src\reference'
Copy-Dir (Join-Path $ref 'jin\actions') 'raw\actions' 'BBCF 原始动作帧'
Copy-Dir (Join-Path $ref 'jin\action_sheets') 'raw\action_sheets' '动作序列图'
Copy-Dir (Join-Path $ref 'jin\effects') 'raw\effects' '特效帧'
Copy-Dir (Join-Path $ref 'jin\effects_sheets') 'raw\effects_sheets' '特效序列图'

# 生成脚本（只挑正式工具，不带 _ 开头的临时脚本）
$toolsDst = Join-Path $pkg 'tools'
New-Item -ItemType Directory -Force -Path $toolsDst | Out-Null
$toolFiles = @(
    'hip_sprite_extract.py', 'hip_extract.py', 'pac_extract.py',
    'make_anim_frames.py', 'make_idle_frames.py', 'make_attack_frames.py',
    'make_overload_frames.py', 'make_victory_frames.py',
    'make_action_sheets.py', 'contact_sheet.py',
    'make_icons.py', 'make_relic_icon.py', 'make_bg.py',
    'shrink_refs.py', 'extract_pdf_images.py', '切图.py'
)
$copied = 0
foreach ($t in $toolFiles) {
    $p = Join-Path $root "tools\$t"
    if (Test-Path $p) { Copy-Item $p $toolsDst; $copied++ }
}
Write-Host "  + tools  ($copied 个脚本)"

# 配置
$visuals = Join-Path (Join-Path $root '..\..') ''
$gameVisuals = $null
try {
    $reg = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 2868840' -ErrorAction SilentlyContinue).InstallLocation
    if ($reg) { $gameVisuals = Join-Path $reg 'mods\JinMod\visuals.json' }
} catch { }
if (-not $gameVisuals -or -not (Test-Path $gameVisuals)) {
    $gameVisuals = 'D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json'
}
if (Test-Path $gameVisuals) {
    Copy-Item $gameVisuals (Join-Path $pkg 'visuals.json')
    Write-Host "  + visuals.json"
}

# ---------- 3. 说明文档 ----------
Write-Host ""
Write-Host "[2/3] 写说明..." -ForegroundColor Yellow

$readme = @"
如月琴恩 Mod —— 立绘素材包 $version
=====================================

这个包给需要开发/修改战斗立绘动作的人使用。

目录结构
--------
anim\                 当前游戏里使用的成品帧（PNG，含 anims.json / offsets.json）
raw\actions\          BBCF 解出来的原始动作帧（每个动作一组，按 jnXXX_YY 命名）
raw\action_sheets\    每个动作拼成一张横向序列图，方便挑选帧
raw\effects\          特效帧（冰刃、雪花、斩击轨迹等）
raw\effects_sheets\   特效序列图
tools\                生成脚本
visuals.json          立绘参数（位置/缩放/速度），可直接编辑


关键规则（改之前务必读）
------------------------
1. 画布固定为 1333 x 768，缩放 1.5736
   这个尺寸是所有动作共享的；改了画布，其它动作的位置全会错位。

2. 摆放规则
   - 横向：每帧的「脚掌中心」对齐画布水平中心（约 x=666）
   - 纵向：内容底边对齐 y = 738（画布高 768 - 边距 30）
   - 最后整帧水平镜像（游戏里朝右）

3. 不要改这些文件，否则会影响其它动作
   anims.json  里的 scale / canvas
   visuals.json 里其它动作的参数


怎么做一个新动作
----------------
1. 在 raw\action_sheets\ 里挑一个动作（比如 jn200 = 轻攻击）
2. 参考 tools\make_attack_frames.py 写一个新的生成脚本：
   - PREFIX 改成你的动作编号
   - FRAME_COUNT 改成要用的帧数
   - 其余（画布、缩放、脚掌对齐、镜像）都照抄
3. 运行脚本，它会把 attack_00.png ... 写进 anim\
4. 在游戏代码里注册（anim 列表 + 触发时机），然后重新编译

依赖：Python 3 + Pillow。脚本里 GAME 路径要改成你自己电脑上 BBCF 的安装位置。


"@
Set-Content -Path (Join-Path $pkg 'README.txt') -Value $readme -Encoding UTF8
Write-Host "  + README.txt"

# ---------- 4. 压缩 ----------
Write-Host ""
Write-Host "[3/3] 压缩..." -ForegroundColor Yellow

$zip = Join-Path $dist "JinMod-素材-$version.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $pkg '*') -DestinationPath $zip -Force
Remove-Item $stage -Recurse -Force

$size = [math]::Round((Get-Item $zip).Length / 1MB, 1)
Write-Host ""
Write-Host "=== 打包完成 ===" -ForegroundColor Green
Write-Host "文件: $zip"
Write-Host "大小: $size MB"
Write-Host ""
Write-Host "提示：这个包含 BBCF 解包素材，只发给合作开发者，不要公开传播。" -ForegroundColor DarkYellow
Read-Host "按回车关闭"
