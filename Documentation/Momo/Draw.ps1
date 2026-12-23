using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
. "$PSScriptRoot/../../ArtSource/Draw.ps1" -DrawingToolsOnly
$art=$root
$root=$PSScriptRoot
$ink='662E48'
$pink='FFABBC'
$cream='FFF1CF'
function Form($color,$path,$line=$ink,$w=2.7){ Paint-Shape $color $path $line $w }
function Gill($x,$y,$angle,$scale){
    $dc.PushTransform([TranslateTransform]::new($x,$y))
    $dc.PushTransform([RotateTransform]::new($angle))
    $dc.PushTransform([ScaleTransform]::new($scale,$scale))
    Form 'ED527B' 'M-3,3 Q-7,-3 -6,-10 C-15,-16 -9,-21 -5,-18 C-8,-32 5,-32 4,-20 Q13,-25 9,-15 L5,-10 Q4,0 1,4Z' $ink 2.4
    Form $null 'M-1,-3 L-1,-21' 'FF9C95' 2.7
    $dc.Pop();$dc.Pop();$dc.Pop()
}
$poses='Momo','MomoSwim','MomoCarry','MomoDrop','MomoTuck'
foreach($pose in $poses){
    $tuck=$pose -eq 'MomoTuck'
    $carry=$pose -eq 'MomoCarry'
    $drop=$pose -eq 'MomoDrop'
    $stroke=$pose -eq 'MomoSwim'
    Save-Drawing $pose 512 {
        $dc.PushTransform([ScaleTransform]::new(4,4))
        if($tuck){
            Form 'FC879F' 'M46,63 C20,53 15,79 19,92 Q27,111 60,98 L58,85 Q22,96 46,63Z'
        }elseif($stroke){
            Form 'FC879F' 'M49,63 C24,49 25,75 6,79 Q16,103 46,83Z'
            Paint-Shape 'FFC2CB' 'M9,80 Q26,77 32,65 Q29,83 13,85Z'
        }else{
            Form 'FC879F' 'M49,69 C34,42 21,59 7,40 Q1,72 41,82Z'
            Paint-Shape 'FFCAD0' 'M9,45 Q14,53 28,55 Q15,56 9,51Z'
        }
        Form 'EF829C' 'M66,79 Q62,105 52,94 L51,80Z'
        Form $pink 'M82,54 Q56,49 37,63 Q32,70 23,66 Q30,80 46,86 Q68,98 89,82Z'
        Paint-Shape $cream 'M34,79 Q53,84 72,73 L83,84 Q62,97 34,79Z'
        if(!$tuck){
            if($stroke -or $carry){Form $pink 'M48,79 C38,80 21,92 33,92 Q45,93 53,84'}
            else{Form $pink 'M47,82 Q29,96 40,99 Q48,100 54,88'}
            Gill 96 48 $(if($drop){18}else{27}) .9
            Gill 95 45 53 .70
        }
        if($carry){ Form 'ED829F' 'M92,77 C104,77 119,81 116,94 Q112,100 106,91 L92,91Z' }
        if($drop){ Form $pink 'M95,78 Q123,69 121,80 Q120,89 95,91Z' }
        Form $pink 'M55,66 C53,42 77,28 98,40 C108,45 108,53 114,60 C127,76 108,87 89,87 Q61,89 55,66Z'
        Paint-Shape $cream 'M67,77 Q78,71 96,70 Q109,70 116,65 C123,80 95,94 67,77Z'
        Form $null 'M72,44 Q80,39 89,41' 'FFE2DA' 3.5
        if($tuck){
            Gill 60 59 -145 .85
            Gill 59 59 -104 .94
            Gill 60 55 -68 .85
        }else{
            $lean=if($carry){-17}elseif($drop){13}else{0}
            Gill 63 51 (-23+$lean) 1.05
            Gill 58 54 (-60+$lean) 1.04
            Gill 57 60 $(if($drop){-112}else{-96}) .74
        }
        Paint-Oval 'F47789' 78 70 6 3.2
        Paint-Oval 'F47789' 112 69 3 2
        if($drop -or $tuck){
            $eyes=if($drop){'M77,62 Q84,51 92,62 M102,61 Q106,53 111,61'}else{'M77,56 L89,61 L78,64 M110,57 L103,61 L111,64'}
            Form $null $eyes $ink 3
        }else{
            foreach($x in 85,106){
                $rx=if($x -eq 85){8.6}else{5.7}
                Paint-Oval 'FFF7E4' $x 60 $rx 10 $ink 2
                Paint-Oval '48223D' ($x+1.6) 61 ($rx*.76) 8.3
                Paint-Oval 'FFFFFF' ($x+3) 57 2.3 2.5
            }
        }
        if($drop){
            Form '8C3049' 'M90,69 Q97,71 104,68 Q100,84 90,69Z' $ink 2
            Paint-Oval 'FF9185' 97 73 3 1.7
        }elseif($tuck){Form $null 'M92,73 Q96,68 101,72' $ink 2}
        else{Form $null 'M92,70 Q97,76 102,69' $ink 2.3}
        # Small scallop satchel with an open, pellet-filled rim.
        Form $null 'M44,62 L55,76' '994547' 4
        foreach($x in 48,55,62){Paint-Oval 'E49742' $x 74 4 4 '713541' 1.6}
        Form 'FFCA78' 'M42,75 Q47,71 52,76 Q57,72 61,76 Q67,72 68,79 Q66,91 55,92 Q45,90 42,75Z' $ink 2
        Form $null 'M49,79 L53,87 M57,79 V88 M64,79 L61,86' 'D8794E' 2
        if($carry){
            Paint-Oval 'D9863B' 102 92 11 11 '713541' 2.5
            Paint-Oval 'FFD479' 102 89 6 5
            Form $pink 'M77,82 Q87,91 94,87 C99,85 98,98 91,99 Q74,99 72,87'
        }elseif($drop){
            Form $pink 'M75,83 Q75,104 85,103 Q92,102 86,94 L85,86'
        }elseif($tuck){
            Form $pink 'M76,88 C60,74 77,61 82,76 L86,86'
            Form $pink 'M103,86 C99,74 113,66 114,77 Q115,84 103,86'
        }else{Form $pink 'M75,82 Q68,102 80,99 Q85,97 87,87'}
        $dc.Pop()
    }
}
$vis=[DrawingVisual]::new()
$c=$vis.RenderOpen()
$c.DrawRectangle([Brush]'#163952',$null,[Rect]::new(0,0,800,540))
function Stamp($folder,$id,$x,$y,$w){
    $img=[BitmapImage]::new([uri](Join-Path $folder "$id.png"))
    $c.DrawImage($img,[Rect]::new($x,$y,$w,$w))
}
for($i=0;$i -lt 5;$i++){Stamp $root $poses[$i] (160*$i) 0 160}
$j=0
foreach($scene in 'SunlitCove','EmeraldForest','ForgottenKingdomPlate'){
    $y=160+100*$j
    $bg=[BitmapImage]::new([uri](Join-Path $art "$scene.png"))
    $c.PushClip([RectangleGeometry]::new([Rect]::new(0,$y,800,100)))
    $c.DrawImage($bg,[Rect]::new(0,($y-182),800,450))
    $c.Pop()
    Stamp $art GoldieWhole1 3 ($y+10) 80
    Stamp $art Lumi 89 ($y+13) 74
    for($i=0;$i -lt 5;$i++){Stamp $root $poses[$i] (165+91*$i) ($y+5) 90}
    Stamp $art Koro 630 ($y+6) 88
    Stamp $art Bloo 715 ($y+9) 82
    $j++
}
for($i=0;$i -lt 5;$i++){Stamp $root $poses[$i] (50+160*$i) 470 60}
$c.Close()
$target=[RenderTargetBitmap]::new(800,540,96,96,[PixelFormats]::Pbgra32)
$target.Render($vis)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$stream=[IO.File]::Create((Join-Path $root 'Compare.png'))
try{$png.Save($stream)}finally{$stream.Dispose()}
