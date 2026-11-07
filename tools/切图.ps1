# 切图工具启动器：找到 Python 并运行 tools\切图.py
# 由根目录的 切图.cmd 调用

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

# 候选 Python 路径（第一个存在的就用）
$candidates = @(
    'C:\Users\冯四友\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe',
    "$env:LOCALAPPDATA\Programs\Python\Python312\python.exe",
    "$env:LOCALAPPDATA\Programs\Python\Python311\python.exe",
    'C:\Python312\python.exe',
    'C:\Python311\python.exe'
)

$python = $candidates | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1

if (-not $python) {
    $onPath = Get-Command python -ErrorAction SilentlyContinue
    if ($onPath) { $python = $onPath.Source }
}

if (-not $python) {
    Write-Host "找不到 Python。请把 python.exe 的完整路径加到 tools\切图.ps1 的候选列表里。" -ForegroundColor Red
    Read-Host "按回车关闭"
    exit 1
}

$script = Join-Path $root 'tools\切图.py'
if (-not (Test-Path $script)) {
    Write-Host "找不到 $script" -ForegroundColor Red
    Read-Host "按回车关闭"
    exit 1
}

$env:PYTHONIOENCODING = 'utf-8'
& $python $script @args
$code = $LASTEXITCODE

if ($code -ne 0) { Write-Host "" }
Read-Host "按回车关闭"
exit $code
