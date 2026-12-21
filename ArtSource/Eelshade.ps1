# Original vector art for #168. Uses the same WPF path helpers as the Cove cast.
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Draw.ps1" -DrawingToolsOnly
$outline='34213D'
function Paint-EelHead($x,$y,$alarm) {
    $dc.PushTransform([TranslateTransform]::new($x,$y))
    Paint-Shape 'C86772' 'M-14,-49 Q18,-113 69,-97 L48,-68 L94,-76 L59,-29 Z' $outline 9
    Paint-Shape '794367' 'M68,-25 Q13,-99 -55,-40 Q-95,-8 -82,26 Q-51,68 27,45 Q52,40 70,19' $outline 10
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
    Paint-Shape '744065' $body $outline 11
    Paint-Shape '' $stripe 'AF5980' 15
}
Save-Drawing EelshadeSwim 512 {
    Paint-EelBack 'M125,216 C261,31 318,383 433,233 L487,158 Q506,258 450,301 C287,466 260,148 146,299 Z' 'M151,215 C259,92 335,385 458,235'
    Paint-Shape 'E59B81' 'M165,271 C279,174 306,434 452,289 C309,454 259,204 165,289Z'
    Paint-EelHead 102 254 $false
}
Save-Drawing EelshadeCoil 512 {
    Paint-EelBack 'M89,355 C-61,92 230,-69 404,77 C566,212 490,493 253,485 Q158,482 113,426 C313,497 473,347 400,190 C324,28 67,111 140,312 Z' 'M76,300 C9,57 286,-41 421,125 Q486,218 449,324'
    Paint-Shape '' 'M123,300 C77,134 265,50 366,130' 'E39A83' 12
    Paint-EelHead 113 393 $false
}
Save-Drawing EelshadeStartled 512 {
    Paint-EelBack 'M128,241 C243,277 176,419 318,377 C435,339 211,186 330,93 Q407,41 484,133 Q371,86 391,182 C425,307 471,436 300,460 Q140,478 107,307 Z' 'M147,273 C279,550 473,384 362,198 Q321,110 385,100'
    Paint-EelHead 112 262 $true
    Paint-Shape '' 'M45,153 L24,125 M81,135 L75,87 M119,133 L135,104' 'FFDC86' 16
}
# Offline scale comparison. Draw the coil on top of Lumi to verify the face opening.
$visual=[DrawingVisual]::new()
$dc=$visual.RenderOpen()
function Stamp($name,$x,$y,$w,$h) {
    $img=[BitmapImage]::new([Uri]::new("$root/$name.png"))
    $dc.DrawImage($img,[Rect]::new($x,$y,$w,$h))
}
Stamp EmeraldForest 0 0 848 477
Stamp EelshadeSwim 116 171 130 130
Stamp Lumi 391.5 203.5 65 65
Stamp EelshadeCoil 359 171 130 130
Stamp EelshadeStartled 594 171 130 130
$dc.Close()
$target=[RenderTargetBitmap]::new(848,477,96,96,[PixelFormats]::Pbgra32)
$target.Render($visual)
$png=[PngBitmapEncoder]::new()
$png.Frames.Add([BitmapFrame]::Create($target))
$out=[IO.File]::Create("$PSScriptRoot/EelshadePhone.png")
try { $png.Save($out) } finally { $out.Dispose() }
