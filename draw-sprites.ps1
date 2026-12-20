# Draws every game asset as smooth, anti-aliased, hand-drawn-style art
# (Hollow-Knight-inspired: dark rounded silhouettes, pale horned masks, a
# moody muted palette). Output files land in the same folders with the same
# names as the pixel exporter, so Unity needs no path changes.
# Canvas sizes are the pixel grids x 8; Unity imports them at 128 PPU, so
# every sprite keeps exactly the world size it always had.
#
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File .\draw-sprites.ps1
#        (add -OutputDir <path> to target somewhere else)

param(
    [string]$OutputDir = ''
)

Add-Type -AssemblyName System.Drawing

# Default: the live Unity project when it exists, else the staging folder.
if ($OutputDir -eq '') {
    if (Test-Path (Join-Path $PSScriptRoot 'unity\ProjectSettings\ProjectVersion.txt')) {
        $OutputDir = Join-Path $PSScriptRoot 'unity\Assets\Resources\Sprites'
    } else {
        $OutputDir = Join-Path $PSScriptRoot 'unity-assets\Assets\Resources\Sprites'
    }
}

$script:S = 8   # pixels per old grid unit

function Col([int]$r, [int]$g, [int]$b) { [System.Drawing.Color]::FromArgb(255, $r, $g, $b) }

# ---- palette (moody, Hollow-Knight-ish) ----
$Ink      = Col 30 34 40      # near-black blue
$InkDeep  = Col 22 26 32
$Cloak    = Col 38 46 56
$Mask     = Col 234 230 217   # pale bone
$MaskShade= Col 209 203 186
$BodyWolf = Col 58 64 72
$BodyBear = Col 74 56 48
$BodyBug  = Col 55 71 60      # dark moss green
$BodyBugD = Col 42 54 46
$Boar     = Col 122 70 48
$Wood     = Col 74 59 46
$WoodDark = Col 51 41 32
$Roof     = Col 94 52 56
$Wall     = Col 110 103 90
$Glow     = Col 216 196 138
$LeafDeep = Col 36 52 58
$LeafMid  = Col 47 74 70
$GrassTop = Col 62 92 72
$Dirt     = Col 51 41 31
$DirtDark = Col 42 33 26
$DirtHi   = Col 74 58 44
$Stone    = Col 86 94 102
$Gold     = Col 216 180 74
$GoldDark = Col 184 147 64
$Slime    = Col 63 110 74
$SlimeHi  = Col 154 216 168
$BoneDark = Col 26 26 26
$Steel    = Col 110 118 126

function New-Art([int]$w, [int]$h) {
    $bmp = New-Object System.Drawing.Bitmap ($w * $script:S), ($h * $script:S)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    @{ B = $bmp; G = $g; W = $w; H = $h }
}

function Save-Art($a, [string]$name, [string]$dir) {
    $out = Join-Path $dir ($name.ToLower() + '.png')
    $a.B.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
    $a.G.Dispose(); $a.B.Dispose()
    Write-Output ("{0} -> {1}x{2}" -f $out, ($a.W * $script:S), ($a.H * $script:S))
}

function Ell($a, [float]$cx, [float]$cy, [float]$rx, [float]$ry, [System.Drawing.Color]$color, [int]$alpha = 255) {
    $s = $script:S
    $c = [System.Drawing.Color]::FromArgb($alpha, $color.R, $color.G, $color.B)
    $b = New-Object System.Drawing.SolidBrush $c
    $a.G.FillEllipse($b, ($cx - $rx) * $s, ($cy - $ry) * $s, 2 * $rx * $s, 2 * $ry * $s)
    $b.Dispose()
}

function Poly($a, $pts, [System.Drawing.Color]$color, [int]$alpha = 255) {
    $s = $script:S
    $n = [int]($pts.Count / 2)
    $pf = New-Object 'System.Drawing.PointF[]' $n
    for ($i = 0; $i -lt $n; $i++) {
        $pf[$i] = [System.Drawing.PointF]::new([float]($pts[2 * $i] * $s), [float]($pts[2 * $i + 1] * $s))
    }
    $c = [System.Drawing.Color]::FromArgb($alpha, $color.R, $color.G, $color.B)
    $b = New-Object System.Drawing.SolidBrush $c
    $a.G.FillPolygon($b, $pf)
    $b.Dispose()
}

