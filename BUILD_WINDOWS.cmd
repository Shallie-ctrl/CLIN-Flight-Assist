@echo off
setlocal
cd /d "%~dp0"
tasklist /FI "IMAGENAME eq CLIN.FlightAssist.exe" /NH | findstr /I /L /C:"CLIN.FlightAssist.exe" >nul
if not errorlevel 1 (
 echo Flight Assist laeuft noch. Bitte im Tray auf Beenden klicken und den Build neu starten.
 pause
 exit /b 1
)
where dotnet >nul 2>nul
if errorlevel 1 (
 echo .NET 8 SDK fehlt. Installiere das SDK von https://dotnet.microsoft.com/download/dotnet/8.0
 echo Danach diese Datei erneut starten.
 pause
 exit /b 1
)
dotnet --list-sdks
echo.
echo Starte automatische Regeltests...
dotnet run --project tests\Rules.Tests.csproj -c Release
if errorlevel 1 goto failed
echo.
echo Erstelle Windows x64 Anwendung. Erster Build benoetigt NuGet-Internetverbindung.
set "OUT=%~dp0App"
if /I "%~1"=="setup" if defined STAGE set "OUT=%STAGE%"
dotnet publish src\CLIN.FlightAssist.csproj -c Release -r win-x64 --self-contained true -o "%OUT%"
if errorlevel 1 goto failed
echo Fertig: "%OUT%"\CLIN.FlightAssist.exe
if /I "%~1"=="setup" exit /b 0
start "" "%~dp0App"
pause
exit /b 0
:failed
echo BUILD FEHLER. Bitte sende die Fehlermeldung an den Entwickler.
pause
exit /b 1
