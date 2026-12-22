# Recaptures the six Google Play screenshots from the game and redraws the captioned listing images. Windows PowerShell 5.1:
#   powershell -Sta -File Tools/StoreShots.ps1 [-CaptureOnly]
# Close the project in Unity first. Look at every image before uploading; this script uploads nothing.
param([string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.15f1\Editor\Unity.exe', [switch]$CaptureOnly)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$local = Join-Path $root 'Local'
New-Item -ItemType Directory -Force $local | Out-Null
$names = '01-aquarium','02-growth','03-teamwork','04-chomper','05-bloo','06-adventure'
foreach ($n in $names) { $old = "$local\Store-$n.png"; if (Test-Path $old) { Remove-Item $old } }
$env:AQUAHAVEN_STORE_SHOTS = '1'
try {
    $run = Start-Process -FilePath $Unity -WindowStyle Hidden -PassThru -ArgumentList "-batchmode -projectPath `"$root\AquaHaven`" -runTests -testPlatform PlayMode -testFilter StoreShots -testResults `"$local\StoreShots.xml`" -logFile `"$local\StoreShots.log`""
    $run.WaitForExit()
} finally { Remove-Item Env:AQUAHAVEN_STORE_SHOTS }
if ($run.ExitCode -ne 0) { throw "Captures failed. See StoreShots.xml and StoreShots.log in $local" }
foreach ($n in $names) { if (!(Test-Path "$local\Store-$n.png")) { throw "Missing Store-$n.png" } }
"Captured $($names.Count) screenshots in $local"
if ($CaptureOnly) { return }
foreach ($n in $names) { Copy-Item "$local\Store-$n.png" "$root\Documentation\GooglePlay\graphics\phone\$n.png" -Force }
& "$root\ArtSource\DrawListingShots.ps1"