function RRect($a, [float]$x, [float]$y, [float]$w, [float]$h, [float]$r, [System.Drawing.Color]$color, [int]$alpha = 255) {
    $s = $script:S
    $X = $x * $s; $Y = $y * $s; $W = $w * $s; $H = $h * $s
    $R = [Math]::Min($r * $s, [Math]::Min($W, $H) / 2)
    if ($R -lt 1) { $R = 1 }
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddArc($X, $Y, 2 * $R, 2 * $R, 180, 90)
    $p.AddArc($X + $W - 2 * $R, $Y, 2 * $R, 2 * $R, 270, 90)
    $p.AddArc($X + $W - 2 * $R, $Y + $H - 2 * $R, 2 * $R, 2 * $R, 0, 90)
    $p.AddArc($X, $Y + $H - 2 * $R, 2 * $R, 2 * $R, 90, 90)
    $p.CloseFigure()
    $c = [System.Drawing.Color]::FromArgb($alpha, $color.R, $color.G, $color.B)
    $b = New-Object System.Drawing.SolidBrush $c
    $a.G.FillPath($b, $p)
    $b.Dispose(); $p.Dispose()
}

function Line($a, [float]$x1, [float]$y1, [float]$x2, [float]$y2, [float]$w, [System.Drawing.Color]$color) {
    $s = $script:S
    $pen = New-Object System.Drawing.Pen $color, ($w * $s)
    $pen.StartCap = 'Round'; $pen.EndCap = 'Round'
    $a.G.DrawLine($pen, $x1 * $s, $y1 * $s, $x2 * $s, $y2 * $s)
    $pen.Dispose()
}

function Dot($a, [float]$cx, [float]$cy, [float]$r) { Ell $a $cx $cy $r $r $InkDeep }

# ---- characters ----

function Art-Hero {
    Art-HeroFrame 'hero' 'idle'
    Art-HeroFrame 'hero-walk-1' 'walk1'
    Art-HeroFrame 'hero-walk-2' 'walk2'
    Art-HeroFrame 'hero-jump' 'jump'
}

function RRectStroke($a, [float]$x, [float]$y, [float]$w, [float]$h, [float]$r, [float]$width, [System.Drawing.Color]$color) {
    $s = $script:S
    $X = $x * $s; $Y = $y * $s; $W = $w * $s; $H = $h * $s
    $R = [Math]::Min($r * $s, [Math]::Min($W, $H) / 2)
    if ($R -lt 1) { $R = 1 }
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddArc($X, $Y, 2 * $R, 2 * $R, 180, 90)
    $p.AddArc($X + $W - 2 * $R, $Y, 2 * $R, 2 * $R, 270, 90)
    $p.AddArc($X + $W - 2 * $R, $Y + $H - 2 * $R, 2 * $R, 2 * $R, 0, 90)
    $p.AddArc($X, $Y + $H - 2 * $R, 2 * $R, 2 * $R, 90, 90)
    $p.CloseFigure()
    $pen = New-Object System.Drawing.Pen $color, ($width * $s)
    $a.G.DrawPath($pen, $p)
    $pen.Dispose(); $p.Dispose()
}

