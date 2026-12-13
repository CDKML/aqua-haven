# Original vector artwork. Run on Windows with pwsh -Sta -File ArtSource/Draw.ps1.
using namespace System.Windows
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
param([switch]$HelpersOnly)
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
