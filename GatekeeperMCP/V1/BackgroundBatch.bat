@echo off

REM Genera timestamp nel formato ggmmyyyy-hhMMss

set "timestamp=%date:~7,2%%date:~4,2%%date:~10,4%-%time:~0,2%%time:~3,2%%time:~6,2%"

REM Rimuove eventuali spazi nelle ore (es. ' 9')
set "timestamp=%timestamp: =0%"

REM Path log basato sul timestamp
set "logfile=C:\CAST\EngineeringMCP\Log\%timestamp%-output.log"

echo Avvio programma, output > "%logfile%"

cd C:\CAST\EngineeringMCP

npm start > "%logfile%" 2>&1