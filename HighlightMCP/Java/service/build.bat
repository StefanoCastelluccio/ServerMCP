@echo off
rem Build the project with Maven (JDK 25+ and Maven 3.9+ required).
setlocal EnableExtensions
cd /d "%~dp0\.."
call mvn -B clean package
if errorlevel 1 (
  echo [ERROR] Build failed.
  exit /b 1
)
echo.
echo [OK] Distribution package: target\highlight-mcp-server-1.0.0-dist.zip
echo      Unzip it where the service should live, edit config\application.yml, then run install.bat as Administrator.
exit /b 0
