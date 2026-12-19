@echo off
setlocal
cd /d "%~dp0"
title CLIN Flight Assist - Deployment

for /f "delims=" %%v in ('powershell -NoProfile -Command "(Get-Content version.json -Raw | ConvertFrom-Json).version"') do set "VERSION=%%v"
if not defined VERSION goto failed

echo CLIN Flight Assist v%VERSION%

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

git push origin main
if errorlevel 1 goto failed

git tag -a v%VERSION% origin/main -m "CLIN Flight Assist v%VERSION%"
if errorlevel 1 goto failed

git push origin v%VERSION%
if errorlevel 1 goto failed

echo Deployment gestartet.
gh run list --limit 3
pause
exit /b 0

:dirty
echo Bitte zuerst alle gewollten Aenderungen committen.
pause
exit /b 1

:failed
echo Deployment fehlgeschlagen.
pause
exit /b 1
