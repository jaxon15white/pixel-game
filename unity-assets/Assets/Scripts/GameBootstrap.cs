using UnityEngine;

/// <summary>
/// Builds the playable scene automatically when Play is pressed: camera, HUD,
/// then - once a save slot is chosen - the hero, the current area (trial,
/// village or woods), the wand shop, gates, benches and HUD. Fresh slots ask
/// for a name and difficulty, show the intro, then start in the trial
/// grounds (Q20). Loaded slots resume straight away.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildScene()
    {
        DestroySceneExceptCamera();
        Camera camera = EnsureCamera(new Vector2(20f, 12f));
        GameHUD.Create();

        if (GameState.CurrentSlot < 0)
        {
            GameState.ShowSlotPicker = true; // no world yet - the picker runs the show
            return;
        }
        if (GameState.NeedsName || GameState.NeedsDifficulty || GameState.IntroPending)
        {
            return; // new-game panels; the world arrives after the intro
        }
        BuildWorld();
    }

    /// <summary>The player chose a save slot from the picker.</summary>
    public static void PickSlot(int slot)
    {
        GameState.CurrentSlot = slot;
        GameState.ShowSlotPicker = false;
        GameState.SlotListDirty = true;

        if (SaveSystem.HasSave(slot))
        {
            ApplySave(SaveSystem.Load(slot));
            EnterWorld(GameState.CurrentArea);
        }
        else
        {
            ApplyDefaults();
            GameState.NeedsName = true;
            GameState.NeedsDifficulty = true;
        }
    }

    /// <summary>Enters (or re-enters) an area, building the whole world for it.</summary>
    public static void EnterWorld(string areaId)
    {
        GameState.CurrentArea = areaId;
        DestroySceneExceptCamera();
        if (!SaveSystem.HasSave(GameState.CurrentSlot))
        {
            SaveSystem.Save(GameState.CurrentSlot); // keep name and difficulty from the very start
        }
        BuildWorld();
    }

    /// <summary>Deletes the current slot's save and returns to the picker.</summary>
    public static void RestartGame()
    {
        SaveSystem.Delete(GameState.CurrentSlot);
        GameState.CurrentSlot = -1;
        GameState.ShowSlotPicker = false;
        GameState.NeedsName = false;
        GameState.NeedsDifficulty = false;
        GameState.IntroPending = false;
        GameState.ConfirmDeleteSave = false;
        BuildScene();
    }

    private static void BuildWorld()
    {
        WorldLayout layout = WorldBuilder.ById(GameState.CurrentArea);
        Camera camera = EnsureCamera(new Vector2(layout.Bounds.width / 2f, layout.Bounds.height / 2f));

        GameObject hero = CreateCharacter("hero", layout.HeroSpawn, true);
        Hero heroVitals = hero.AddComponent<Hero>();
        heroVitals.RespawnPoint = new Vector2(10f, 13f); // the village well
        heroVitals.RespawnArea = "meadow";
        hero.AddComponent<HeroCombat>();
        hero.AddComponent<HeroAnimator>();
        GameState.HeroTransform = hero.transform;
        GameState.HeroHealth = GameState.HeroMaxHealth;
        GameState.Energy = GameState.MaxEnergy;

        // The relic gem rides on the hero's wand (Q12: relics change the look).
        // It hangs off the Visual child so it squashes with the animation.
        GameObject heroVisual = hero.transform.Find("Visual").gameObject;
        GameObject gem = new GameObject("WandGem");
        gem.transform.SetParent(heroVisual.transform);
        gem.transform.localPosition = new Vector3(0.8f, -0.12f, 0f);
        gem.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
        SpriteRenderer gemRenderer = gem.AddComponent<SpriteRenderer>();
        gemRenderer.sprite = Resources.Load<Sprite>("Sprites/spark");
        gemRenderer.sortingOrder = 70;
        gemRenderer.enabled = false;
        gem.AddComponent<WandGem>();

        // Managers first, so the area build can hand the shop its door.
        WandShop.Create();
        GateManager.Create();
        BenchManager.Create();
        GuideManager.Create();
        AreaManager.Create(GameState.CurrentArea, hero.transform);
        GameHUD.Create();

        CameraFollow follow = camera != null ? camera.GetComponent<CameraFollow>() : null;
        if (camera != null && follow == null) follow = camera.gameObject.AddComponent<CameraFollow>();
        if (follow != null) follow.Target = hero.transform;

        Debug.Log("Pixel Game - " + GameState.HeroName + " (" + GameState.DifficultyName(GameState.Difficulty)
            + ") enters " + layout.DisplayName
            + ". Arrows/WASD move, Space/J shoot, K spread, L slam, E interacts.");
    }

    /// <summary>Resets run state to a fresh game.</summary>
    private static void ApplyDefaults()
    {
        GameState.Difficulty = 1;
        GameState.Tokens = 0;
        GameState.HeroMaxHealth = 5;
        GameState.HeroHealth = 5;
        GameState.HeartFragments = 0;
        GameState.MaxEnergy = 3;
        GameState.Energy = 3;
        GameState.EquippedWand = WandLibrary.Basic;
        GameState.OwnedWandIds.Clear();
        GameState.OwnedWandIds.Add(WandLibrary.Basic.Id);
        GameState.UnlockedFlags.Clear();
        GameState.HeroName = "";
        GameState.CurrentArea = "meadow";
        GameState.WandDebuffed = false;
        GameState.DeathArea = "";
        GameState.DeathPosX = 0f;
        GameState.DeathPosY = 0f;
        GameState.WandRelicLevel = 0;
        GameState.QuestIndex = 0;
        GameState.QuestState = Quests.StateNone;
        GameState.QuestRemaining = 0;
        GameState.ShopOpen = false;
        GameState.QuestOpen = false;
        GameState.TransientMessage = "";
        GameState.TransientMessageUntil = 0f;
    }

    private static void ApplySave(SaveData save)
    {
        ApplyDefaults();
        GameState.HeroName = save.heroName;
        GameState.Difficulty = Mathf.Clamp(save.difficulty, 0, 2);
        GameState.Tokens = save.tokens;
        GameState.HeroMaxHealth = Mathf.Clamp(save.maxHealth, 5, 10);
        GameState.HeroHealth = GameState.HeroMaxHealth;
        GameState.MaxEnergy = Mathf.Clamp(save.maxEnergy, 3, 8);
        GameState.Energy = GameState.MaxEnergy;
        GameState.HeartFragments = save.heartFragments;
        if (string.IsNullOrEmpty(GameState.HeroName)) GameState.NeedsName = true;

        foreach (string wandId in save.ownedWandIds)
        {
            WandDef wand = WandLibrary.ById(wandId);
            if (wand != null) GameState.OwnWand(wand.Id);
        }
        WandDef equipped = WandLibrary.ById(save.equippedWandId);
        if (equipped != null && GameState.OwnsWand(equipped.Id)) GameState.EquippedWand = equipped;

        foreach (string flag in save.unlockedFlags)
        {
            GameState.SetFlag(flag);
        }
        if (save.currentArea == "woods" || save.currentArea == "trial" || save.currentArea == "thicket")
        {
            GameState.CurrentArea = save.currentArea;
        }
        GameState.WandDebuffed = save.wandDebuffed;
        GameState.DeathArea = save.deathArea;
        GameState.DeathPosX = save.deathX;
        GameState.DeathPosY = save.deathY;
        GameState.WandRelicLevel = Mathf.Clamp(save.wandRelicLevel, 0, 3);
        GameState.QuestIndex = Mathf.Clamp(save.questIndex, 0, Quests.All.Length - 1);
        GameState.QuestState = save.questState;
        GameState.QuestRemaining = save.questRemaining;
        GameState.QuestOpen = false;
    }

    private static void DestroySceneExceptCamera()
    {
        UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        foreach (GameObject rootObject in activeScene.GetRootGameObjects())
        {
            if (rootObject.name == "Main Camera") continue;
            Object.Destroy(rootObject);
        }
    }

    /// <summary>Creates one of the five exported characters at a spot. The hero
    /// gets a physics body so the world blocks him; friends are walk-through.</summary>
    public static GameObject CreateCharacter(string characterName, Vector2 position, bool isHero)
    {
        Sprite sprite = Resources.Load<Sprite>("Sprites/" + characterName);
        if (sprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/" + characterName + ".png - run export-sprites.ps1");
        }

        GameObject character = new GameObject(characterName);
        character.transform.position = position;

        // The sprite lives on a Visual child: animations squash and stretch the
        // child, while the physics collider on the root stays rock-steady, so
        // grounding can never flicker with the animation.
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(character.transform);
        visual.transform.localPosition = Vector3.zero;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = WorldBuilder.OrderFor(position.y);

        BoxCollider2D collider = character.AddComponent<BoxCollider2D>();
        if (sprite != null) collider.size = sprite.bounds.size;
        collider.isTrigger = !isHero;

        if (isHero)
        {
            Rigidbody2D body = character.AddComponent<Rigidbody2D>();
            body.gravityScale = 1f; // side view: the hero falls and jumps
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        CharacterMover mover = character.AddComponent<CharacterMover>();
        if (isHero) mover.Select();

        // CharacterMover's RequireComponent auto-adds an empty SpriteRenderer
        // on the root - a stale layer that would render under the animated
        // Visual child. Delete it; the Visual child is the only sprite layer.
        SpriteRenderer stale = character.GetComponent<SpriteRenderer>();
        if (stale != null) Object.Destroy(stale);

        return character;
    }

    /// <summary>Configures (or creates) the camera. Always sets ortho size and
    /// background so the view is right no matter which scene Play starts from.</summary>
    private static Camera EnsureCamera(Vector2 center)
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }

        camera.orthographic = true;
        camera.orthographicSize = 5.625f; // 180 sprite pixels tall: whole-number zoom at 1080p
        camera.backgroundColor = new Color32(18, 20, 32, 255);
        camera.transform.position = new Vector3(center.x, center.y, -10f);
        return camera;
    }
}
