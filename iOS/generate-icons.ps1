# Generates the opaque iOS AppIcon.appiconset from the Windows/PC application icon.
# pc-icon-source.png is the 256x256 icon extracted from the Windows demo exe
# (ApostateVerity.exe). The generated PNGs are committed to the repository; CI
# only copies the finished catalog into the exported Xcode project.
#
# Requires PowerShell 7+ on Windows (System.Drawing).

Add-Type -AssemblyName System.Drawing

$iOSDir = $PSScriptRoot
$sourcePath = Join-Path $iOSDir 'pc-icon-source.png'
$appIconDir = Join-Path $iOSDir 'AppIcon.appiconset'
$size = 1024

if (-not (Test-Path $sourcePath)) {
    throw "PC icon source not found: $sourcePath"
}

New-Item -ItemType Directory -Path $appIconDir -Force | Out-Null

$source = [System.Drawing.Image]::FromFile($sourcePath)
$master = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
$g = [System.Drawing.Graphics]::FromImage($master)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
$g.Clear([System.Drawing.Color]::Black)
$g.DrawImage($source, (New-Object System.Drawing.Rectangle(0, 0, $size, $size)), 0, 0, $source.Width, $source.Height, [System.Drawing.GraphicsUnit]::Pixel)
$g.Dispose()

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
    $tg.Clear([System.Drawing.Color]::Black)
    $tg.DrawImage($master, (New-Object System.Drawing.Rectangle(0, 0, $entry.Pixels, $entry.Pixels)), 0, 0, $master.Width, $master.Height, [System.Drawing.GraphicsUnit]::Pixel)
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

$master.Dispose()
$source.Dispose()

Write-Host "Wrote $($entries.Count) app icons to $appIconDir"
