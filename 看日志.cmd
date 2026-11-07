@echo off
chcp 65001 >nul
title StS2 Log Viewer
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0看日志.ps1"
