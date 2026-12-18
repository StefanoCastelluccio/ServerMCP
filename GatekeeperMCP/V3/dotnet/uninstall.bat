@echo off
setlocal

:: ============================================================
::  CAST Gatekeeper MCP Server - Uninstall Service
::  Must be run as Administrator.
::
::  IMPORTANT: keep SERVICE_NAME in sync with install.bat
:: ============================================================

set "SERVICE_NAME=CastGatekeeperMcp"

echo.
echo ============================================================
echo   CAST Gatekeeper MCP Server - Uninstall Service
echo ============================================================
echo.

net session >nul 2>&1
if errorlevel 1 (
    echo ERROR: Administrator privileges required.
    exit /b 1
)

:: Check the service exists
sc query "%SERVICE_NAME%" >nul 2>&1
if errorlevel 1 (
    echo Service "%SERVICE_NAME%" not found - nothing to remove.
    exit /b 0
)

echo Stopping service "%SERVICE_NAME%"...
sc stop "%SERVICE_NAME%" >nul 2>&1
timeout /t 5 /nobreak >nul

echo Deleting service "%SERVICE_NAME%"...
sc delete "%SERVICE_NAME%"

if errorlevel 1 (
    echo ERROR: Failed to delete service. It may still be stopping.
    echo Wait a few seconds and try again.
    exit /b 1
)

echo.
echo Service removed successfully.
echo.

endlocal
