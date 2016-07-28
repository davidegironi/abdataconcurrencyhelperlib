@echo off

rem Copy the latest Release to the dropbox folder
rem Copyright (c) Davide Gironi, 2014

rem load config
if not exist config.dropbox-publishlastestrelease.bat exit
call config.dropbox-publishlastestrelease.bat

rem search the newest SRC and BIN
set NEWSESTSRC=
set NEWSESTBIN=
set NEWSESTDBG=
set NEWESTRELEASEDIR=
for /f "delims=" %%a in ('dir /b /ad-h /t:c /od "%RELEASEDIR%"') do (
	set NEWESTRELEASEDIR=%%a
)
if not ["%NEWESTRELEASEDIR%"] == [] (
	for /f "tokens=*" %%b in ('dir /b /od "%RELEASEDIR%\%NEWESTRELEASEDIR%\%SOLUTIONNAME%-src_*.zip"') do (
		set NEWSESTSRC=%RELEASEDIR%\%NEWESTRELEASEDIR%\%%b
	)
	for /f "tokens=*" %%b in ('dir /b /od "%RELEASEDIR%\%NEWESTRELEASEDIR%\%SOLUTIONNAME%-bin_*.zip"') do (
		set NEWSESTBIN=%RELEASEDIR%\%NEWESTRELEASEDIR%\%%b
	)
	for /f "tokens=*" %%b in ('dir /b /od "%RELEASEDIR%\%NEWESTRELEASEDIR%\%SOLUTIONNAME%-dbg_*.zip"') do (
		set NEWSESTDBG=%RELEASEDIR%\%NEWESTRELEASEDIR%\%%b
	)
)

if not ["%NEWSESTSRC%"] == [] (
	if not ["%NEWSESTBIN%"] == [] (
		echo %NEWSESTSRC%
		echo %NEWSESTBIN%
		
		rem remove all the destinatin dir files
		for /d %%p in ("%DROPBOXPATH%\*") do rmdir "%%p" /s /q
		del /q "%DROPBOXPATH%"
		
		rem copy new files to destination
		copy "%NEWSESTSRC%" "%DROPBOXPATH%"
		copy "%NEWSESTBIN%" "%DROPBOXPATH%"
	)
)

if not ["%NEWSESTDBG%"] == [] (
	echo %NEWSESTDBG%
		
	rem copy new files to destination
	copy "%NEWSESTDBG%" "%DROPBOXPATH%"
)
