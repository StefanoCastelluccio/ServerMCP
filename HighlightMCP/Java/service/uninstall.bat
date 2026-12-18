@echo off
rem ===========================================================================
rem  Stop and remove the Highlight MCP Server Windows service.
rem  Files (jar, config, logs) are left untouched. Run as Administrator.
rem ===========================================================================
setlocal EnableExtensions
cd /d "%~dp0"
net session >nul 2>&1
if errorlevel 1 (
  echo [ERROR] Administrator rights are required.
  exit /b 1
)
if not exist "highlight-mcp-service.exe" (
  echo [INFO] Nothing to uninstall ^(no service wrapper found^).
  exit /b 0
)
"highlight-mcp-service.exe" stop >nul 2>&1
"highlight-mcp-service.exe" uninstall
if errorlevel 1 (
  echo [ERROR] Uninstall failed. Close services.msc / Task Manager and retry.
  exit /b 1
)
echo [OK] Service removed. You can delete this folder if the server is no longer needed.
exit /b 0
