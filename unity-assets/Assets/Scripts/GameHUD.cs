using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// All IMGUI screens (no UI package needed): the four-slot save picker (Q9),
/// the new-game panel with hero name (Teddy default, Q8) and difficulty
/// (Q22), the intro story (Q20), hearts, energy, tokens, boss bar, hints,
/// the bench reminder, and the delete-save panel (F9).
/// </summary>
public class GameHUD : MonoBehaviour
{
    private Texture2D heartTexture;
    private Texture2D coinTexture;
    private GUIStyle centeredStyle;
    private GUIStyle bigStyle;
    private GUIStyle wrapStyle;
    private string nameInput = "";
    private readonly List<SaveData> slotCache = new List<SaveData>();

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
        if (pressedF9 && !GameState.ConfirmDeleteSave && GameState.CurrentSlot >= 0 && SaveSystem.HasSave(GameState.CurrentSlot))
        {
            GameState.ConfirmDeleteSave = true;
        }
    }

    private void OnGUI()
    {
        if (GameState.ShowSlotPicker)
        {
            DrawSlotPicker();
            return;
        }
        if (GameState.NeedsName || GameState.NeedsDifficulty)
        {
            DrawNewGamePanel();
            return;
        }
        if (GameState.IntroPending)
        {
            DrawIntro();
            return;
        }

        if (GameState.ConfirmDeleteSave) DrawDeletePanel();
        if (GameState.QuestOpen) DrawQuestPanel();

        DrawHearts();
        DrawEnergy();
        DrawTokens();
        DrawBossBar();
        DrawMessage();
        DrawHint();
    }

    private void DrawSlotPicker()
    {
        if (GameState.SlotListDirty)
        {
            slotCache.Clear();
            for (int i = 0; i < SaveSystem.SlotCount; i++)
            {
                slotCache.Add(SaveSystem.HasSave(i) ? SaveSystem.Load(i) : null);
            }
            GameState.SlotListDirty = false;
        }

        Rect rect = new Rect((Screen.width - 460f) / 2f, (Screen.height - 360f) / 2f, 460f, 360f);
        GUI.Box(rect, "Pixel Game - choose a save slot");

        float y = rect.y + 40f;
        for (int i = 0; i < SaveSystem.SlotCount; i++)
        {
            SaveData save = slotCache[i];
            string label = save == null
                ? "Slot " + (i + 1) + ":  empty - new adventure"
                : "Slot " + (i + 1) + ":  " + save.heroName + "  -  " + GameState.DifficultyName(save.difficulty)
                    + "  -  " + save.tokens + " tokens";
            if (GUI.Button(new Rect(rect.x + 24f, y, 340f, 40f), label))
            {
                GameBootstrap.PickSlot(i);
                return;
            }
            if (save != null && GUI.Button(new Rect(rect.x + 380f, y + 8f, 60f, 26f), "Erase"))
            {
                SaveSystem.Delete(i);
                GameState.SlotListDirty = true;
            }
            y += 52f;
        }

        GUI.Label(new Rect(rect.x + 24f, rect.yMax - 42f, 412f, 30f),
            "New adventures start in the trial grounds. The game saves at benches, shops and bosses.");
    }

    private void DrawNewGamePanel()
    {
        Rect rect = new Rect((Screen.width - 420f) / 2f, (Screen.height - 260f) / 2f, 420f, 260f);
        GUI.Box(rect, "A new adventure!");
        GUI.Label(new Rect(rect.x + 20f, rect.y + 34f, 380f, 22f), "Name your hero (leave blank for Teddy):");
        nameInput = GUI.TextField(new Rect(rect.x + 20f, rect.y + 60f, 380f, 26f), nameInput, 16);

        GUI.Label(new Rect(rect.x + 20f, rect.y + 96f, 380f, 22f), "Difficulty:");
        string[] difficulties = { "Easy", "Medium", "Hard" };
        for (int i = 0; i < 3; i++)
        {
            string label = GameState.Difficulty == i ? "[ " + difficulties[i] + " ]" : difficulties[i];
            if (GUI.Button(new Rect(rect.x + 20f + i * 130f, rect.y + 120f, 120f, 28f), label))
            {
                GameState.Difficulty = i;
            }
        }

        if (GUI.Button(new Rect(rect.x + 130f, rect.y + 168f, 160f, 30f), "To the trial"))
        {
            GameState.HeroName = nameInput.Trim().Length == 0 ? "Teddy" : nameInput.Trim();
            GameState.NeedsName = false;
            GameState.NeedsDifficulty = false;
            GameState.IntroPending = true;
        }
    }

    private void DrawIntro()
    {
        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture, ScaleMode.StretchToFill);
        GUI.color = Color.white;

        Rect rect = new Rect((Screen.width - 560f) / 2f, (Screen.height - 300f) / 2f, 560f, 300f);
        GUI.Box(rect, "The wilds have gone mad");
        if (bigStyle == null) bigStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };

        GUI.Label(new Rect(rect.x + 24f, rect.y + 40f, 512f, 44f),
            "The old magic that kept the forest calm has failed. Monsters prowl every road.",
            bigStyle);
        GUI.Label(new Rect(rect.x + 24f, rect.y + 92f, 512f, 44f),
            "One wanderer arrives at the great gate - " + GameState.HeroName + ", wand in hand.",
            bigStyle);
        GUI.Label(new Rect(rect.x + 24f, rect.y + 144f, 512f, 44f),
            "The elder sets a trial: defeat the beasts beyond the gate, and the village will call you its champion.",
            bigStyle);

        if (GUI.Button(new Rect(rect.x + 190f, rect.y + 230f, 180f, 32f), "To the trial grounds"))
        {
            GameState.IntroPending = false;
            GameBootstrap.EnterWorld("trial");
        }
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

    private void DrawEnergy()
    {
        for (int i = 0; i < GameState.MaxEnergy; i++)
        {
            GUI.color = i < GameState.Energy
                ? new Color(0.45f, 0.75f, 1f)
                : new Color(0.3f, 0.4f, 0.55f, 0.7f);
            GUI.DrawTexture(new Rect(14 + i * 18, 60, 14, 14), Texture2D.whiteTexture, ScaleMode.StretchToFill, false);
        }
        GUI.color = Color.white;
        GUI.Label(new Rect(14 + GameState.MaxEnergy * 18 + 6, 59, 80f, 18f), "Energy");
    }

    private void DrawTokens()
    {
        float rightX = Screen.width - 210f;
        if (coinTexture != null)
        {
            GUI.DrawTexture(new Rect(rightX, 12, 22, 22), coinTexture, ScaleMode.ScaleToFit, true);
        }
        GUI.Label(new Rect(rightX + 26f, 12f, 180f, 24f), "Tokens: " + GameState.Tokens);
        GUI.Label(new Rect(14f, 36f, 240f, 20f), "Hero: " + GameState.HeroName
            + (GameState.WandDebuffed ? "  (wand weakened!)" : ""));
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

    private void DrawQuestPanel()
    {
        Rect rect = new Rect((Screen.width - 460f) / 2f, (Screen.height - 240f) / 2f, 460f, 240f);
        GUI.Box(rect, "The Elder Guide");

        Quests.Def bounty = Quests.Current();
        float y = rect.y + 40f;
        if (GameState.QuestState == Quests.StateNone)
        {
            GUI.Label(new Rect(rect.x + 20f, y, 420f, 40f), "\"" + bounty.Text + "\"", Wrap());
            GUI.Label(new Rect(rect.x + 20f, y + 52f, 420f, 22f), "Reward: " + bounty.Reward + " tokens.");
            if (GUI.Button(new Rect(rect.x + 150f, y + 92f, 160f, 30f), "Accept bounty"))
            {
                Quests.Accept();
            }
        }
        else if (GameState.QuestState == Quests.StateAccepted)
        {
            GUI.Label(new Rect(rect.x + 20f, y, 420f, 40f),
                "The bounty stands: " + GameState.QuestRemaining + " more "
                + Quests.TargetName(bounty) + " to defeat.", Wrap());
            GUI.Label(new Rect(rect.x + 20f, y + 52f, 420f, 22f), "Come back when it is done.");
        }
        else
        {
            GUI.Label(new Rect(rect.x + 20f, y, 420f, 40f),
                "You fulfilled the bounty! Take your earned tokens.", Wrap());
            if (GUI.Button(new Rect(rect.x + 140f, y + 92f, 180f, 30f), "Claim " + bounty.Reward + " tokens"))
            {
                Quests.Claim();
            }
        }

        GUI.Label(new Rect(rect.x + 20f, rect.yMax - 34f, 420f, 22f),
            "Tokens: " + GameState.Tokens + "   Press E or Esc to close.");
    }

    private GUIStyle Wrap()
    {
        if (wrapStyle == null) wrapStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
        return wrapStyle;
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
            foreach (Vector2 bench in area.Layout.Benches)
            {
                if (Vector2.Distance(position, bench) <= 1.5f) return "Press E to rest - full hearts and a saved game.";
            }
            foreach (GateDef gate in area.Layout.Gates)
            {
                if (Vector2.Distance(position, gate.Position) > 2.1f) continue;
                if (!string.IsNullOrEmpty(gate.RequiresFlag) && !GameState.HasFlag(gate.RequiresFlag)) return gate.LockedHint;
                if (!string.IsNullOrEmpty(gate.RequiresFlagB) && !GameState.HasFlag(gate.RequiresFlagB)) return gate.LockedHint;
                if (string.IsNullOrEmpty(gate.TargetArea)) return "The road east opens in a future update. Explore!";
                return gate.TargetArea == "woods" ? "Press E to travel to Darkling Woods"
                    : gate.TargetArea == "thicket" ? "Press E to travel to Gustfall Thicket"
                    : gate.TargetArea == "trial" ? "Press E to return to the trial grounds"
                    : "Press E to return to the village meadows";
            }
            if (area.Layout.HasStore && Vector2.Distance(position, area.Layout.StoreDoor) <= 2.2f)
            {
                return "Press E to open the Wand Shop - grand opening, everything free!";
            }
            foreach (NpcDef npc in area.Layout.Npcs)
            {
                if (npc.Sprite == "guide" && Vector2.Distance(position, npc.Position) <= 1.8f)
                {
                    return "Press E to speak with the Guide.";
                }
            }
        }

        bool inWilderness = area != null && area.Layout != null && (area.Layout.Id != "meadow" || position.x >= 21f);
        if (inWilderness) return "Click to shoot at the cursor   K: wind burst   L: ground slam   -   watch your energy!";
        return "Arrows/WASD to walk, Space to jump. Follow the path east to hunt for tokens.";
    }

    private void DrawDeletePanel()
    {
        Rect rect = new Rect((Screen.width - 420f) / 2f, (Screen.height - 160f) / 2f, 420f, 160f);
        GUI.Box(rect, "Delete save?");
        GUI.Label(new Rect(rect.x + 20f, rect.y + 34f, 380f, 40f),
            "Delete this save slot and start over? Tokens, wands and progress are lost.");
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
