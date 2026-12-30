@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
title Flight Assist 0.5.44 - Crew Link
echo.
echo   FLIGHT ASSIST   /   CREW LINK   /   UBUNTU
echo.
echo   Zuerst wird nur der Server geprueft.
echo   SSH-Passwort nur in der SSH-Abfrage eingeben. Keine Codes verschicken.
echo   Bei neuer SSH-Hostkennung vorher mit dem Anbieter abgleichen.
echo.
set "SSH=%SystemRoot%\System32\OpenSSH\ssh.exe"
set "SCP=%SystemRoot%\System32\OpenSSH\scp.exe"
if not exist "%SSH%" goto missing
if not exist "%SCP%" goto missing
set "FA_USER="
set "FA_SERVER="
set "FA_PORT=22"
set /p "FA_USER=SSH-Benutzer: "
set /p "FA_SERVER=Serveradresse (IPv4 oder DNS-Name): "
set /p "FA_PORT=SSH-Port [22]: "
set FA_USER| "%SystemRoot%\System32\findstr.exe" /r /x "FA_USER=[a-zA-Z0-9_][a-zA-Z0-9_.-]*" >nul || goto invalid
set FA_SERVER| "%SystemRoot%\System32\findstr.exe" /r /x "FA_SERVER=[a-zA-Z0-9][a-zA-Z0-9.-]*" >nul || goto invalid
set FA_PORT| "%SystemRoot%\System32\findstr.exe" /r /x "FA_PORT=[0-9][0-9]*" >nul || goto invalid
set "DEST=%FA_USER%@%FA_SERVER%"
set "STAGE=crewlink-0544-%RANDOM%-%RANDOM%"
echo.
echo   1 / System, bestehender Dienst und TCP 38441
"%SSH%" -p %FA_PORT% %DEST% "set -e; uname -m; grep PRETTY_NAME /etc/os-release; grep -qx ID=ubuntu /etc/os-release; case $(uname -m) in x86_64|amd64|arm64|aarch64) true ;; *) echo 'CPU nicht unterstuetzt'; exit 2 ;; esac; test -d /run/systemd/system; command -v ss; command -v sha256sum; if test -e /etc/systemd/system/flightassist-crew.service; then echo 'Dienst vorhanden'; systemctl is-active flightassist-crew; exit 20; fi; if ss -H -ltn 'sport = :38441' | grep -q .; then echo 'TCP 38441 belegt'; exit 21; fi; echo 'TCP 38441 frei'"
if errorlevel 21 goto error
if errorlevel 20 goto already
if errorlevel 1 goto error
echo.
echo   2 / Dateien in ein neues privates Verzeichnis auf %FA_SERVER% kopieren
choice /c JN /n /m "   Jetzt hochladen und pruefen? [J/N] "
if errorlevel 2 goto done
"%SSH%" -p %FA_PORT% %DEST% "umask 077; mkdir %STAGE%" || goto error
"%SCP%" -P %FA_PORT% -r linux-x64 linux-arm64 installieren.sh start.sh flightassist-crew.service ANLEITUNG.md LICENSE NOTICE MIETSERVER.cmd SHA256SUMS.txt %DEST%:%STAGE%/ || goto error
echo.
echo   3 / Dateien und Architektur pruefen. Installation erst nach Bestaetigung.
echo   Erreichbare Adresse bei der Installation in der Regel %FA_SERVER%
"%SSH%" -t -p %FA_PORT% %DEST% "cd %STAGE% && chmod 755 linux-*/FlightAssist-CrewServer && bash installieren.sh --check && bash installieren.sh --dialog" || goto error
goto done
:already
echo Dienst ist aktiv. Es wird nichts ueberschrieben.
echo Den eigenen Leitungscode bei Bedarf in der SSH-Konsole erneuern.
echo Anleitung im Ordner unter ANLEITUNG.md.
goto done
:missing
echo Windows OpenSSH-Client fehlt. Alternativ ANLEITUNG.md verwenden.
goto done
:invalid
echo Bitte Benutzername, IPv4 oder DNS-Name und numerischen Port pruefen.
goto done
:error
echo.
echo Pruefung oder Einrichtung abgebrochen. Die letzte Fehlermeldung beachten.
echo Falls bereits hochgeladen, liegen die Dateien im Benutzerordner unter %STAGE%.
:done
popd
pause
