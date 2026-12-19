using UnityEngine;

/// <summary>
/// Interesting spots in the world, filled in by WorldBuilder.Build().
/// </summary>
public class WorldLayout
{
    public Vector2 HeroSpawn;
    public Vector2 StoreDoor;
    public float WildernessStartX;
    public Rect Bounds;
}

/// <summary>
/// Builds the little medieval world out of sprites: grass and paths in the
/// village west, a fence line with a gap, and a tree-scattered wilderness
/// east where the bad animals live. Also places the invisible map border.
/// </summary>
public static class WorldBuilder
{
    public const int WidthTiles = 40;
    public const int HeightTiles = 24;

    public static int OrderFor(float y)
    {
        // South everything draws in front of north (classic top-down layering).
        return 50 - Mathf.RoundToInt(y * 2f);
    }

    public static WorldLayout Build()
    {
        WorldLayout layout = new WorldLayout();
        layout.Bounds = new Rect(0f, 0f, WidthTiles, HeightTiles);
        layout.HeroSpawn = new Vector2(10f, 13f);
        layout.StoreDoor = new Vector2(9.8f, 18.4f);
        layout.WildernessStartX = 21f;

        Sprite grass = Load("grass");
        Sprite path = Load("path");
        Sprite tree = Load("tree");
        Sprite house = Load("house");
        Sprite store = Load("store");
        Sprite well = Load("well");
        Sprite fence = Load("fence");
        Sprite flower = Load("flower");

        // Ground: grass everywhere, dirt path cross through the village
        // continuing east into the wilderness.
        GameObject ground = new GameObject("Ground");
        for (int y = 0; y < HeightTiles; y++)
        {
            for (int x = 0; x < WidthTiles; x++)
            {
                bool onPath = (x >= 9 && x <= 10 && y >= 2 && y <= 18)
                    || (y >= 12 && y <= 13 && x >= 2 && x <= 31);
                Sprite tile = onPath ? path : grass;
                GameObject cell = new GameObject("tile");
                cell.transform.SetParent(ground.transform);
                cell.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                SpriteRenderer renderer = cell.AddComponent<SpriteRenderer>();
                renderer.sprite = tile;
                renderer.sortingOrder = 0;

                // Deterministic flower sprinkle on plain grass.
                if (!onPath && flower != null && x > 1 && x < WidthTiles - 2
                    && (x * 7 + y * 13) % 19 == 3)
                {
                    GameObject blossom = new GameObject("flower");
                    blossom.transform.SetParent(ground.transform);
                    blossom.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    SpriteRenderer flowerRenderer = blossom.AddComponent<SpriteRenderer>();
                    flowerRenderer.sprite = flower;
                    flowerRenderer.sortingOrder = 1;
                }
            }
        }

        // Buildings (drawn at 2x so they loom over the hero; integer scale
        // keeps the pixels square). Colliders cover the walkable lower part.
        PlaceProp("Store", store, new Vector2(9.8f, 20.6f), 2f, new Vector2(3.6f, 1.7f), new Vector2(0f, -0.75f));
        PlaceProp("HouseA", house, new Vector2(15.5f, 20.2f), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
        PlaceProp("HouseB", house, new Vector2(5.0f, 8.0f), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
        PlaceProp("Well", well, new Vector2(14f, 14.6f), 2f, new Vector2(2f, 1.2f), new Vector2(0f, -0.6f));

        // Village trees.
        PlaceProp("Tree", tree, new Vector2(3.5f, 17f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
        PlaceProp("Tree", tree, new Vector2(18f, 16.5f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
        PlaceProp("Tree", tree, new Vector2(3f, 4f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
        PlaceProp("Tree", tree, new Vector2(17.5f, 3.5f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));

        // Fence line between village and wilderness, with a gap on the path.
        if (fence != null)
        {
            float[] southYs = { 2.25f, 3.75f, 5.25f, 6.75f, 8.25f, 9.75f };
            float[] northYs = { 15.75f, 17.25f, 18.75f, 20.25f, 21.75f };
            foreach (float fy in southYs) PlaceProp("Fence", fence, new Vector2(21.5f, fy), 2f, Vector2.zero, Vector2.zero);
            foreach (float fy in northYs) PlaceProp("Fence", fence, new Vector2(21.5f, fy), 2f, Vector2.zero, Vector2.zero);
            AddBox("FenceWallSouth", new Vector2(21.5f, 6f), new Vector2(0.4f, 9.4f));
            AddBox("FenceWallNorth", new Vector2(21.5f, 18.75f), new Vector2(0.4f, 7.6f));
        }

        // Wilderness tree scatter (deterministic, keeps off the path).
        for (int gx = 24; gx <= 38; gx += 2)
        {
            for (int gy = 2; gy <= 21; gy += 2)
            {
                if ((gx * 31 + gy * 17) % 5 != 0) continue;
                if (gy >= 11 && gy <= 14) continue; // keep the east path clear
                PlaceProp("Tree", tree, new Vector2(gx + 0.5f, gy + 0.5f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            }
        }

        // Forest border all around the map (visual; the walls do the blocking).
        if (tree != null)
        {
            for (int x = 0; x < WidthTiles; x++)
            {
                PlaceProp("TreeBorder", tree, new Vector2(x + 0.5f, 1.4f), 2f, Vector2.zero, Vector2.zero);
                PlaceProp("TreeBorder", tree, new Vector2(x + 0.5f, 22.6f), 2f, Vector2.zero, Vector2.zero);
            }
            for (int y = 3; y <= 21; y += 2)
            {
                PlaceProp("TreeBorder", tree, new Vector2(0.5f, y), 2f, Vector2.zero, Vector2.zero);
                PlaceProp("TreeBorder", tree, new Vector2(WidthTiles - 0.5f, y), 2f, Vector2.zero, Vector2.zero);
            }
        }

        // Invisible walls on the map edges.
        AddBox("WallWest", new Vector2(-0.5f, HeightTiles / 2f), new Vector2(1f, HeightTiles + 4f));
        AddBox("WallEast", new Vector2(WidthTiles + 0.5f, HeightTiles / 2f), new Vector2(1f, HeightTiles + 4f));
        AddBox("WallSouth", new Vector2(WidthTiles / 2f, -0.5f), new Vector2(WidthTiles + 4f, 1f));
        AddBox("WallNorth", new Vector2(WidthTiles / 2f, HeightTiles + 0.5f), new Vector2(WidthTiles + 4f, 1f));

        return layout;
    }

    private static Sprite Load(string name)
    {
        Sprite sprite = Resources.Load<Sprite>("Sprites/" + name);
        if (sprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/" + name + ".png - run export-sprites.ps1");
        }
        return sprite;
    }

    /// <summary>Places a prop sprite at a world position. Collider sizes are
    /// given in world units; zero size means no collider (decoration only).</summary>
    private static void PlaceProp(string name, Sprite sprite, Vector2 center, float scale,
        Vector2 colliderSize, Vector2 colliderOffset)
    {
        if (sprite == null) return;
        GameObject prop = new GameObject(name);
        prop.transform.position = center;
        prop.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = prop.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = OrderFor(center.y);

        if (colliderSize.sqrMagnitude > 0f)
        {
            BoxCollider2D collider = prop.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(colliderSize.x / scale, colliderSize.y / scale);
            collider.offset = new Vector2(colliderOffset.x / scale, colliderOffset.y / scale);
        }
    }

    private static void AddBox(string name, Vector2 center, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = center;
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
    }
}
