using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
Add-Type -AssemblyName PresentationCore, WindowsBase
$root=Resolve-Path "$PSScriptRoot/../AquaHaven/Assets/AquaHaven/Content/Art"
$visual=[DrawingVisual]::new()
$dc=$visual.RenderOpen()
$x=0
foreach ($icon in 'BlooRange','BlooRecharge','BlooPower') {
    $image=[BitmapImage]::new([Uri]::new("$root/$icon.png"))
    $dc.DrawRoundedRectangle([Brush]'#163A4A',$null,[Rect]::new($x,0,72,72),14,14)
    $dc.DrawImage($image,[Rect]::new(($x+7),7,58,58))
    $x+=80
}
$dc.Close()
$target=[RenderTargetBitmap]::new(232,72,96,96,[PixelFormats]::Pbgra32)
$target.Render($visual)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$out=[IO.File]::Create("$PSScriptRoot/BlooBadges.png")
try { $png.Save($out) } finally { $out.Dispose() }
