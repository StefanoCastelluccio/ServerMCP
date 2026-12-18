@echo off
rem Start the Highlight MCP Server service (run as Administrator).
setlocal EnableExtensions
cd /d "%~dp0"
net session >nul 2>&1
if errorlevel 1 (
  echo [ERROR] Administrator rights are required.
  exit /b 1
)
if not exist "highlight-mcp-service.exe" (
  echo [ERROR] Service not installed. Run install.bat first.
  exit /b 1
)
"highlight-mcp-service.exe" start
if errorlevel 1 (
  echo [ERROR] Could not start the service. See logs\ for details.
  exit /b 1
)
echo [INFO] Waiting for the MCP endpoint ...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ok=$false; 1..30 | ForEach-Object { try { $r=Invoke-WebRequest -UseBasicParsing -Uri 'http://127.0.0.1:8765/actuator/health' -TimeoutSec 2; if($r.StatusCode -eq 200){$ok=$true; break} } catch { Start-Sleep -Seconds 1 } }; if($ok){Write-Host '[OK] Highlight MCP Server is up: http://127.0.0.1:8765/mcp'} else {Write-Host '[WARN] Health check did not answer on port 8765 (custom port? still starting? see logs\).'}"
exit /b 0
