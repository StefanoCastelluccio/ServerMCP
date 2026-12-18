@echo off
:: =============================================================================
:: build-publish.bat — Build and publish HighlightMCP as a self-contained
:: Windows x64 executable to the .\publish\ folder.
:: Run this before installing the service.
:: =============================================================================
setlocal

set "SCRIPT_DIR=%~dp0"
set "ROOT_DIR=%SCRIPT_DIR%.."
set "PROJECT=%ROOT_DIR%\src\HighlightMCP\HighlightMCP.csproj"
set "OUTPUT=%ROOT_DIR%\publish"

echo.
echo =============================================
echo   HighlightMCP — Build and Publish
echo =============================================
echo.

:: Check .NET SDK
dotnet --version >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] .NET SDK not found. Please install .NET 8 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [INFO] Publishing self-contained Windows x64 executable...
echo [INFO] Output directory: %OUTPUT%
echo.

dotnet publish "%PROJECT%" ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    --output "%OUTPUT%" ^
    /p:PublishSingleFile=true ^
    /p:IncludeNativeLibrariesForSelfExtract=true

if %errorLevel% neq 0 (
    echo.
    echo [ERROR] Build failed. Check the output above for details.
    pause
    exit /b 1
)

echo.
echo [SUCCESS] Published to: %OUTPUT%
echo.
echo Next step: Run scripts\install-service.bat (as Administrator)
echo.
pause
