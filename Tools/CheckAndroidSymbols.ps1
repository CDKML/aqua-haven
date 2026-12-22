# Offline check for an IL2CPP Android App Bundle and its native symbols.
# Archives stay read-only. Only one library is staged at a time.
param(
    [string]$Bundle,
    [string]$Symbols,
    [string]$ReadElf
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = (Resolve-Path "$PSScriptRoot/..").Path
if (!$Bundle) {
    $version = (Get-Content "$root/VERSION" -Raw).Trim()
    $Bundle = "$root/AquaHaven/Builds/AquaHaven-v$version.aab"
}
if (!$Symbols) { $Symbols = [IO.Path]::ChangeExtension($Bundle, 'symbols.zip') }
if (!$ReadElf) {
    $project = Get-Content "$root/AquaHaven/ProjectSettings/ProjectVersion.txt"
    $editor = ($project | Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value.Trim()
    $ndk = "$env:ProgramFiles/Unity/Hub/Editor/$editor/Editor/Data/PlaybackEngines/AndroidPlayer/NDK"
    $ReadElf = "$ndk/toolchains/llvm/prebuilt/windows-x86_64/bin/llvm-readelf.exe"
}
if (!(Test-Path -LiteralPath $ReadElf -PathType Leaf)) { throw "Set -ReadElf to the Android NDK llvm-readelf executable. Missing $ReadElf" }

function Get-ElfId($Entry, [switch]$RequireTable) {
    # Unity's Windows llvm-readelf needs a seekable file. Ignore archive paths.
    $process = [Diagnostics.Process]::new()
    $process.StartInfo.FileName = (Resolve-Path -LiteralPath $ReadElf).Path
    $process.StartInfo.UseShellExecute = $false
    $process.StartInfo.CreateNoWindow = $true
    $process.StartInfo.RedirectStandardOutput = $true
    $process.StartInfo.RedirectStandardError = $true
    $temp = [IO.Path]::GetTempFileName()
    try {
        [IO.Compression.ZipFileExtensions]::ExtractToFile($Entry, $temp, $true)
        $process.StartInfo.Arguments = '--wide --sections --notes "' + $temp + '"'
        $null = $process.Start()
        $output = $process.StandardOutput.ReadToEndAsync()
        # Symbol-only ELF files may warn about a missing dynamic table.
        $errors = $process.StandardError.ReadToEndAsync()
        $process.WaitForExit()
        if ($process.ExitCode) { throw "Cannot inspect $($Entry.FullName). $($errors.Result)" }
        if ($RequireTable -and $output.Result -cnotmatch '\.symtab\s+SYMTAB\s') {
            throw "Missing native symbol table in $($Entry.FullName)"
        }
        if ($output.Result -notmatch 'Build ID:\s*([0-9a-f]+)') {
            throw "Missing ELF build ID in $($Entry.FullName)"
        }
        return $Matches[1]
    } finally {
        $process.Dispose()
        [IO.File]::Delete($temp)
    }
}

function Get-Libraries($Archive, $Pattern) {
    $entries = [hashtable]::new([StringComparer]::Ordinal)
    foreach ($entry in $Archive.Entries) {
        if ($entry.FullName -cnotmatch $Pattern) { continue }
        $key = $Matches[1] + '/' + $Matches[2] + '.so'
        if ($entries.ContainsKey($key)) { throw "Duplicate native library $key" }
        $entries[$key] = $entry
    }
    if (!$entries.Count) { throw "No native libraries found matching $Pattern" }
    return $entries
}

$aab = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Bundle).Path)
try {
    $zip = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Symbols).Path)
    try {
        $libs = Get-Libraries $aab '^base/lib/([^/]+)/([^/]+)\.so$'
        $tables = Get-Libraries $zip '^([^/]+)/([^/]+?)(?:\.(?:sym|dbg)\.so|\.so(?:\.(?:sym|dbg))?)$'
        foreach ($abi in ($libs.Keys | ForEach-Object { $_.Split('/')[0] } | Sort-Object -Unique)) {
            foreach ($core in 'libunity.so', 'libil2cpp.so') {
                if (!$tables.ContainsKey("$abi/$core")) { throw "Missing core symbols for $abi/$core" }
            }
        }
        foreach ($key in ($tables.Keys | Sort-Object)) {
            if (!$libs.ContainsKey($key)) { throw "No matching bundle library for $key" }
            $id = Get-ElfId $libs[$key]
            $symbolId = Get-ElfId $tables[$key] -RequireTable
            if ($id -ne $symbolId) { throw "Build ID mismatch for $key (bundle $id, symbols $symbolId)" }
            Write-Output "Matched $key ($id)"
        }
        foreach ($key in ($libs.Keys | Sort-Object)) {
            if (!$tables.ContainsKey($key)) { Write-Output "No symbols supplied for $key" }
        }
        Write-Output "Verified $($tables.Count) symbol files against $($libs.Count) native libraries."
    } finally { $zip.Dispose() }
} finally { $aab.Dispose() }
