# Original Koro poses. Run pwsh -Sta -File ArtSource/KoroPoses.ps1
using namespace System.Windows
using namespace System.Windows.Media
. "$PSScriptRoot/Draw.ps1" -DrawingToolsOnly

function Paint-KoroShell {
    Paint-Oval F2B56C 136 107 88 89 612C23 8
    Paint-Shape '' 'M60 116 C36 12 214 -14 206 103 C203 176 95 153 113 90 Q134 57 161 89 Q168 111 145 109' B96542 13
    Paint-Shape '' 'M81 68 Q113 23 165 42' FFE4AC 12
}

function Paint-KoroFace($happy) {
    Paint-Oval D95C59 125 168 75 41 612C23 7
    foreach ($x in 88,156) {
        Paint-Oval F9E3C2 $x 145 21 25 612C23 6
        if ($happy) {
            $dc.PushTransform([TranslateTransform]::new($x,145))
            Paint-Shape '' 'M-12 5 Q0 -17 12 5' 382226 8
            $dc.Pop()
        } else {
            Paint-Oval 382226 ($x-5) 149 10 14
        }
    }
    if ($happy) {
        Paint-Shape 612C23 'M107 177 Q122 181 138 177 Q122 204 107 177' 612C23 4
    } else {
        Paint-Shape '' 'M111 182 Q122 173 134 182' 612C23 6
    }
}

foreach ($pose in 'StepA','StepB','Grab') {
    Save-Drawing "Koro$pose" 256 {
        Paint-KoroShell
        # The planted feet end at y=227 plus the original round cap.
        $legs = switch ($pose) {
            StepA { 'M82 187 Q47 189 33 227 M115 192 L119 213 M150 192 L141 227 M182 186 Q205 190 227 207' }
            StepB { 'M82 187 Q47 185 28 207 M115 192 L83 227 M150 192 L164 213 M182 186 Q211 192 222 227' }
            Grab  { 'M84 190 Q59 191 52 224 M114 190 L99 227 M154 189 L172 227 M182 184 Q207 191 215 218' }
        }
        Paint-Shape '' $legs 772F2B 17
        Paint-KoroFace ($pose -eq 'Grab')
        if ($pose -eq 'Grab') {
            Paint-Shape '' 'M68 174 Q30 164 35 123 M183 172 Q222 167 218 123' 612C23 23
            Paint-Shape '' 'M68 174 Q30 164 35 123 M183 172 Q222 167 218 123' D95C59 10
            Paint-Shape EF7452 'M36 138 Q-5 119 14 60 L34 86 L54 51 Q83 112 36 138 M219 138 Q174 110 202 51 L222 86 L242 60 Q259 119 219 138' 612C23 7
        } else {
            Paint-Shape EF7452 'M56 195 Q-1 178 15 125 L34 147 L46 118 Q84 151 56 195 M194 200 Q172 158 218 134 L219 160 L245 148 Q247 193 194 200' 612C23 7
        }
    }
}
Save-Drawing KoroTuck 256 {
    $dc.PushTransform([TranslateTransform]::new(0,35.5))
    Paint-KoroShell
    $dc.Pop()
    Paint-Oval 612C23 126 197 61 29
    foreach ($x in 99,153) {
        Paint-Oval F9E3C2 $x 196 19 20
        Paint-Oval 382226 ($x-4) 192 10 13
    }
}

# Static phone comparisons at 200 PPU and camera half-height 5.
Add-Type -AssemblyName System.Drawing
$folder = Join-Path $PSScriptRoot '../Documentation/Koro'
New-Item -ItemType Directory -Force $folder | Out-Null
foreach ($tank in 'SunlitCove','ForgottenKingdomPlate') {
    $canvas = [Drawing.Bitmap]::new(848,477)
    $g = [Drawing.Graphics]::FromImage($canvas)
    $g.InterpolationMode = 'HighQualityBicubic'
    $plate = [Drawing.Image]::FromFile((Join-Path $root "$tank.png"))
    $g.DrawImage($plate,0,0,848,477)
    $plate.Dispose()
    $x = 124
    $y = if ($tank -eq 'SunlitCove') { 365 } else { 354 }
    foreach ($pose in 'StepA','StepB','Grab','Tuck') {
        $sprite = [Drawing.Bitmap]::new((Join-Path $root "Koro$pose.png"))
        $g.DrawImage($sprite,$x,$y,61,61)
        $sprite.Dispose()
        $x += 169
    }
    $canvas.Save((Join-Path $folder "$tank.png"),[Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $canvas.Dispose()
}
