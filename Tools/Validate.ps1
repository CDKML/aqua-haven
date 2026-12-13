# Run from the repository root with Unity closed.
param([string]$Editor = "C:/Program Files/Unity/Hub/Editor/6000.3.15f1/Editor/Unity.exe",
      [switch]$RebuildScene, [switch]$Android)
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
if ($Android) {
    Invoke-CoveUnity 'android' '-quit -buildTarget Android -executeMethod AquaHaven.Editor.AndroidBuild.Development'
    $version = (Get-Content "$root/VERSION" -Raw).Trim()
    Get-Item "$root/AquaHaven/Builds/AquaHaven-v$version.apk"
}