## The original hero design, drawn smooth (not pixelated): the tall
## four-band figure - dark hat with a left-swept brim and a gray strap, tan
## face, brown torso with arms, dark green legs, black shoes - and the wand
## floating at his side. Poses: idle, two walk frames, tucked jump.
function Art-HeroFrame([string]$fileName, [string]$pose) {
    $a = New-Art 29 26

    $Hat       = Col 38 34 48
    $Strap     = Col 90 96 120
    $Face      = Col 244 206 166
    $FaceShade = Col 226 189 142
    $Coat      = Col 122 78 46
    $CoatDark  = Col 106 66 31
    $Legs      = Col 18 64 40
    $LegsDark  = Col 14 48 32
    $Shoe      = Col 23 19 30
    $Eye       = Col 42 33 26
    $InkLine   = Col 36 30 40
    $WandWood  = Col 74 42 22

    # pose table
    $lift = 0
    $legBack = $null; $legFront = $null
    $legsIdle = $true
    $shoeL = @(7.0, 23.8); $shoeR = @(16.4, 23.8)
    $armLY = 13.3; $armRY = 13.3
    $staffX1 = 27.3; $staffY1 = 11.2; $staffX2 = 27.3; $staffY2 = 19.0
    switch ($pose) {
        'walk1' {
            $legBack = @(10.4,18.3,13.0,18.3,9.8,23.4,7.6,23.4)
            $legFront = @(14.6,18.3,17.2,18.3,19.6,23.4,17.4,23.4)
            $legsIdle = $false
            $shoeL = @(7.2,23.2); $shoeR = @(16.6,23.2)
            $armLY = 13.8; $armRY = 12.9
        }
        'walk2' {
            $shoeL = @(10.9,23.8); $shoeR = @(15.3,23.8)
            $lift = 0.15
            $armLY = 12.9; $armRY = 13.8
        }
        'jump' {
            $legBack = @(10.0,18.3,12.6,18.3,11.6,21.4,9.4,21.4)
            $legFront = @(15.0,18.3,17.4,18.3,16.8,21.2,14.6,21.2)
            $legsIdle = $false
            $shoeL = @(8.6,21.2); $shoeR = @(14.4,21.0)
            $lift = 0.2
            $armLY = 12.5; $armRY = 12.5
            $staffX1 = 26.6; $staffY1 = 10.6; $staffX2 = 27.6; $staffY2 = 18.2
        }
    }

    # legs and shoes stand on the ground line (drawn before the body)
    if ($legsIdle) {
        RRect $a 9.1 18.4 10.8 5.0 0.9 $Legs
        RRect $a 9.7 20.6 10.0 2.2 0.7 $LegsDark
        RRect $a $shoeL[0] $shoeL[1] 5.6 2.0 0.9 $Shoe
        RRect $a $shoeR[0] $shoeR[1] 5.6 2.0 0.9 $Shoe
        RRectStroke $a 9.1 18.4 10.8 5.0 0.9 0.28 $InkLine
    } else {
        Poly $a $legBack $Legs
        Poly $a $legFront $Legs
        RRect $a $shoeL[0] $shoeL[1] 5.0 1.9 0.8 $Shoe
        RRect $a $shoeR[0] $shoeR[1] 5.0 1.9 0.8 $Shoe
    }

    # the upper body lifts a touch when striding or airborne
    $a.G.TranslateTransform(0, [float](-$lift * $script:S))

    # torso band
    RRect $a 5.4 12.3 18.2 5.9 1.2 $Coat
    RRect $a 6.0 15.4 17.0 2.2 0.9 $CoatDark
    RRectStroke $a 5.4 12.3 18.2 5.9 1.2 0.28 $InkLine
    # arms (same brown as the torso, hanging into the legs band)
    RRect $a 5.5 $armLY 2.6 6.3 1.0 $Coat
    RRectStroke $a 5.5 $armLY 2.6 6.3 1.0 0.28 $InkLine
    RRect $a 20.9 $armRY 2.6 6.3 1.0 $Coat
    RRectStroke $a 20.9 $armRY 2.6 6.3 1.0 0.28 $InkLine

    # face band with two dark eyes
    RRect $a 9.1 6.3 10.8 5.5 1.1 $Face
    RRect $a 9.7 9.7 9.6 1.7 0.8 $FaceShade
    RRect $a 11.9 7.5 1.05 1.9 0.45 $Eye
    RRect $a 15.3 7.5 1.05 1.9 0.45 $Eye
    RRectStroke $a 9.1 6.3 10.8 5.5 1.1 0.28 $InkLine

    # hat band with the left-swept brim, gray strap and adjustment holes
    RRect $a 8.5 0.5 12.0 5.5 1.3 $Hat
    RRect $a 3.0 1.7 6.0 2.3 1.1 $Hat
    RRect $a 8.9 3.6 11.2 2.1 0.9 $Strap
    Ell $a 18.6 4.3 0.24 0.24 $Eye
    Ell $a 18.6 5.0 0.24 0.24 $Eye
    RRectStroke $a 8.5 0.5 12.0 5.5 1.3 0.28 $InkLine
    RRectStroke $a 3.0 1.7 6.0 2.3 1.1 0.28 $InkLine

    $a.G.ResetTransform()

    # the wand floats at his side and does not touch him
    Line $a $staffX1 $staffY1 $staffX2 $staffY2 0.55 $WandWood
    Ell $a $staffX1 $staffY1 0.4 0.4 (Col 90 54 32)
    Save-Art $a $fileName $OutputDir
}

