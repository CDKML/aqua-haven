using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
Add-Type -AssemblyName PresentationCore
$ErrorActionPreference = 'Stop'

function Draw-Shape($path, $color, $width=0, $edge='#38283F') {
    $pen = [Pen]::new([Brush]$edge, $width)
    $pen.LineJoin = $pen.StartLineCap = $pen.EndLineCap = 'Round'
    $ctx.DrawGeometry([Brush]$color, $pen, [Geometry]::Parse($path))
}

function Export-Board($name,$light,$dark) {
    $visual = [DrawingVisual]::new()
    $ctx = $visual.RenderOpen()
    $ctx.DrawRectangle([LinearGradientBrush]::new([Color]$light,[Color]$dark,78.0),$null,[Windows.Rect]::new(0,0,512,512))
    Draw-Shape 'M146 0 L268 0 0 440 0 280Z M316 0 L370 0 63 512 37 512Z' '#18FFFFDF'
    Draw-Shape 'M0 375 Q146 288 320 377 T550 316 L550 530 0 530Z' '#27042642'
    Draw-Shape 'M0 398 Q75 454 283 389 T530 363 L530 530 0 530Z' '#33082441'
    foreach ($b in @(@(78,182,12),@(110,123,6),@(406,103,16),@(447,148,5),@(74,328,6),@(425,364,10))) {
        $ctx.DrawEllipse([Brush]'#30FFF6D0',[Pen]::new([Brush]'#76FFF6D0',3),[Windows.Point]::new($b[0],$b[1]),$b[2],$b[2])
    }
    $ctx.DrawEllipse([Brush]'#4905213B',$null,[Windows.Point]::new(256,409),111,13)
    switch ($name) {
        SunlitCove {
            Draw-Shape 'M188 380 L190 347 Q65 300 94 222 Q98 205 123 198 Q117 147 176 149 Q205 113 247 137 Q301 103 330 151 Q384 144 389 200 Q442 221 407 277 Q388 321 308 347 L320 380 Q253 404 188 380Z' '#FF9561' 15
            Draw-Shape 'M250 353 Q166 285 112 240 Q103 217 138 218 L224 316 Q152 208 141 182 Q143 164 176 165 L235 307 Q199 174 194 155 Q213 137 238 151Z' '#FFD598'
            Draw-Shape 'M259 350 L261 150 Q302 125 315 158 L276 304 L338 167 Q369 162 372 196 L284 321 L391 218 Q422 239 382 270Z' '#FFE4A8'
            Draw-Shape 'M157 275 Q249 345 358 273 Q335 345 253 369Z' '#EC6251'
            $ctx.DrawEllipse([Brush]'#FFF1C6',[Pen]::new([Brush]'#653349',11),[Windows.Point]::new(254,318),43,43)
            Draw-Shape 'M220 324 Q260 355 290 303 Q294 346 257 354 Q226 354 220 324Z' '#F6AE98'
        }
        EmeraldForest {
            Draw-Shape 'M246 378 Q102 354 106 174 Q207 191 228 253 Q187 158 311 79 Q376 208 288 281 Q335 222 409 226 Q386 361 271 377 L252 403 227 396Z' '#65DB9D' 15 '#10394B'
            Draw-Shape 'M258 283 Q195 191 305 105 Q249 194 258 283 M125 196 Q212 216 236 338Z M288 338 Q324 252 388 244Z' '#E8F59C'
            Draw-Shape 'M149 243 Q180 330 243 352 Q189 291 149 243 M285 357 Q355 335 384 265Z M270 263 Q323 187 310 136Z' '#21A58A'
            Draw-Shape 'M243 385 Q251 247 293 156 M246 362 Q214 288 157 235 M256 360 Q320 321 354 279' 'Transparent' 11 '#185457'
        }
        ForgottenKingdom {
            Draw-Shape 'M153 362 L92 171 Q102 153 118 166 L198 218 244 117 Q256 97 268 117 L314 218 395 165 Q416 154 420 173 L358 362 Q252 394 153 362Z' '#FFB552' 15
            Draw-Shape 'M112 181 L191 237 211 230 255 132 301 230 320 237 401 181 371 235 299 270 255 188 213 270 142 233Z' '#FFF1AD'
            Draw-Shape 'M153 303 Q246 326 358 303 L350 348 Q253 377 162 348Z' '#E47751'
            Draw-Shape 'M153 328 Q251 351 358 328' 'Transparent' 12 '#FFDF84'
            Draw-Shape 'M255 207 L296 259 255 310 214 259Z' '#51CFCE' 11
            Draw-Shape 'M255 222 L255 260 226 260Z' '#E6FFF7'
        }
    }
    $ctx.Close()
    foreach ($size in 512,48) {
        $target = [RenderTargetBitmap]::new($size,$size,96*$size/512,96*$size/512,[PixelFormats]::Pbgra32)
        $target.Render($visual)
        $png = [PngBitmapEncoder]::new()
        $png.Frames.Add([BitmapFrame]::Create($target))
        $suffix = if ($size -eq 48) { '-preview' } else { '' }
        $file = [IO.File]::Create("$PSScriptRoot/$name$suffix.png")
        try { $png.Save($file) } finally { $file.Dispose() }
    }
}
Export-Board SunlitCove '#54D8D6' '#135485'
Export-Board EmeraldForest '#39BA96' '#053843'
Export-Board ForgottenKingdom '#849AD8' '#433669'
