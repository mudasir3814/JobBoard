param([string]$Project='jobboard-m1')
$ErrorActionPreference='Stop'
foreach ($pair in @('DEV:jobboard_dev:jobboard_test','TEST:jobboard_test:jobboard_dev')) {
    $kind,$own,$other = $pair.Split(':')
    $cmd = 'export PGPASSWORD="$'+$kind+'_DB_PASSWORD"; exec psql -X -w -h 127.0.0.1 -U "$'+$kind+'_DB_USER" -d "$1" -Atc \"$2\"'
    $query = "SELECT current_database(),current_user,extname,to_regclass('guard.test_target') FROM pg_extension WHERE extname='pg_trgm'"
    $out = docker compose -p $Project exec -T db sh -c $cmd check $own $query
    if ($LASTEXITCODE -or !$out -or ($kind -eq 'TEST' -and $out -notmatch 'test_target')) {throw "Provisioning failed for $own"}
    Write-Output $out
    $ErrorActionPreference='Continue'
    $denied = docker compose -p $Project exec -T db sh -c $cmd check $other 'SELECT 1' 2>&1
    $ErrorActionPreference='Stop'
    if (!$LASTEXITCODE -or "$denied" -notmatch 'permission denied') {throw 'Cross-access check failed'}
    Write-Output "$kind cross-database access denied"
}
