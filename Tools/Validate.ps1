# Run from the repository root with Unity closed.
param([string]$Editor = "C:/Program Files/Unity/Hub/Editor/6000.3.15f1/Editor/Unity.exe",
      [switch]$RebuildScene, [switch]$Android, [switch]$Release)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/..").Path
$work = Join-Path $root 'Local'
New-Item -ItemType Directory -Force $work | Out-Null
function Invoke-CoveUnity([string]$name,[string]$options) {
    $log = Join-Path $work "$name.log"
    $process = Start-Process -FilePath $Editor -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -projectPath `"$root/AquaHaven`" -logFile `"$log`" $options"
    if ($process.ExitCode -ne 0 -or (Select-String $log -Pattern 'error CS\d+|Shader error in')) {
        throw "$name failed. Inspect $log"
    }
}
if ($RebuildScene) { Invoke-CoveUnity 'build' '-quit -executeMethod AquaHaven.Editor.CoveBuilder.Build' }
foreach ($mode in 'EditMode','PlayMode') {
    $xml = Join-Path $work "$mode.xml"
    Invoke-CoveUnity $mode "-runTests -testPlatform $mode -testResults `"$xml`""
    $run = ([xml](Get-Content $xml -Raw)).'test-run'
    if ($run.result -ne 'Passed' -or [int]$run.passed -lt 1) { throw "Check $xml" }
    Write-Output "$mode passed $($run.passed) tests"
}
$version = (Get-Content "$root/VERSION" -Raw).Trim()
if ($Android) {
    Invoke-CoveUnity 'android' '-quit -buildTarget Android -executeMethod AquaHaven.Editor.AndroidBuild.Development'
    Get-Item "$root/AquaHaven/Builds/AquaHaven-v$version.apk"
}
if ($Release) {
    # Needs AQUAHAVEN_KEYSTORE and AQUAHAVEN_KEYSTORE_PASS in this session; see Tools/NewUploadKey.ps1.
    if (-not $env:AQUAHAVEN_KEYSTORE -or -not $env:AQUAHAVEN_KEYSTORE_PASS) { throw 'Set AQUAHAVEN_KEYSTORE and AQUAHAVEN_KEYSTORE_PASS first' }
    Invoke-CoveUnity 'release' '-quit -buildTarget Android -executeMethod AquaHaven.Editor.AndroidBuild.Release'
    Get-Item "$root/AquaHaven/Builds/AquaHaven-v$version.aab", "$root/AquaHaven/Builds/AquaHaven-v$version.symbols.zip",
        "$root/AquaHaven/Builds/AquaHaven-v$version-release.apk"
}
