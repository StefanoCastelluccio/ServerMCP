@echo off
setlocal EnableDelayedExpansion

:: ============================================================
::  CAST Gatekeeper MCP Server - Install as Windows Service
::  Must be run as Administrator.
::
::  IMPORTANT: if you changed service.name in configuration.conf
::  update SERVICE_NAME below to match.
:: ============================================================

set "SERVICE_NAME=CastGatekeeperMcp"

:: ── Resolve paths ────────────────────────────────────────────
set "ROOT=%~dp0"
set "EXE=%ROOT%publish\castgatekeeper-mcp.exe"
set "CONF=%ROOT%publish\configuration.conf"

echo.
echo ============================================================
echo   CAST Gatekeeper MCP Server - Install Service
echo ============================================================
echo.

:: ── Require Administrator ────────────────────────────────────
net session >nul 2>&1
if errorlevel 1 (
    echo ERROR: Administrator privileges required.
    echo Right-click install.bat and choose "Run as administrator".
    exit /b 1
)

:: ── Verify executable exists ─────────────────────────────────
if not exist "%EXE%" (
    echo ERROR: Executable not found:
    echo   %EXE%
    echo Run build.bat first, then retry.
    exit /b 1
)

:: ── Verify configuration exists ──────────────────────────────
if not exist "%CONF%" (
    echo ERROR: Configuration not found:
    echo   %CONF%
    echo Edit configuration.conf and run build.bat first.
    exit /b 1
)

echo Service name : %SERVICE_NAME%
echo Executable   : %EXE%
echo.

:: ── Remove previous installation if present ──────────────────
sc query "%SERVICE_NAME%" >nul 2>&1
if not errorlevel 1 (
    echo Stopping existing service...
    sc stop "%SERVICE_NAME%" >nul 2>&1
    timeout /t 4 /nobreak >nul
    echo Removing existing service...
    sc delete "%SERVICE_NAME%"
    timeout /t 2 /nobreak >nul
)

:: ── Create service ────────────────────────────────────────────
echo Installing service...
sc create "%SERVICE_NAME%" ^
    binPath= "\"%EXE%\"" ^
    start= auto ^
    DisplayName= "CAST Gatekeeper MCP Server"

if errorlevel 1 (
    echo ERROR: Failed to create service.
    exit /b 1
)

:: ── Set description ───────────────────────────────────────────
sc description "%SERVICE_NAME%" ^
    "Provides CAST Dashboards data via Model Context Protocol (MCP)"

:: ── Set automatic restart on failure ─────────────────────────
:: Restart after 5s, 10s, 30s; reset failure count after 60s
sc failure "%SERVICE_NAME%" reset= 60 ^
    actions= restart/5000/restart/10000/restart/30000

:: ── Start the service ─────────────────────────────────────────
echo Starting service...
sc start "%SERVICE_NAME%"

if errorlevel 1 (
    echo WARNING: Service installed but failed to start.
    echo Check the log files in: %ROOT%publish\log\
    exit /b 1
)

echo.
echo ============================================================
echo   Service installed and started successfully.
echo.
echo   Status : sc query %SERVICE_NAME%
echo   Logs   : %ROOT%publish\log\
echo   Health : http://127.0.0.1:3100/health
echo ============================================================
echo.

endlocal
