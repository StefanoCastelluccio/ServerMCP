@echo off
setlocal

:: ============================================================
::  CAST Gatekeeper MCP Server - Stop Service
::  Must be run as Administrator.
::
::  IMPORTANT: keep SERVICE_NAME in sync with install.bat
:: ============================================================

set "SERVICE_NAME=CastGatekeeperMcp"

net session >nul 2>&1
if errorlevel 1 (
    echo ERROR: Administrator privileges required.
    exit /b 1
)

echo Stopping %SERVICE_NAME%...
sc stop "%SERVICE_NAME%"

if errorlevel 1 (
    echo ERROR: Failed to stop service. Is it running?
    exit /b 1
)

timeout /t 4 /nobreak >nul
sc query "%SERVICE_NAME%"

endlocal
