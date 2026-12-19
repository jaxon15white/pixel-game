. (Join-Path $PSScriptRoot 'sprite-library.ps1')

$cast = @($hero, $guide)
$scale = 14
$padX = 36
$padY = 48
$gap = 28
$labelH = 36
$totalW = $padX * 2 + (($cast | ForEach-Object { $_.Width } | Measure-Object -Sum).Sum) * $scale + $gap * ($cast.Count - 1)
$maxH = ($cast | ForEach-Object { $_.Height } | Measure-Object -Maximum).Maximum
$totalH = $padY + $maxH * $scale + $labelH + 28

Write-Output ("W={0} ({1}) H={2} ({3}) maxH={4} sumW={5}" -f $totalW, $totalW.GetType().FullName, $totalH, $totalH.GetType().FullName, $maxH, (($cast | ForEach-Object { $_.Width } | Measure-Object -Sum).Sum))
$bmp = [System.Drawing.Bitmap]::new([int]$totalW, [int]$totalH)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
$g.Clear([System.Drawing.Color]::FromArgb(255, 18, 20, 32))

$font = New-Object System.Drawing.Font 'Segoe UI', 16, ([System.Drawing.FontStyle]::Bold)
$brush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 232, 226, 208))
$x = $padX
foreach ($sprite in $cast) {
  for ($row = 0; $row -lt $sprite.Height; $row++) {
    $line = $sprite.Rows[$row]
    for ($col = 0; $col -lt $sprite.Width; $col++) {
      $color = $palette["$($line[$col])"]
      if ($null -eq $color) { continue }
      $px = $x + $col * $scale
      $py = $padY + (($maxH - $sprite.Height) * $scale) + $row * $scale
      $pixelBrush = New-Object System.Drawing.SolidBrush $color
      $g.FillRectangle($pixelBrush, $px, $py, $scale, $scale)
      $pixelBrush.Dispose()
    }
  }
  $labelRect = New-Object System.Drawing.RectangleF $x, ($padY + $maxH * $scale + 10), ($sprite.Width * $scale), $labelH
  $format = New-Object System.Drawing.StringFormat
  $format.Alignment = [System.Drawing.StringAlignment]::Center
  $g.DrawString($sprite.Name, $font, $brush, $labelRect, $format)
  $x += $sprite.Width * $scale + $gap
}

$out = Join-Path $PSScriptRoot 'character-concepts.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$bmp.Dispose()
Write-Output $out
