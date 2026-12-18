@echo off
rem Stop the Highlight MCP Server service (run as Administrator).
setlocal EnableExtensions
cd /d "%~dp0"
net session >nul 2>&1
if errorlevel 1 (
  echo [ERROR] Administrator rights are required.
  exit /b 1
)
if not exist "highlight-mcp-service.exe" (
  echo [ERROR] Service not installed.
  exit /b 1
)
"highlight-mcp-service.exe" stop
if errorlevel 1 (
  echo [WARN] Stop returned an error ^(service already stopped?^).
  exit /b 1
)
echo [OK] Service stopped.
exit /b 0