function Art-Guide {
    $a = New-Art 16 17
    Ell $a 8 11 4.2 5.6 (Col 46 70 56)
    Ell $a 8 14.2 3.7 2.4 (Col 36 58 46)
    Ell $a 8 6.9 2.5 2.1 (Col 228 220 200)
    Dot $a 7.2 7 0.3; Dot $a 8.8 7 0.3
    Ell $a 8 3.3 3.3 2.1 $GoldDark
    Ell $a 8 4.5 6.2 1.5 $Gold
    Line $a 13.5 9 13.5 10.8 0.25 $Wood
    RRect $a 12.7 10.8 1.7 2.7 0.5 $Gold
    Ell $a 13.55 12.2 0.5 0.8 (Col 244 232 176)
    Save-Art $a 'guide' $OutputDir
}

function Art-Wolf {
    $a = New-Art 18 12
    Ell $a 1.7 5.2 1.3 0.9 $BodyWolf
    Ell $a 9 6.6 7.3 3.0 $BodyWolf
    RRect $a 4.2 8.4 1.3 3.4 0.5 $InkDeep
    RRect $a 6.8 8.7 1.3 3.1 0.5 $InkDeep
    RRect $a 11 8.7 1.3 3.1 0.5 $InkDeep
    RRect $a 13.6 8.4 1.3 3.4 0.5 $InkDeep
    Poly $a @(13.2,2.7,13.9,0.9,14.7,2.9) $BodyWolf
    Ell $a 14.6 4.9 2.7 2.3 $BodyWolf
    Ell $a 15.3 5.2 1.9 1.8 $Mask
    Ell $a 14.9 4.8 0.26 0.4 $InkDeep
    Ell $a 15.9 4.9 0.26 0.4 $InkDeep
    Save-Art $a 'wolf' $OutputDir
}

function Art-Bear {
    $a = New-Art 20 14
    Ell $a 14 3.4 0.8 0.8 $BodyBear
    Ell $a 17.3 3.6 0.8 0.8 $BodyBear
    Ell $a 9.5 8.2 8.1 4.6 $BodyBear
    RRect $a 4 10.8 1.6 3 0.6 $InkDeep
    RRect $a 7 11.2 1.6 2.6 0.6 $InkDeep
    RRect $a 11.4 11.2 1.6 2.6 0.6 $InkDeep
    RRect $a 14.4 10.8 1.6 3 0.6 $InkDeep
    Ell $a 15.6 6 3.1 2.7 $BodyBear
    Ell $a 16.6 6.4 2.1 1.9 $Mask
    Ell $a 15.9 5.8 0.3 0.45 $InkDeep
    Ell $a 17.1 5.9 0.3 0.45 $InkDeep
    Ell $a 18.3 6.9 0.5 0.4 $InkDeep
    Save-Art $a 'bear' $OutputDir
}

function Art-GoblinBody($a) {
    Poly $a @(4.6,3.4,2.2,2.2,4.4,5.6) $BodyBug
    Ell $a 7.6 7.1 3.7 2.6 $BodyBug
    RRect $a 4.9 8.5 1.2 2.3 0.5 $BodyBugD
    RRect $a 8.5 8.5 1.2 2.3 0.5 $BodyBugD
    Ell $a 7.8 4.6 3.3 2.7 $BodyBug
    Ell $a 8.7 4.9 2.3 1.9 $Mask
    Ell $a 8.1 4.6 0.28 0.42 $InkDeep
    Ell $a 9.4 4.8 0.28 0.42 $InkDeep
    Ell $a 10.7 5.4 0.5 0.4 $MaskShade
}

function Art-Goblin {
    $a = New-Art 16 11
    Art-GoblinBody $a
    Save-Art $a 'goblin' $OutputDir
}

function Art-GoblinMace {
    $a = New-Art 18 11
    Art-GoblinBody $a
    Line $a 11.4 4.4 14.4 2.2 0.4 $Wood
    Ell $a 15.3 1.8 1.4 1.2 $WoodDark
    Line $a 14.4 1.5 16.3 2.2 0.25 $Steel
    Save-Art $a 'goblinmace' $OutputDir
}

