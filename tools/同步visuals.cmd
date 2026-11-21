@echo off
chcp 65001 >nul
title JinMod - 回填 visuals.json
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0同步visuals.ps1"
pause
