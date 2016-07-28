@echo off

rem Backup an MSSQL database to a tsql file
rem Copyright (c) Davide Gironi, 2014
	
rem load config
if not exist config.db-backup.bat exit
call config.db-backup.bat

rem config parameters
set SQLCMD="Tools\SQLCmd\Binn\sqlcmd.exe"
set DESTPATH=Working\%1\_DBDump
set SERVERBACKUPFOLDER=%SQLREMOTEFOLDER%

rem set local backup folder
for /f "tokens=*" %%A in ('cd') do set HERE=%%A
if not exist "%HERE%\%DESTPATH%" (
	mkdir "%HERE%\%DESTPATH%"
)

rem set output file
set SQLFILE=%SQLDATABASE%.bak

rem delete previous backup
if exist "%SERVERBACKUPFOLDER%\%SQLFILE%" del "%SERVERBACKUPFOLDER%\%SQLFILE%"

rem set autentication mode
set OPTAUT=-E
if not "%SQLUSERNAME%"=="" (
	if not "%SQLPASSWORD%"=="" (
		set OPTAUT=-U "%SQLUSERNAME%" -P "%SQLPASSWORD%"
	)
)

rem run backup
%SQLCMD% -S %SQLHOSTNAME% %OPTAUT% -Q "BACKUP DATABASE %SQLDATABASE% TO DISK = N'%SQLFILE%' WITH NAME = N'%SQLDATABASE% Database Backup', INIT, NOSKIP;"

rem wait a little
timeout /t %SQLREMOTECOPYTIMEOUT%

rem copy to local folder
copy "%SERVERBACKUPFOLDER%\%SQLFILE%" "%HERE%\%DESTPATH%\%SQLFILE%"

rem purge server backup
if exist "%SERVERBACKUPFOLDER%\%SQLFILE%" del "%SERVERBACKUPFOLDER%\%SQLFILE%"

exit
