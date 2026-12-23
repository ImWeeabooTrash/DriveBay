@echo off
rem Double-click this file and it builds DriveBay.exe by itself. Nothing has to be installed: it uses what Windows 10 and 11
rem already have, plus the official Python, which it gets from python.org and checks. The finished file is in the folder "dist".
setlocal
cd /d "%~dp0"
title Building DriveBay
set "SYS=%SystemRoot%\System32"
set "WORK=build\work"
set "PYVER=3.14.10"
set "PYSUM=90905e64a840557d8c1bc4f5b74db3d7ee85e3ffb217611cac1c7813acea4159"
set "PYZIP=%WORK%\cache\python-%PYVER%-embed-amd64.zip"
echo.
echo   Building DriveBay. This takes a minute or two.
echo.
if not exist "build\build.py" goto :unzip
if not exist "app\engine\main.py" goto :unzip
if not exist "%WORK%\cache" mkdir "%WORK%\cache"
if exist "%PYZIP%" goto :check
echo Getting Python %PYVER% from python.org
"%SYS%\curl.exe" -sSfL --retry 3 -o "%PYZIP%.part" "https://www.python.org/ftp/python/%PYVER%/python-%PYVER%-embed-amd64.zip"
if errorlevel 1 goto :net
move /y "%PYZIP%.part" "%PYZIP%" >nul
:check
"%SYS%\certutil.exe" -hashfile "%PYZIP%" SHA256 | "%SYS%\findstr.exe" /i /x "%PYSUM%" >nul
if errorlevel 1 goto :sum
if exist "%WORK%\python" rmdir /s /q "%WORK%\python"
mkdir "%WORK%\python"
"%SYS%\tar.exe" -xf "%PYZIP%" -C "%WORK%\python"
if errorlevel 1 goto :fail
"%WORK%\python\python.exe" -B "build\build.py" %*
if errorlevel 1 goto :fail
echo.
echo   Done. Your file: dist\DriveBay.exe
echo.
if defined DRIVEBAY_NO_PAUSE exit /b 0
"%SystemRoot%\explorer.exe" /select,"%CD%\dist\DriveBay.exe"
pause
exit /b 0

:unzip
echo   Some files are missing next to BUILD.cmd. Unzip the whole download into a folder first, then start it from there.
goto :bad
:net
echo   Python could not be downloaded. Check the internet connection, then start this again.
goto :bad
:sum
del /q "%PYZIP%"
echo   The Python download was not the file it should be, so it was deleted. Start this again.
goto :bad
:fail
echo.
echo   It did not work. The reason is in the lines above.
:bad
echo.
if not defined DRIVEBAY_NO_PAUSE pause
exit /b 1
