@echo off
chcp 65001 >nul
title JinMod - 热重载 visuals.json
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0热重载visuals.ps1"
pause
