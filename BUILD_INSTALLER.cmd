@echo off
setlocal
cd /d "%~dp0"
set "ISCC="
for /f "delims=" %%i in ('where ISCC.exe 2^>nul') do set "ISCC=%%i"
for %%i in ("%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" "%LocalAppData%\Programs\Inno Setup 6\ISCC.exe" "%ProgramFiles%\Inno Setup 6\ISCC.exe") do if exist "%%~i" set "ISCC=%%~i"
for %%i in ("%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe" "%LocalAppData%\Programs\Inno Setup 7\ISCC.exe" "%ProgramFiles%\Inno Setup 7\ISCC.exe") do if exist "%%~i" set "ISCC=%%~i"
if not defined ISCC (
 echo Bitte zuerst Inno Setup 6.3 oder neuer installieren. https://jrsoftware.org/isdl.php
 pause
 exit /b 1
)
set "STAGE=%TEMP%\CLIN-publish-%RANDOM%-%RANDOM%"
if exist "%STAGE%" exit /b 1
call BUILD_WINDOWS.cmd setup
if errorlevel 1 exit /b 1
"%ISCC%" "/DPublishRoot=%STAGE%" Setup.iss
if errorlevel 1 (
 echo Fehler beim Erstellen des Installers.
 pause
 exit /b 1
)
if exist "%STAGE%\CLIN.FlightAssist.exe" rmdir /s /q "%STAGE%"
powershell.exe -NoProfile -Command "$f='Installer\CLIN-Flight-Assist-0.5.10-Setup.exe'; (Get-FileHash -Algorithm SHA256 $f).Hash | Set-Content -Encoding ASCII ($f+'.sha256')"
start "" "%~dp0Installer"
pause
