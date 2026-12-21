# Rebuilds Preview.html from the listing text files. Run after editing any locale:
#   powershell -File Documentation/GooglePlay/BuildPreview.ps1
# Locales appear in this order; the first is the Play Console default language.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Web.Extensions
$locales = [ordered]@{
    'en-US' = 'English (United States)'; 'es-ES' = 'Español (España)'; 'pt-BR' = 'Português (Brasil)'; 'de-DE' = 'Deutsch'
    'fr-FR' = 'Français (France)'; 'ja-JP' = '日本語'; 'ko-KR' = '한국어'; 'id' = 'Bahasa Indonesia'
}
$utf8 = [Text.UTF8Encoding]::new($false)
function Read-Text($locale, $file) { [IO.File]::ReadAllText((Join-Path $PSScriptRoot "$locale/$file"), $utf8).Trim() }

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
$json = [Web.Script.Serialization.JavaScriptSerializer]::new().Serialize($data)
$template = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Preview.template.html'), $utf8)
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'Preview.html'), $template.Replace('/*DATA*/{}', $json), $utf8)
"Preview.html rebuilt with $($data.Count) locales"
