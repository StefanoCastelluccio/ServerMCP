@echo off
rem ===========================================================================
rem  Install the Highlight MCP Server as a Windows service (auto-start).
rem  Usage:  install.bat [/nostart]
rem  Must be run from an elevated (Administrator) prompt.
rem ===========================================================================
setlocal EnableExtensions
cd /d "%~dp0"

set "SVC_EXE=highlight-mcp-service.exe"
set "WINSW_VERSION=2.12.0"
set "WINSW_URL=https://github.com/winsw/winsw/releases/download/v%WINSW_VERSION%/WinSW-x64.exe"

net session >nul 2>&1
if errorlevel 1 (
  echo [ERROR] Administrator rights are required. Right-click and choose "Run as administrator".
  exit /b 1
)

echo ... Admin OK

if not exist "highlight-mcp-server.jar" (
  echo [ERROR] highlight-mcp-server.jar not found in %~dp0
  echo         Build it with build.bat, or unzip the distribution package and run install.bat from there.
  exit /b 1
)

echo ... JAR OK

rem ---- locate Java 25+ -------------------------------------------------------
set "JAVA_EXE="
if defined JAVA_HOME if exist "%JAVA_HOME%\bin\java.exe" set "JAVA_EXE=%JAVA_HOME%\bin\java.exe"
if not defined JAVA_EXE (
  for /f "delims=" %%J in ('where java 2^>nul') do if not defined JAVA_EXE set "JAVA_EXE=%%J"
)
if not defined JAVA_EXE (
  echo [ERROR] Java 25 or later was not found. Install a JRE/JDK 25+ and set JAVA_HOME, then retry.
  exit /b 1
)

echo ... Java OK

set "JV="
set "JAVA_VERSION_FILE=%TEMP%\java_version_%RANDOM%.tmp"

powershell.exe -NoProfile -Command "$line = (& '%JAVA_EXE%' -version 2>&1)[0]; $version = ($line -split '\"')[1]; Set-Content -Path '%JAVA_VERSION_FILE%' -Value $version -NoNewline"

set /p JV=<"%JAVA_VERSION_FILE%"

del /q "%JAVA_VERSION_FILE%"

echo JV=[%JV%]

for /f "delims=." %%M in ("%JV%") do set "JMAJOR=%%M"
if "%JMAJOR%"=="1" (
  echo [ERROR] Java %JV% is too old. Java 25 or later is required.
  exit /b 1
)
if not defined JMAJOR (
    echo [ERROR] Cannot determine Java version.
    exit /b 1
)
if %JMAJOR% LSS 25 (
  echo [ERROR] Java %JV% is too old. Java 25 or later is required.
  exit /b 1
)
echo [INFO] Using Java %JV% : %JAVA_EXE%

rem ---- WinSW wrapper (service host) ------------------------------------------
if not exist "%SVC_EXE%" (
  if exist "winsw.exe" (
    copy /y "winsw.exe" "%SVC_EXE%" >nul
  ) else (
    echo [INFO] Downloading WinSW %WINSW_VERSION% from GitHub ...
    powershell -NoProfile -ExecutionPolicy Bypass -Command "[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; Invoke-WebRequest -UseBasicParsing -Uri '%WINSW_URL%' -OutFile '%SVC_EXE%'"
    if errorlevel 1 (
      echo [ERROR] Download failed. Download WinSW-x64.exe manually from
      echo         %WINSW_URL%
      echo         save it next to this script as winsw.exe and run install.bat again.
      exit /b 1
    )
  )
)

rem ---- configuration ---------------------------------------------------------
if not exist "config" mkdir "config"
if not exist "logs" mkdir "logs"
if not exist "config\application.yml" (
  if exist "config\application.yml.example" (
    copy /y "config\application.yml.example" "config\application.yml" >nul
    echo [INFO] Created config\application.yml from the example. EDIT IT to set your Highlight token.
  )
)
findstr /r /c:"^ *token: *[A-Za-z0-9]" "config\application.yml" >nul 2>&1
if errorlevel 1 (
  findstr /r /c:"^ *username: *[A-Za-z0-9]" "config\application.yml" >nul 2>&1
  if errorlevel 1 echo [WARN] Could not detect Highlight credentials in config\application.yml ^(highlight.token or username/password^). Ignore if you set them with environment variables.
)

rem ---- service descriptor ----------------------------------------------------
set "JAVA_EXE_X=%JAVA_EXE%"
powershell -NoProfile -ExecutionPolicy Bypass -Command "(Get-Content -Raw -Encoding UTF8 'highlight-mcp-service.xml.template').Replace('@JAVA_EXE@', $env:JAVA_EXE_X) | Set-Content -Encoding UTF8 'highlight-mcp-service.xml'"
if errorlevel 1 (
  echo [ERROR] Could not generate highlight-mcp-service.xml
  exit /b 1
)

"%SVC_EXE%" status >nul 2>&1
"%SVC_EXE%" install
if errorlevel 1 (
  echo [ERROR] Service installation failed ^(already installed? run uninstall.bat first^).
  exit /b 1
)
echo [OK] Service "Highlight MCP Server" installed ^(startup: automatic, delayed^).

if /i "%~1"=="/nostart" (
  echo [INFO] Not started ^(/nostart^). Run start.bat when ready.
  exit /b 0
)
call "%~dp0start.bat"
exit /b %errorlevel%
