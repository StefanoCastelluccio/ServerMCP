@echo off
:: =============================================================================
:: stop-service.bat — Stop the HighlightMCP Windows service.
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
echo   HighlightMCP — Stop Service
echo =============================================
echo.

sc query "%SERVICE_NAME%" >nul 2>&1
if %errorLevel% neq 0 (
    echo [WARN] Service "%SERVICE_NAME%" is not installed.
    pause
    exit /b 0
)

echo [INFO] Stopping service: %SERVICE_NAME%
sc stop "%SERVICE_NAME%"

timeout /t 3 /nobreak >nul
sc query "%SERVICE_NAME%"
echo.
pause
