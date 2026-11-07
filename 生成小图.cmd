@echo off
chcp 65001 >nul
title JinMod - Sync Card Art
cd /d "%~dp0"
python "tools\sync_card_art.py"
if errorlevel 1 (
  echo.
  echo [FAILED] python not found or script error.
)
echo.
pause