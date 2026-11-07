@echo off
chcp 65001 >nul
title JinMod - Package
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0tools\打包.ps1"
