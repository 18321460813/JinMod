import io
script = r'''# ============================================
# 首次推送到 GitHub
# 前置条件：已在 GitHub 上创建好「空仓库」（不要勾 README / .gitignore / license）
# 用法：右键此文件 → 使用 PowerShell 运行
# ============================================
Set-Location "C:\dev\JinMod"

$git = "C:\Program Files\Git\cmd\git.exe"
if (-not (Test-Path $git)) { $git = "git" }

Write-Host "=== 推送到 GitHub ===" -ForegroundColor Cyan

# 1) 用户名：可以只填用户名，也可以直接粘贴仓库地址，脚本会自动截取
$input_name = Read-Host "你的 GitHub 用户名（或直接粘贴仓库地址）"
if ([string]::IsNullOrWhiteSpace($input_name)) {
    Write-Host "用户名不能为空。" -ForegroundColor Red
    exit 1
}
$username = $input_name.Trim()
$username = $username -replace '^https?://github\.com/', ''
$username = $username -replace '/.*$', ''
$username = $username -replace '^@', ''

$input_repo = Read-Host "仓库名（直接回车 = JinMod）"
if ([string]::IsNullOrWhiteSpace($input_repo)) { $input_repo = "JinMod" }
$repo = $input_repo.Trim()

$url = "https://github.com/$username/$repo.git"
Write-Host "`n远程地址: $url`n" -ForegroundColor Cyan

# 2) 重设远程地址
& $git remote remove origin 2>$null | Out-Null
& $git remote add origin $url

# 3) 分支统一为 main
& $git branch -M main

# 4) 清理误提交的 Python 缓存（忽略报错：没有这个目录也没关系）
& $git rm -r --cached tools/__pycache__ 2>$null | Out-Null

# 5) 提交未提交的改动
& $git add -A
$pending = & $git status --porcelain
if ($pending) {
    & $git commit -m "忽略 Python 缓存与系统文件"
    Write-Host "已提交本地改动。" -ForegroundColor Green
}

# 6) 推送
Write-Host "`n开始推送（首次会弹出浏览器要求登录并授权）..." -ForegroundColor Yellow
& $git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n=== 推送成功 ===" -ForegroundColor Green
    Write-Host "仓库地址: https://github.com/$username/$repo" -ForegroundColor Green
    Write-Host "接下来：Settings → Collaborators → Add people 邀请协作者" -ForegroundColor Cyan
} else {
    Write-Host "`n=== 推送失败 ===" -ForegroundColor Red
    Write-Host "把上面的红色报错复制给助手。" -ForegroundColor Red
}

Read-Host "`n按回车关闭"
'''
p = r"C:\dev\JinMod\推送到GitHub.ps1"
io.open(p, "w", encoding="utf-8-sig", newline="\r\n").write(script)
print("已生成:", p)
# 校验 BOM
raw = open(p, "rb").read(3)
print("BOM:", raw.hex(), "(efbbbf = 正确)")