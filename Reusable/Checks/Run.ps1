param([Parameter(Mandatory)][string]$Unity)
$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) ("MobileKit-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path "$root/Assets/Editor", "$root/Packages", "$root/ProjectSettings" | Out-Null
Copy-Item "$PSScriptRoot/KitCheck.cs" "$root/Assets/Editor/"
Copy-Item "$PSScriptRoot/../com.cdkgames.mobile" "$root/Packages/" -Recurse
$log = "$root/check.log"
Write-Output "Temporary project at $root"
$process = Start-Process -FilePath $Unity -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -nographics -quit -projectPath `"$root`" -executeMethod KitCheck.Run -logFile `"$log`""
$result = Select-String -Path $log -Pattern 'MOBILE_KIT_PASS [0-9]+'
if ($process.ExitCode -ne 0 -or !$result) { throw "Check failed. See $log" }
$result.Line
