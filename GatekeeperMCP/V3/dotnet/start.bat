@echo off
setlocal

:: ============================================================
::  CAST Gatekeeper MCP Server - Start Service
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

echo Starting %SERVICE_NAME%...
sc start "%SERVICE_NAME%"

if errorlevel 1 (
    echo ERROR: Failed to start service. Is it installed?
    exit /b 1
)

timeout /t 2 /nobreak >nul
sc query "%SERVICE_NAME%"

endlocal
