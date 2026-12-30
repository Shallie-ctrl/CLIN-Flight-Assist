@echo off
setlocal
set "VERSION="
set "BRANCH="
set "FA_SHA="
cd /d "%~dp0"
title Flight Assist - Deployment

for /f "delims=" %%v in ('powershell -NoProfile -Command "(Get-Content version.json -Raw | ConvertFrom-Json).version"') do set "VERSION=%%v"
if not defined VERSION goto failed

echo Flight Assist v%VERSION%

for /f "delims=" %%b in ('git branch --show-current') do set "BRANCH=%%b"
if not "%BRANCH%"=="main" goto failed
for /f "delims=" %%s in ('git status --porcelain') do goto dirty

git status --short
if errorlevel 1 goto failed

git fetch origin --tags
if errorlevel 1 goto failed

git show-ref --verify --quiet refs/tags/v%VERSION%
if not errorlevel 1 (
    echo Diese Version wurde bereits getaggt.
    pause
    exit /b 1
)

choice /C JN /M "Diese Version oeffentlich veroeffentlichen"
if errorlevel 2 exit /b 0

git diff --quiet
if errorlevel 1 goto dirty
git diff --cached --quiet
if errorlevel 1 goto dirty

for /f "delims=" %%h in ('git rev-parse --verify HEAD') do set "FA_SHA=%%h"
if not defined FA_SHA goto failed
git push origin main
if errorlevel 1 goto failed

echo Warte auf den Windows-Build fuer main. Bei einem Fehler wird kein Tag gesetzt.
rem BEGIN BUILD CHECK
powershell -NoProfile -NonInteractive -Command ^
 "$ErrorActionPreference='Stop';" ^
 "$rev=$env:FA_SHA; $remote=git remote get-url origin;" ^
 "if($LASTEXITCODE -ne 0 -or $remote -notmatch '^(?:https://github[.]com/|git@github[.]com:|ssh://git@github[.]com/)([a-zA-Z0-9_.-]+/[a-zA-Z0-9_.-]+?)(?:[.]git)?/?$'){throw 'GitHub-Remote unklar.'};" ^
 "$repo=$Matches[1]; $end=[DateTime]::UtcNow.AddMinutes(20); $waiting=0; $last='';" ^
 "while([DateTime]::UtcNow -lt $end){" ^
 "$raw=gh run list --repo $repo --workflow build.yml --event push --branch main --commit $rev --limit 1 --json headSha,headBranch,event,status,conclusion,url;" ^
 "if($LASTEXITCODE -ne 0){throw 'GitHub Actions konnte nicht abgefragt werden.'};" ^
 "$run=ConvertFrom-Json -InputObject ($raw -join ' ');" ^
 "if($run){" ^
 "if($run.headSha -ne $rev -or $run.headBranch -ne 'main' -or $run.event -ne 'push'){throw 'Falscher Build.'};" ^
 "if($last -ne $run.status){Write-Host $run.status $run.url; $last=$run.status};" ^
 "if($run.status -eq 'completed'){" ^
 "if($run.conclusion -ne 'success'){throw ('Windows-Build: '+$run.conclusion)};" ^
 "$tip=git ls-remote --exit-code origin refs/heads/main;" ^
 "if($LASTEXITCODE -ne 0 -or ($tip -split '\s+')[0] -ne $rev){throw 'main wurde inzwischen geaendert.'};" ^
 "Write-Host 'Windows-Build erfolgreich.'; exit 0}" ^
 "}else{$waiting++; if($waiting -ge 18){throw 'Kein passender Workflow gefunden.'}};" ^
 "Start-Sleep -Seconds 10}; throw 'Wartezeit abgelaufen.'"
rem END BUILD CHECK
if errorlevel 1 goto notbuilt

git tag -a v%VERSION% %FA_SHA% -m "Flight Assist v%VERSION%"
if errorlevel 1 goto failed

git push origin v%VERSION%
if errorlevel 1 goto failed

echo Deployment gestartet.
gh run list --limit 3
pause
exit /b 0


:notbuilt
echo Kein neuer Tag. Bitte GitHub Actions und die Anmeldung von gh pruefen.
echo Nach erfolgreichem main-Build DEPLOY.cmd erneut starten.
pause
exit /b 1

:dirty
echo Bitte zuerst alle gewollten Aenderungen committen.
pause
exit /b 1

:failed
echo Deployment fehlgeschlagen.
pause
exit /b 1
