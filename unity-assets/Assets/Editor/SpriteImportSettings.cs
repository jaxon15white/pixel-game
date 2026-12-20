using UnityEditor;
using UnityEngine;

/// <summary>
/// Imports everything under Assets/Resources/Sprites as single Sprites drawn
/// by draw-sprites.ps1: smooth hand-drawn-style art at 8x the old pixel
/// resolution, so 128 pixels per world unit keeps every sprite at exactly the
/// world size it always had. Bilinear filtering + mipmaps keep the look soft.
/// </summary>
public class SpriteImportSettings : AssetPostprocessor
{
    private const float PixelsPerUnit = 128f;

    private void OnPreprocessTexture()
    {
        TextureImporter importer = assetImporter as TextureImporter;
        if (importer == null) return;
        if (!assetPath.Contains("/Resources/Sprites/")) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Bilinear;
        importer.mipmapEnabled = true;
        importer.alphaIsTransparency = true;
        importer.spritePixelsPerUnit = PixelsPerUnit;
    }
}
