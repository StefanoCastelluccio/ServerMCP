@echo off
:: =============================================================================
:: install-service.bat — Install HighlightMCP as a Windows service.
:: Must be run as Administrator.
:: Run build-publish.bat first to generate the executable.
:: =============================================================================
setlocal

:: --- Require elevation --------------------------------------------------
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] This script must be run as Administrator.
    echo         Right-click the script and select "Run as administrator".
    pause
    exit /b 1
)

:: --- Configuration -------------------------------------------------------
set "SERVICE_NAME=HighlightMCP"
set "SERVICE_DISPLAY=CAST Highlight MCP Server"
set "SERVICE_DESC=MCP (Model Context Protocol) server exposing CAST Highlight REST API tools for AI assistants and agentic systems. HTTP/SSE transport on port 5050."
set "SCRIPT_DIR=%~dp0"
set "EXE_PATH=%SCRIPT_DIR%..\publish\HighlightMCP.exe"

:: Resolve to absolute path
for %%i in ("%EXE_PATH%") do set "EXE_PATH=%%~fi"

echo.
echo =============================================
echo   HighlightMCP — Install Windows Service
echo =============================================
echo.

:: --- Check if executable exists -----------------------------------------
if not exist "%EXE_PATH%" (
    echo [ERROR] Executable not found: %EXE_PATH%
    echo         Run scripts\build-publish.bat first.
    pause
    exit /b 1
)

:: --- Check if service already exists ------------------------------------
sc query "%SERVICE_NAME%" >nul 2>&1
if %errorLevel% equ 0 (
    echo [WARN] Service "%SERVICE_NAME%" already exists.
    echo        Run uninstall-service.bat first to reinstall.
    pause
    exit /b 1
)

:: --- Install the service ------------------------------------------------
echo [INFO] Installing service: %SERVICE_NAME%
echo [INFO] Executable: %EXE_PATH%
echo.

sc create "%SERVICE_NAME%" ^
    binPath= "\"%EXE_PATH%\"" ^
    DisplayName= "%SERVICE_DISPLAY%" ^
    start= auto ^
    obj= "LocalSystem"

if %errorLevel% neq 0 (
    echo [ERROR] Failed to create service.
    pause
    exit /b 1
)

:: --- Set service description --------------------------------------------
sc description "%SERVICE_NAME%" "%SERVICE_DESC%"

:: --- Configure failure recovery (restart on failure) -------------------
sc failure "%SERVICE_NAME%" reset= 86400 actions= restart/5000/restart/10000/restart/30000

echo.
echo [SUCCESS] Service "%SERVICE_NAME%" installed successfully.
echo.
echo   Display name : %SERVICE_DISPLAY%
echo   Executable   : %EXE_PATH%
echo   Startup type : Automatic
echo.
echo IMPORTANT: Edit publish\appsettings.json to configure your Highlight
echo            credentials before starting the service.
echo.
echo Next step: Edit appsettings.json, then run start-service.bat
echo.
pause
