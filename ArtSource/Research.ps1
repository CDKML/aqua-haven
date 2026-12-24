# Original vector art for #336. Run with pwsh -Sta -File ArtSource/Research.ps1
. (Join-Path $PSScriptRoot 'Draw.ps1') -DrawingToolsOnly

function Paint-Eye($x,$y,$edge) {
    Paint-Oval 'FFF9E6' $x $y 43 51 $edge 10
    Paint-Oval '25324C' ($x+10) ($y+4) 31 40
    Paint-Oval 'FFFFFF' ($x+20) ($y-15) 11 13
    Paint-Oval '89DAE5' ($x+3) ($y+25) 8 6
}

foreach ($stage in 0..2) {
    Save-Drawing "Moonfin$stage" 512 {
        $edge = '243D65'
        $top = 130-48*$stage
        $bottom = 382+48*$stage
        # The sail and trailing streamers lengthen with age.
        Paint-Shape '6598DE' "M160,221 Q220,148 176,$top Q305,$top 340,202 Z M174,287 Q228,339 183,$bottom Q310,$bottom 346,312 Z" $edge 13
        Paint-Shape 'AEF4EF' "M207,$($top+16) Q255,$($top+26) 279,179 L230,190 Z M212,$($bottom-17) Q252,$($bottom-26) 279,336 L229,326 Z"
        Paint-Shape '82B6F1' 'M172,242 Q63,127 25,155 Q89,240 28,349 Q88,364 173,272Z' $edge 13
        Paint-Shape 'DBFFFF' 'M52,170 Q97,188 137,241 Q79,213 52,170 M53,332 Q116,303 134,268 Q84,290 53,332'
        Paint-Shape 'BEE9FA' 'M113,254 C205,221 219,122 333,132 Q416,137 473,241 Q493,260 465,282 Q399,389 282,372 C202,355 191,291 113,270Z' $edge 14
        Paint-Shape '79B4E5' 'M128,261 C209,221 237,132 330,139 Q392,140 437,204 Q340,144 273,224 Q218,287 128,261Z'
        Paint-Shape 'FFFAE3' 'M192,298 Q260,335 341,297 Q404,273 460,278 Q404,372 297,367 Q246,364 192,298'
        Paint-Shape 'E5FFFF' 'M230,206 Q267,151 335,156 Q265,176 230,206'
        if ($stage -ge 1) {
            Paint-Shape 'FEF6BA' 'M249,195 Q202,259 269,273 Q193,294 205,244 Q212,212 249,195Z'
        }
        if ($stage -eq 2) {
            Paint-Shape 'FFF6B0' 'M285,182 Q292,207 308,208 Q291,217 287,236 Q281,216 264,212 Q283,201 285,182Z'
            Paint-Shape '' 'M311,351 Q247,437 130,433' $edge 13
            Paint-Shape '' 'M311,351 Q247,437 130,433' 'C2F6F4' 6
        }
        Paint-Shape '85C7EA' 'M306,283 Q279,261 245,303 Q269,327 312,296Z' $edge 9
        Paint-Eye 385 233 $edge
        Paint-Oval 'F59FA0' 345 287 21 10
        Paint-Shape '' 'M430,270 Q447,288 466,265' $edge 8
    }
}

function Paint-Seahorse($frame,$stroke,$pose) {
    Save-Drawing $frame 512 {
        $edge = '56304A'
        $dc.PushTransform([Windows.Media.TranslateTransform]::new(0,-14))
        $hide = $pose -eq 'hide'
        $happy = $pose -eq 'happy'
        $curl = 23*$stroke
        $wing = 42*$stroke
        # A coiled tail sweeps around a fixed hip and the fin fans on the upstroke.
        $dc.PushTransform([Windows.Media.RotateTransform]::new($curl,229,351))
        Paint-Shape 'F59454' 'M184,309 C225,411 119,481 99,414 C87,371 152,365 136,406 Q117,392 117,416 C166,452 198,344 115,343 C14,340 29,489 139,478 Q246,469 272,341Z' $edge 13
        Paint-Shape '' 'M74,401 Q66,455 132,459' 'FFCF78' 12
        $dc.Pop()
        Paint-Shape 'E57869' "M210,244 Q78,$(165+$wing) 117,259 Q73,$(319+$wing) 202,321Z" $edge 12
        Paint-Shape '' "M134,$(239+$wing/3) L177,269 M125,$(292+$wing/3) L172,285" 'FFD983' 10
        Paint-Shape 'FFC555' 'M212,184 C160,210 147,305 186,362 Q219,398 277,372 C355,335 264,259 304,196Z' $edge 14
        Paint-Shape 'FFF0B7' 'M264,234 Q235,270 234,316 Q232,366 210,368 C332,396 298,301 277,275Z'
        Paint-Shape '' 'M247,301 L285,292 M247,337 L291,328' 'EEB463' 8
        $tilt = if ($hide) { 31 } elseif ($happy) { -16 } else { 3*$stroke }
        $dc.PushTransform([Windows.Media.RotateTransform]::new($tilt,258,198))
        Paint-Shape 'F88861' 'M180,206 Q127,193 152,160 Q93,135 163,112 Q110,55 223,75 Q204,4 286,49 L310,102Z' $edge 13
        Paint-Shape 'FFCA59' 'M193,218 C121,100 279,23 355,96 Q391,125 386,158 L427,176 Q456,141 462,213 Q458,247 424,218 L363,208 C328,255 244,265 193,218Z' $edge 13
        Paint-Shape 'FFEB9C' 'M185,155 Q197,72 299,84 Q217,98 185,155'
        Paint-Shape 'FFF0B7' 'M223,213 Q267,235 319,206 L371,180 426,198 424,210 358,201 Q314,269 223,213'
        if ($hide -or $happy) {
            $arch = if ($hide) {195} else {117}
            Paint-Shape '' "M273,164 Q310,$arch 340,164" $edge 13
        } else { Paint-Eye 309 153 $edge }
        Paint-Oval 'EF876D' 249 191 23 12
        Paint-Oval 'FFF7C6' 217 142 10 11
        Paint-Oval 'FFF7C6' 236 121 6 7
        Paint-Shape '' 'M342,198 Q341,218 368,205' $edge 8
        $dc.Pop()
        if ($hide) {
            Paint-Shape 'FF9365' 'M202,293 Q157,181 268,193 Q306,204 258,237 Q286,265 202,293Z' $edge 12
        } else {
            Paint-Shape 'FFA760' "M237,250 Q201,225 175,$(285-$wing) Q207,$(309-$wing) 241,266 Z" $edge 10
        }
        $dc.Pop()
    }
}
$beats = @(0,0.50,0.58,0.08,-0.50,-0.58)
for ($i=0; $i -lt 6; $i++) {
    Paint-Seahorse "Seahorse$i" $beats[$i] 'swim'
}
Paint-Seahorse SeahorseHappy 0.6 'happy'
Paint-Seahorse SeahorseHide -0.5 'hide'
