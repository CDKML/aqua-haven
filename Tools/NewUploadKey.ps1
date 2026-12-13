# Creates the Google Play upload key once. Run it yourself; keytool asks for the passwords.
#   powershell -File Tools/NewUploadKey.ps1
# The keystore is written OUTSIDE the repository. Never commit it, and back it up (with its password)
# somewhere safe, such as a password manager. With Play App Signing a lost upload key can be reset
# through Play Console support, but it takes days.
param(
    [string]$Keystore = (Join-Path $env:USERPROFILE '.aquahaven\aquahaven-upload.jks'),
    [string]$Alias = 'upload',
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.15f1'
)
$ErrorActionPreference = 'Stop'
$keytool = Join-Path $Unity 'Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe'
if (-not (Test-Path $keytool)) { throw "keytool not found at $keytool; pass -Unity <editor folder>" }
if (Test-Path $Keystore) { throw "$Keystore already exists; refusing to overwrite an upload key" }
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if ([IO.Path]::GetFullPath($Keystore).StartsWith($repo, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Keep the keystore outside the repository'
}
New-Item -ItemType Directory -Force (Split-Path $Keystore) | Out-Null
# RSA 2048, valid ~27 years (Google Play requires validity past 2033).
& $keytool -genkeypair -v -storetype PKCS12 -keystore $Keystore -alias $Alias -keyalg RSA -keysize 2048 `
    -validity 10000 -dname 'CN=Aqua Haven Upload, O=Aqua Haven'
if ($LASTEXITCODE -ne 0) { throw "keytool failed ($LASTEXITCODE)" }
Write-Output "Upload key written to $Keystore (alias '$Alias')."
Write-Output 'Before a release build, set these for that PowerShell session only:'
Write-Output "  `$env:AQUAHAVEN_KEYSTORE = '$Keystore'"
Write-Output '  $env:AQUAHAVEN_KEYSTORE_PASS = Read-Host ''Keystore password'''
Write-Output 'Then run: powershell -File Tools/Validate.ps1 -Release'
