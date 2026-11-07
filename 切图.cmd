@echo off
chcp 65001 >nul
title JinMod Art Tool
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0tools\切图.ps1" %*
