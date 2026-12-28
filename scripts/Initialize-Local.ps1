$ErrorActionPreference = 'Stop'
$path = Join-Path $PSScriptRoot '../.env'
if (Test-Path $path) { throw 'Existing .env left unchanged.' }
function New-DatabasePassword {
    $bytes = New-Object byte[] 32
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $random.GetBytes($bytes) } finally { $random.Dispose() }
    [Convert]::ToBase64String($bytes)
}
$lines = Get-Content (Join-Path $PSScriptRoot '../.env.example') | ForEach-Object {
    if ($_ -match '_PASSWORD=$') { $_ + (New-DatabasePassword) } else { $_ }
}
[IO.File]::WriteAllLines([IO.Path]::GetFullPath($path),$lines,[Text.Encoding]::ASCII)
