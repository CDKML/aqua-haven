using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
# Derived from the original Draw, Eelshade and Reefcrab vectors.
. "$PSScriptRoot/../../ArtSource/Draw.ps1" -DrawingToolsOnly
$art=$root
$root=$PSScriptRoot
Save-Drawing StrongChomper 512 {
    $line = '4A1E1E'
    # Tail and fins behind the body.
    Paint-Shape DA5D4C 'M112 284 Q78 248 42 246 Q30 252 40 270 L64 292 L42 318 Q32 340 48 346 Q82 342 112 300 Z' $line 9
    Paint-Shape C9474C 'M104 290 L66 280 Q74 300 66 318 Z'
    Paint-Shape 'E46846' 'M124 277 Q80 199 73 143 L151 174 L131 76 L208 130 L221 41 Q270 93 270 186 Z' $line 11
    Paint-Shape 'FFCC71' 'M84 155 L128 174 L102 193 Z M140 91 L181 118 L158 143 Z M225 56 L250 99 L218 105 Z'
    Paint-Shape '' 'M119 202 L157 230 M174 157 L204 204 M232 125 L240 177' '9D3847' 10
    Paint-Shape DA5D4C 'M170 362 Q150 386 154 414 Q176 420 204 386 Z M262 370 Q262 400 274 422 Q300 416 306 380 Z' $line 8
    # Lure stalk, behind the head.
    Paint-Shape '' 'M290 178 C300 112 338 80 386 82 C424 84 444 110 440 136' $line 24
    Paint-Shape '' 'M290 178 C300 112 338 80 386 82 C424 84 444 110 440 136' 8B385B 12
    # Wedge body.
    Paint-Shape 8B385B 'M108 292 C140 238 186 194 250 174 C318 152 376 176 398 232 C410 262 412 290 406 312 L392 386 C340 410 260 410 208 392 C164 376 128 336 108 292 Z' $line 10
    Paint-Shape 5B284D 'M112 296 C170 300 220 290 270 310 C300 322 330 330 352 330 L360 392 C300 412 230 404 190 384 C150 364 124 330 112 296 Z'
    Paint-Shape '' 'M212 206 Q258 182 300 186' F5C59A 13
    Paint-Oval F5C59A 182 252 13 9
    Paint-Shape 'FFC777' 'M143 277 L164 253 L188 322 L163 306 Z M174 235 L197 215 L216 267 L190 258 Z'
    # Sink the roots behind the rising jaw so its edge masks each tooth base.
    Paint-Shape F9E3C2 'M337 325 L346 291 Q349 282 354 290 L368 316 Z M369 315 L378 273 Q381 264 386 272 L401 304 Z M403 303 L411 272 Q414 265 419 272 L432 296 Z' $line 6
    Paint-Shape F5C59A 'M256 330 C300 336 350 312 420 288 Q448 282 446 304 C440 346 398 386 330 394 C292 398 262 380 250 356 Q246 336 256 330 Z' $line 9
    Paint-Shape E49B78 'M262 366 C306 382 380 368 430 322 C420 360 384 390 330 394 C298 396 274 386 262 366 Z'
    # Cheek, eye and stubborn brow.
    Paint-Oval F07F74 222 292 24 15
    Paint-Shape '' 'M214 288 l-4 8 M226 288 l-4 8' C9474C 4
    Paint-Oval FBEBD0 296 278 40 40 $line 9
    Paint-Oval 2A1414 308 286 19 22
    Paint-Oval FFFFF1 314 276 6 6
    Paint-Shape '' 'M258 236 Q300 230 340 260 Q352 248 350 236' $line 10
    # Lure bulb: muted amber, one small highlight, no glow.
    Paint-Oval F5AA45 440 168 36 36 $line 9
    Paint-Shape E08A35 'M408 178 Q440 208 474 176 Q466 202 440 204 Q414 202 408 178 Z'
    Paint-Shape '' 'M434 152 Q444 146 452 152' FFF2D7 7
}
$outline='34213D'
function Paint-EelHead($x,$y,$alarm) {
    $dc.PushTransform([TranslateTransform]::new($x,$y))
    Paint-Shape 'CE5682' 'M-50,-40 Q-65,-94 -49,-135 L-8,-85 L32,-154 L40,-87 L119,-132 L89,-52 L151,-70 L76,-7 Z' $outline 9
    Paint-Shape 'AC4477' 'M-12,31 L90,92 L75,56 L144,64 L83,2 Z' $outline 10
    Paint-Shape 'FFCC83' 'M-48,-122 L-24,-90 L-49,-85 Z M28,-134 L30,-99 L8,-103 Z M108,-118 L96,-87 L78,-99 Z'
    Paint-Shape '573568' 'M68,-25 Q13,-99 -55,-40 Q-95,-8 -82,26 Q-51,68 27,45 Q52,40 70,19' $outline 10
    Paint-Shape 'E6A278' 'M-78,21 Q-34,35 38,18 Q57,32 17,43 Q-55,60 -78,21Z'
    Paint-Shape '' 'M-76,20 Q-42,30 -16,19' $outline 7
    if ($alarm) {
        Paint-Oval 'FFE4A4' -22 -12 29 32 $outline 7
        Paint-Oval $outline -29 -11 11 18
        Paint-Oval 'FFF5DB' -33 -20 5 5
        Paint-Oval $outline -56 28 11 13
    } else {
        Paint-Shape 'FFD37D' 'M-53,-29 L16,-17 Q-22,31 -53,-29Z' $outline 7
        Paint-Oval $outline -25 -15 8 12
    }
    Paint-Shape '' 'M31,-6 L44,-14 M39,6 L52,-2' 'E38A82' 7
    $dc.Pop()
}
function Paint-EelBack($body,$stripe) {
    Paint-Shape '42305D' $body $outline 11
    Paint-Shape '' $stripe 'A36198' 15
}
Save-Drawing StrongEelshadeSwim 512 {
    Paint-EelBack 'M125,216 C261,31 318,383 433,233 L487,158 Q506,258 450,301 C287,466 260,148 146,299 Z' 'M151,215 C259,92 335,385 458,235'
    Paint-Shape 'E59B81' 'M165,271 C279,174 306,434 452,289 C309,454 259,204 165,289Z'
    Paint-EelHead 102 254 $false
}
Save-Drawing StrongEelshadeCoil 512 {
    Paint-EelBack 'M89,355 C-61,92 230,-69 404,77 C566,212 490,493 253,485 Q158,482 113,426 C313,497 473,347 400,190 C324,28 67,111 140,312 Z' 'M76,300 C9,57 286,-41 421,125 Q486,218 449,324'
    Paint-Shape '' 'M123,300 C77,134 265,50 366,130' 'E39A83' 12
    Paint-EelHead 113 393 $false
}
Save-Drawing StrongEelshadeStartled 512 {
    Paint-EelBack 'M128,241 C243,277 176,419 318,377 C435,339 211,186 330,93 Q407,41 484,133 Q371,86 391,182 C425,307 471,436 300,460 Q140,478 107,307 Z' 'M147,273 C279,550 473,384 362,198 Q321,110 385,100'
    Paint-EelHead 112 262 $true
    Paint-Shape '' 'M39,96 L21,73 M91,91 L81,47 M140,76 L159,46' 'FFDC86' 16
}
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
    foreach($side in 0,1){
        if($side){$dc.PushTransform([MatrixTransform]::new(-1,0,0,1,512,0))}
        Paint-Shape 'B74642' 'M158,297 L137,207 L164,210 L151,113 L184,133 L192,120 L218,144 L248,202 Z' $line 12
        Paint-Shape 'FFBC68' 'M159,126 L185,144 L164,164 Z M195,131 L215,151 L198,151 Z'
        if($side){$dc.Pop()}
    }
    Paint-Shape '983B50' 'M121 263 L151 194 L189 202 L211 165 L256 186 L301 165 L323 202 L361 194 L391 263 L364 336 Q256 414 148 336 Z' $line 13
    Paint-Shape 'DA644A' 'M134 259 L157 207 L191 216 L216 181 L256 203 L296 181 L321 216 L355 207 L378 259 Q257 217 134 259Z'
    Paint-Shape 'FFCB78' 'M211,182 L256,201 L301,182 L256,237 Z'
    Paint-Shape 'F8B477' 'M150 306 Q255 336 362 306 L347 334 Q256 391 165 334Z'
    if($mode -eq 'Startled'){
        foreach($x in 198,314){
            Paint-Oval 'FFF1BC' $x 258 36 42 $line 10
            Paint-Oval $line $x 258 12 23
        }
        Paint-Oval $line 256 324 17 20
        Paint-Shape '' 'M219 97 L197 63 M256 103 L256 37 M293 97 L315 63' 'FFDC80' 15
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
    Save-Drawing "StrongReefcrab$pose" 512 {Paint-Crab $pose}
}
$names=@('Chomper','EelshadeSwim','EelshadeCoil','EelshadeStartled','ReefcrabWalk','ReefcrabBoth','ReefcrabLeft','ReefcrabRight','ReefcrabStartled')
$panel=[DrawingVisual]::new()
$c=$panel.RenderOpen()
$row=0
foreach($scene in 'SunlitCove','EmeraldForest','ForgottenKingdomPlate'){
    $bg=[BitmapImage]::new([uri](Join-Path $art "$scene.png"))
    $y=220*$row
    $c.PushClip([RectangleGeometry]::new([Rect]::new(0,$y,540,220)))
    $c.DrawImage($bg,[Rect]::new(0,($y-42),540,304))
    for($i=0;$i -lt 9;$i++){
        $x=24+180*($i%3)
        $top=$y+7+73*[math]::Floor($i/3)
        $id=$names[$i]
        $normal=[BitmapImage]::new([uri](Join-Path $art "$id.png"))
        $strong=[BitmapImage]::new([uri](Join-Path $root "Strong$id.png"))
        if($strong.PixelWidth -ne 512 -or $strong.PixelHeight -ne 512){throw $id}
        $buf=[byte[]]::new(1048576)
        $strong.CopyPixels($buf,2048,0)
        for($p=0;$p -lt 512;$p++){
            foreach($idx in @($p,(261632+$p),($p*512),($p*512+511))){
                if($buf[4*$idx+3]){throw "Edge $id"}
            }
        }
        $c.DrawImage($normal,[Rect]::new($x,$top,60,60))
        $c.DrawImage($strong,[Rect]::new(($x+68),$top,60,60))
    }
    $c.Pop()
    $row++
}
$c.Close()
$target=[RenderTargetBitmap]::new(540,660,96,96,[PixelFormats]::Pbgra32)
$target.Render($panel)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$stream=[IO.File]::Create((Join-Path $root 'Compare.png'))
try{$png.Save($stream)}finally{$stream.Dispose()}
