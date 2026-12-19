using UnityEngine;

/// <summary>
/// Builds the playable scene automatically when Play is pressed: camera,
/// the medieval village, the wilderness with bad animals, the hero and
/// friends, the wand shop and the HUD. No editor scene setup is required.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildScene()
    {
        Camera camera = EnsureCamera();
        WorldLayout world = WorldBuilder.Build();

        GameState.Tokens = 0;
        GameState.HeroHealth = GameState.HeroMaxHealth;
        GameState.EquippedWand = WandLibrary.Basic;
        GameState.ShopOpen = false;

        GameObject hero = CreateCharacter("hero", world.HeroSpawn, true);
        hero.AddComponent<Hero>().RespawnPoint = world.HeroSpawn;
        hero.AddComponent<HeroCombat>();
        GameState.HeroTransform = hero.transform;

        GameObject companion = CreateCharacter("companion", world.HeroSpawn + new Vector2(1.1f, -0.8f), false);
        companion.AddComponent<CompanionFollow>().Target = hero.transform;

        CreateCharacter("guide", new Vector2(15.5f, 12.8f), false);
        CreateCharacter("rival", new Vector2(7.2f, 16.8f), false);

        WandShop.Create(world.StoreDoor);

        EnemySpawner spawner = EnemySpawner.Create();
        spawner.AddPoint(Enemy.Kind.Slime, new Vector2(23.5f, 13.2f));
        spawner.AddPoint(Enemy.Kind.Slime, new Vector2(25.5f, 15.5f));
        spawner.AddPoint(Enemy.Kind.Slime, new Vector2(24.5f, 10.5f));
        spawner.AddPoint(Enemy.Kind.Wolf, new Vector2(27.5f, 17.5f));
        spawner.AddPoint(Enemy.Kind.Wolf, new Vector2(29.5f, 8.5f));
        spawner.AddPoint(Enemy.Kind.Wolf, new Vector2(33f, 13.5f));
        spawner.AddPoint(Enemy.Kind.Bear, new Vector2(35.5f, 9f));
        spawner.AddPoint(Enemy.Kind.Bear, new Vector2(36.5f, 19.5f));
        spawner.AddPoint(Enemy.Kind.Bear, new Vector2(31.5f, 21f));

        GameHUD.Create(world);

        if (camera != null)
        {
            CameraFollow follow = camera.gameObject.AddComponent<CameraFollow>();
            follow.Target = hero.transform;
        }

        Debug.Log("Pixel Game village ready - move with Arrows/WASD, attack with Space/J, press E at the shop door.");
    }

    /// <summary>Creates one of the five exported characters at a spot. The hero
    /// gets a physics body so the world blocks him; friends are walk-through.</summary>
    private static GameObject CreateCharacter(string characterName, Vector2 position, bool isHero)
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
    private static Camera EnsureCamera()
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
        camera.transform.position = new Vector3(WorldBuilder.WidthTiles / 2f, WorldBuilder.HeightTiles / 2f, -10f);
        return camera;
    }
}
