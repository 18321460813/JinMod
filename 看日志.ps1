$ErrorActionPreference = 'SilentlyContinue'
$dir = Join-Path $env:APPDATA 'SlayTheSpire2\logs'
$log = Get-ChildItem $dir -Filter *.log | Sort-Object LastWriteTime -Descending | Select-Object -First 1

if (-not $log) {
    Write-Host "找不到日志目录: $dir" -ForegroundColor Red
    Write-Host "先启动一次游戏，日志就会生成。"
    Write-Host ""
    Read-Host "按回车关闭"
    exit
}

Write-Host "+--------------------------------------------------+" -ForegroundColor DarkCyan
Write-Host "|  杀戮尖塔2 日志（最新一次运行）                  |" -ForegroundColor Cyan
Write-Host "+--------------------------------------------------+" -ForegroundColor DarkCyan
Write-Host "文件: $($log.FullName)"
Write-Host "时间: $($log.LastWriteTime)    大小: $([math]::Round($log.Length/1kb,1)) KB"
Write-Host ""

$errs = Select-String -Path $log.FullName -Pattern 'ERROR|Exception' -Encoding UTF8 |
        Where-Object { $_.Line -notmatch 'leaked|never freed|still in use|ObjectDB' } |
        Select-Object -Last 25

if ($errs) {
    Write-Host "===== 错误 / 异常（最后 25 条）=====" -ForegroundColor Yellow
    $errs | ForEach-Object { Write-Host ("  行{0}: {1}" -f $_.LineNumber, $_.Line.Trim()) -ForegroundColor Red }
    Write-Host ""
} else {
    Write-Host "===== 这次运行没有报错 =====" -ForegroundColor Green
    Write-Host ""
}

Write-Host "===== 日志末尾 30 行 =====" -ForegroundColor Yellow
Get-Content $log.FullName -Encoding UTF8 -Tail 30 | ForEach-Object { Write-Host $_ }

Write-Host ""
Write-Host "提示: 这一段截图发给助手，比描述现象更快定位问题。" -ForegroundColor DarkGray
Read-Host "按回车关闭"
