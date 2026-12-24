# Original vector artwork: Tula the sea turtle (#326), a body and a separate flipper so she can swim.
# powershell -Sta -File ArtSource/Tula.ps1 [-Out folder]
param([string]$Out)
. (Join-Path $PSScriptRoot 'Draw.ps1') -DrawingToolsOnly
if ($Out) { $root = $Out }
$edge = '214A48'
Save-Drawing Tula 512 {
    # Far flippers and tail, behind the shell.
    Paint-Shape '6FB08A' 'M300,338 Q318,418 276,452 Q250,440 256,340 Z' $edge 13
    Paint-Shape '6FB08A' 'M118,322 Q52,366 46,402 Q92,420 170,352 Z' $edge 13
    Paint-Shape '8FD3A0' 'M78,306 Q40,318 24,344 Q62,352 100,330 Z' $edge 12
    # Neck and head.
    Paint-Shape '8FD3A0' 'M330,252 Q372,196 404,176 Q486,150 492,226 Q492,286 420,300 Q372,322 336,342 Z' $edge 14
    Paint-Shape 'C3EFB4' 'M396,192 Q436,170 464,190 Q424,192 392,222 Z'
    # Belly, then the shell with its plates.
    Paint-Shape 'F9E3B0' 'M74,304 Q196,398 366,318 Q372,350 312,368 Q180,396 90,342 Z' $edge 13
    Paint-Shape 'E08A54' 'M62,312 C60,150 172,92 238,96 C330,100 384,190 378,310 Q214,366 62,312 Z' $edge 14
    Paint-Shape 'F6B26B' 'M88,276 C98,170 178,116 236,116 Q288,118 322,154 Q206,140 150,206 Q112,246 104,290 Z'
    Paint-Shape '' 'M178,122 L150,214 L78,246 M150,214 L186,336 M150,214 L272,206 L296,116 M272,206 L262,342 M272,206 L368,238' 'A85A3A' 10
    Paint-Shape 'FFE0A0' 'M186,138 Q212,124 244,128 L238,146 Q208,144 184,156 Z'
    # Face.
    Paint-Oval 'FFF8E6' 438 222 27 31 $edge 9
    Paint-Oval '1D2F36' 446 226 14 19
    Paint-Oval 'FFFFFF' 451 217 6 7
    Paint-Shape '' 'M446,272 Q464,276 478,260' $edge 9
    Paint-Oval 'F49685' 414 262 15 9
}
Save-Drawing TulaFlipper 512 {
    # The near front flipper; it turns about its top left, at 210,150 of the picture.
    Paint-Shape '8FD3A0' 'M188,140 Q236,116 268,166 Q330,262 306,372 Q292,404 262,380 Q196,300 176,202 Z' $edge 14
    Paint-Shape 'C3EFB4' 'M208,158 Q236,146 252,180 Q286,240 288,300 Q246,226 206,196 Z'
    Paint-Oval '6FB08A' 262 292 11 14
    Paint-Oval '6FB08A' 276 336 8 11
    Paint-Oval '6FB08A' 236 240 10 12
}
