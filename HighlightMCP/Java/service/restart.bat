@echo off
rem Restart the Highlight MCP Server service (run as Administrator). Use after editing config\application.yml.
setlocal EnableExtensions
cd /d "%~dp0"
call "%~dp0stop.bat"
call "%~dp0start.bat"
exit /b %errorlevel%
