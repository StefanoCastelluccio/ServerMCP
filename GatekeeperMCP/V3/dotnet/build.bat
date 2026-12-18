@echo off
setlocal

:: ============================================================
::  CAST Gatekeeper MCP Server - Build
::  Produces a self-contained Windows x64 single-file executable
::  in the  publish\  subfolder.
:: ============================================================

set "ROOT=%~dp0"
set "SRC=%ROOT%src"
set "OUT=%ROOT%publish"

echo.
echo ============================================================
echo   CAST Gatekeeper MCP Server - Build
echo ============================================================
echo.

:: Verify dotnet SDK is available
where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK not found. Install it from https://dot.net
    exit /b 1
)

echo Publishing to: %OUT%
echo.

dotnet publish "%SRC%\CastGatekeeperMcp.csproj" ^
    -c Release ^
    -r win-x64 ^
    --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:PublishReadyToRun=true ^
    -o "%OUT%"

if errorlevel 1 (
    echo.
    echo Build FAILED. Check errors above.
    exit /b 1
)

:: Copy configuration file
echo.
echo Copying configuration.conf to publish folder...
if exist "%ROOT%configuration.conf" (
    copy /y "%ROOT%configuration.conf" "%OUT%\configuration.conf" >nul
    echo   Done.
) else (
    echo   WARNING: configuration.conf not found - create it before installing.
)

echo.
echo ============================================================
echo   Build complete.  Output: %OUT%
echo.
echo   Next steps:
echo     1. Edit %OUT%\configuration.conf
echo        - Set baseUrl, authentication, http.port
echo     2. Run install.bat as Administrator
echo ============================================================
echo.

endlocal
