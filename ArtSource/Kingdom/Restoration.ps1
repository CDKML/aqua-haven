using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$root=Resolve-Path "$PSScriptRoot/../../AquaHaven/Assets/AquaHaven/Content/Art/Kingdom"
$plate=[BitmapImage]::new([Uri]::new("$PSScriptRoot/../../Documentation/Aquariums/Terrace.png"))
$pieces=@(
    @('RoyalMosaic',164,649,344,206),
    @('RoseFan',12,536,210,280),
    @('ShellGate',1322,232,332,492)
)
for($stage=0;$stage -le 3;$stage++){
    $visual=[DrawingVisual]::new()
    [RenderOptions]::SetBitmapScalingMode($visual,[BitmapScalingMode]::HighQuality)
    $dc=$visual.RenderOpen()
    $dc.PushTransform([ScaleTransform]::new((848/1672),(477/941)))
    $dc.DrawImage($plate,[Rect]::new(0,0,1672,941))
    for($i=0;$i -lt $stage;$i++){
        $name,$x,$y,$w,$h=$pieces[$i]
        $img=[BitmapImage]::new([Uri]::new("$root/$name.png"))
        if($img.PixelWidth -ne $w -or $img.PixelHeight -ne $h){throw $name}
        $dc.DrawImage($img,[Rect]::new($x,$y,$w,$h))
    }
    $dc.Pop()
    $dc.Close()
    $target=[RenderTargetBitmap]::new(848,477,96,96,[PixelFormats]::Pbgra32)
    $target.Render($visual)
    $png=[PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($target))
    $out=[IO.File]::Create("$PSScriptRoot/Terrace$stage.png")
    try { $png.Save($out) } finally { $out.Dispose() }
}
