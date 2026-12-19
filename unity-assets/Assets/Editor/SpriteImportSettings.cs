using UnityEditor;
using UnityEngine;

/// <summary>
/// Keeps pixel-art sprites crisp: imports everything under
/// Assets/Resources/Sprites as single Sprites with point filtering,
/// no mipmaps, and 16 pixels per world unit.
/// </summary>
public class SpriteImportSettings : AssetPostprocessor
{
    private const float PixelsPerUnit = 16f;

    private void OnPreprocessTexture()
    {
        TextureImporter importer = assetImporter as TextureImporter;
        if (importer == null) return;
        if (!assetPath.Contains("/Resources/Sprites/")) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = PixelsPerUnit;
    }
}