function Art-GoblinArcher {
    $a = New-Art 16 12
    Art-GoblinBody $a
    $pen = New-Object System.Drawing.Pen $Wood, 3
    $a.G.DrawArc($pen, 9.5 * $script:S, 1.6 * $script:S, 4.4 * $script:S, 8.4 * $script:S, -75, 150)
    $pen.Dispose()
    Line $a 12.2 2.2 12.2 9.4 0.2 $Mask
    Save-Art $a 'goblinarcher' $OutputDir
}

function Art-WandGoblin {
    $a = New-Art 16 11
    Art-GoblinBody $a
    Line $a 11.6 3.2 12.1 9.6 0.3 $Wood
    Ell $a 11.9 2.8 0.4 0.4 (Col 127 216 216)
    Save-Art $a 'wandgoblin' $OutputDir
}

function Art-Boar {
    $a = New-Art 18 10
    Poly $a @(12.4,2.9,13.4,1.1,14.4,3.0) $Boar
    Ell $a 8.8 5.3 7.0 2.9 $Boar
    RRect $a 4 6.9 1.4 2.9 0.5 $InkDeep
    RRect $a 6.6 7.2 1.4 2.6 0.5 $InkDeep
    RRect $a 10.6 7.2 1.4 2.6 0.5 $InkDeep
    RRect $a 13.2 6.9 1.4 2.9 0.5 $InkDeep
    Ell $a 15 5.1 2.6 2.2 $Mask
    Ell $a 13.8 4.3 0.3 0.42 $InkDeep
    Poly $a @(16.4,6.4,17.6,7.6,16,7.4) $Mask
    Ell $a 1.7 4.6 0.9 0.6 $Boar
    Save-Art $a 'boar' $OutputDir
}

function Art-Wasp {
    $a = New-Art 12 8
    Ell $a 4.4 1.8 2.5 1.1 (Col 230 230 230) 150
    Ell $a 7.2 1.9 2.2 0.9 (Col 230 230 230) 120
    Ell $a 5.6 4.8 3.4 2.2 $Gold
    Ell $a 4.4 4.8 0.6 2.0 $InkDeep
    Ell $a 6 4.8 0.6 2.0 $InkDeep
    Ell $a 8.6 4.5 1.4 1.2 $InkDeep
    Ell $a 9 4.2 0.28 0.28 $Mask
    Poly $a @(2.6,4.4,1,4.8,2.6,5.3) $InkDeep
    Save-Art $a 'wasp' $OutputDir
}

function Art-Slime {
    $a = New-Art 16 18
    Ell $a 8 15.6 5.6 1.8 $InkDeep 90
    Ell $a 8 11.6 6.2 5.6 $Slime 215
    Ell $a 12.9 6.4 0.8 1.1 $Slime 190
    Ell $a 6.2 8.4 2.8 1.7 $SlimeHi 110
    Ell $a 8 12.6 2.7 2.4 $SlimeHi 130
    Ell $a 6.5 10.6 0.55 0.8 $InkDeep
    Ell $a 9.5 10.6 0.55 0.8 $InkDeep
    Save-Art $a 'slime' $OutputDir
}

# ---- environment ----

function Art-Grass {
    $a = New-Art 16 16
    RRect $a 0 0 16 16 0 $Dirt
    RRect $a 0 0 16 1.7 0 $GrassTop
    for ($x = 0; $x -lt 16; $x += 2) { Ell $a ($x + 1) 1.8 1.05 0.55 $GrassTop }
    Ell $a 3 3.2 0.8 0.5 $DirtHi; Ell $a 11 4.4 0.9 0.55 $DirtHi
    Ell $a 7 6.2 0.7 0.45 $DirtDark; Ell $a 13 8 0.8 0.5 $DirtDark
    Ell $a 2 10 0.8 0.5 $DirtHi; Ell $a 9 12 0.9 0.55 $DirtDark
    Ell $a 5 13.6 0.7 0.45 $DirtHi
    Save-Art $a 'grass' $OutputDir
}

function Art-Dirt {
    $a = New-Art 16 16
    RRect $a 0 0 16 16 0 $Dirt
    Ell $a 3 3 0.9 0.6 $DirtHi; Ell $a 11 5 1 0.6 $DirtDark
    Ell $a 6 8 0.8 0.55 $DirtDark; Ell $a 13 10 0.9 0.6 $DirtHi
    Ell $a 2 12 0.8 0.55 $DirtDark; Ell $a 9 13.6 0.9 0.5 $DirtHi
    Ell $a 5 14.6 0.6 0.4 (Col 78 70 64)
    Save-Art $a 'path' $OutputDir
}

