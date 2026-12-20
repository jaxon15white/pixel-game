using System.Collections.Generic;
using UnityEngine;

public struct SpawnDef
{
    public Enemy.Kind Kind;
    public Vector2 Position;
}

public struct NpcDef
{
    public string Sprite;
    public Vector2 Position;
}

public struct GateDef
{
    public Vector2 Position;
    public string TargetArea;    // "" = the road is not built yet
    public Vector2 Arrival;      // where the hero appears in the target area
    public string RequiresFlag;  // "" = always open
    public string RequiresFlagB; // "" = no second requirement
    public string LockedHint;
}

/// <summary>
/// One area of the world, seen from the side: a solid ground strip along the
/// bottom, props standing on it, and sky above.
/// </summary>
public class WorldLayout
{
    public string Id;
    public string DisplayName;
    public Rect Bounds;
    public Vector2 HeroSpawn;
    public bool HasStore;
    public Vector2 StoreDoor;
    public Color GroundTint = Color.white;
    public readonly List<SpawnDef> Enemies = new List<SpawnDef>();
    public readonly List<NpcDef> Npcs = new List<NpcDef>();
    public readonly List<GateDef> Gates = new List<GateDef>();
    public readonly List<Vector2> Benches = new List<Vector2>();
    public SpawnDef? Boss;
    public string BossFlag = "";
}

/// <summary>
/// Builds an area out of sprites, side-view style: a grass-topped dirt ground
/// strip along the bottom, buildings, trees and fences standing on it, gates
/// at the edges, and open sky. Village Meadows is the home base, then
/// Darkling Woods (goblins + Bramblefang) and Gustfall Thicket (windy, no
/// boss, with platforms for jumping and dashing).
/// </summary>
public static class WorldBuilder
{
    public const float GroundTop = 3f; // the walkable surface every prop stands on

    private static readonly int GroundLayer = LayerMask.NameToLayer("Ground");

    /// <summary>Puts a collider on the Ground layer: the jump probe only
    /// trusts these, so animals underfoot can't re-arm a mid-air jump.</summary>
    private static void MarkStandable(GameObject go)
    {
        if (GroundLayer >= 0) go.layer = GroundLayer;
    }

    private static WorldLayout meadow;
    private static WorldLayout woods;
    private static WorldLayout trial;
    private static WorldLayout thicket;

    public static int OrderFor(float y)
    {
        // Lower on screen draws in front (classic side-view layering).
        return 50 - Mathf.RoundToInt(y * 2f);
    }

    public static WorldLayout ById(string areaId)
    {
        if (areaId == "woods")
        {
            if (woods == null) woods = BuildWoodsLayout();
            return woods;
        }
        if (areaId == "trial")
        {
            if (trial == null) trial = BuildTrialLayout();
            return trial;
        }
        if (areaId == "thicket")
        {
            if (thicket == null) thicket = BuildThicketLayout();
            return thicket;
        }
        if (meadow == null) meadow = BuildMeadowLayout();
        return meadow;
    }

    /// <summary>The area the hero is in (or the meadow before the game starts).</summary>
    public static WorldLayout ActiveLayout()
    {
        AreaManager area = AreaManager.Instance;
        if (area != null && area.Layout != null) return area.Layout;
        return ById(GameState.CurrentArea);
    }

