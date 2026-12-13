# Original app icon composed from the existing Goldie layers. Run on Windows:
#   powershell -Sta -File ArtSource/DrawIcon.ps1
# Writes 1024 px AppIcon (legacy and round), AppIconBackground and AppIconForeground (Android adaptive).
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$art = (Resolve-Path (Join-Path $PSScriptRoot '../AquaHaven/Assets/AquaHaven/Content/Art')).Path
$out = Join-Path $art 'Icon'
New-Item -ItemType Directory -Force $out | Out-Null
$size = 1024

function Load-Layer($name) {
    $image = [BitmapImage]::new()
    $image.BeginInit()
    $image.CacheOption = 'OnLoad'
    $image.UriSource = [Uri]::new((Join-Path $art "$name.png"))
    $image.EndInit()
    $image
}

function Save-Icon($name, $draw) {
    $visual = [DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    & $draw $dc
    $dc.Close()
    $target = [RenderTargetBitmap]::new($size, $size, 96, 96, [PixelFormats]::Pbgra32)
    $target.Render($visual)
    $png = [PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($target))
    $stream = [IO.File]::Create((Join-Path $out "$name.png"))
    try { $png.Save($stream) } finally { $stream.Dispose() }
}

# Calm water, soft light shafts, a few bubbles and a warm sand bank (ART_DIRECTION: matte, restrained).
$background = {
    param($dc)
    $water = [LinearGradientBrush]::new([Color]'#FF6FC1CF', [Color]'#FF1F6F86', 90)
    $dc.DrawRectangle($water, $null, [Rect]::new(0, 0, $size, $size))
    $shaft = [SolidColorBrush]::new([Color]'#1CFFFFFF')
    foreach ($x in 180, 470, 760) {
        $dc.DrawGeometry($shaft, $null, [Geometry]::Parse("M$x 0 L$($x + 150) 0 L$($x - 40) $size L$($x - 170) $size Z"))
    }
    $sand = [SolidColorBrush]::new([Color]'#FFE6C58C')
    $dc.DrawGeometry($sand, $null, [Geometry]::Parse('M0 880 Q260 820 520 860 Q790 900 1024 840 L1024 1024 L0 1024 Z'))
    $bubble = [Pen]::new([SolidColorBrush]::new([Color]'#B3F4FBF8'), 9)
    foreach ($b in @(@(800, 250, 34), @(850, 160, 22), @(775, 105, 15))) {
        $dc.DrawEllipse([SolidColorBrush]::new([Color]'#26FFFFFF'), $bubble, [Point]::new($b[0], $b[1]), $b[2], $b[2])
    }
}

# Goldie from its game layers, using the scene offsets: fan (-0.335, -0.12) and fin (0.115, -0.155)
# units at 200 px per unit, each placed by its own sprite pivot.
$body = Load-Layer 'Goldie1'; $fan = Load-Layer 'Fan'; $fin = Load-Layer 'Wing'
$goldie = {
    param($dc, $scale)
    $dc.PushTransform([TranslateTransform]::new($size / 2 + 40 * $scale, $size / 2 + 20 * $scale))
    $dc.PushTransform([ScaleTransform]::new($scale, $scale))
    $dc.DrawImage($fan, [Rect]::new(-67 - 189, 24 - 280, 512, 512))
    $dc.DrawImage($body, [Rect]::new(-256, -256, 512, 512))
    $dc.DrawImage($fin, [Rect]::new(23 - 279, 31 - 287, 512, 512))
    $dc.Pop(); $dc.Pop()
}

Save-Icon 'AppIconBackground' $background
# Adaptive foreground keeps Goldie inside the 66% safe zone that launchers never mask.
Save-Icon 'AppIconForeground' { param($dc) & $goldie $dc 1.25 }
Save-Icon 'AppIcon' { param($dc) & $background $dc; & $goldie $dc 1.55 }
Write-Output "Icons written to $out"
