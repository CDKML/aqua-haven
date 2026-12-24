# Captioned Google Play screenshots from the staged gameplay captures. Run on Windows:
#   powershell -Sta -File ArtSource/DrawListingShots.ps1
# Reads Documentation/GooglePlay/<locale>/captions.txt ("capture.png|Caption" per line, in listing order)
# and writes 1920 x 1080 JPEGs to Documentation/GooglePlay/graphics/listing/<locale>/<n>-<name>.jpg.
# The capture is scaled down under a caption band so the game HUD stays visible; nothing inside it is edited.
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
param([switch]$NextRelease)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$play = (Resolve-Path (Join-Path $PSScriptRoot '../Documentation/GooglePlay')).Path
$captures = Join-Path $play 'graphics/phone'
$width, $height = 1920, 1080
$shotScale = 0.78
$shotWidth, $shotHeight = ($width * $shotScale), ($height * $shotScale)
$shotRect = [Rect]::new(($width - $shotWidth) / 2, $height - $shotHeight - 40, $shotWidth, $shotHeight)
$bandCentre = $shotRect.Top / 2
$maxTextWidth = 1760

# Palette from the app icon and wordmark (ART_DIRECTION: matte, restrained).
$water = [LinearGradientBrush]::new([Color]'#FF1F6F86', [Color]'#FF0E3B4C', 90)
$cream = [SolidColorBrush]::new([Color]'#FFFFF4DE')
$ink = [Color]'#FF133448'
$outline = [Pen]::new([SolidColorBrush]::new($ink), 16)
$outline.LineJoin = 'Round'
$frame = [Pen]::new($cream, 6)
# Rounded Latin face first; WPF falls back per glyph for Japanese and Korean.
$typeface = [Typeface]::new([FontFamily]::new('Arial Rounded MT, Segoe UI, Yu Gothic UI, Malgun Gothic'), [FontStyles]::Normal, [FontWeights]::Bold, [FontStretches]::Normal)

function Load-Capture($name) {
    $image = [BitmapImage]::new()
    $image.BeginInit()
    $image.CacheOption = 'OnLoad'
    $image.UriSource = [Uri]::new((Join-Path $captures $name))
    $image.EndInit()
    $image
}

function New-Caption($text) {
    for ($size = 96; $size -ge 48; $size -= 2) {
        $formatted = [FormattedText]::new($text, [Globalization.CultureInfo]::InvariantCulture, 'LeftToRight', $typeface, $size, $cream, 1.0)
        if ($formatted.Width -le $maxTextWidth) { break }
    }
    $origin = [Point]::new(($width - $formatted.Width) / 2, $bandCentre - $formatted.Height / 2)
    $formatted.BuildGeometry($origin)
}

function Save-Shot($path, $capture, $caption) {
    $visual = [DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    $dc.DrawRectangle($water, $null, [Rect]::new(0, 0, $width, $height))
    $clip = [RectangleGeometry]::new($shotRect, 28, 28)
    $dc.PushClip($clip)
    $dc.DrawImage($capture, $shotRect)
    $dc.Pop()
    $dc.DrawGeometry($null, $frame, $clip)
    $text = New-Caption $caption
    $dc.DrawGeometry($null, $outline, $text)
    $dc.DrawGeometry($cream, $null, $text)
    $dc.Close()
    $target = [RenderTargetBitmap]::new($width, $height, 96, 96, [PixelFormats]::Pbgra32)
    $target.Render($visual)
    $jpeg = [JpegBitmapEncoder]::new()
    $jpeg.QualityLevel = 92
    $jpeg.Frames.Add([BitmapFrame]::Create([FormatConvertedBitmap]::new($target, [PixelFormats]::Bgr24, $null, 0)))
    $stream = [IO.File]::Create($path)
    try { $jpeg.Save($stream) } finally { $stream.Dispose() }
}

if ($NextRelease) {
    $next = Join-Path $play 'Next'
    $captures = (Resolve-Path "$play/../../Local").Path
    $sheet = [DrawingVisual]::new()
    $canvas = $sheet.RenderOpen()
    $column = 0
    foreach ($locale in 'en-US','es-ES') {
        $out = Join-Path $next $locale
        $row = 0
        foreach ($line in [IO.File]::ReadAllLines("$out/shots.txt")) {
            $file, $name, $caption, $alt = $line.Split('|')
            if (!$alt) { throw "Missing description for $name" }
            $capture = Load-Capture $file
            Save-Shot "$out/$name" $capture $caption
            $thumb = [BitmapImage]::new([Uri]::new("$out/$name"))
            $canvas.DrawImage($thumb, [Rect]::new(480*$column,270*$row,480,270))
            $row++
        }
        $column++
    }
    $canvas.Close()
    $bitmap = [RenderTargetBitmap]::new(960,1890,96,96,[PixelFormats]::Pbgra32)
    $bitmap.Render($sheet)
    $jpeg = [JpegBitmapEncoder]::new()
    $jpeg.QualityLevel = 92
    $jpeg.Frames.Add([BitmapFrame]::Create($bitmap))
    $stream = [IO.File]::Create("$next/Contact.jpg")
    try { $jpeg.Save($stream) } finally { $stream.Dispose() }
    return
}
foreach ($list in Get-ChildItem $play -Recurse -Filter 'captions.txt') {
    $locale = $list.Directory.Name
    $out = Join-Path $play "graphics/listing/$locale"
    New-Item -ItemType Directory -Force $out | Out-Null
    $index = 0
    foreach ($line in [IO.File]::ReadAllLines($list.FullName, [Text.Encoding]::UTF8)) {
        if (-not $line.Trim()) { continue }
        $file, $caption = $line.Split('|', 2)
        $index++
        $name = ($file -replace '^\d+-', '') -replace '\.png$', ''
        Save-Shot (Join-Path $out "$index-$name.jpg") (Load-Capture $file) $caption.Trim()
    }
    "$locale  $index shots"
}
