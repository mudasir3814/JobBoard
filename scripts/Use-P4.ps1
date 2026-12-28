# T187–T189. Isolated rehearsal only. Run from repository root.
$ErrorActionPreference='Stop'
$env:P3_HOME=Join-Path $env:LOCALAPPDATA 'JobBoard-P4-Rehearsal'
$setup=Get-Content scripts/Use-Pndc.ps1 -Raw
New-Item -ItemType Directory -Force .local/p4 | Out-Null
$setup.Replace('JobBoard-P3-Isolated','JobBoard-P4-Rehearsal').Replace('jobboard-p3-isolated','jobboard-p4-rehearsal').Replace('-f compose.pndc.yaml','--project-directory . -f .local/p4/compose.yaml') | Set-Content .local/p4/setup.ps1
. ./.local/p4/setup.ps1
$env:VITE_API_BASE_URL='https://127.0.0.1:18443/api/v1'
$env:NODE_PATH="$PWD/.local/node_modules;$PWD/.local/p4/node_modules"
foreach($role in 'Administrator','Candidate','Employer'){
    [Environment]::SetEnvironmentVariable("Seed__${role}__Email","$role@p4.example.invalid")
    [Environment]::SetEnvironmentVariable("Seed__${role}__Password",$env:P3_ADMIN+'aA1!')
}
(Get-Content compose.pndc.yaml -Raw).Replace('17443:','18443:').Replace('16686:','18686:').Replace('9090:','18990:').Replace('3000:','18300:').Replace('8025:','18025:').Replace('localhost:5173','localhost:5373') | Set-Content -Encoding ascii .local/p4/compose.yaml
if(!(Test-Path "$env:P3_HOME/schema.sql")){
    dotnet ef migrations script --project backend/JobBoard.Api --configuration Release --output "$env:P3_HOME/schema.sql"
    if($LASTEXITCODE){throw 'Schema generation failed'}
}
function Initialize-P4Accounts {
    $db=Invoke-PndcStack ps -q db
    if(!$db){throw 'Start rehearsal DB first'}
    @'
\getenv pw P3_RUNTIME
CREATE ROLE jb_dev LOGIN PASSWORD :'pw';
GRANT pndc_runtime TO jb_dev;
'@ | docker exec -i $db psql -U postgres -d jobboard_dev -v ON_ERROR_STOP=1
    if($LASTEXITCODE){throw 'Use once per fresh rehearsal volume'}
    $env:ConnectionStrings__JobBoard="Host=127.0.0.1;Database=jobboard_dev;Username=jb_dev;Password=$env:P3_RUNTIME"
    $env:Jwt__SigningKey=$env:P3_JWT
    docker run --rm --network "container:$db" -e ConnectionStrings__JobBoard -e Jwt__SigningKey -e Jwt__Issuer=isolated -e Jwt__Audience=isolated -e Cors__AllowedOrigins__0=https://localhost:5373 -e ASPNETCORE_ENVIRONMENT=Development -e Seed__Enabled=true -e Seed__Candidate__Email -e Seed__Candidate__Password -e Seed__Administrator__Email -e Seed__Administrator__Password -e Seed__Employer__Email -e Seed__Employer__Password -e Logging__LogLevel__Default=Warning jobboard-p4-rehearsal-api --seed-development
    if($LASTEXITCODE){throw 'Seed failed'}
}
