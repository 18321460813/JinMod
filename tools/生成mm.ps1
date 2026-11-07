# 把「如月琴恩-设计导图.md」的大纲转换成 FreeMind 的 .mm 文件
# 用法：在 C:\dev\JinMod 下执行  powershell -ExecutionPolicy Bypass -File tools\生成mm.ps1
# 规则：# 根节点  ## 一级分支  ### 二级分支  - 叶子节点

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$mdPath = Join-Path $root 'docs\如月琴恩-设计导图.md'
$mmPath = Join-Path $root 'docs\如月琴恩-设计导图.mm'

if (-not (Test-Path $mdPath)) { throw "找不到 $mdPath" }

function Esc([string]$t) {
    return $t.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;').Replace('"', '&quot;')
}

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('<map version="1.0.1">')

$h1Open = $false
$h2Open = $false
$rootOpen = $false
$count = 0

foreach ($line in (Get-Content $mdPath -Encoding UTF8)) {
    $t = $line.TrimEnd()

    if ($t -match '^#\s+(.+)$') {
        $text = $Matches[1].Trim()
        [void]$sb.AppendLine("<node TEXT=`"$(Esc $text)`">")
        $rootOpen = $true
        $count++
    }
    elseif ($t -match '^##\s+(.+)$') {
        $text = $Matches[1].Trim()
        if ($h2Open) { [void]$sb.AppendLine('</node>'); $h2Open = $false }
        if ($h1Open) { [void]$sb.AppendLine('</node>'); $h1Open = $false }
        [void]$sb.AppendLine("<node TEXT=`"$(Esc $text)`">")
        $h1Open = $true
        $count++
    }
    elseif ($t -match '^###\s+(.+)$') {
        $text = $Matches[1].Trim()
        if ($h2Open) { [void]$sb.AppendLine('</node>'); $h2Open = $false }
        [void]$sb.AppendLine("<node TEXT=`"$(Esc $text)`">")
        $h2Open = $true
        $count++
    }
    elseif ($t -match '^-\s+(.+)$') {
        $text = $Matches[1].Trim()
        [void]$sb.AppendLine("<node TEXT=`"$(Esc $text)`"/>")
        $count++
    }
}

if ($h2Open) { [void]$sb.AppendLine('</node>') }
if ($h1Open) { [void]$sb.AppendLine('</node>') }
[void]$sb.AppendLine('</node>')
[void]$sb.AppendLine('</map>')

$utf8 = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText($mmPath, $sb.ToString(), $utf8)

# 校验生成的 XML
[xml]$check = Get-Content $mmPath -Raw -Encoding UTF8
Write-Host "已生成: $mmPath"
Write-Host "节点数: $($check.SelectNodes('//node').Count)"
