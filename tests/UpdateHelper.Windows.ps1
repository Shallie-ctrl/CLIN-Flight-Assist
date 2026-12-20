# Run from a regular Windows publish. The fixture contains no executable setup.
param([string]$AppDir = (Join-Path $PSScriptRoot '..\App'))
$ErrorActionPreference = 'Stop'
$id = [Guid]::NewGuid().ToString('N')
$root = Join-Path $env:LOCALAPPDATA "CLIN\UpdateBackups\$id"
$copy = Join-Path $root App
$reg = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\CLIN.FlightAssist_is1'
$target = (Get-ItemProperty -LiteralPath $reg -ErrorAction SilentlyContinue).InstallLocation
if ([string]::IsNullOrWhiteSpace($target)) { $target = Join-Path $env:LOCALAPPDATA 'Programs\CLIN Flight Assist' }
$target = [IO.Path]::GetFullPath($target).TrimEnd('\')
$null = New-Item -ItemType Directory -Path $root
try {
    Copy-Item -LiteralPath $AppDir -Destination $copy -Recurse
    $setup = Join-Path $root 'CLIN-Flight-Assist-99.0.0-Setup.exe'
    [IO.File]::WriteAllText($setup,'inert test fixture')
    $hash = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash
    $ready = [Threading.EventWaitHandle]::new($false,'ManualReset',"Local\CLIN.Update.$id")
    $commit = [Threading.EventWaitHandle]::new($false,'ManualReset',"Local\CLIN.Update.$id.Commit")
    $arguments = "--clin-install $id $PID 99.0.0 $hash `"$target`""
    $worker = Start-Process -FilePath (Join-Path $copy CLIN.FlightAssist.exe) -WorkingDirectory $copy -ArgumentList $arguments -PassThru
    if (!$ready.WaitOne(60000)) { throw "No ready signal. Check $root" }
    # Never signal Commit. The helper must exit without setup or profile writes.
    if (!$worker.WaitForExit(45000) -or $worker.ExitCode -ne 2) { throw "Unexpected helper exit. Check $root" }
    if ((Test-Path "$root\Profil") -or (Test-Path "$root\Setup.log") -or
        !(Select-String -Path "$root\Update.log" -SimpleMatch 'No commit' -Quiet)) { throw "Unexpected handoff. Check $root" }
    Write-Output 'PASS: helper ready and safely stopped before installation'
    Remove-Item -LiteralPath $root -Recurse -Force
} finally {
    if ($ready) { $ready.Dispose() }
    if ($commit) { $commit.Dispose() }
}
