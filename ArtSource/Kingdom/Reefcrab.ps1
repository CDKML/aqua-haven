using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../Draw.ps1" -DrawingToolsOnly
$line='43243B'
function Paint-Side($held,$mode) {
    foreach($path in @('M173 298 L91 313 L53 374','M168 324 L110 348 L95 408','M197 349 L151 377 L151 424')){
        Paint-Shape '' $path $line 32
        Paint-Shape '' $path 'B55048' 15
    }
    if ($held) {
        Paint-Shape '' 'M167 276 L104 230 L80 159' $line 48
        Paint-Shape '' 'M167 276 L104 230 L80 159' 'E26747' 27
        Paint-Oval 'FFD17C' 104 227 21 21 $line 9
        Paint-Shape 'E46547' 'M79 195 Q-29 142 47 51 L78 123 L116 47 Q189 155 79 195Z' $line 12
        Paint-Shape 'FFB76A' 'M44 76 Q9 148 74 174 Q41 147 44 76Z'
        Paint-Shape 'A93F43' 'M86 177 Q148 147 117 79 Q130 139 86 177Z'
        Paint-Shape '' 'M23 33 L13 16 M79 29 L79 10 M133 32 L146 15' 'FFE18F' 12
    } else {
        $lift=if($mode -eq 'Walk'){60}elseif($mode -eq 'Startled'){99}else{0}
        $dc.PushTransform([TranslateTransform]::new(0,(-$lift)))
        Paint-Shape '' 'M184 316 L94 264' $line 45
        Paint-Shape '955066' 'M121 259 Q75 338 19 248 L67 249 L25 206 Q97 182 121 259Z' $line 11
        Paint-Shape '' 'M51 216 L80 223' 'DC846C' 9
        $dc.Pop()
    }
}
function Paint-Crab($mode){
    Paint-Side ($mode -in 'Both','Left') $mode
    $dc.PushTransform([MatrixTransform]::new(-1,0,0,1,512,0))
    Paint-Side ($mode -in 'Both','Right') $mode
    $dc.Pop()
    Paint-Shape 'BD494A' 'M121 263 L151 194 L189 202 L211 165 L256 186 L301 165 L323 202 L361 194 L391 263 L364 336 Q256 414 148 336 Z' $line 13
    Paint-Shape 'EF8058' 'M134 259 L157 207 L191 216 L216 181 L256 203 L296 181 L321 216 L355 207 L378 259 Q257 217 134 259Z'
    Paint-Shape 'F8B477' 'M150 306 Q255 336 362 306 L347 334 Q256 391 165 334Z'
    if($mode -eq 'Startled'){
        foreach($x in 198,314){
            Paint-Oval 'FFF1BC' $x 258 36 42 $line 10
            Paint-Oval $line $x 258 12 23
        }
        Paint-Oval $line 256 324 17 20
        Paint-Shape '' 'M209 128 L182 80 M256 114 L256 54 M303 128 L330 80' 'FFDC80' 15
    } else {
        foreach($side in 0,1){
            if($side){$dc.PushTransform([MatrixTransform]::new(-1,0,0,1,512,0))}
            Paint-Shape 'FFDE88' 'M154 233 L238 264 Q185 332 154 233Z' $line 12
            Paint-Oval $line 204 268 12 19
            if($side){$dc.Pop()}
        }
        Paint-Shape '' 'M222 334 Q255 305 290 334' $line 10
    }
}
foreach($pose in 'Walk','Both','Left','Right','Startled'){
    Save-Drawing "Reefcrab$pose" 512 {Paint-Crab $pose}
    $v=[DrawingVisual]::new()
    [RenderOptions]::SetBitmapScalingMode($v,[BitmapScalingMode]::HighQuality)
    $dc=$v.RenderOpen()
    $dc.DrawImage([BitmapImage]::new([Uri]::new("$PSScriptRoot/Terrace3.png")),[Rect]::new(0,0,848,477))
    $x=if($pose -eq 'Walk'){473}else{668}
    $y=if($pose -eq 'Walk'){270}else{210}
    $dc.DrawImage([BitmapImage]::new([Uri]::new("$root/Reefcrab$pose.png")),[Rect]::new($x,$y,174,174))
    $dc.Close()
    $t=[RenderTargetBitmap]::new(848,477,96,96,[PixelFormats]::Pbgra32)
    $t.Render($v)
    $png=[PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($t))
    $out=[IO.File]::Create("$PSScriptRoot/Reefcrab$pose.png")
    try{$png.Save($out)}finally{$out.Dispose()}
}
