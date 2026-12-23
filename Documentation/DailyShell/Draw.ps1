using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
. "$PSScriptRoot/../../ArtSource/Draw.ps1" -DrawingToolsOnly
$root=$PSScriptRoot
$edge='542C3A'
$sea='203D4C'
function Shape($fill,$path,$stroke=$edge,$width=4){
    Paint-Shape $fill $path $stroke $width
}
function Spot($fill,$x,$y,$r,$line=$null){
    Paint-Oval $fill $x $y $r $r $line 4
}
function Turn($count,$draw){
    for($i=0;$i -lt $count;$i++){
        $dc.PushTransform([RotateTransform]::new(360*$i/$count,64,64))
        & $draw
        $dc.Pop()
    }
}
function Sprite($name,$art){
    Save-Drawing $name 512 {
        $dc.PushTransform([ScaleTransform]::new(4,4))
        & $art
        $dc.Pop()
    }
}
$cream='FFF4C7'
$gold='FFC358'
$rust='BB5740'
foreach($stage in 'Closed','Half','Open'){
    Sprite "Shell$stage" {
        if($stage -ne 'Closed'){
            $dc.PushTransform([ScaleTransform]::new(1,$(if($stage -eq 'Half'){0.61}else{1}),64,83))
            Shape 'FFCA86' 'M27,85 Q2,70 13,50 Q9,31 30,30 Q34,13 50,18 Q64,3 78,18 Q96,12 99,30 Q119,31 115,50 Q127,70 101,85 Z'
            Shape 'CE5570' 'M30,82 Q9,63 21,52 Q17,39 35,39 Q38,23 53,28 Q64,14 75,28 Q90,23 94,39 Q110,39 107,52 Q120,65 98,82 Z' 'A94B56' 3
            & {
                foreach($a in -56,-29,0,29,56){
                    $dc.PushTransform([RotateTransform]::new($a,64,82))
                    Paint-Shape 'FF9380' 'M64,79 Q54,34 64,28 Q73,34 64,79'
                    $dc.Pop()
                }
            }
            Paint-Oval '863858' 64 79 36 15
            $dc.Pop()
        }
        Shape 'E96B56' 'M11,81 Q17,107 38,106 Q48,117 64,113 Q80,117 90,106 Q111,107 117,81 Z'
        Paint-Shape 'FFAB68' 'M17,84 Q24,102 38,101 L32,89 M36,91 Q47,111 60,109 L56,94 M63,94 L65,109 Q81,109 87,91'
        Paint-Oval 'FFD590' 64 81 53 15 $edge 4
        Paint-Oval 'A53D56' 64 80 46 10
        Paint-Oval 'F28678' 64 82 32 6
        if($stage -eq 'Half'){
            Paint-Oval 'FFE37C' 64 79 45 10
            Paint-Oval 'FFFECA' 64 77 34 8
            foreach($x in 43,65,84){
                $dc.PushTransform([TranslateTransform]::new($x,$(if($x -eq 65){54}else{65})))
                Shape 'FFFCDB' 'M0,-14 Q1,-2 10,0 Q1,2 0,14 Q-1,2 -10,0 Q-1,-2 0,-14Z' 'FFCA52' 2
                $dc.Pop()
            }
        }
        if($stage -eq 'Closed'){
            Paint-Oval 'ED7960' 64 82 46 10
            Shape 'FF946A' 'M10,78 Q5,57 22,55 Q24,40 42,44 Q54,29 66,39 Q82,32 92,47 Q107,44 109,59 Q124,62 117,79 Q107,91 92,86 Q81,96 66,89 Q48,96 35,86 Q18,91 10,78Z'
            Paint-Shape 'FFD18A' 'M13,75 Q10,59 24,59 L29,79 Q26,55 39,49 L48,80 Q43,37 63,42 L64,83 Q68,39 82,44 Q90,50 82,78 L94,51 Q108,51 100,78 L110,63 Q118,67 114,75 Q105,85 93,78 Q80,87 65,82 Q46,88 35,79 Q22,85 13,75'
            Shape $null 'M34,86 Q29,69 23,56 M65,88 L65,41 M92,86 Q99,70 108,59' 'C45349' 2.5
            Paint-Shape $cream 'M47,64 Q45,43 60,44 Q52,49 47,64 M29,62 Q28,50 39,50Z'
            Spot $gold 64 88 11 $edge
            Spot '52BFAF' 64 87 7
            Spot '9FF3D0' 63 86 5
            Spot 'FFFFFF' 62 84 2.6
        }
    }
}
Sprite PearlLantern {
    Paint-Shape $null 'M54,31 A13,13 0 1 1 74,31' $sea 11
    Paint-Shape $null 'M54,31 A13,13 0 1 1 74,31' $gold 5
    Shape '31979A' 'M41,44 L48,94 Q64,121 80,94 L87,44Z' $sea
    Shape '31979A' 'M36,50 Q14,69 39,90 L49,88 L46,50Z M92,50 Q114,69 89,90 L79,88 L82,50Z' $sea 3
    Spot '5ECAB6' 64 68 35 $sea
    Spot 'B2F6CE' 61 65 29
    Spot 'FFE69A' 64 70 21 '508E82'
    Spot $cream 62 67 16
    Spot 'FFFFFF' 56 60 6
    Shape $gold 'M26,48 Q40,43 48,29 L80,29 Q88,43 102,48 Q68,56 26,48Z' $sea
    Paint-Shape $cream 'M40,46 L53,33 L64,33 L57,45Z'
    Shape $gold 'M40,96 Q64,102 88,96 L93,109 Q64,118 35,109Z' $sea
}
Sprite Starfish {
    $star='M54,37 Q66,-17 77,37 Q79,47 95,45 Q142,40 99,71 Q90,76 96,91 Q112,133 71,102 Q64,96 54,104 Q16,132 31,88 Q37,75 24,68 Q-12,40 33,45 Q51,48 54,37Z'
    Shape 'D75151' $star
    Paint-Shape 'FF9362' 'M58,35 Q67,-6 73,40 Q74,55 102,49 Q119,46 94,63 Q81,69 91,96 Q96,108 75,94 Q62,84 40,104 Q28,112 38,85 Q45,71 23,60 Q4,48 31,49 Q56,54 58,35Z'
    Turn 5 { Spot 'FFE18A' 64 43 4; Spot $cream 64 31 2 }
    Spot 'FFBF68' 64 65 12
    Spot $cream 60 60 4
}
Sprite Chest {
    Shape '844134' 'M18,98 H39 L36,113 H19Z M89,98 H110 L109,113 H92Z' $edge 3
    Shape 'A34B37' 'M14,66 L19,104 Q65,113 109,104 L114,66Z'
    Shape 'ED8050' 'M12,66 Q6,25 33,24 H95 Q122,25 116,66Z'
    Paint-Shape 'FFBA68' 'M18,46 Q20,28 33,28 H96 Q104,29 108,40Z'
    Paint-Shape 'C25838' 'M14,52 L113,44 L113,60 H14Z'
    Shape $null 'M15,53 H113 M20,87 H108' '873436' 3
    foreach($x in 24,90){
        $dc.PushTransform([TranslateTransform]::new($x,0))
        Shape $gold 'M0,104 V44 Q0,29 8,24 H20 Q11,31 11,44 V106Z' $edge 3
        Spot $cream 5 41 2
        $dc.Pop()
    }
    Shape $gold 'M11,61 H117 V73 H11Z'
    Shape 'FFE486' 'M50,56 H78 V82 L64,89 L50,82Z'
    Spot $edge 64 68 5
    Paint-Shape $edge 'M64,69 L59,79 H69Z'
}
Sprite GlassFloat {
    Shape $gold 'M54,95 Q56,107 43,115 L55,120 L64,113 L74,120 L85,115 Q72,107 74,95Z' $sea 3
    Spot '4ABCAC' 64 73 43 $sea
    Spot '80E9CA' 60 68 36
    Paint-Shape '288A90' 'M26,76 Q54,97 102,61 Q98,112 64,112 Q33,110 26,76Z'
    Spot 'C4FFE0' 83 80 6
    Spot 'FFFFFF' 43 55 6
    Shape $null 'M64,33 C28,11 75,-4 64,31 C87,0 100,31 64,33' $edge 11
    Shape $null 'M64,33 C28,11 75,-4 64,31 C87,0 100,31 64,33' $gold 5
    foreach($w in 10,5){Shape $null 'M25,62 Q64,101 102,62 M64,33 Q34,67 55,113 M64,33 Q94,67 73,113' $(if($w -eq 10){$edge}else{'FFD58C'}) $w}
    Paint-Oval $gold 64 34 15 6 $edge 3
}
Sprite Wheel {
    Turn 8 {
        Shape 'E88D49' 'M60,64 L60,23 Q51,7 64,7 Q77,7 68,23 L68,64Z' $edge 3
        Spot $cream 62 13 2
    }
    foreach($w in 17,10){Paint-Shape $null 'M64,28 A36,36 0 1 1 63.99,28Z' $(if($w -eq 17){$edge}else{$gold}) $w}
    Turn 8 {Spot $rust 64 28 3}
    Spot $gold 64 64 17 $edge
    Spot '42BDAC' 64 64 9 $edge
    Spot $cream 61 61 3
}
Sprite CoralCrown {
    Shape 'ED615A' 'M26,92 Q25,72 13,59 Q5,48 13,43 Q19,41 25,53 Q23,28 32,30 Q40,31 36,56 Q39,71 51,63 Q55,57 44,44 Q38,33 47,32 Q52,32 57,40 Q54,16 64,16 Q74,16 71,41 Q79,27 85,35 Q90,40 77,53 Q71,64 82,66 Q97,65 92,41 Q90,29 100,31 Q107,32 103,53 Q113,38 118,50 Q121,55 111,64 Q101,75 102,92Z'
    Shape $null 'M31,38 Q27,66 45,74 M64,25 V56 M98,40 L97,56' 'FFB577' 5
    Shape $gold 'M21,78 Q64,91 107,78 L103,102 Q64,115 25,102Z'
    Shape '6EDAC5' 'M64,72 L80,92 L64,111 L48,92Z' $edge 3
    Spot $cream 61 89 4
    Spot $cream 36 93 4
    Spot $cream 92 93 4
}
Sprite Bottle {
    $dc.PushTransform([RotateTransform]::new(33,64,64))
    Shape 'DA854D' 'M51,9 H77 L73,29 H55Z'
    Shape '43B1A2' 'M51,22 H77 V45 Q94,56 94,69 V106 Q94,118 64,118 Q34,118 34,106 V69 Q34,56 51,45Z' $sea
    Paint-Shape '88E4BD' 'M55,31 H72 V48 Q90,56 90,76 Q54,97 39,79 Q36,59 55,47Z'
    Shape '85E7CA' 'M47,22 H81 V33 H47Z' $sea 3
    Shape 'FFDA88' 'M44,65 L77,55 Q85,57 82,67 L85,95 L52,105Z' $edge 3
    Shape $null 'M46,72 L82,63 M52,83 L70,78 M56,90 L66,87' 'B76B44' 3
    Spot 'DB5654' 78 82 7 $edge
    Shape $null 'M44,60 L54,51 M54,27 H62' $cream 4
    $dc.Pop()
}
$items='PearlLantern','Starfish','Chest','GlassFloat','Wheel','CoralCrown','Bottle'
$sheet=[DrawingVisual]::new()
$canvas=$sheet.RenderOpen()
$canvas.DrawRectangle([Brush]'#256482',$null,[Rect]::new(0,0,560,344))
$index=0
foreach($id in (@('ShellClosed','ShellHalf','ShellOpen')+$items)){
    $img=[BitmapImage]::new([uri](Join-Path $root "$id.png"))
    if($img.PixelWidth -ne 512 -or $img.PixelHeight -ne 512){throw $id}
    $pixels=[byte[]]::new(512*512*4)
    $img.CopyPixels($pixels,2048,0)
    for($i=0;$i -lt 512;$i++){
        foreach($pos in @($i,(261632+$i),($i*512),($i*512+511))){
            if($pixels[$pos*4+3]){throw "Edge $id"}
        }
    }
    if($index -lt 3){
        $canvas.DrawImage($img,[Rect]::new((16+178*$index),0,166,166))
    }else{
        $x=10+80*($index-3)
        $canvas.DrawImage($img,[Rect]::new($x,183,60,60))
        Save-Drawing "$($id)Locked" 512 {
            $dc.PushOpacityMask([ImageBrush]::new($img))
            $dc.DrawRectangle([Brush]'#102B42',$null,[Rect]::new(0,0,512,512))
            $dc.Pop()
        }
        $shadow=[BitmapImage]::new([uri](Join-Path $root "$($id)Locked.png"))
        $mask=[byte[]]::new($pixels.Length)
        $shadow.CopyPixels($mask,2048,0)
        for($p=3;$p -lt $mask.Length;$p+=4){
            if($mask[$p] -ne $pixels[$p]){throw "Alpha mismatch $id"}
        }
        $canvas.DrawImage($shadow,[Rect]::new($x,261,60,60))
    }
    $index++
}
$canvas.Close()
$target=[RenderTargetBitmap]::new(560,344,96,96,[PixelFormats]::Pbgra32)
$target.Render($sheet)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$stream=[IO.File]::Create((Join-Path $root 'Sheet.png'))
try{$png.Save($stream)}finally{$stream.Dispose()}
