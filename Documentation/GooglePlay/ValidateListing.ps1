# Windows PowerShell 5.1. Invoked by BuildPreview.ps1 -Check.
param([string[]]$Locales)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$strictUtf8 = [Text.UTF8Encoding]::new($false, $true)

function Read-ListingField($Relative, $Limit = 0) {
    $path = Join-Path $PSScriptRoot $Relative
    if (![IO.File]::Exists($path)) { throw "Missing $Relative" }
    $value = [IO.File]::ReadAllText($path, $strictUtf8).Trim().Replace("`r`n", "`n")
    if (!$value) { throw "Empty $Relative" }
    if ($Limit -and $value.Length -gt $Limit) {
        throw "$Relative has $($value.Length) UTF-16 units (limit $Limit)"
    }
    return $value
}

function Test-ListingImage($Relative, $Width, $Height, $Format) {
    $path = Join-Path $PSScriptRoot $Relative
    if (![IO.File]::Exists($path)) { throw "Missing $Relative" }
    $image = [Drawing.Image]::FromFile($path)
    try {
        if ($image.Width -ne $Width -or $image.Height -ne $Height -or $image.RawFormat.Guid -ne $Format.Guid) {
            throw "$Relative must be $Width x $Height $Format"
        }
    } finally { $image.Dispose() }
}

# The dimensions and six-shot order below are AquaHaven's export conventions.
$png = [Drawing.Imaging.ImageFormat]::Png
Test-ListingImage 'graphics/icon.png' 512 512 $png
Test-ListingImage 'graphics/feature.png' 1024 500 $png
$source = '01-aquarium','04-chomper','03-teamwork','05-bloo','02-growth','06-adventure'
foreach ($name in $source) { Test-ListingImage "graphics/phone/$name.png" 1920 1080 $png }

$shots = for ($i = 0; $i -lt $source.Count; $i++) {
    "$($i+1)-$($source[$i].Substring(3)).jpg"
}
$expected = @('icon.png','feature.png') + $shots
foreach ($dir in Get-ChildItem -LiteralPath $PSScriptRoot -Directory) {
    if ($dir.Name -notin @('graphics','Next','Submitted-0.2.5') -and $dir.Name -cnotin $Locales) {
        throw "Unexpected locale folder $($dir.Name). Check BuildPreview.ps1."
    }
}
foreach ($locale in $Locales) {
    $null = Read-ListingField "$locale/title.txt" 30
    $null = Read-ListingField "$locale/short-description.txt" 80
    $null = Read-ListingField "$locale/full-description.txt" 4000
    $alt = (Read-ListingField "$locale/alt-text.txt") -split '\n'
    $captions = (Read-ListingField "$locale/captions.txt") -split '\n'
    if ($alt.Count -ne $expected.Count) { throw "$locale/alt-text.txt needs $($expected.Count) entries" }
    if ($captions.Count -ne $source.Count) { throw "$locale/captions.txt needs $($source.Count) entries" }
    for ($i = 0; $i -lt $expected.Count; $i++) {
        $file, $description = $alt[$i] -split ' \u2014 ', 2
        if ($file -cne $expected[$i] -or [string]::IsNullOrWhiteSpace($description)) {
            throw "$locale/alt-text.txt line $($i+1) needs $($expected[$i]) and a description"
        }
    }
    for ($i = 0; $i -lt $shots.Count; $i++) {
        $file, $caption = $captions[$i] -split '\|', 2
        if ($file -cne "$($source[$i]).png" -or [string]::IsNullOrWhiteSpace($caption)) {
            throw "$locale/captions.txt line $($i+1) needs $($source[$i]).png and a caption"
        }
        Test-ListingImage "graphics/listing/$locale/$($shots[$i])" 1920 1080 ([Drawing.Imaging.ImageFormat]::Jpeg)
    }
}
"Checked $($Locales.Count) locales, $($Locales.Count * $shots.Count) listing screenshots and 8 shared PNGs."

# Keep the submitted snapshot and the review pack separate from the legacy locales.
foreach ($locale in 'en-US','es-ES') {
    $old = "Submitted-0.2.5/$locale"
    [void](Read-ListingField "$old/title.txt" 30)
    [void](Read-ListingField "$old/short-description.txt" 80)
    [void](Read-ListingField "$old/full-description.txt" 4000)
    $files = @(Get-ChildItem "$PSScriptRoot/$old/phone" -Filter '*.jpg')
    $rows = (Read-ListingField "Next/$locale/shots.txt") -split "\r?\n"
    if ($files.Count -ne 7 -or $rows.Count -ne 7) { throw "Expected seven images per set for $locale" }
    foreach ($file in $files) {
        Test-ListingImage "$old/phone/$($file.Name)" 1920 1080 ([Drawing.Imaging.ImageFormat]::Jpeg)
    }
    $i = 0
    foreach ($row in $rows) {
        $raw, $name, $caption, $alt = $row.Split('|')
        $i++
        $lang = if ($locale -eq 'es-ES') { 'Spanish' } else { 'English' }
        if (!$caption -or !$alt -or $raw -notlike "*Listing-$lang-$i*.png" -or $name -notlike "0$i-*.jpg") {
            throw "Check $locale row $i"
        }
        Test-ListingImage "Next/$locale/$name" 1920 1080 ([Drawing.Imaging.ImageFormat]::Jpeg)
    }
}
Test-ListingImage 'Next/Contact.jpg' 960 1890 ([Drawing.Imaging.ImageFormat]::Jpeg)
Test-ListingImage 'Submitted-0.2.5/graphics/icon.png' 512 512 ([Drawing.Imaging.ImageFormat]::Png)
Test-ListingImage 'Submitted-0.2.5/graphics/feature.png' 1024 500 ([Drawing.Imaging.ImageFormat]::Png)
'Checked the submitted 0.2.5 snapshot and 14 proposed screenshots.'
