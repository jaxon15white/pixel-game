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
/// One area of the world: its size, its doors, and what lives in it.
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
    public int PathRowA = 13;    // horizontal dirt path rows (non-village areas)
    public int PathRowB = 14;
    public int PathLength = 30;
    public readonly List<SpawnDef> Enemies = new List<SpawnDef>();
    public readonly List<NpcDef> Npcs = new List<NpcDef>();
    public readonly List<GateDef> Gates = new List<GateDef>();
    public readonly List<Vector2> Benches = new List<Vector2>();
    public SpawnDef? Boss;
    public string BossFlag = "";
}

/// <summary>
/// Builds an area out of sprites: ground, props, trees, gates and villagers.
/// Two areas exist: Village Meadows (the starting map) and Darkling Woods,
/// a dusky forest east of the gate with tougher animals and Bramblefang.
/// </summary>
public static class WorldBuilder
{
    private static WorldLayout meadow;
    private static WorldLayout woods;
    private static WorldLayout trial;
    private static WorldLayout thicket;

    public static int OrderFor(float y)
    {
        // South everything draws in front of north (classic top-down layering).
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
        layout.Bounds = new Rect(0f, 0f, 40f, 24f);
        layout.HeroSpawn = new Vector2(10f, 13f);
        layout.HasStore = true;
        layout.StoreDoor = new Vector2(9.8f, 18.4f);
        layout.PathRowA = 12;
        layout.PathRowB = 13;
        layout.PathLength = 31;

        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(23.5f, 13.2f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(25.5f, 15.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Slime, Position = new Vector2(24.5f, 10.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(27.5f, 17.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(29.5f, 8.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(33f, 13.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(35.5f, 9f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(36.5f, 19.5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(31.5f, 21f) });

        layout.Npcs.Add(new NpcDef { Sprite = "guide", Position = new Vector2(15.5f, 12.8f) });

        layout.Benches.Add(new Vector2(11.5f, 15.2f));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(38.6f, 13f),
            TargetArea = "woods",
            Arrival = new Vector2(2.5f, 13.5f)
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
        layout.Bounds = new Rect(0f, 0f, 24f, 16f);
        layout.HeroSpawn = new Vector2(3f, 8f);
        layout.GroundTint = new Color(1f, 0.97f, 0.9f);
        layout.PathRowA = 8;
        layout.PathRowB = 9;
        layout.PathLength = 20;

        // Listed for tree clearance only; TrialWatcher spawns the real beasts.
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(11f, 8f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(16f, 8f) });

        layout.Benches.Add(new Vector2(4f, 10.5f));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(21.8f, 8f),
            TargetArea = "meadow",
            Arrival = new Vector2(2.5f, 13f),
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
        layout.Bounds = new Rect(0f, 0f, 44f, 26f);
        layout.HeroSpawn = new Vector2(2.5f, 13.5f);
        layout.GroundTint = new Color(0.62f, 0.68f, 0.85f);
        layout.PathRowA = 13;
        layout.PathRowB = 14;
        layout.PathLength = 30;

        // The goblin warband (Q16): headbutters, maces and archers.
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Goblin, Position = new Vector2(12f, 8f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Goblin, Position = new Vector2(17f, 19f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinMace, Position = new Vector2(20f, 15f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinMace, Position = new Vector2(27f, 9f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinArcher, Position = new Vector2(22f, 17f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.GoblinArcher, Position = new Vector2(30f, 7f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(22f, 21f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(31f, 11f) });

        layout.Boss = new SpawnDef { Kind = Enemy.Kind.Bear, Position = new Vector2(35f, 13.5f) };
        layout.BossFlag = "bramblefang";

        layout.Benches.Add(new Vector2(4.5f, 16f));
        layout.Benches.Add(new Vector2(30.5f, 17.5f));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(1.4f, 13.5f),
            TargetArea = "meadow",
            Arrival = new Vector2(37.4f, 13f)
        });
        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(42.4f, 13f),
            TargetArea = "thicket",
            Arrival = new Vector2(2.5f, 11.5f),
            RequiresFlag = "woods_key",
            RequiresFlagB = "dash",
            LockedHint = "The eastern road needs the Darkling Key and the lost art of Dash."
        });
        return layout;
    }

    /// <summary>Area 3: a wind-carved thicket with no boss (Q17) - the boars
    /// and wasps live here, and the road further east is still being carved.</summary>
    private static WorldLayout BuildThicketLayout()
    {
        WorldLayout layout = new WorldLayout();
        layout.Id = "thicket";
        layout.DisplayName = "Gustfall Thicket";
        layout.Bounds = new Rect(0f, 0f, 44f, 22f);
        layout.HeroSpawn = new Vector2(2.5f, 11.5f);
        layout.GroundTint = new Color(0.85f, 0.95f, 0.9f);
        layout.PathRowA = 11;
        layout.PathRowB = 12;
        layout.PathLength = 38;

        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(10f, 6f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(15f, 16f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Boar, Position = new Vector2(24f, 9f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(16f, 5f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(22f, 17f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(30f, 8f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wasp, Position = new Vector2(33f, 15f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(20f, 19f) });
        layout.Enemies.Add(new SpawnDef { Kind = Enemy.Kind.Wolf, Position = new Vector2(28f, 4f) });

        layout.Benches.Add(new Vector2(4.5f, 14f));
        layout.Benches.Add(new Vector2(34f, 9f));

        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(1.4f, 11.5f),
            TargetArea = "woods",
            Arrival = new Vector2(41f, 13f)
        });
        layout.Gates.Add(new GateDef
        {
            Position = new Vector2(42.4f, 11.5f),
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
        Sprite path = Load("path");
        Sprite tree = Load("tree");
        Sprite gate = Load("gate");
        Sprite flower = Load("flower");
        Sprite benchSprite = Load("bench");
        Sprite house = village ? Load("house") : null;
        Sprite store = village ? Load("store") : null;
        Sprite well = village ? Load("well") : null;
        Sprite fence = village ? Load("fence") : null;

        // Ground: grass everywhere, a dirt path through the middle.
        GameObject ground = new GameObject("Ground");
        ground.transform.SetParent(root.transform);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool onPath = village
                    ? (x >= 9 && x <= 10 && y >= 2 && y <= 18) || (y >= 12 && y <= 13 && x >= 2 && x <= 31)
                    : (y >= layout.PathRowA && y <= layout.PathRowB && x >= 1 && x <= layout.PathLength);
                Sprite tile = onPath ? path : grass;
                GameObject cell = new GameObject("tile");
                cell.transform.SetParent(ground.transform);
                cell.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                SpriteRenderer renderer = cell.AddComponent<SpriteRenderer>();
                renderer.sprite = tile;
                renderer.color = layout.GroundTint;
                renderer.sortingOrder = 0;

                if (!onPath && flower != null && x > 1 && x < width - 2 && (x * 7 + y * 13) % 19 == 3)
                {
                    GameObject blossom = new GameObject("flower");
                    blossom.transform.SetParent(ground.transform);
                    blossom.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    SpriteRenderer flowerRenderer = blossom.AddComponent<SpriteRenderer>();
                    flowerRenderer.sprite = flower;
                    flowerRenderer.color = layout.GroundTint;
                    flowerRenderer.sortingOrder = 1;
                }
            }
        }

        if (village)
        {
            PlaceProp(root, "Store", store, new Vector2(9.8f, 20.6f), 2f, new Vector2(3.6f, 1.7f), new Vector2(0f, -0.75f));
            PlaceProp(root, "HouseA", house, new Vector2(15.5f, 20.2f), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
            PlaceProp(root, "HouseB", house, new Vector2(5.0f, 8.0f), 2f, new Vector2(2.9f, 1.5f), new Vector2(0f, -0.6f));
            PlaceProp(root, "Well", well, new Vector2(14f, 14.6f), 2f, new Vector2(2f, 1.2f), new Vector2(0f, -0.6f));

            PlaceProp(root, "Tree", tree, new Vector2(3.5f, 17f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            PlaceProp(root, "Tree", tree, new Vector2(18f, 16.5f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            PlaceProp(root, "Tree", tree, new Vector2(3f, 4f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
            PlaceProp(root, "Tree", tree, new Vector2(17.5f, 3.5f), 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));

            if (fence != null)
            {
                float[] southYs = { 2.25f, 3.75f, 5.25f, 6.75f, 8.25f, 9.75f };
                float[] northYs = { 15.75f, 17.25f, 18.75f, 20.25f, 21.75f };
                foreach (float fy in southYs) PlaceProp(root, "Fence", fence, new Vector2(21.5f, fy), 2f, Vector2.zero, Vector2.zero);
                foreach (float fy in northYs) PlaceProp(root, "Fence", fence, new Vector2(21.5f, fy), 2f, Vector2.zero, Vector2.zero);
                AddBox(root, "FenceWallSouth", new Vector2(21.5f, 6f), new Vector2(0.4f, 9.4f));
                AddBox(root, "FenceWallNorth", new Vector2(21.5f, 18.75f), new Vector2(0.4f, 7.6f));
            }
        }
        else
        {
            // Darkling Woods: denser tree scatter with clearances around the
            // path, the boss clearing, the gates and the animal spawn points.
            for (int gx = 2; gx <= width - 2; gx += 2)
            {
                for (int gy = 2; gy <= height - 2; gy += 2)
                {
                    if ((gx * 31 + gy * 17) % 4 != 0) continue;
                    if (gy >= 13 && gy <= 14) continue;
                    Vector2 position = new Vector2(gx + 0.5f, gy + 0.5f);
                    if (TooClose(position, layout)) continue;
                    PlaceProp(root, "Tree", tree, position, 2f, new Vector2(0.7f, 0.6f), new Vector2(0f, -1.1f));
                }
            }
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

        // Villagers belong to their area and travel with it.
        foreach (NpcDef npc in layout.Npcs)
        {
            GameObject character = GameBootstrap.CreateCharacter(npc.Sprite, npc.Position, false);
            character.transform.SetParent(root.transform);
        }

        // Forest border and invisible walls.
        if (tree != null)
        {
            for (int x = 0; x < width; x++)
            {
                PlaceProp(root, "TreeBorder", tree, new Vector2(x + 0.5f, 1.4f), 2f, Vector2.zero, Vector2.zero);
                PlaceProp(root, "TreeBorder", tree, new Vector2(x + 0.5f, height - 1.4f), 2f, Vector2.zero, Vector2.zero);
            }
            for (int y = 3; y <= height - 3; y += 2)
            {
                PlaceProp(root, "TreeBorder", tree, new Vector2(0.5f, y), 2f, Vector2.zero, Vector2.zero);
                PlaceProp(root, "TreeBorder", tree, new Vector2(width - 0.5f, y), 2f, Vector2.zero, Vector2.zero);
            }
        }
        AddBox(root, "WallWest", new Vector2(-0.5f, height / 2f), new Vector2(1f, height + 4f));
        AddBox(root, "WallEast", new Vector2(width + 0.5f, height / 2f), new Vector2(1f, height + 4f));
        AddBox(root, "WallSouth", new Vector2(width / 2f, -0.5f), new Vector2(width + 4f, 1f));
        AddBox(root, "WallNorth", new Vector2(width / 2f, height + 0.5f), new Vector2(width + 4f, 1f));

        return root;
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

    /// <summary>Places a prop sprite at a world position. Collider sizes are
    /// given in world units; zero size means no collider (decoration only).</summary>
    private static void PlaceProp(GameObject parent, string name, Sprite sprite, Vector2 center, float scale,
        Vector2 colliderSize, Vector2 colliderOffset)
    {
        if (sprite == null) return;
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
        }
    }

    private static void AddBox(GameObject parent, string name, Vector2 center, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent.transform);
        wall.transform.position = center;
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
    }
}