function Art-Tree {
    $a = New-Art 16 22
    Poly $a @(6.8,22,5.9,12.5,6.6,8.6,9.4,8.6,10.1,12.5,9.2,22) $WoodDark
    Ell $a 8 5.6 7.4 5.0 $LeafDeep
    Ell $a 5.8 7.6 4.0 3.0 $LeafMid
    Ell $a 10.4 6.8 4.2 3.2 $LeafMid
    Ell $a 8 3.6 4.6 3.2 $LeafMid
    Ell $a 6.2 3.0 2.2 1.6 $GrassTop 150
    Save-Art $a 'tree' $OutputDir
}

function Art-BgTree {
    $a = New-Art 16 24
    Poly $a @(8,0.6,14.2,10.2,12.2,10.8,15.2,17.4,2.8,17.4,5.8,10.8,3.8,10.2) $LeafDeep 235
    Poly $a @(7.4,24,7,16,9,16,8.6,24) $DirtDark 235
    Save-Art $a 'bgtree' $OutputDir
}

function Art-House {
    $a = New-Art 26 22
    RRect $a 3.4 9.2 19.2 12.4 0.6 $Wall
    Poly $a @(0.6,9.6,13,1.0,25.4,9.6,23.8,11,13,3.4,2.2,11) $Roof
    Line $a 13 1.2 13 3.4 0.4 $InkDeep
    RRect $a 4.6 11 1.2 10.6 0.4 $WoodDark
    RRect $a 20.2 11 1.2 10.6 0.4 $WoodDark
    RRect $a 11.2 14.4 3.6 7.2 0.8 $InkDeep
    RRect $a 6 12 3.4 3.4 0.4 $Glow
    RRect $a 16.6 12 3.4 3.4 0.4 $Glow
    Line $a 7.7 12 7.7 15.4 0.3 $InkDeep
    Line $a 18.3 12 18.3 15.4 0.3 $InkDeep
    Save-Art $a 'house' $OutputDir
}

function Art-Store {
    $a = New-Art 30 26
    RRect $a 3.4 10.4 23.2 15 0.6 $Wall
    Poly $a @(0.6,10.6,15,0.8,29.4,10.6,27.8,12,15,3.2,2.2,12) $Roof
    RRect $a 12.2 16.2 5.6 9.2 1 $InkDeep
    RRect $a 6 13.8 3.6 3.6 0.4 $Glow
    RRect $a 20.4 13.8 3.6 3.6 0.4 $Glow
    RRect $a 11.2 5.6 7.6 3.8 0.5 $Gold
    RRect $a 11.8 6.2 6.4 2.6 0.4 $GoldDark
    for ($i = 0; $i -lt 8; $i++) {
        $c = if ($i % 2 -eq 0) { $Roof } else { $Mask }
        Ell $a (2.4 + $i * 3.4) 12.9 1.9 1.15 $c
    }
    Save-Art $a 'store' $OutputDir
}

function Art-Well {
    $a = New-Art 18 20
    Poly $a @(1,4.4,9,0.8,17,4.4) $Roof
    RRect $a 2.4 4.2 1.2 8.6 0.5 $Wood
    RRect $a 14.4 4.2 1.2 8.6 0.5 $Wood
    Line $a 9 4.6 9 6.6 0.22 $InkDeep
    RRect $a 8.1 6.6 1.8 2.1 0.4 $Wood
    Ell $a 9 14.6 8 4.5 $Stone
    Ell $a 9 14.9 6.3 3.3 $InkDeep
    Ell $a 9 14.3 6.3 3.1 (Col 20 24 28)
    Ell $a 3.4 12.6 1.1 0.8 (Col 120 128 136)
    Ell $a 14.6 12.8 1.1 0.8 (Col 120 128 136)
    Save-Art $a 'well' $OutputDir
}

function Art-Fence {
    $a = New-Art 16 12
    RRect $a 1 3.1 14 1.4 0.7 $WoodDark
    RRect $a 1 7.3 14 1.4 0.7 $WoodDark
    RRect $a 0.8 0.4 2.6 11.2 1 $Wood
    RRect $a 12.6 0.4 2.6 11.2 1 $Wood
    Save-Art $a 'fence' $OutputDir
}

