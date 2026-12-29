# Generates assets\PulseMonitor.ico and a PNG preview from the same vector mark used in the app.
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $PSScriptRoot
$assets = Join-Path $root 'assets'
New-Item -ItemType Directory -Force -Path $assets | Out-Null

function Add-RoundRectPath([System.Drawing.Drawing2D.GraphicsPath]$path, [single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    $d = $r * 2
    $path.AddArc($x, $y, $d, $d, 180, 90)
    $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $path.CloseFigure()
}

function New-MarkBitmap([int]$size, [string]$accentHex, [bool]$withPlate = $true) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([System.Drawing.Color]::Transparent)
    $s = [single]$size
    $accent = [System.Drawing.ColorTranslator]::FromHtml($accentHex)

    if ($withPlate) {
        $inset = $s * 0.035
        $r = $s * 0.22
        $path = New-Object System.Drawing.Drawing2D.GraphicsPath
        Add-RoundRectPath $path $inset $inset ($s - 2 * $inset) ($s - 2 * $inset) $r
        $rect = [System.Drawing.RectangleF]::new([single]0, [single]0, [single]$s, [single]$s)
        $bg = [System.Drawing.Drawing2D.LinearGradientBrush]::new($rect, [System.Drawing.Color]::FromArgb(255, 38, 42, 46), [System.Drawing.Color]::FromArgb(255, 8, 9, 10), [single]52)
        $g.FillPath($bg, $path)
        $bg.Dispose()

        # glossy top edge: fade from the top to zero exactly at the bottom so no tiling seam appears
        $sheenTop = [System.Drawing.PointF]::new([single]0, [single]0)
        $sheenBottom = [System.Drawing.PointF]::new([single]0, [single]$s)
        $sheen = [System.Drawing.Drawing2D.LinearGradientBrush]::new($sheenTop, $sheenBottom, [System.Drawing.Color]::FromArgb(30, 255, 255, 255), [System.Drawing.Color]::FromArgb(0, 255, 255, 255))
        $g.SetClip($path)
        $g.FillRectangle($sheen, $rect)
        $g.ResetClip()
        $sheen.Dispose()

        $borderW = [Math]::Max(1.0, $s * 0.028)
        $borderPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(150, 74, 82, 87), [single]$borderW)
        $g.DrawPath($borderPen, $path)
        $borderPen.Dispose()
        $path.Dispose()
    }

    # v2.2: instrument-dial mark, identical in geometry to the BrandMark shown left of "PULSE" in the panel header.
    # Open 260-degree track arc, accent value arc (168 degrees), white needle and accent hub.
    $cx = $s * 0.5
    $cy = $s * 0.525
    $radius = $s * 0.355
    $diameter = $radius * 2.0

    function Get-OnCircle([single]$ox, [single]$oy, [single]$r, [double]$deg) {
        $rad = $deg * [Math]::PI / 180.0
        return New-Object System.Drawing.PointF([single]($ox + $r * [Math]::Cos($rad)), [single]($oy + $r * [Math]::Sin($rad)))
    }

    # Track arc (grey)
    $trackW = [Math]::Max([single]1.05, [single]($s * 0.070))
    $trackPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 74, 86, 92), $trackW)
    $trackPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $trackPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($trackPen, [single]($cx - $radius), [single]($cy - $radius), [single]$diameter, [single]$diameter, [single]140, [single]260)
    $trackPen.Dispose()

    # Accent glow + accent arc
    $arcW = [Math]::Max([single]1.25, [single]($s * 0.082))
    $glowW = [Math]::Max([single]2.4, [single]($s * 0.205))
    $glowPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(74, $accent.R, $accent.G, $accent.B), $glowW)
    $glowPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $glowPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($glowPen, [single]($cx - $radius), [single]($cy - $radius), [single]$diameter, [single]$diameter, [single]140, [single]168)
    $glowPen.Dispose()

    $arcPen = New-Object System.Drawing.Pen($accent, $arcW)
    $arcPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $arcPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($arcPen, [single]($cx - $radius), [single]($cy - $radius), [single]$diameter, [single]$diameter, [single]140, [single]168)
    $arcPen.Dispose()

    # Needle (white, pointing at 308 degrees = end of the value arc)
    $needleAngle = 308.0
    $needleFrom = Get-OnCircle $cx $cy ([single]($radius * 0.18)) ($needleAngle + 180.0)
    $needleTo = Get-OnCircle $cx $cy ([single]($radius * 0.72)) $needleAngle
    $needleW = [Math]::Max([single]1.25, [single]($s * 0.078))
    $needlePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 242, 246, 248), $needleW)
    $needlePen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $needlePen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawLine($needlePen, $needleFrom, $needleTo)
    $needlePen.Dispose()

    # Hub: dark ring + accent dot
    $dotR = [single]($s * 0.092)
    $ringW = [Math]::Max([single]1.0, [single]($s * 0.042))
    $ringPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 16, 19, 21), $ringW)
    $g.DrawEllipse($ringPen, [single]($cx - $dotR), [single]($cy - $dotR), [single]($dotR * 2), [single]($dotR * 2))
    $ringPen.Dispose()
    $dotBrush = New-Object System.Drawing.SolidBrush($accent)
    $g.FillEllipse($dotBrush, [single]($cx - $dotR), [single]($cy - $dotR), [single]($dotR * 2), [single]($dotR * 2))
    $dotBrush.Dispose()

    $g.Dispose()
    return $bmp
}

$accentHex = '#44D62C'
$sizes = @(16, 20, 24, 32, 40, 48, 64, 128, 256)
$frames = @()
foreach ($sz in $sizes) {
    $bmp = New-MarkBitmap $sz $accentHex $true
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $frames += ,@($sz, $ms.ToArray())
    $ms.Dispose()
    $bmp.Dispose()
}

$icoPath = Join-Path $assets 'PulseMonitor.ico'
$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$frames.Count)
$offset = 6 + 16 * $frames.Count
foreach ($f in $frames) {
    $sz = [int]$f[0]; $bytes = [byte[]]$f[1]
    $dim = if ($sz -ge 256) { 0 } else { $sz }
    $bw.Write([byte]$dim)
    $bw.Write([byte]$dim)
    $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$bytes.Length); $bw.Write([uint32]$offset)
    $offset += $bytes.Length
}
foreach ($f in $frames) { $bw.Write([byte[]]$f[1]) }
$bw.Flush(); $bw.Dispose(); $fs.Dispose()

$preview = New-MarkBitmap 256 $accentHex $true
$preview.Save((Join-Path $assets 'icon-preview.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$preview.Dispose()
Write-Output ("Wrote " + $icoPath + " (" + (Get-Item $icoPath).Length + " bytes, " + $frames.Count + " frames)")