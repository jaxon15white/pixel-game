using UnityEngine;

/// <summary>
/// Builds the playable scene automatically when Play is pressed: camera,
/// hero and companion, the current area (village or woods), the wand shop,
/// the travel gates and the HUD. Loads the saved game if there is one, or
/// asks for the hero's name on a fresh start. No editor scene setup needed.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildScene()
    {
        ApplySaveOrDefaults();

        WorldLayout layout = WorldBuilder.ById(GameState.CurrentArea);
        Camera camera = EnsureCamera(new Vector2(layout.Bounds.width / 2f, layout.Bounds.height / 2f));

        GameObject hero = CreateCharacter("hero", layout.HeroSpawn, true);
        Hero heroVitals = hero.AddComponent<Hero>();
        heroVitals.RespawnPoint = new Vector2(10f, 13f); // the village well
        heroVitals.RespawnArea = "meadow";
        hero.AddComponent<HeroCombat>();
        GameState.HeroTransform = hero.transform;

        GameObject companion = CreateCharacter("companion", layout.HeroSpawn + new Vector2(1.1f, -0.8f), false);
        companion.AddComponent<CompanionFollow>().Target = hero.transform;

        AreaManager.Create(GameState.CurrentArea, hero.transform);

        WandShop.Create();
        GateManager.Create();
        GameHUD.Create();

        CameraFollow follow = camera != null ? camera.GetComponent<CameraFollow>() : null;
        if (camera != null && follow == null) follow = camera.gameObject.AddComponent<CameraFollow>();
        if (follow != null) follow.Target = hero.transform;

        if (GameState.NeedsName)
        {
            Debug.Log("Pixel Game - a fresh adventure. Name your hero to begin.");
        }
        else
        {
            Debug.Log("Welcome back, " + GameState.HeroName
                + " - Arrows/WASD move, Space/J shoot, K spread, L blast, E at doors and gates.");
        }
    }

    /// <summary>Starts a brand-new game (or reloads the save) mid-session.</summary>
    public static void RestartGame()
    {
        SaveSystem.Delete();
        UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        foreach (GameObject rootObject in activeScene.GetRootGameObjects())
        {
            if (rootObject.name == "Main Camera") continue;
            Object.Destroy(rootObject);
        }
        BuildScene();
    }

    /// <summary>Resets run state, then applies the save file if one exists.</summary>
    private static void ApplySaveOrDefaults()
    {
        GameState.Tokens = 0;
        GameState.HeroMaxHealth = 5;
        GameState.HeroHealth = 5;
        GameState.EquippedWand = WandLibrary.Basic;
        GameState.OwnedWandIds.Clear();
        GameState.OwnedWandIds.Add(WandLibrary.Basic.Id);
        GameState.UnlockedFlags.Clear();
        GameState.HeroName = "";
        GameState.CurrentArea = "meadow";
        GameState.ShopOpen = false;
        GameState.NeedsName = false;
        GameState.ConfirmDeleteSave = false;
        GameState.TransientMessage = "";
        GameState.TransientMessageUntil = 0f;

        if (!SaveSystem.HasSave())
        {
            GameState.NeedsName = true;
            return;
        }

        SaveData save = SaveSystem.Load();
        if (save == null)
        {
            GameState.NeedsName = true;
            return;
        }

        GameState.HeroName = save.heroName;
        GameState.Tokens = save.tokens;
        GameState.HeroMaxHealth = Mathf.Clamp(save.maxHealth, 5, 10);
        GameState.HeroHealth = GameState.HeroMaxHealth;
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
        if (save.currentArea == "woods") GameState.CurrentArea = "woods";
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

        SpriteRenderer renderer = character.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = WorldBuilder.OrderFor(position.y);

        BoxCollider2D collider = character.AddComponent<BoxCollider2D>();
        if (sprite != null) collider.size = sprite.bounds.size;
        collider.isTrigger = !isHero;

        if (isHero)
        {
            Rigidbody2D body = character.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        CharacterMover mover = character.AddComponent<CharacterMover>();
        if (isHero) mover.Select();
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
