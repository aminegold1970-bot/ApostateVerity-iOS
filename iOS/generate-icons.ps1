# Generates the opaque iOS AppIcon.appiconset from the game's title artwork.
# Requires PowerShell 7+ on Windows (System.Drawing). The generated PNGs are
# committed to the repository; CI only copies the finished catalog into the
# exported Xcode project.

Add-Type -AssemblyName System.Drawing

$iOSDir = $PSScriptRoot
$repoRoot = Split-Path -Parent $iOSDir
$textureDir = Join-Path $repoRoot 'UnityProject/Assets/Texture2D'
$bgPath = Join-Path $textureDir 'title_back2.png'
$logoPath = Join-Path $textureDir 'title_logo2.png'
$appIconDir = Join-Path $iOSDir 'AppIcon.appiconset'
$size = 1024

New-Item -ItemType Directory -Path $appIconDir -Force | Out-Null

$bg = [System.Drawing.Image]::FromFile($bgPath)
$logo = [System.Drawing.Image]::FromFile($logoPath)
$master = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($master)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality

$rect = New-Object System.Drawing.Rectangle(0, 0, $size, $size)

# Parchment gradient.
$grad = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
    $rect,
    [System.Drawing.Color]::FromArgb(255, 239, 231, 211),
    [System.Drawing.Color]::FromArgb(255, 198, 182, 150),
    55.0)
$g.FillRectangle($grad, $rect)

# Grunge texture from the title background, faded so it reads as paper grain.
$cm = New-Object System.Drawing.Imaging.ColorMatrix
$cm.Matrix33 = 0.13
$ia = New-Object System.Drawing.Imaging.ImageAttributes
$ia.SetColorMatrix($cm)
$g.DrawImage($bg, $rect, 0, 0, $bg.Width, $bg.Height, [System.Drawing.GraphicsUnit]::Pixel, $ia)

# Full-canvas radial vignette (fades from transparent center to the edges).
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$path.AddRectangle($rect)
$pgb = New-Object System.Drawing.Drawing2D.PathGradientBrush($path)
$pgb.CenterColor = [System.Drawing.Color]::FromArgb(0, 0, 0, 0)
$pgb.SurroundColors = [System.Drawing.Color[]]@([System.Drawing.Color]::FromArgb(95, 26, 15, 9))
$g.FillPath($pgb, $path)

# Title wordmark, centered and slightly shadowed.
$targetW = [int]($size * 0.90)
$targetH = [int]($logo.Height * $targetW / $logo.Width)
$x = [int](($size - $targetW) / 2)
$y = [int](($size - $targetH) / 2)

$shadowAttr = New-Object System.Drawing.Imaging.ImageAttributes
$scm = New-Object System.Drawing.Imaging.ColorMatrix
$scm.Matrix33 = 0.30
$shadowAttr.SetColorMatrix($scm)
$g.DrawImage($logo, (New-Object System.Drawing.Rectangle(($x + 5), ($y + 7), $targetW, $targetH)), 0, 0, $logo.Width, $logo.Height, [System.Drawing.GraphicsUnit]::Pixel, $shadowAttr)
$g.DrawImage($logo, (New-Object System.Drawing.Rectangle($x, $y, $targetW, $targetH)))

# Double frame in oxblood and antique gold.
$frame1 = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 92, 23, 28), 10)
$inset = 34
$g.DrawRectangle($frame1, $inset, $inset, ($size - 2 * $inset), ($size - 2 * $inset))
$frame2 = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(190, 168, 132, 74), 3)
$inset2 = 52
$g.DrawRectangle($frame2, $inset2, $inset2, ($size - 2 * $inset2), ($size - 2 * $inset2))

$entries = @(
    @{ Idiom = 'iphone'; Size = '20x20'; Scale = '2x'; Pixels = 40 },
    @{ Idiom = 'iphone'; Size = '20x20'; Scale = '3x'; Pixels = 60 },
    @{ Idiom = 'iphone'; Size = '29x29'; Scale = '2x'; Pixels = 58 },
    @{ Idiom = 'iphone'; Size = '29x29'; Scale = '3x'; Pixels = 87 },
    @{ Idiom = 'iphone'; Size = '40x40'; Scale = '2x'; Pixels = 80 },
    @{ Idiom = 'iphone'; Size = '40x40'; Scale = '3x'; Pixels = 120 },
    @{ Idiom = 'iphone'; Size = '60x60'; Scale = '2x'; Pixels = 120 },
    @{ Idiom = 'iphone'; Size = '60x60'; Scale = '3x'; Pixels = 180 },
    @{ Idiom = 'ipad'; Size = '20x20'; Scale = '1x'; Pixels = 20 },
    @{ Idiom = 'ipad'; Size = '20x20'; Scale = '2x'; Pixels = 40 },
    @{ Idiom = 'ipad'; Size = '29x29'; Scale = '1x'; Pixels = 29 },
    @{ Idiom = 'ipad'; Size = '29x29'; Scale = '2x'; Pixels = 58 },
    @{ Idiom = 'ipad'; Size = '40x40'; Scale = '1x'; Pixels = 40 },
    @{ Idiom = 'ipad'; Size = '40x40'; Scale = '2x'; Pixels = 80 },
    @{ Idiom = 'ipad'; Size = '76x76'; Scale = '1x'; Pixels = 76 },
    @{ Idiom = 'ipad'; Size = '76x76'; Scale = '2x'; Pixels = 152 },
    @{ Idiom = 'ipad'; Size = '83.5x83.5'; Scale = '2x'; Pixels = 167 },
    @{ Idiom = 'ios-marketing'; Size = '1024x1024'; Scale = '1x'; Pixels = 1024 }
)

$jsonEntries = @()
foreach ($entry in $entries) {
    $name = ('AppIcon-{0}-{1}@{2}.png' -f $entry.Idiom, $entry.Size, $entry.Scale)
    $target = New-Object System.Drawing.Bitmap($entry.Pixels, $entry.Pixels, [System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
    $tg = [System.Drawing.Graphics]::FromImage($target)
    $tg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $tg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $tg.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
    $tg.DrawImage($master, (New-Object System.Drawing.Rectangle(0, 0, $entry.Pixels, $entry.Pixels)))
    $target.Save((Join-Path $appIconDir $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $tg.Dispose()
    $target.Dispose()
    $jsonEntries += [ordered]@{
        filename = $name
        idiom = $entry.Idiom
        scale = $entry.Scale
        size = $entry.Size
    }
}

$contents = [ordered]@{
    images = $jsonEntries
    info = [ordered]@{ author = 'xcode'; version = 1 }
}
$contents | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $appIconDir 'Contents.json') -Encoding utf8

$g.Dispose()
$master.Dispose()
$bg.Dispose()
$logo.Dispose()
$grad.Dispose()
$pgb.Dispose()
$path.Dispose()
$frame1.Dispose()
$frame2.Dispose()

Write-Host "Wrote $($entries.Count) app icons to $appIconDir"
