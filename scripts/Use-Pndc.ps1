$ErrorActionPreference='Stop'
$env:P3_HOME=Join-Path $env:LOCALAPPDATA 'JobBoard-P3-Isolated'
if(!(Test-Path $env:P3_HOME)){
    New-Item -ItemType Directory $env:P3_HOME | Out-Null
    dotnet backend/JobBoard.ResumeService/bin/p3publish/JobBoard.ResumeService.dll init $env:P3_HOME
    if($LASTEXITCODE){throw 'Identity setup failed'}
    $tls=New-Item -ItemType Directory "$env:P3_HOME/tls"
    dotnet backend/JobBoard.ResumeService/bin/p3publish/JobBoard.ResumeService.dll init $tls.FullName
    if($LASTEXITCODE){throw 'TLS setup failed'}
    New-Item -ItemType Directory "$env:P3_HOME/logos" | Out-Null
}
foreach($name in 'P3_DB','P3_RUNTIME','P3_JWT','P3_ADMIN'){
    $file=Join-Path $env:P3_HOME "$name.key"
    if(!(Test-Path $file)){
        $bytes=New-Object byte[] 32
        [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
        [IO.File]::WriteAllBytes($file,$bytes)
    }
    [Environment]::SetEnvironmentVariable($name,[Convert]::ToBase64String([IO.File]::ReadAllBytes($file)))
}
function Invoke-PndcStack { docker compose -p jobboard-p3-isolated -f compose.pndc.yaml @args }
