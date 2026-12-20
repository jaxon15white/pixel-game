using UnityEngine;

/// <summary>
/// Owns the current area: builds its world, tears it down on travel, spawns
/// its boss, and moves the hero to the right spot. Everything area-specific
/// (ground, props, villagers, animals) lives under one root object that dies
/// with the area; the hero, companion, camera and UI persist across switches.
/// </summary>
public class AreaManager : MonoBehaviour
{
    public WorldLayout Layout { get; private set; }
    public GameObject CurrentAreaRoot { get; private set; }

    /// <summary>The area's boss while it lives; the HUD reads this for the bar.</summary>
    public static Enemy CurrentBoss;

    public static AreaManager Instance { get; private set; }
    private Transform heroTransform;

    public static WorldLayout Create(string areaId, Transform hero)
    {
        AreaManager manager = new GameObject("AreaManager").AddComponent<AreaManager>();
        Instance = manager;
        manager.heroTransform = hero;
        manager.Build(WorldBuilder.ById(areaId));
        return manager.Layout;
    }

    public void Build(WorldLayout layout, Vector2? heroArrival = null)
    {
        // Keep selection on the hero: villagers of the old area are about to die.
        if (CharacterMover.Selected != null && heroTransform != null
            && CharacterMover.Selected.transform != heroTransform)
        {
            heroTransform.GetComponent<CharacterMover>().Select();
        }

        if (CurrentAreaRoot != null) Destroy(CurrentAreaRoot);
        CurrentBoss = null;

        Layout = layout;
        CurrentAreaRoot = WorldBuilder.PopulateArea(layout);

        if (layout.Id == "trial")
        {
            // The trial beasts return only while the trial is still unfinished.
            if (!GameState.HasFlag("trial_done")) TrialWatcher.Create(CurrentAreaRoot);
        }
        else
        {
            EnemySpawner.Create(CurrentAreaRoot, layout);
        }

        // The wand goblin waits where the hero died until it is defeated (Q21).
        if (GameState.WandDebuffed && layout.Id == GameState.DeathArea)
        {
            Vector2 deathSpot = new Vector2(GameState.DeathPosX, GameState.DeathPosY);
            deathSpot.x = Mathf.Clamp(deathSpot.x, 1f, layout.Bounds.width - 1f);
            deathSpot.y = Mathf.Clamp(deathSpot.y, 1f, layout.Bounds.height - 1f);
            Enemy.Spawn(Enemy.Kind.WandGoblin, deathSpot, CurrentAreaRoot.transform);
        }

        if (layout.Boss.HasValue && !GameState.HasFlag(layout.BossFlag))
        {
            SpawnDef boss = layout.Boss.Value;
            CurrentBoss = Enemy.SpawnBoss(boss.Kind, boss.Position, layout.BossFlag, CurrentAreaRoot.transform);
        }

        if (WandShop.Instance != null)
        {
            if (layout.HasStore) WandShop.Instance.SetDoor(layout.StoreDoor);
            else WandShop.Instance.ClearDoor();
        }

        PlaceHero(heroArrival ?? layout.HeroSpawn);
    }

    /// <summary>Travels to another area. Entering the village saves the game.</summary>
    public static void SwitchTo(string areaId, Vector2 arrival)
    {
        if (Instance == null) return;
        GameState.CurrentArea = areaId;
        Instance.Build(WorldBuilder.ById(areaId), arrival);
        if (areaId == "meadow") SaveSystem.Save(GameState.CurrentSlot);
    }

    private void PlaceHero(Vector2 position)
    {
        if (heroTransform == null) return;
        heroTransform.position = new Vector3(position.x, position.y, 0f);
        Rigidbody2D body = heroTransform.GetComponent<Rigidbody2D>();
        if (body != null) body.position = position;
    }
}
