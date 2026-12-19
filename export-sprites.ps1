param(
    [string]$OutputDir = ''
)

. (Join-Path $PSScriptRoot 'sprite-library.ps1')

# Default: export straight into the live Unity project when it exists,
# otherwise into the staging folder.
if ($OutputDir -eq '') {
    if (Test-Path (Join-Path $PSScriptRoot 'unity\ProjectSettings\ProjectVersion.txt')) {
        $OutputDir = Join-Path $PSScriptRoot 'unity\Assets\Resources\Sprites'
    } else {
        $OutputDir = Join-Path $PSScriptRoot 'unity-assets\Assets\Resources\Sprites'
    }
}

[System.IO.Directory]::CreateDirectory($OutputDir) | Out-Null

foreach ($sprite in $Sprites) {
    # Native pixel resolution, transparent background: exactly what Unity wants.
    $bmp = [System.Drawing.Bitmap]::new($sprite.Width, $sprite.Height)
    for ($row = 0; $row -lt $sprite.Height; $row++) {
        $line = $sprite.Rows[$row]
        for ($col = 0; $col -lt $sprite.Width; $col++) {
            $color = $palette["$($line[$col])"]
            if ($null -eq $color) { continue }
            $bmp.SetPixel($col, $row, $color)
        }
    }
    $fileName = ($sprite.Name.ToLower() -replace '[^a-z]', '')
    $out = Join-Path $OutputDir "$fileName.png"
    $bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    Write-Output ("{0} -> {1}x{2}" -f $out, $sprite.Width, $sprite.Height)
}
