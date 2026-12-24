# Rebuilds Preview.html from the listing text files. Run after editing any locale:
#   powershell -File Documentation/GooglePlay/BuildPreview.ps1
# Locales appear in this order; the first is the Play Console default language.
param([switch]$Check)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -lt 6) { Add-Type -AssemblyName System.Web.Extensions }
$locales = [ordered]@{
    'en-US' = 'English (United States)'; 'es-ES' = 'Español (España)'; 'pt-BR' = 'Português (Brasil)'; 'de-DE' = 'Deutsch'
    'fr-FR' = 'Français (France)'; 'ja-JP' = '日本語'; 'ko-KR' = '한국어'; 'id' = 'Bahasa Indonesia'
}
$utf8 = [Text.UTF8Encoding]::new($false)
function Read-Text($locale, $file) { [IO.File]::ReadAllText((Join-Path $PSScriptRoot "$locale/$file"), $utf8).Trim() }

if ($Check) { & "$PSScriptRoot/ValidateListing.ps1" -Locales $locales.Keys }
$data = [ordered]@{}
foreach ($locale in $locales.Keys) {
    $shots = foreach ($line in (Read-Text $locale 'alt-text.txt') -split "`r?`n") {
        $file, $alt = $line -split ' — ', 2
        if ($file -like '*.jpg') { , @($file, $alt) }
    }
    $data[$locale] = [ordered]@{
        name = $locales[$locale]; title = Read-Text $locale 'title.txt'
        short = Read-Text $locale 'short-description.txt'; full = Read-Text $locale 'full-description.txt'; shots = @($shots)
    }
}
if ($PSVersionTable.PSVersion.Major -ge 6) {
    $json = (ConvertTo-Json -InputObject $data -Depth 8 -Compress).Replace("'", '\u0027').Replace('<', '\u003c').Replace('>', '\u003e')
} else {
    $json = [Web.Script.Serialization.JavaScriptSerializer]::new().Serialize($data)
}
$template = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Preview.template.html'), $utf8)
$path = Join-Path $PSScriptRoot 'Preview.html'
$html = $template.Replace('/*DATA*/{}', $json)
if ($Check) {
    # Git can convert literal line breaks as well as the ones in our input text files.
    function Normalize-Preview($text) { $text.Replace("`r`n", "`n").Replace('\r\n', '\n') }
    if ((Normalize-Preview ([IO.File]::ReadAllText($path))) -cne (Normalize-Preview $html)) {
        throw 'Preview.html is stale. Run BuildPreview.ps1 without -Check to regenerate it.'
    }
    'Preview.html is current.'
} else {
    [IO.File]::WriteAllText($path, $html, $utf8)
    "Preview.html rebuilt with $($data.Count) locales"
}
