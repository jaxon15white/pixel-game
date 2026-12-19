using UnityEngine;

/// <summary>
/// On-screen status drawn with IMGUI (no UI package needed): hearts, the
/// token balance, the hero's name, a boss health bar, hint text, the
/// name-your-hero panel on a fresh game, and the delete-save panel (F9).
/// </summary>
public class GameHUD : MonoBehaviour
{
    private Texture2D heartTexture;
    private Texture2D coinTexture;
    private GUIStyle centeredStyle;
    private string nameInput = "";

    public static GameHUD Create()
    {
        return new GameObject("GameHUD").AddComponent<GameHUD>();
    }

    private void Start()
    {
        heartTexture = SpriteTexture("Sprites/heart");
        coinTexture = SpriteTexture("Sprites/coin");
    }

    private void Update()
    {
        bool pressedF9;
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        pressedF9 = keyboard != null && keyboard.f9Key.wasPressedThisFrame;
#else
        pressedF9 = Input.GetKeyDown(KeyCode.F9);
#endif
        if (pressedF9 && !GameState.ConfirmDeleteSave && SaveSystem.HasSave())
        {
            GameState.ConfirmDeleteSave = true;
        }
    }

    private void OnGUI()
    {
        if (GameState.NeedsName)
        {
            DrawNamePanel();
            return;
        }

        if (GameState.ConfirmDeleteSave) DrawDeletePanel();

        DrawHearts();
        DrawTokens();
        DrawBossBar();
        DrawMessage();
        DrawHint();
    }

    private void DrawHearts()
    {
        if (heartTexture == null) return;
        for (int i = 0; i < GameState.HeroMaxHealth; i++)
        {
            GUI.color = i < GameState.HeroHealth
                ? new Color(1f, 0.35f, 0.35f)
                : new Color(0.4f, 0.35f, 0.4f, 0.75f);
            GUI.DrawTexture(new Rect(14 + i * 26, 12, 22, 22), heartTexture, ScaleMode.ScaleToFit, true);
        }
        GUI.color = Color.white;
    }

    private void DrawTokens()
    {
        float rightX = Screen.width - 210f;
        if (coinTexture != null)
        {
            GUI.DrawTexture(new Rect(rightX, 12, 22, 22), coinTexture, ScaleMode.ScaleToFit, true);
        }
        GUI.Label(new Rect(rightX + 26f, 12f, 180f, 24f), "Tokens: " + GameState.Tokens);
        GUI.Label(new Rect(14f, 36f, 240f, 20f), "Hero: " + GameState.HeroName);
    }

    private void DrawBossBar()
    {
        Enemy boss = AreaManager.CurrentBoss;
        if (boss == null) return;

        float width = 320f;
        Rect background = new Rect((Screen.width - width) / 2f, 14f, width, 24f);
        GUI.Box(background, "");
        GUI.color = new Color(0.85f, 0.2f, 0.2f);
        Rect fill = new Rect(background.x + 2f, background.y + 2f,
            (width - 4f) * boss.HealthPercent, background.height - 4f);
        GUI.Box(fill, "");
        GUI.color = Color.white;
        GUI.Label(background, boss.BossName, Centered());
    }

    private void DrawMessage()
    {
        if (Time.time >= GameState.TransientMessageUntil) return;
        GUI.Label(new Rect(Screen.width / 2f - 330f, Screen.height - 66f, 660f, 24f),
            GameState.TransientMessage, Centered());
    }

    private void DrawHint()
    {
        string hint = ComputeHint();
        if (hint.Length == 0) return;
        GUI.Label(new Rect(Screen.width / 2f - 330f, Screen.height - 36f, 660f, 24f), hint, Centered());
    }

    private string ComputeHint()
    {
        if (GameState.GameplayPaused) return "";
        Transform hero = GameState.HeroTransform;
        if (hero == null) return "";
        if (CharacterMover.Selected == null) return "Click the hero to take control.";

        Vector2 position = hero.position;

        AreaManager area = AreaManager.Instance;
        if (area != null && area.Layout != null)
        {
            foreach (GateDef gate in area.Layout.Gates)
            {
                if (Vector2.Distance(position, gate.Position) > 1.7f) continue;
                if (gate.RequiresFlag.Length > 0 && !GameState.HasFlag(gate.RequiresFlag)) return gate.LockedHint;
                if (gate.TargetArea.Length == 0) return "The road east opens in a future update. Explore!";
                return gate.TargetArea == "woods" ? "Press E to travel to Darkling Woods" : "Press E to return to the village meadows";
            }
            if (area.Layout.HasStore && Vector2.Distance(position, area.Layout.StoreDoor) <= 2.2f)
            {
                return "Press E to open the Wand Shop - grand opening, everything free!";
            }
        }

        bool inWilderness = area != null && area.Layout != null && (area.Layout.Id == "woods" || position.x >= 21f);
        if (inWilderness) return "Space/J: shot   K: spread   L: big blast   -   the animals here bite!";
        return "Arrows or WASD to walk. Follow the path east to hunt for tokens.";
    }

    private void DrawNamePanel()
    {
        Rect rect = new Rect((Screen.width - 400f) / 2f, (Screen.height - 180f) / 2f, 400f, 180f);
        GUI.Box(rect, "A new adventure!");
        GUI.Label(new Rect(rect.x + 20f, rect.y + 34f, 360f, 22f), "What is your hero's name?");
        nameInput = GUI.TextField(new Rect(rect.x + 20f, rect.y + 62f, 360f, 26f), nameInput, 16);

        GUI.enabled = nameInput.Trim().Length > 0;
        if (GUI.Button(new Rect(rect.x + 130f, rect.y + 104f, 140f, 28f), "Begin the quest"))
        {
            GameState.HeroName = nameInput.Trim();
            GameState.NeedsName = false;
            SaveSystem.Save();
            GameState.ShowMessage("Welcome, " + GameState.HeroName + "!");
        }
        GUI.enabled = true;
        GUI.Label(new Rect(rect.x + 20f, rect.y + 144f, 360f, 20f),
            "The game saves automatically when you return to the village and when a boss falls.");
    }

    private void DrawDeletePanel()
    {
        Rect rect = new Rect((Screen.width - 420f) / 2f, (Screen.height - 160f) / 2f, 420f, 160f);
        GUI.Box(rect, "Delete save?");
        GUI.Label(new Rect(rect.x + 20f, rect.y + 34f, 380f, 40f),
            "Delete the saved game and start a brand-new adventure? Tokens, wands and progress are lost.");
        if (GUI.Button(new Rect(rect.x + 70f, rect.y + 96f, 130f, 28f), "Delete it"))
        {
            GameState.ConfirmDeleteSave = false;
            GameBootstrap.RestartGame();
        }
        if (GUI.Button(new Rect(rect.x + 220f, rect.y + 96f, 130f, 28f), "Keep playing"))
        {
            GameState.ConfirmDeleteSave = false;
        }
    }

    private GUIStyle Centered()
    {
        if (centeredStyle == null)
        {
            centeredStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        }
        return centeredStyle;
    }

    private static Texture2D SpriteTexture(string path)
    {
        Sprite sprite = Resources.Load<Sprite>(path);
        return sprite != null ? sprite.texture : null;
    }
}