    private static WorldLayout BuildMeadowLayout()
    {
        WorldLayout layout = new WorldLayout();
        layout.Id = "meadow";
        layout.DisplayName = "Village Meadows";
        layout.Bounds = new Rect(0f, 0f, 40f, 16f);
        layout.HeroSpawn = new Vector2(10f, GroundTop + 0.6f);
        layout.HasStore = true;
        layout.StoreDoor = new Vector2(9.8f, GroundTop + 0.4f);

        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(23.5f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(25.5f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(27f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(30f, GroundTop + 0.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(33f, GroundTop + 0.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(36f, GroundTop + 0.6f) });

        layout.Npcs.Add(new NpcDef { Sprite = "guide", Position = new Vector2(13.5f, GroundTop + 0.5f) });

        layout.Benches.Add(new Vector2(6.5f, GroundTop));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(38.4f, GroundTop),
            TargetArea = "woods",
            Arrival = new Vector2(2.5f, GroundTop + 0.6f)
        });
        return layout;
    }

    /// <summary>The opening challenge (Q20): fight a wolf and a bear, and the
    /// great gate to the village opens.</summary>
    private static WorldLayout BuildTrialLayout()
    {
        WorldLayout layout = new WorldLayout();
        layout.Id = "trial";
        layout.DisplayName = "The Trial Grounds";
        layout.Bounds = new Rect(0f, 0f, 24f, 13f);
        layout.HeroSpawn = new Vector2(3f, GroundTop + 0.6f);
        layout.GroundTint = new Color(1f, 0.97f, 0.9f);

        // Listed for tree clearance only; TrialWatcher spawns the real beasts.
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(11f, GroundTop + 0.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(16f, GroundTop + 0.6f) });

        layout.Benches.Add(new Vector2(5f, GroundTop));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(21.8f, GroundTop),
            TargetArea = "meadow",
            Arrival = new Vector2(2.5f, GroundTop + 0.6f),
            RequiresFlag = "trial_done",
            LockedHint = "The great gate is sealed. Defeat the beasts to prove yourself!"
        });
        return layout;
    }

    private static WorldLayout BuildWoodsLayout()
    {
        WorldLayout layout = new WorldLayout();
        layout.Id = "woods";
        layout.DisplayName = "Darkling Woods";
        layout.Bounds = new Rect(0f, 0f, 44f, 16f);
        layout.HeroSpawn = new Vector2(2.5f, GroundTop + 0.6f);
        layout.GroundTint = new Color(0.62f, 0.68f, 0.85f);

        // The goblin warband (Q16): headbutters, maces and archers.
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Goblin, Position = new Vector2(10f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Goblin, Position = new Vector2(17f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinMace, Position = new Vector2(20f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinMace, Position = new Vector2(27f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinArcher, Position = new Vector2(24f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinArcher, Position = new Vector2(31f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(22f, GroundTop + 0.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(33f, GroundTop + 0.5f) });

        layout.Boss = new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(36f, GroundTop + 1.2f) };
        layout.BossFlag = "bramblefang";

        layout.Benches.Add(new Vector2(4.5f, GroundTop));
        layout.Benches.Add(new Vector2(30f, GroundTop));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(1.4f, GroundTop),
            TargetArea = "meadow",
            Arrival = new Vector2(37.4f, GroundTop + 0.6f)
        });
        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(42.4f, GroundTop),
            TargetArea = "thicket",
            Arrival = new Vector2(2.5f, GroundTop + 0.6f),
            RequiresFlag = "woods_key",
            RequiresFlagB = "dash",
            LockedHint = "The eastern road needs the Darkling Key and the lost art of Dash."
        });
        return layout;
    }

    /// <summary>Area 3: a wind-carved thicket with no boss (Q17) - the boars
    /// and wasps live here, and platforms reward jumping and dashing.</summary>
    private static WorldLayout BuildThicketLayout()
    {
        WorldLayout layout = new WorldLayout();
        layout.Id = "thicket";
        layout.DisplayName = "Gustfall Thicket";
        layout.Bounds = new Rect(0f, 0f, 44f, 16f);
        layout.HeroSpawn = new Vector2(2.5f, GroundTop + 0.6f);
        layout.GroundTint = new Color(0.85f, 0.95f, 0.9f);

        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(10f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(15f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(24f, GroundTop + 0.4f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(13f, 7f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(20f, 8f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(28f, 7f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(33f, 9f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(31f, GroundTop + 0.5f) });

        layout.Benches.Add(new Vector2(4.5f, GroundTop));
        layout.Benches.Add(new Vector2(30f, GroundTop));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(1.4f, GroundTop),
            TargetArea = "woods",
            Arrival = new Vector2(41f, GroundTop + 0.6f)
        });
        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(42.4f, GroundTop),
            TargetArea = "",
            LockedHint = "The road east opens in a future update - this is the thicket's end, for now."
        });
        return layout;
    }

    /// <summary>Builds the whole area under one root GameObject and returns it.</summary>
    public static GameObject PopulateArea(WorldLayout layout)
    {
        GameObject root = new GameObject("AreaRoot");
        bool village = layout.Id == "meadow";
        int width = (int)layout.Bounds.width;
        int height = (int)layout.Bounds.height;

        Sprite grass = Load("grass");
        Sprite dirt = Load("path");
        Sprite tree = Load("tree");
        Sprite gate = Load("gate");
        Sprite benchSprite = Load("bench");
        Sprite flower = Load("flower");
        Sprite fence = Load("fence");
        Sprite bgTree = Load("bgtree");
        Sprite house = village ? Load("house") : null;
        Sprite store = village ? Load("store") : null;
        Sprite well = village ? Load("well") : null;

        // Parallax forest wall: two layers of tall background pines filling the
        // whole screen. They follow the camera at a fraction of its speed, so
        // the ground under the hero scrolls faster than the woods behind it.
        if (bgTree != null)
        {
            BuildBackgroundForest(root, bgTree, layout, farLayer: true);
            BuildBackgroundForest(root, bgTree, layout, farLayer: false);
        }

        // Ground strip: grass on top, dirt below, solid all the way across.
        GameObject ground = new GameObject("Ground");
        ground.transform.SetParent(root.transform);
        for (int x = 0; x < width; x++)
        {
            MakeGroundTile(ground, grass, x, 2.5f, layout.GroundTint);
            MakeGroundTile(ground, dirt, x, 1.5f, layout.GroundTint);
            MakeGroundTile(ground, dirt, x, 0.5f, layout.GroundTint);
        }
        AddBox(root, "GroundSolid", new Vector2(width / 2f, 1.5f), new Vector2(width + 4f, 3f));

        // Sky-side border walls (the ground collider handles the bottom).
        AddBox(root, "WallWest", new Vector2(-0.5f, height / 2f), new Vector2(1f, height + 4f));
        AddBox(root, "WallEast", new Vector2(width + 0.5f, height / 2f), new Vector2(1f, height + 4f));
        AddBox(root, "WallTop", new Vector2(width / 2f, height + 0.5f), new Vector2(width + 4f, 1f));

        // Trees standing on the ground: village rows plus a wild scatter.
        if (tree != null)
        {
            if (village)
            {
                PlaceProp(root, "Tree", tree, new Vector2(3f, GroundTop), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
                PlaceProp(root, "Tree", tree, new Vector2(18f, GroundTop), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            }
            int density = village ? 6 : 3;
            for (int gx = village ? 24 : 3; gx <= width - 2; gx += 2)
            {
                if ((gx * 31 + 7) % density != 0) continue;
                Vector2 baseSpot = new Vector2(gx + 0.5f, GroundTop);
                if (TooClose(baseSpot, layout)) continue;
                PlaceProp(root, "Tree", tree, baseSpot, 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            }
        }

        // Village buildings (they already read correctly from the side).
        if (village)
        {
            PlaceProp(root, "Store", store, new Vector2(9.8f, GroundTop), 2f, new Vector2(3.6f, 1.7f), new Vector2(0f, -0.75f));
            PlaceProp(root, "HouseA", house, new Vector2(15.5f, GroundTop), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
            PlaceProp(root, "HouseB", house, new Vector2(5f, GroundTop), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
            PlaceProp(root, "Well", well, new Vector2(12f, GroundTop), 2f, new Vector2(2f, 1.2f), new Vector2(0f, -0.6f));

            // The fence between village and wilderness: jumpable now (side view).
            if (fence != null)
            {
                PlaceProp(root, "FenceA", fence, new Vector2(20.8f, GroundTop), 2f, Vector2.zero, Vector2.zero);
                PlaceProp(root, "FenceB", fence, new Vector2(22.2f, GroundTop), 2f, Vector2.zero, Vector2.zero);
                AddBox(root, "FenceWall", new Vector2(21.5f, GroundTop + 0.7f), new Vector2(3.4f, 1.4f));
            }
        }

        // Gustfall Thicket's one-way platforms: jump up, dash across.
        if (layout.Id == "thicket" && fence != null)
        {
            PlacePlatform(root, "PlatformA", fence, new Vector2(12f, 5.9f), 2f);
            PlacePlatform(root, "PlatformB", fence, new Vector2(19f, 7.4f), 2f);
            PlacePlatform(root, "PlatformC", fence, new Vector2(27f, 5.9f), 2f);
        }

        // Travel gates (walk up and press E; the map walls stop you behind them).
        for (int i = 0; i < layout.Gates.Count; i++)
        {
            PlaceProp(root, "Gate" + i, gate, layout.Gates[i].Position, 2f, Vector2.zero, Vector2.zero);
        }

        // Benches (Q6): press E nearby to rest and save.
        foreach (Vector2 benchSpot in layout.Benches)
        {
            PlaceProp(root, "Bench", benchSprite, benchSpot, 2f, new Vector2(1.8f, 0.5f), new Vector2(0f, -0.4f));
        }

        // Flowers sprinkled along the ground line (background dressing).
        if (flower != null)
        {
            for (int x = 2; x < width - 2; x++)
            {
                if ((x * 13 + 5) % 11 != 3) continue;
                GameObject blossom = new GameObject("flower");
                blossom.transform.SetParent(root.transform);
                blossom.transform.position = new Vector3(x + 0.5f, GroundTop + 0.15f, 0f);
                SpriteRenderer flowerRenderer = blossom.AddComponent<SpriteRenderer>();
                flowerRenderer.sprite = flower;
                flowerRenderer.color = layout.GroundTint;
                flowerRenderer.sortingOrder = 1;
            }
        }

        // Villagers belong to their area and travel with it.
        foreach (NpcDef npc in layout.Npcs)
        {
            GameObject character = GameBootstrap.CreateCharacter(npc.Sprite, npc.Position, false);
            character.transform.SetParent(root.transform);
        }

        return root;
    }

    private static void MakeGroundTile(GameObject ground, Sprite sprite, int x, float y, Color tint)
    {
        GameObject cell = new GameObject("tile");
        cell.transform.SetParent(ground.transform);
        cell.transform.position = new Vector3(x + 0.5f, y, 0f);
        SpriteRenderer renderer = cell.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = 0;
    }

    /// <summary>A dense wall of tall pines planted across the whole area, drawn
    /// behind the gameplay. The far wall is darker and hugs the camera more
    /// closely, so it crawls; the near one is lighter and scrolls faster -
    /// both slower than the ground the hero runs on.</summary>
    private static void BuildBackgroundForest(GameObject root, Sprite tree, WorldLayout layout, bool farLayer)
    {
        float factor = farLayer ? 0.85f : 0.6f;
        float scale = farLayer ? 7f : 8f;
        float spacing = farLayer ? 2.2f : 3f;
        Color tint = farLayer
            ? new Color(0.42f, 0.52f, 0.48f)
            : new Color(0.66f, 0.78f, 0.72f);
        int sortOrder = farLayer ? -20 : -10;

        GameObject layer = new GameObject(farLayer ? "BgTreesFar" : "BgTreesNear");
        layer.transform.SetParent(root.transform);
        ParallaxLayer parallax = layer.AddComponent<ParallaxLayer>();
        parallax.FollowFactor = factor;

        // Wider than the map on both sides so the strip still covers the
        // screen no matter where the parallax factor has carried it.
        for (float x = -16f; x <= layout.Bounds.width + 16f; x += spacing)
        {
            // A steady stagger so the wall reads as a forest, not a fence.
            float jitter = ((int)(x * 10) % 7) * 0.06f;
            GameObject pine = new GameObject("pine");
            pine.transform.SetParent(layer.transform);
            pine.transform.position = new Vector3(x + jitter, GroundTop, 0f);
            pine.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer renderer = pine.AddComponent<SpriteRenderer>();
            renderer.sprite = tree;
            renderer.color = tint;
            renderer.sortingOrder = sortOrder;
        }
    }

    /// <summary>A one-way platform: jump up through it, land on top.</summary>
    private static void PlacePlatform(GameObject parent, string name, Sprite sprite, Vector2 center, float scale)
    {
        GameObject platform = new GameObject(name);
        platform.transform.SetParent(parent.transform);
        platform.transform.position = center;
        platform.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 5;

        BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(sprite.bounds.size.x, 0.2f);
        collider.offset = new Vector2(0f, sprite.bounds.size.y / 2f - 0.1f);
        PlatformEffector2D effector = platform.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        MarkStandable(platform);
    }

    private static bool TooClose(Vector2 position, WorldLayout layout)
    {
        if (layout.Boss.HasValue && Vector2.Distance(position, layout.Boss.Value.Position) < 4.5f) return true;
        foreach (SpawnDef enemy in layout.Enemies)
        {
            if (Vector2.Distance(position, enemy.Position) < 1.5f) return true;
        }
        foreach (GateDef gate in layout.Gates)
        {
            if (Vector2.Distance(position, gate.Position) < 2.5f) return true;
        }
        foreach (Vector2 bench in layout.Benches)
        {
            if (Vector2.Distance(position, bench) < 1.5f) return true;
        }
        return false;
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

    /// <summary>Places a prop so its feet sit on the given base line (the ground
    /// top). Collider sizes are world units; zero size means decoration only.</summary>
    private static void PlaceProp(GameObject parent, string name, Sprite sprite, Vector2 baseSpot, float scale,
        Vector2 colliderSize, Vector2 colliderOffset)
    {
        if (sprite == null) return;
        Vector2 center = new Vector2(baseSpot.x, baseSpot.y + sprite.bounds.size.y * scale / 2f);
        GameObject prop = new GameObject(name);
        prop.transform.SetParent(parent.transform);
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
            MarkStandable(prop);
        }
    }

    private static void AddBox(GameObject parent, string name, Vector2 center, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent.transform);
        wall.transform.position = center;
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
        MarkStandable(wall);
    }
}
