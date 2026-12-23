using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
. "$PSScriptRoot/../../ArtSource/Draw.ps1" -DrawingToolsOnly
$art=$root
$root=$PSScriptRoot
$ink='23384A'
Save-Drawing TapHand 256 {
    Paint-Shape 'FFE0A0' 'M94,202 Q79,194 61,166 L28,123 C14,99 37,82 56,98 L80,120 L80,36 C80,10 116,10 116,36 L116,84 C120,63 147,65 152,86 C161,69 185,77 188,96 C201,83 222,96 222,116 Q224,174 192,206Z' $ink 10
    Paint-Shape 'FFFADE' 'M85,125 L85,36 C85,17 111,15 111,36 L111,108 Q126,98 124,80 Q142,66 146,92 L146,109 Q155,105 159,87 Q178,78 182,103 L182,118 Q194,112 196,99 Q214,93 215,123 Q206,168 164,180 Q113,194 84,162 L32,118 Q22,96 48,99 Z'
    Paint-Shape '' 'M116,84 V109 M152,86 V113 M188,96 V122 M79,119 Q111,121 122,152' '8B5342' 7
    Paint-Shape 'F39D3C' 'M86,196 Q140,186 196,198 Q207,201 202,234 Q145,246 84,232 Q75,204 86,196Z' $ink 10
    Paint-Shape 'FFDA71' 'M88,201 Q139,193 195,203 L197,217 Q146,207 86,217Z'
    Paint-Oval '68DBC9' 144 216 15 15 $ink 6
    Paint-Oval 'FFFDE7' 140 212 5 5
}
Save-Drawing TapRing 256 {
    foreach($w in 26,15){
        $pen=[Pen]::new([Brush]$(if($w -eq 26){'#86334650'}else{'#FFF6AE'}),$w)
        $dc.DrawEllipse($null,$pen,[Point]::new(128,128),106,106)
    }
}
function Read-Art($file){[BitmapImage]::new([uri]$file)}
$hand=Read-Art "$root/TapHand.png"
$ring=Read-Art "$root/TapRing.png"
$pixels=[byte[]]::new(256*256*4)
$hand.CopyPixels($pixels,1024,0)
$first=0
while($pixels[4*$first+3] -lt 128){$first++}
$y=[Math]::Floor($first/256)
$xs=@(0..255 | Where-Object {$pixels[4*($y*256+$_)+3] -ge 128})
$tip=($xs[0]+$xs[-1]+1)/2
"Tip $tip $y"
if([Math]::Abs($tip-98) -gt 1 -or $y -lt 9 -or $y -gt 14){throw 'Tip moved'}
$vis=[DrawingVisual]::new()
$c=$vis.RenderOpen()
$j=0
foreach($scene in 'SunlitCove','EmeraldForest','ForgottenKingdomPlate'){
    $x=200*$j
    $c.PushClip([RectangleGeometry]::new([Rect]::new($x,0,200,192)))
    $c.DrawImage((Read-Art "$art/$scene.png"),[Rect]::new(($x-70),0,341,192))
    foreach($step in 0,1,2){
        $tx=$x+39+60*$step
        $ty=88
        $scale=48/256
        if($step){
            $r=if($step -eq 1){13}else{23}
            $c.PushOpacity($(if($step -eq 1){1}else{.5}))
            $c.DrawImage($ring,[Rect]::new(($tx-$r),($ty-$r),(2*$r),(2*$r)))
            $c.Pop()
        }
        if($j -eq 0){$c.PushTransform([RotateTransform]::new(180,$tx,$ty))}
        $gap=if($step -eq 1){0}else{7}
        $c.DrawImage($hand,[Rect]::new(($tx-$tip*$scale),($ty-$y*$scale+$gap),48,48))
        if($j -eq 0){$c.Pop()}
    }
    $c.Pop()
    $j++
}
$c.Close()
$target=[RenderTargetBitmap]::new(600,192,96,96,[PixelFormats]::Pbgra32)
$target.Render($vis)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$stream=[IO.File]::Create((Join-Path $root 'Contact.png'))
try{$png.Save($stream)}finally{$stream.Dispose()}
