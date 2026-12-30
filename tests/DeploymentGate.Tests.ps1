# Exercise the exact PowerShell check in DEPLOY.cmd with local stand-ins only.
$ErrorActionPreference='Stop'
$source=Get-Content (Join-Path $PSScriptRoot '../DEPLOY.cmd') -Raw
$body=($source -split 'rem BEGIN BUILD CHECK')[1].Split(@('rem END BUILD CHECK'),[System.StringSplitOptions]::None)[0]
$code=([regex]::Matches($body,'"([^"]+)"') | ForEach-Object {$_.Groups[1].Value}) -join ' '
if(!$code -or $source -notmatch '(?s)git push origin main.*rem BEGIN BUILD CHECK.*rem END BUILD CHECK\s+if errorlevel 1 goto notbuilt\s+git tag -a v%VERSION% %FA_SHA%'){
    throw 'Missing deployment gate'
}
$old=$env:FA_SHA
try {
    $env:FA_SHA='a'*40
    foreach($case in 'direct','pending','missing','failure','cancelled','wrong','otherBranch','otherEvent','changed','cliError','empty','timeout'){
        $script:calls=0
        function git {
            $global:LASTEXITCODE=0
            if($args[0] -eq 'remote'){return 'https://github.com/Test/Flight-Assist.git'}
            if($args[0] -ne 'ls-remote'){throw 'Unexpected git operation'}
            if($case -eq 'changed'){return ('b'*40+" refs/heads/main")}
            return $env:FA_SHA+" refs/heads/main"
        }
        function gh {
            $script:calls++
            $global:LASTEXITCODE=0
            if(($args -join ' ') -notmatch 'run list --repo Test/Flight-Assist --workflow build.yml --event push --branch main --commit a{40} '){throw 'Unexpected gh operation'}
            if($case -eq 'cliError'){$global:LASTEXITCODE=2;return}
            if($case -eq 'empty' -or ($case -eq 'missing' -and $script:calls -eq 1)){return '[]'}
            $job=@{headSha=$env:FA_SHA;headBranch='main';event='push';status='completed';conclusion='success';url='fixture'}
            if($case -in 'failure','cancelled'){$job.conclusion=$case}
            if($case -eq 'wrong'){$job.headSha='b'*40}
            if($case -eq 'otherBranch'){$job.headBranch='feature'}
            if($case -eq 'otherEvent'){$job.event='workflow_dispatch'}
            if(($case -eq 'pending' -and $script:calls -eq 1) -or $case -eq 'timeout'){$job.status='in_progress'}
            return ConvertTo-Json -InputObject @($job) -Compress
        }
        function Start-Sleep {param($Seconds) if($case -eq 'timeout'){$script:fakeTimeout=$true;throw 'Simulated timeout'}}
        $ok=$false
        try {
            & ([scriptblock]::Create($code.Replace('exit 0','return')))
            $ok=$true
        } catch { if($case -in 'direct','pending','missing'){throw} }
        if($ok -ne ($case -in 'direct','pending','missing')){throw "Incorrect gate decision: $case"}
        if($case -in 'pending','missing' -and $script:calls -ne 2){throw 'Missing poll'}
        Write-Host "PASS $case"
    }
} finally {$env:FA_SHA=$old}
