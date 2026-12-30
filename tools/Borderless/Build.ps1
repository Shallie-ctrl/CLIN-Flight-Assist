# Optional isolated package. Does not install anything or change certificate trust.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Publisher,
    [string]$MakeAppx = "makeappx.exe"
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$version = (Get-Content (Join-Path $root 'version.json') -Raw | ConvertFrom-Json).version
$make = (Get-Command $MakeAppx -CommandType Application).Source
$base = Join-Path ([System.IO.Path]::GetTempPath()) ("FlightAssist-" + [guid]::NewGuid().ToString("N"))
$stage = Join-Path $base 'stage'
$out = Join-Path $base "FlightAssist-$version-Hangar-Test.msix"
New-Item -ItemType Directory -Path $stage | Out-Null
& dotnet publish (Join-Path $root 'src\CLIN.FlightAssist.csproj') -c Release -r win-x64 --self-contained true -p:FlightAssistMsix=true -p:FlightAssistTrial=true -o $stage
if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen' }
[xml]$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'AppxManifest.xml') -Raw -Encoding UTF8
$manifest.Package.Identity.Publisher = $Publisher
$manifest.Package.Identity.Version = "$version.0"
$manifest.Save((Join-Path $stage 'AppxManifest.xml'))
Add-Type -AssemblyName System.Drawing
$assets = Join-Path $stage 'Assets'
New-Item -ItemType Directory -Path $assets | Out-Null
$icon = [System.Drawing.Icon]::new((Join-Path $root 'src\FlightAssist.ico'),256,256)
$original = $icon.ToBitmap()
try {
    foreach ($item in @{'StoreLogo'=50;'Small'=44;'Large'=150}.GetEnumerator()) {
        $bitmap = [System.Drawing.Bitmap]::new($original,[int]$item.Value,[int]$item.Value)
        try { $bitmap.Save((Join-Path $assets ($item.Key+'.png')),[System.Drawing.Imaging.ImageFormat]::Png) }
        finally { $bitmap.Dispose() }
    }
} finally { $original.Dispose(); $icon.Dispose() }
& $make pack /d $stage /p $out
if ($LASTEXITCODE -ne 0) { throw 'MakeAppx fehlgeschlagen' }
Write-Output "Unsigniertes Testpaket $out"
