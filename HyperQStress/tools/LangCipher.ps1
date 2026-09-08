# Decrypt / encrypt BSPResources *.lang files (see BSPResources\StringCipher.cs).
# Rijndael-256 CBC, PKCS7, Rfc2898 (1000 iters), 32-byte salt + 32-byte IV prefix.
param(
    [Parameter(Mandatory=$true)][ValidateSet('decrypt','encrypt')][string]$Mode,
    [Parameter(Mandatory=$true)][string]$In,
    [Parameter(Mandatory=$true)][string]$Out,
    [string]$Pass = 'bspresources'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Security

function New-Rijndael {
    $r = New-Object System.Security.Cryptography.RijndaelManaged
    $r.BlockSize = 256
    $r.Mode = [System.Security.Cryptography.CipherMode]::CBC
    $r.Padding = [System.Security.Cryptography.PaddingMode]::PKCS7
    return $r
}

if ($Mode -eq 'decrypt') {
    $all = [Convert]::FromBase64String((Get-Content -Raw -Path $In))
    $salt = $all[0..31]
    $iv = $all[32..63]
    $cipher = $all[64..($all.Length - 1)]
    $kdf = New-Object System.Security.Cryptography.Rfc2898DeriveBytes($Pass, [byte[]]$salt, 1000)
    $key = $kdf.GetBytes(32)
    $rij = New-Rijndael
    $dec = $rij.CreateDecryptor($key, [byte[]]$iv)
    $ms = New-Object System.IO.MemoryStream(,[byte[]]$cipher)
    $cs = New-Object System.Security.Cryptography.CryptoStream($ms, $dec, [System.Security.Cryptography.CryptoStreamMode]::Read)
    $buf = New-Object byte[] $cipher.Length
    $n = $cs.Read($buf, 0, $buf.Length)
    $cs.Close(); $ms.Close()
    [System.IO.File]::WriteAllText($Out, [System.Text.Encoding]::UTF8.GetString($buf, 0, $n), (New-Object System.Text.UTF8Encoding($false)))
} else {
    $plain = [System.IO.File]::ReadAllText($In)
    $rng = [System.Security.Cryptography.RNGCryptoServiceProvider]::Create()
    $salt = New-Object byte[] 32; $rng.GetBytes($salt)
    $iv = New-Object byte[] 32; $rng.GetBytes($iv)
    $kdf = New-Object System.Security.Cryptography.Rfc2898DeriveBytes($Pass, [byte[]]$salt, 1000)
    $key = $kdf.GetBytes(32)
    $rij = New-Rijndael
    $enc = $rij.CreateEncryptor($key, $iv)
    $ms = New-Object System.IO.MemoryStream
    $cs = New-Object System.Security.Cryptography.CryptoStream($ms, $enc, [System.Security.Cryptography.CryptoStreamMode]::Write)
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($plain)
    $cs.Write($bytes, 0, $bytes.Length)
    $cs.FlushFinalBlock()
    $body = $ms.ToArray()
    $cs.Close(); $ms.Close()
    $outBytes = New-Object byte[] (64 + $body.Length)
    [Array]::Copy($salt, 0, $outBytes, 0, 32)
    [Array]::Copy($iv, 0, $outBytes, 32, 32)
    [Array]::Copy($body, 0, $outBytes, 64, $body.Length)
    [System.IO.File]::WriteAllText($Out, [Convert]::ToBase64String($outBytes), (New-Object System.Text.UTF8Encoding($false)))
}
