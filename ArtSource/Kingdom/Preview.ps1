using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$root=Resolve-Path "$PSScriptRoot/../../AquaHaven/Assets/AquaHaven/Content/Art"
$visual=[DrawingVisual]::new()
$dc=$visual.RenderOpen()
$plate=[BitmapImage]::new([Uri]::new("$root/ForgottenKingdomPlate.png"))
if ($plate.PixelWidth -ne 1672 -or $plate.PixelHeight -ne 941) {throw 'Check plate dimensions'}
$dc.DrawImage($plate,[Rect]::new(0,0,848,477))
$dc.Close()
$target=[RenderTargetBitmap]::new(848,477,96,96,[PixelFormats]::Pbgra32)
$target.Render($visual)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$out=[IO.File]::Create("$PSScriptRoot/KingdomBarePhone.png")
try { $png.Save($out) } finally { $out.Dispose() }
