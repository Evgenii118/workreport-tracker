@echo off
setlocal
title WorkReport Tracker Installer Builder
cd /d "%~dp0"

echo ==========================================
echo   WorkReport Tracker - Build Installer
echo ==========================================
echo.
echo This will build the Windows installer.
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\build-installer.ps1"

if errorlevel 1 (
    echo.
    echo Installer build failed.
    echo Check the messages above. Most often this means:
    echo 1. .NET SDK is not installed
    echo 2. Inno Setup 6 is not installed
    echo 3. One of the required project files is missing
    echo.
    pause
    exit /b 1
)

echo.
echo Installer created successfully.
echo Output: artifacts\installer\WorkReportTracker-Setup.exe
echo.
pause
