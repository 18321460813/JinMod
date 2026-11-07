@echo off
chcp 65001 >nul
title JinMod - Asset Pack
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0tools\打包素材.ps1"