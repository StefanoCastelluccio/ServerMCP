@echo off
rem Show the Windows service state and the HTTP health of the MCP server.
setlocal EnableExtensions
cd /d "%~dp0"
if not exist "highlight-mcp-service.exe" (
  echo Service not installed.
  exit /b 1
)
echo Service state:
"highlight-mcp-service.exe" status
echo.
powershell -NoProfile -ExecutionPolicy Bypass -Command "try { $r=Invoke-WebRequest -UseBasicParsing -Uri 'http://127.0.0.1:8765/actuator/health' -TimeoutSec 3; Write-Host ('HTTP health: ' + $r.StatusCode + ' ' + $r.Content) } catch { Write-Host 'HTTP health: no answer on 127.0.0.1:8765' }"
exit /b 0
