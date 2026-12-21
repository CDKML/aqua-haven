using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$art=Resolve-Path "$PSScriptRoot/../../AquaHaven/Assets/AquaHaven/Content/Art"
function Stamp($file,$x,$y,$w,$h){
    $img=[BitmapImage]::new([Uri]::new($file))
    if($w -eq 848 -and ($img.PixelWidth -ne 1672 -or $img.PixelHeight -ne 941)){throw $file}
    $dc.DrawImage($img,[Rect]::new($x,$y,$w,$h))
}
foreach($name in 'SunlitCove','Canopy','Terrace'){
    $visual=[DrawingVisual]::new()
    $dc=$visual.RenderOpen()
    $folder=if($name -eq 'SunlitCove'){$art}else{$PSScriptRoot}
    Stamp "$folder/$name.png" 0 0 848 477
    foreach($part in 'Fan','Goldie1','Wing'){Stamp "$art/$part.png" 200 151 110 110}
    Stamp "$art/Lumi.png" 440 224 65 65
    Stamp "$art/Coin.png" 323 302 40 40
    Stamp "$art/Bloo.png" 580 117 98 98
    $dc.Close()
    $target=[RenderTargetBitmap]::new(848,477,96,96,[PixelFormats]::Pbgra32)
    $target.Render($visual)
    $png=[PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($target))
    $out=[IO.File]::Create("$PSScriptRoot/${name}Phone.png")
    try { $png.Save($out) } finally { $out.Dispose() }
}
