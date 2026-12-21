# Original vector artwork. Run on Windows with pwsh -Sta -File ArtSource/Draw.ps1.
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
param([switch]$HelpersOnly, [switch]$ReefOnly, [switch]$DrawingToolsOnly)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$root = Join-Path $PSScriptRoot '../AquaHaven/Assets/AquaHaven/Content/Art'
New-Item -ItemType Directory -Force $root | Out-Null
$ink = '612C23'
function Paint-Shape($fill,$path,$line=$null,$weight=5) {
    $brush = if ($fill) { [Brush]"#$fill" }
    $pen = if ($line) {
        $p = [Pen]::new([Brush]"#$line", $weight)
        $p.LineJoin = $p.StartLineCap = $p.EndLineCap = 'Round'
        $p
    }
    $dc.DrawGeometry($brush,$pen,[Geometry]::Parse($path))
}
function Paint-Oval($fill,$x,$y,$rx,$ry,$line=$null,$weight=5) {
    $pen = if ($line) { [Pen]::new([Brush]"#$line",$weight) }
    $dc.DrawEllipse([Brush]"#$fill",$pen,[Point]::new($x,$y),$rx,$ry)
}
function Save-Drawing($name,$size,$draw) {
    $visual = [DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    & $draw
    $dc.Close()
    $target = [RenderTargetBitmap]::new($size,$size,96,96,[PixelFormats]::Pbgra32)
    $target.Render($visual)
    $png = [PngBitmapEncoder]::new()
    $png.Frames.Add([BitmapFrame]::Create($target))
    $stream = [IO.File]::Create((Join-Path $root "$name.png"))
    try { $png.Save($stream) } finally { $stream.Dispose() }
}
if ($DrawingToolsOnly) { return }
if (!$HelpersOnly) {
# Original Sunlit Cove sprout for the Reef tab (#148).
Save-Drawing Reef 256 {
    $edge = '214A48'
    Paint-Shape '49AA83' 'M121,206 C85,151 120,125 96,88 Q68,39 142,14 C132,64 182,66 146,134 Q127,161 141,206 Z' $edge 9
    Paint-Shape 'ACD96D' 'M119,167 C123,110 65,67 133,26 C108,74 152,95 119,167 Z'
    Paint-Shape '388E80' 'M120,211 Q114,148 68,141 C27,133 14,106 17,67 Q34,81 64,72 C103,66 128,110 120,147 L135,206 Z' $edge 9
    Paint-Shape '83D29A' 'M23,79 Q94,62 111,131 Q70,92 23,79 Z'
    Paint-Shape '68B862' 'M130,211 C120,166 145,152 158,114 Q173,68 237,76 C211,96 236,146 192,157 Q153,163 148,213 Z' $edge 9
    Paint-Shape 'D4E783' 'M144,172 Q170,77 224,83 Q190,95 175,142 Z'
    Paint-Shape '63BC9A' 'M107,213 Q100,193 66,193 Q27,189 22,155 C70,166 91,135 122,204 Z' $edge 8
    Paint-Shape 'D98D58' 'M60,221 Q62,198 95,202 Q121,174 151,200 Q188,192 201,223 Q153,245 60,221 Z' '683E36' 8
    Paint-Shape 'FFDA88' 'M74,216 Q82,204 100,208 Q125,184 146,205 Q172,198 185,216 Q124,206 74,216 Z'
}
if ($ReefOnly) { return }

}


Save-Drawing Lumi 256 {
    foreach ($x in 69,106,144,181) {
        $dc.PushTransform([TranslateTransform]::new($x,0))
        Paint-Shape '' 'M0 128 Q19 160 0 181 Q-12 198 2 212' 17465B 25
        Paint-Shape '' 'M0 128 Q19 160 0 181 Q-12 198 2 212' 91EFE0 14
        $dc.Pop()
    }
    Paint-Shape 7ED6C2 'M20 134 C20 -14 231 -12 236 134 Q215 169 178 148 Q132 179 82 148 Q38 165 20 134 Z' '173E52' 8
    Paint-Shape BCF5DF 'M35 113 Q62 7 162 44 Q100 38 76 81 Z'
    Paint-Shape '' 'M70 109 Q83 126 95 109 M158 109 Q171 126 184 109 M116 125 Q128 138 140 125' '173E52' 7
    Paint-Oval F49685 66 132 12 6
    Paint-Oval F49685 190 132 12 6
}
Save-Drawing Koro 256 {
    Paint-Oval F2B56C 136 107 88 89 612C23 8
    Paint-Shape '' 'M60 116 C36 12 214 -14 206 103 C203 176 95 153 113 90 Q134 57 161 89 Q168 111 145 109' B96542 13
    Paint-Shape '' 'M81 68 Q113 23 165 42' FFE4AC 12
    Paint-Shape '' 'M84 190 Q59 191 52 224 M114 190 L99 227 M154 189 L172 227 M182 184 Q207 191 215 218' 772F2B 17
    Paint-Oval D95C59 125 168 75 41 612C23 7
    foreach ($x in 88,156) {
        Paint-Oval F9E3C2 $x 145 21 25 612C23 6
        Paint-Oval 382226 ($x-5) 149 10 14
    }
    Paint-Shape '' 'M111 182 Q122 173 134 182' 612C23 6
    Paint-Shape EF7452 'M56 195 Q-1 178 15 125 L34 147 L46 118 Q84 151 56 195 M194 200 Q172 158 218 134 L219 160 L245 148 Q247 193 194 200' 612C23 7
}
Save-Drawing Boost 128 {
    Paint-Oval 154659 64 64 58 58 B7F7DA 6
    Paint-Shape '' 'M34 65 L64 36 L94 65 M34 94 L64 65 L94 94' 9FF1D7 12
}
Save-Drawing Radius 512 {
    Paint-Oval 137ED6C2 256 256 251 251 917ED6C2 3
    for ($i=0; $i -lt 48; $i++) {
        $dc.PushTransform([RotateTransform]::new($i*7.5,256,256))
        Paint-Oval D1BBF5DC 256 5 4 4
        $dc.Pop()
    }
}
# Chomper (#45): vector redraw of Documentation/References/ChomperConcept.png. Grumpy, pushy angler, faces right like Goldie.
# Silhouette cues: curved lure, stubborn brow, jutting lower jaw.
Save-Drawing Chomper 512 {
    $line = '4A1E1E'
    # Tail and fins behind the body.
    Paint-Shape EE6B60 'M112 284 Q78 248 42 246 Q30 252 40 270 L64 292 L42 318 Q32 340 48 346 Q82 342 112 300 Z' $line 9
    Paint-Shape C9474C 'M104 290 L66 280 Q74 300 66 318 Z'
    Paint-Shape EE6B60 'M140 212 Q132 160 156 130 Q176 126 190 140 Q206 126 222 136 Q240 150 250 172 Z' $line 9
    Paint-Shape '' 'M172 160 Q196 168 214 188 M164 182 Q184 186 200 200' C9474C 8
    Paint-Shape EE6B60 'M170 362 Q150 386 154 414 Q176 420 204 386 Z M262 370 Q262 400 274 422 Q300 416 306 380 Z' $line 8
    # Lure stalk, behind the head.
    Paint-Shape '' 'M290 178 C300 112 338 80 386 82 C424 84 444 110 440 136' $line 24
    Paint-Shape '' 'M290 178 C300 112 338 80 386 82 C424 84 444 110 440 136' B84455 12
    # Wedge body.
    Paint-Shape B84455 'M108 292 C140 238 186 194 250 174 C318 152 376 176 398 232 C410 262 412 290 406 312 L392 386 C340 410 260 410 208 392 C164 376 128 336 108 292 Z' $line 10
    Paint-Shape 8C2E42 'M112 296 C170 300 220 290 270 310 C300 322 330 330 352 330 L360 392 C300 412 230 404 190 384 C150 364 124 330 112 296 Z'
    Paint-Shape '' 'M212 206 Q258 182 300 186' F5C59A 13
    Paint-Oval F5C59A 182 252 13 9
    # Jutting lower jaw with blunt teeth.
    Paint-Shape F9E3C2 'M340 276 L352 252 L362 276 Z M372 272 L386 238 L396 270 Z M404 274 L416 252 L426 276 Z' $line 6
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
# Warning ripple (#45): soft rings that pulse where Chomper will enter.
Save-Drawing Ripple 256 {
    foreach ($ring in @(@(120,'55'), @(88,'88'), @(56,'BB'))) {
        $pen = [Pen]::new([Brush]"#$($ring[1])B8E3E8", 9)
        $dc.DrawEllipse($null,$pen,[Point]::new(128,128),$ring[0],$ring[0])
    }
}
# Bloo (#49): vector redraw of the Bloo concept sheet (swim, inflate, repel). Anxious but brave pufferfish,
# cornflower body, ivory belly, blunt muted-gold spikes; faces right like Goldie. Swim and puff share one
# 512 canvas and scale, so switching sprites reads as the body inflating.
function F($v) { [string]::Format([Globalization.CultureInfo]::InvariantCulture, '{0:0.#}', [double]$v) }
function Paint-Bloo([bool]$puff) {
    $line = '25284A'
    if ($puff) { $cx=262; $cy=266; $rx=166; $ry=158; $angles=38,82,124,162,212,322; $h=46; $w=23 }
    else { $cx=272; $cy=266; $rx=152; $ry=116; $angles=96,122,148; $h=30; $w=19 }
    # Forked tail behind the body.
    $dc.PushTransform([TranslateTransform]::new($cx-$rx+18-150, $cy-262))
    Paint-Shape 5E86D8 'M168 262 Q122 234 86 204 Q64 212 70 240 L96 262 L70 284 Q64 312 86 320 Q122 290 168 262 Z' $line 9
    Paint-Shape 4C72C4 'M150 262 L102 236 Q96 250 110 262 Q96 274 102 288 Z'
    $dc.Pop()
    # Spikes: tucked in swim, raised all round when puffed.
    foreach ($a in $angles) {
        $t = $a * [Math]::PI / 180
        $px = $cx + $rx * .9 * [Math]::Cos($t); $py = $cy - $ry * .9 * [Math]::Sin($t)
        $nx = [Math]::Cos($t) * $ry; $ny = -[Math]::Sin($t) * $rx
        $len = [Math]::Sqrt($nx*$nx + $ny*$ny); $nx /= $len; $ny /= $len
        $reach = $h + $rx * .1
        Paint-Shape E7B647 ("M$(F ($px-$ny*$w)) $(F ($py+$nx*$w)) L$(F ($px+$nx*$reach)) $(F ($py+$ny*$reach)) L$(F ($px+$ny*$w)) $(F ($py-$nx*$w)) Z") $line 8
    }
    # Body with an ivory belly and one lower shade, clipped to the body; outline on top.
    $center = [Point]::new($cx,$cy)
    $dc.DrawEllipse([Brush]'#6F93E0', $null, $center, $rx, $ry)
    $dc.PushClip([EllipseGeometry]::new($center, $rx, $ry))
    Paint-Oval 5E82D4 ($cx-$rx*.55) ($cy+$ry*.1) ($rx*.7) ($ry*.9)
    Paint-Oval F6E7CC ($cx+$rx*.3) ($cy+$ry*.82) ($rx*1.05) ($ry*.72)
    Paint-Oval EAD3AE ($cx+$rx*.25) ($cy+$ry*1.25) ($rx*.95) ($ry*.42)
    $dc.Pop()
    $dc.DrawEllipse($null, [Pen]::new([Brush]"#$line", 10), $center, $rx, $ry)
    Paint-Shape '' "M$(F ($cx-$rx*.5)) $(F ($cy-$ry*.5)) Q$(F ($cx-$rx*.15)) $(F ($cy-$ry*.86)) $(F ($cx+$rx*.22)) $(F ($cy-$ry*.8))" B4CBF7 15
    # Face: big cream eye, worried brow, blush; a small smile in swim, a braced "o" and puffed cheek when inflated.
    $er = if ($puff) { 40 } else { 36 }
    $ex = $cx + $rx * .56; $ey = $cy - $ry * .2
    Paint-Oval FBF1DC $ex $ey $er $er $line 8
    Paint-Oval 1F2240 ($ex+$er*.3) ($ey+$er*.08) ($er*.5) ($er*.56)
    Paint-Oval FFFFFF ($ex+$er*.45) ($ey-$er*.2) ($er*.16) ($er*.16)
    Paint-Shape '' "M$(F ($ex-$er*.95)) $(F ($ey-$er*1.5)) Q$(F ($ex-$er*.1)) $(F ($ey-$er*1.85)) $(F ($ex+$er*.75)) $(F ($ey-$er*1.2))" $line 9
    Paint-Oval F3A6A0 ($ex-$er*.6) ($ey+$er*1.5) 21 12
    $mx = $cx + $rx * $(if ($puff) { .85 } else { .9 }); $my = $cy + $ry * .14
    if ($puff) {
        Paint-Oval D9716E $mx $my 9 11 $line 5
        Paint-Shape '' "M$(F ($mx-34)) $(F ($my+14)) Q$(F ($mx-18)) $(F ($my+34)) $(F ($mx-36)) $(F ($my+52))" $line 6
    } else {
        Paint-Shape '' "M$(F ($mx-14)) $(F $my) Q$(F ($mx-4)) $(F ($my+11)) $(F ($mx+6)) $(F ($my-2))" $line 6
    }
    # Paddle fin over the belly.
    $fs = if ($puff) { 1.25 } else { 1 }
    $dc.PushTransform([MatrixTransform]::new([Matrix]::new($fs,0,0,$fs,$cx+$rx*.02,$cy+$ry*.42)))
    Paint-Shape 82A5EE 'M0 0 Q-8 52 40 58 Q66 42 38 4 Q18 -6 0 0 Z' $line 8
    $dc.Pop()
}
# Bloo upgrade badges (#167). Keep the original poses and draw the cues at icon scale.
function Paint-BadgeBloo($puff,$x,$y,$scale) {
    $dc.PushTransform([TranslateTransform]::new($x,$y))
    $dc.PushTransform([ScaleTransform]::new($scale,$scale))
    Paint-Bloo $puff
    $dc.Pop()
    $dc.Pop()
}
Save-Drawing BlooRange 256 {
    Paint-Oval '302BB493' 128 128 111 111 '8FEAD3' 14
    foreach ($angle in 0,90,180,270) {
        $dc.PushTransform([RotateTransform]::new($angle,128,128))
        Paint-Oval 'FFF0BA' 128 17 13 13
        $dc.Pop()
    }
    Paint-BadgeBloo $false 19 14 .43
}
Save-Drawing BlooRecharge 256 {
    Paint-Shape '' 'M219 172 A102 102 0 1 1 202 57' 'FFCB66' 23
    Paint-Shape 'FFDA80' 'M155 76 L216 16 L231 93 Z' 'FFDA80' 6
    Paint-BadgeBloo $false 20 24 .41
}
Save-Drawing BlooPower 256 {
    Paint-BadgeBloo $true -6 15 .43
    Paint-Shape '78DADB' 'M155 15 Q317 118 156 241 Q249 126 155 15 Z' 'D8FFF3' 8
    Paint-Shape '' 'M213 54 Q265 117 223 181' '96EBDD' 11
}

Save-Drawing Bloo 512 { Paint-Bloo $false }
Save-Drawing BlooPuff 512 { Paint-Bloo $true }
# Repel (#49): one short crescent of displaced water, a separate effect in front of Bloo. No shield dome.
Save-Drawing BlooShove 256 {
    Paint-Shape 99D2EEDF 'M104 26 Q226 128 104 230 Q170 128 104 26 Z' 6CB0DC 6
    Paint-Shape '' 'M122 64 Q168 110 160 150' E8F7FF 7
}
# Bloo's protection ring (#49): restrained like Lumi's, in Bloo's blue, shown only during danger.
Save-Drawing BlooRing 512 {
    Paint-Oval 109FC2F2 256 256 251 251 8A7FA3E6 3
    for ($i=0; $i -lt 36; $i++) {
        $dc.PushTransform([RotateTransform]::new($i*10,256,256))
        Paint-Oval C9C4D8FA 256 6 4 4
        $dc.Pop()
    }
}
if ($HelpersOnly) { return }
# 512 square canvas. Tail hinge at (189,280), side fin at (279,287).
Save-Drawing Fan 512 {
    Paint-Shape F9E3C2 'M214 265 C155 285 139 172 47 200 Q-8 221 28 238 C66 252 -3 279 48 303 C81 317 38 346 78 362 Q131 385 171 315 L214 300 Z' $ink 8
    Paint-Shape FFC376 'M29 222 Q104 188 149 258 Q93 214 29 222 M56 297 Q77 305 114 285 L172 282 Q118 363 75 351 Q108 340 117 312 Q80 318 56 297'
    Paint-Shape F28A3C 'M204 272 Q167 288 125 243 Q90 213 73 237 Q112 221 139 270 Q98 249 89 278 Q104 294 147 281 Q125 311 101 334 Q145 317 162 300 L203 293'
    Paint-Shape '' 'M31 221 Q65 200 103 220' FFF6DA 7
}
Save-Drawing Wing 512 {
    Paint-Shape F2A24B 'M291 280 Q285 267 249 264 C191 253 239 327 273 311 Q296 299 291 280' $ink 6
    Paint-Shape FFD07A 'M235 274 Q243 303 274 304 Q261 314 243 298 Z'
    Paint-Shape EF7132 'M284 283 L250 272 Q262 290 284 283'
}
foreach ($stage in 0..2) {
    Save-Drawing "Goldie$stage" 512 {
        if ($stage -ge 1) {
            Paint-Shape F08B32 'M261 213 C183 217 169 183 186 147 Q209 99 133 106 C169 45 301 50 346 167 Z' $ink 8
            Paint-Shape FFC457 'M195 183 Q202 117 280 172 Q230 110 175 91 Q278 69 319 159 L258 188 Z'
            Paint-Shape '' 'M157 92 Q213 57 275 104' FFE3A4 8
            Paint-Shape E16B32 'M405 333 Q423 391 363 416 Q379 395 369 355 Z' $ink 7
        } else {
            Paint-Shape FFAD42 'M267 191 Q288 161 241 140 Q304 100 336 164 Z' $ink 8
        }
        Paint-Shape F2A24B 'M167 265 C209 238 218 162 315 143 C406 123 466 179 473 240 Q500 247 475 268 C448 367 302 403 210 323 Q195 309 169 305 Z' $ink 9
        Paint-Shape E77531 'M172 270 Q196 262 218 226 Q206 301 299 317 Q260 288 286 246 Q258 328 408 338 Q305 402 208 314 L173 301 Z'
        Paint-Shape F9E3C2 'M208 308 C250 305 239 345 307 324 Q278 310 294 279 Q326 300 362 250 Q383 218 425 236 Q459 244 466 225 L471 249 Q481 245 484 253 Q481 260 470 264 C435 374 286 401 208 308'
        Paint-Shape F5C496 'M237 332 Q348 387 441 308 Q364 406 237 332'
        Paint-Shape '' 'M279 162 Q355 129 406 159' FFE6AB 8
        Paint-Shape FFD16B 'M238 232 Q249 190 288 179 Q266 215 279 231 Q253 251 238 232'
        Paint-Oval FFE294 289 194 9 13
        Paint-Oval FFE294 223 249 6 8
        if ($stage -eq 2) {
            Paint-Shape FFE5A0 'M310 187 Q297 212 281 216 Q297 222 301 239 Q309 220 327 214 Q310 208 310 187'
            Paint-Shape F8AC43 'M330 335 C310 423 249 459 185 429 Q220 424 226 388 Q238 364 271 361 Q300 362 330 335' $ink 7
            Paint-Shape FFE397 'M309 363 Q272 432 211 430 Q246 416 250 391 Z'
        } else {
            Paint-Shape F8AC43 'M312 343 Q302 414 236 411 Q255 405 260 383 Q263 360 312 343' $ink 7
        }
        Paint-Oval F8AC86 338 291 23 14
        Paint-Shape '' 'M329 290 l4 -6 M340 293 l4 -7' E97D62 4
        $eye = @(54,46,43)[$stage]
        Paint-Oval FFF2D7 393 223 $eye ($eye+3) '532A23' 6
        Paint-Oval 974624 411 221 ($eye*0.57) ($eye*0.72) '371E1C' 4
        Paint-Oval 331B17 414 214 ($eye*0.49) ($eye*0.54)
        Paint-Oval FFFFF1 405 202 8 9
        Paint-Oval FFB66E 422 242 5 4
        Paint-Shape '' 'M345 177 Q354 166 364 167 M449 256 Q459 268 472 251' $ink 7
    }
}
Save-Drawing Coin 128 {
    Paint-Oval C57620 64 66 55 58 582D20 6
    Paint-Oval F5C84C 64 60 54 54 753813 4
    Paint-Oval F5AD27 64 60 41 41 FFEBA2 5
    Paint-Shape FFF2A6 'M62 26 L75 47 L99 52 L81 70 L84 94 L62 82 L40 94 L44 69 L29 52 L53 47 Z' D8791B 4
    Paint-Shape '' 'M24 37 Q36 15 62 13' FFFFF0 6
}
Save-Drawing Pellet 128 {
    Paint-Oval EBA449 62 65 47 44 502D2A 12
    Paint-Shape BD5734 'M21 75 Q72 99 103 55 Q106 100 61 104 Q30 104 21 75'
    Paint-Oval FFE598 48 47 17 10
}
Save-Drawing Heart 128 {
    Paint-Shape E76964 'M64 110 C-43 37 40 -17 64 36 C93 -15 169 41 64 110' FFF1D0 8
}
Save-Drawing Hungry 128 {
    Paint-Oval FFF2D7 64 58 55 49 6F3832 6
    Paint-Shape FFF2D7 'M56 96 L66 123 L80 97'
    Paint-Oval B85A32 63 58 29 26 612C23 6
    Paint-Oval FFD48A 57 50 12 8
}
Save-Drawing Chip 128 {
    $dc.DrawRoundedRectangle([Brush]'White',$null,[Rect]::new(0,0,128,128),56,56)
}
