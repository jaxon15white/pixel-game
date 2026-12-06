Add-Type -AssemblyName System.Drawing

$palette = @{
  '.' = $null
  'K' = [System.Drawing.Color]::FromArgb(255, 22, 24, 38)
  'S' = [System.Drawing.Color]::FromArgb(255, 244, 206, 166)
  'H' = [System.Drawing.Color]::FromArgb(255, 46, 184, 168)
  'T' = [System.Drawing.Color]::FromArgb(255, 26, 122, 112)
  'C' = [System.Drawing.Color]::FromArgb(255, 242, 228, 196)
  'B' = [System.Drawing.Color]::FromArgb(255, 122, 78, 46)
  'D' = [System.Drawing.Color]::FromArgb(255, 48, 42, 58)
  'E' = [System.Drawing.Color]::FromArgb(255, 28, 24, 36)
  'R' = [System.Drawing.Color]::FromArgb(255, 214, 64, 74)
  'Q' = [System.Drawing.Color]::FromArgb(255, 150, 36, 48)
  'O' = [System.Drawing.Color]::FromArgb(255, 232, 122, 62)
  'F' = [System.Drawing.Color]::FromArgb(255, 176, 78, 36)
  'W' = [System.Drawing.Color]::FromArgb(255, 255, 244, 220)
  'G' = [System.Drawing.Color]::FromArgb(255, 62, 122, 86)
  'J' = [System.Drawing.Color]::FromArgb(255, 36, 82, 58)
  'Y' = [System.Drawing.Color]::FromArgb(255, 232, 186, 92)
  'V' = [System.Drawing.Color]::FromArgb(255, 186, 140, 54)
  'N' = [System.Drawing.Color]::FromArgb(255, 36, 64, 112)
  'L' = [System.Drawing.Color]::FromArgb(255, 126, 196, 64)
  'X' = [System.Drawing.Color]::FromArgb(255, 78, 150, 42)
  'P' = [System.Drawing.Color]::FromArgb(255, 210, 240, 140)
  'M' = [System.Drawing.Color]::FromArgb(255, 72, 160, 78)
  'Z' = [System.Drawing.Color]::FromArgb(255, 255, 214, 96)
  'U' = [System.Drawing.Color]::FromArgb(255, 90, 96, 120)
  'A' = [System.Drawing.Color]::FromArgb(255, 18, 64, 40)
  'I' = [System.Drawing.Color]::FromArgb(255, 74, 42, 22)
}

function Sprite([string]$name, [string[]]$rows) {
  $w = $rows[0].Length
  foreach ($row in $rows) {
    if ($row.Length -ne $w) { throw "$name row width $($row.Length) != $w : [$row]" }
  }
  [pscustomobject]@{ Name = $name; Rows = $rows; Width = $w; Height = $rows.Count }
}

$hero = Sprite 'Hero' @(
  '.......DDDDDDDDDDDD..........'
  '......DDDDDDDDDDDDDD.........'
  'DDDDDDDDDDDDDDDDDDDD.........'
  '......DDDDDDDDDDDDDD.........'
  '......UUUUUUUUUUUUEE.........'
  '......UUUUUUUUUUUUEE.........'
  '......SSSSSSSSSSSSSS.........'
  '......SSSSEESSSSEESS.........'
  '......SSSSSSSSSSSSSS.........'
  '......SSSSSSSSSSSSSS.........'
  '......SSSSSSSSSSSSSS.........'
  '......SSSSSSSSSSSSSS........I'
  '.....BBBBBBBBBBBBBBBB.......I'
  '...BBBBBBBBBBBBBBBBBBBB.....I'
  '..BBBBBBBBBBBBBBBBBBBBBB....I'
  '..BBBBBBBBBBBBBBBBBBBBBB....I'
  '..BBBBBBBBBBBBBBBBBBBBBB....I'
  '..BBBBBBBBBBBBBBBBBBBBBB....I'
  '..BBB.AAAAAAAAAAAAAA.BBB....I'
  '..BBB.AAAAAAAAAAAAAA.BBB.....'
  '......AAAAAAAAAAAAAA.........'
  '......AAAAAAAAAAAAAA.........'
  '......AAAAAAAAAAAAAA.........'
  '......AAAAAAAAAAAAAA.........'
  '....DDDDDD......DDDDDD.......'
  '....DDDDDD......DDDDDD.......'
)

$fox = Sprite 'Companion' @(
  '................'
  '................'
  '..OO......M.....'
  '.KOOK....MM.....'
  '.KOOOK...M......'
  '.KOOOOOOOK......'
  '.KOOWEEWOOK.....'
  '.KOOOOOOOOOK....'
  '..KOOOOOOOK.....'
  '...KOOOOOK......'
  '....KWWWWK......'
  '...KWWWWWWK.....'
  '...KFWWWWWFK....'
  '....KDDDDK......'
  '.....KDDK.......'
  '................'
  '................'
  '................'
)

$guide = Sprite 'Guide' @(
  '......YYYY......'
  '....YYYYYYYY....'
  '...YYYYYYYYYY...'
  '....VVYYVVVV....'
  '......GGGG......'
  '.....GGGGGG.....'
  '....GGSSSSGG....'
  '....GGSSESSG....'
  '....GGSSSSGG....'
  '.....GGKKGG.....'
  '....GGGGGGGG....'
  '...GGGGGGGGGG...'
  '...GGGZZGGGGG...'
  '....GGGGGGGG....'
  '.....GG..GG.....'
  '.....DD..DD.....'
  '....DDD..DDD....'
  '....DD....DD....'
)

$rival = Sprite 'Rival' @(
  '.....QQQQQQ.....'
  '....QRRRRRRQ....'
  '....QRRRRRRQ....'
  '...QRRSSSSRQ....'
  '...QRRSSSSRQ....'
  '...QRRSSSSRQ....'
  '....QSSUUSSQ....'
  '.....NNNNNN.....'
  '....NNNNNNNN....'
  '...NNNNNNNNNN...'
  '...NNNRRNNNNN...'
  '...NNNNNNNNNN...'
  '....NNNNNNNN....'
  '.....NN..NN.....'
  '.....DD..DD.....'
  '.....DD..DD.....'
  '....DDD..DDD....'
  '....DD....DD....'
)

$slime = Sprite 'Slime' @(
  '................'
  '................'
  '................'
  '................'
  '................'
  '......XXXX......'
  '....XXLLLLXX....'
  '...XLLLLLLLLX...'
  '..XLLLPLLLLLLX..'
  '..XLLEEELLLLX...'
  '..XLLLLLLLLLX...'
  '...XLLLLLLLLX...'
  '....XXLLLLXX....'
  '.....XLLLLX.....'
  '......XXXX......'
  '................'
  '................'
  '................'
)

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
