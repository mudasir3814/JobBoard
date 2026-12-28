$ErrorActionPreference = 'Stop'
$dir = Join-Path $env:LOCALAPPDATA JobBoard
[void][IO.Directory]::CreateDirectory($dir)
$path = Join-Path $dir accounts.json
if (Test-Path $path) { return }
function New-BoardSecret {
    $bytes = New-Object byte[] 36
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    [Convert]::ToBase64String($bytes)
}
$data = @{ Key = New-BoardSecret }
foreach ($role in 'Candidate','Employer','Administrator') {
    $data[$role] = @{ Email = "$role@example.invalid"; Password = (New-BoardSecret) + 'aA1!' }
}
$data | ConvertTo-Json | Out-File -FilePath $path -Encoding utf8 -NoClobber
Remove-Variable data
