@echo off
:: =============================================================================
:: start-service.bat — Start the HighlightMCP Windows service.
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
echo   HighlightMCP — Start Service
echo =============================================
echo.

sc query "%SERVICE_NAME%" >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] Service "%SERVICE_NAME%" is not installed.
    echo         Run install-service.bat first.
    pause
    exit /b 1
)

echo [INFO] Starting service: %SERVICE_NAME%
sc start "%SERVICE_NAME%"

if %errorLevel% neq 0 (
    echo [ERROR] Failed to start service. Check Windows Event Viewer for details.
    pause
    exit /b 1
)

:: Wait for service to be running
timeout /t 3 /nobreak >nul

sc query "%SERVICE_NAME%"
echo.
echo [INFO] MCP server should now be available at:
echo        http://localhost:5050/sse  (SSE endpoint)
echo        http://localhost:5050/health  (health check)
echo.
pause
