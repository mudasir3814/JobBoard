# Dot-source from the repository root in each development terminal.
$ErrorActionPreference = 'Stop'
$env:COMPOSE_PROJECT_NAME = 'jobboard-m1'
$localSdk = Join-Path $env:LOCALAPPDATA 'JobBoard/dotnet10'
if (Test-Path "$localSdk/dotnet.exe") {
    $env:DOTNET_ROOT = $localSdk
    $env:Path = "$localSdk;$env:Path"
}
fnm use (Get-Content "$PSScriptRoot/../.node-version")
if ($LASTEXITCODE) { throw 'Select the pinned Node release first.' }
$settings = @{}
foreach ($line in Get-Content "$PSScriptRoot/../.env") {
    if ($line -match '^([A-Z_]+)=(.+)$') { $settings[$Matches[1]] = $Matches[2] }
}
foreach ($kind in 'DEV','TEST') {
    $user = $settings["${kind}_DB_USER"]
    $password = $settings["${kind}_DB_PASSWORD"]
    if ($user -notmatch '^[a-z_][a-z0-9_]*$' -or $password -notmatch '^[a-zA-Z0-9+/=]+$') {
        throw 'Expected generated local credentials.'
    }
    $db = "jobboard_" + $kind.ToLowerInvariant()
    $connection = "Host=127.0.0.1;Port=5432;Database=$db;Username=$user;Password=$password;Timeout=4"
    if ($kind -eq 'DEV') { $env:ConnectionStrings__JobBoard = $connection }
    else { $env:ConnectionStrings__Test = $connection }
}
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Cors__AllowedOrigins__0 = 'https://localhost:5173'
$env:VITE_API_BASE_URL = 'https://localhost:7043/api/v1'
Remove-Variable settings,password,connection,line
