@echo off

rem Copy License folder from solution folder to a destination path
rem Copyright (c) Davide Gironi, 2014

rem load config
if not exist config.copylicense.bat exit
call config.copylicense.bat

rem config parameters
set DESTPATH=Working\Bin\License\
set LICENSEFOLDER=..\..\%SOLUTIONNAME%\License

rem copy
xcopy %LICENSEFOLDER% %DESTPATH% /s /e /y

exit
