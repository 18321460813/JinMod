@echo off
chcp 65001 >nul
cd /d "%~dp0"

tasklist /FI "IMAGENAME eq SlayTheSpire2.exe" 2>nul | find /I "SlayTheSpire2.exe" >nul
if not errorlevel 1 (
    echo [提示] 检测到游戏正在运行，先关闭它...
    taskkill /IM SlayTheSpire2.exe /F >nul 2>&1
    timeout /t 2 /nobreak >nul
)

echo [1/1] 编译并部署到 mods 目录...
dotnet build
if errorlevel 1 (
    echo.
    echo [失败] 编译未通过，请把上面的错误信息发给助手。
    pause
    exit /b 1
)

echo.
echo [完成] 已部署到 D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\
pause
