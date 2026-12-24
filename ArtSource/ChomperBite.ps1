# Chomper's bite: opens the jaw of the two original Chomper pictures, half and wide. The lower jaw and its teeth are cut
# out and turned about the corner of the mouth; the mouth, tongue and upper teeth behind it are drawn new.
# powershell -File ArtSource/ChomperBite.ps1 [-Out folder]
param([string]$Out)
Add-Type -AssemblyName System.Drawing
$art = Join-Path $PSScriptRoot '../AquaHaven/Assets/AquaHaven/Content/Art'
if (-not $Out) { $Out = $art }
function Points([string]$s) { ,([Drawing.PointF[]]($s.Split(' ') | ForEach-Object { $p = $_.Split(','); New-Object Drawing.PointF([single]$p[0], [single]$p[1]) })) }
function Ink([string]$hex) { [Drawing.ColorTranslator]::FromHtml("#$hex") }
$edge = '4A1B22'
# Jaw with its outline and the three lower teeth, on the 512 canvas both pictures share.
$jaw = Points '243,328 262,322 300,326 336,320 346,280 364,310 368,305 380,262 400,300 408,293 412,262 428,287 444,280 454,292 448,322 438,346 414,372 382,391 346,400 310,399 280,390 258,370 247,350'
# What goes from the head with it: also the shade under the jaw.
$gone = Points '256,336 266,322 300,322 332,314 342,276 354,276 366,300 374,258 386,258 400,290 408,284 416,254 470,270 470,420 392,420 316,406 282,388 262,366'
$hinge = New-Object Drawing.PointF 262, 342
function Save-Bite([string]$from, [string]$to, [single]$turn, [single]$raise) {
    $source = New-Object Drawing.Bitmap (Join-Path $art $from)
    $k = $source.Width / 512.0
    $cut = New-Object Drawing.Drawing2D.GraphicsPath; $cut.AddPolygon($jaw)
    $hole = New-Object Drawing.Drawing2D.GraphicsPath; $hole.AddPolygon($gone)
    $picture = New-Object Drawing.Bitmap 512, 512, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [Drawing.Graphics]::FromImage($picture)
    $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
    # The head tips up a little while the jaw drops.
    $g.TranslateTransform($hinge.X, $hinge.Y); $g.RotateTransform(-$raise); $g.TranslateTransform(-$hinge.X, -$hinge.Y)
    $g.SetClip($hole, 'Exclude')
    $g.DrawImage($source, 0, 0, 512, 512)
    $g.ResetClip()
    # Skin where the lower teeth stood.
    $skin = New-Object Drawing.SolidBrush ($source.GetPixel([int](372 * $k), [int](225 * $k)))
    $g.FillPolygon($skin, (Points '318,324 338,272 356,272 370,252 390,252 404,264 408,278 398,290 356,306'))
    # Where the front of the open jaw ends up, seen from the head.
    $m = New-Object Drawing.Drawing2D.Matrix; $m.RotateAt($turn + $raise, $hinge)
    $tip = Points '438,300 330,346'; $m.TransformPoints($tip)
    $mouth = New-Object Drawing.Drawing2D.GraphicsPath
    $mouth.AddPolygon([Drawing.PointF[]]@((New-Object Drawing.PointF 250, 330), (New-Object Drawing.PointF 300, 318), (New-Object Drawing.PointF 360, 300), (New-Object Drawing.PointF 404, 279), (New-Object Drawing.PointF 408, 292), $tip[0], $tip[1], (New-Object Drawing.PointF 256, 352)))
    $pen = New-Object Drawing.Pen (Ink $edge), 12; $pen.LineJoin = 'Round'
    $g.DrawPath($pen, $mouth)
    $g.FillPath((New-Object Drawing.SolidBrush (Ink '35101C')), $mouth)
    $g.SetClip($mouth)
    $g.TranslateTransform($hinge.X, $hinge.Y); $g.RotateTransform($turn + $raise); $g.TranslateTransform(-$hinge.X, -$hinge.Y)
    $g.FillEllipse((New-Object Drawing.SolidBrush (Ink 'E0626B')), 290, 290, 116, 64)
    $g.ResetTransform(); $g.TranslateTransform($hinge.X, $hinge.Y); $g.RotateTransform(-$raise); $g.TranslateTransform(-$hinge.X, -$hinge.Y)
    $g.ResetClip()
    # Upper teeth hang from the lip.
    $pen = New-Object Drawing.Pen (Ink $edge), 7; $pen.LineJoin = 'Round'
    $long = [Math]::Min(1, $turn / 24)
    foreach ($t in @(@(318, 313, 26), @(354, 302, 34), @(386, 288, 28))) {
        $tooth = [Drawing.PointF[]]@((New-Object Drawing.PointF ($t[0] - 13), ($t[1] + 5)), (New-Object Drawing.PointF ($t[0] + 13), ($t[1] - 6)), (New-Object Drawing.PointF ($t[0] + 7), ($t[1] + $t[2] * $long)))
        $g.DrawPolygon($pen, $tooth); $g.FillPolygon((New-Object Drawing.SolidBrush (Ink 'FFF1D6')), $tooth)
    }
    # The lip itself, over the roots of the teeth.
    $pen = New-Object Drawing.Pen (Ink $edge), 12; $pen.StartCap = $pen.EndCap = 'Round'; $pen.LineJoin = 'Round'
    $g.DrawCurve($pen, (Points '252,332 300,319 358,301 404,279'), 0.5)
    # The jaw, turned.
    $g.ResetTransform(); $g.TranslateTransform($hinge.X, $hinge.Y); $g.RotateTransform($turn); $g.TranslateTransform(-$hinge.X, -$hinge.Y)
    $g.SetClip($cut)
    $g.DrawImage($source, 0, 0, 512, 512)
    $g.Dispose()
    $file = Join-Path $Out $to
    $picture.Save($file, [Drawing.Imaging.ImageFormat]::Png)
    $picture.Dispose(); $source.Dispose()
}
Save-Bite 'Chomper.png' 'ChomperHalf.png' 13 3
Save-Bite 'Chomper.png' 'ChomperWide.png' 27 7
Save-Bite 'Strong/StrongChomper.png' 'Strong/StrongChomperHalf.png' 13 3
Save-Bite 'Strong/StrongChomper.png' 'Strong/StrongChomperWide.png' 27 7