function Art-Gate {
    $a = New-Art 16 18
    RRect $a 0.6 0.6 14.8 16.8 1.4 $WoodDark
    RRect $a 1.6 1.6 3.6 14.8 0.8 $Wood
    RRect $a 6.2 1.6 3.6 14.8 0.8 $Wood
    RRect $a 10.8 1.6 3.6 14.8 0.8 $Wood
    RRect $a 0.6 8.2 14.8 1.3 0.5 $Steel
    Save-Art $a 'gate' $OutputDir
}

function Art-Bench {
    $a = New-Art 20 10
    RRect $a 3 0.4 14 3 1 $WoodDark
    RRect $a 2 4.4 16 2.4 1 $Wood
    RRect $a 3.6 6.6 1.5 3 0.6 $WoodDark
    RRect $a 14.9 6.6 1.5 3 0.6 $WoodDark
    Save-Art $a 'bench' $OutputDir
}

function Art-Flower {
    $a = New-Art 6 6
    foreach ($p in @(@(3,1.2),@(4.6,2.2),@(4,4.2),@(2,4.2),@(1.4,2.2))) {
        Ell $a $p[0] $p[1] 0.95 0.95 (Col 234 234 234)
    }
    Ell $a 3 2.7 0.75 0.75 (Col 200 200 200)
    Save-Art $a 'flower' $OutputDir
}

function Art-Spark {
    $a = New-Art 5 5
    Ell $a 2.5 2.5 2.4 2.4 (Col 255 255 255) 70
    Ell $a 2.5 2.5 1.7 1.7 (Col 255 255 255) 150
    Ell $a 2.5 2.5 0.9 0.9 (Col 255 255 255) 255
    Save-Art $a 'spark' $OutputDir
}

function Art-Heart {
    $a = New-Art 9 8
    Ell $a 3.1 2.9 2.2 2.1 (Col 234 234 234)
    Ell $a 5.9 2.9 2.2 2.1 (Col 234 234 234)
    Poly $a @(1.05,3.9,7.95,3.9,4.5,7.5) (Col 234 234 234)
    Ell $a 2.8 2.5 0.5 0.4 (Col 255 255 255)
    Save-Art $a 'heart' $OutputDir
}

function Art-Coin {
    $a = New-Art 8 8
    Ell $a 4 4 3.8 3.8 $Gold
    Ell $a 4 4 2.8 2.8 $GoldDark
    Ell $a 4 4 2.1 2.1 $Gold
    RRect $a 3.5 2.5 1 3 0.5 $GoldDark
    Save-Art $a 'coin' $OutputDir
}

function Art-Bag {
    $a = New-Art 8 8
    Ell $a 4 5.2 3.3 2.7 $Boar
    RRect $a 2.7 1.1 2.6 2.1 0.7 (Col 106 58 38)
    Line $a 2.7 2.3 5.3 2.3 0.35 $WoodDark
    Ell $a 3 4.4 0.9 0.7 (Col 154 106 76) 160
    Save-Art $a 'bag' $OutputDir
}

function Art-Arrow {
    $a = New-Art 8 1
    Line $a 0.2 0.5 5.4 0.5 0.5 $Wood
    Poly $a @(5.2,0.05,7.8,0.5,5.2,0.95) $Mask
    Save-Art $a 'arrow' $OutputDir
}

function Art-Key {
    $a = New-Art 10 5
    Ell $a 2.1 2.5 1.9 1.9 $Gold
    Ell $a 2.1 2.5 0.9 0.9 $InkDeep
    RRect $a 3.6 1.9 6 1.2 0.6 $Gold
    RRect $a 7 3 1.1 1.6 0.5 $Gold
    RRect $a 8.6 3 1.1 1.4 0.5 $Gold
    Save-Art $a 'key' $OutputDir
}

[System.IO.Directory]::CreateDirectory($OutputDir) | Out-Null
Art-Hero
Art-Guide
Art-Wolf
Art-Bear
Art-Goblin
Art-GoblinMace
Art-GoblinArcher
Art-WandGoblin
Art-Boar
Art-Wasp
Art-Slime
Art-Grass
Art-Dirt
Art-Tree
Art-BgTree
Art-House
Art-Store
Art-Well
Art-Fence
Art-Gate
Art-Bench
Art-Flower
Art-Spark
Art-Heart
Art-Coin
Art-Bag
Art-Arrow
Art-Key
Write-Output "ALL_DONE"
