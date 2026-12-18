@echo off
:: =============================================================================
:: uninstall-service.bat — Stop and remove the HighlightMCP Windows service.
:: Must be run as Administrator.
:: =============================================================================
setlocal

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] This script must be run as Administrator.
    pause
    exit /b 1
)

set "SERVICE_NAME=HighlightMCP"

echo.
echo =============================================
echo   HighlightMCP — Uninstall Windows Service
echo =============================================
echo.

sc query "%SERVICE_NAME%" >nul 2>&1
if %errorLevel% neq 0 (
    echo [WARN] Service "%SERVICE_NAME%" is not installed. Nothing to do.
    pause
    exit /b 0
)

:: Stop first if running
echo [INFO] Stopping service (if running)...
sc stop "%SERVICE_NAME%" >nul 2>&1
timeout /t 3 /nobreak >nul

echo [INFO] Removing service: %SERVICE_NAME%
sc delete "%SERVICE_NAME%"

if %errorLevel% neq 0 (
    echo [ERROR] Failed to delete service. It may still be stopping. Try again in a few seconds.
    pause
    exit /b 1
)

echo.
echo [SUCCESS] Service "%SERVICE_NAME%" has been removed.
echo.
pause
