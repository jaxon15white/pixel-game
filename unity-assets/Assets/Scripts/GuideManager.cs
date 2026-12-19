using UnityEngine;

/// <summary>
/// The village Guide (Q19): press E near him to open the bounty panel.
/// </summary>
public class GuideManager : MonoBehaviour
{
    private const float GuideRange = 1.6f;

    private static GuideManager instance;

    public static void Create()
    {
        instance = new GameObject("GuideManager").AddComponent<GuideManager>();
    }

    private void Update()
    {
        if (GameState.ShowSlotPicker || GameState.NeedsName || GameState.NeedsDifficulty || GameState.IntroPending)
        {
            return; // menus other than the quest panel own the screen
        }

        bool nearGuide = NearGuide();
        if (GameInput.InteractPressed())
        {
            if (GameState.QuestOpen) GameState.QuestOpen = false;
            else if (nearGuide && !GameState.GameplayPaused) GameState.QuestOpen = true;
        }
        else if (GameState.QuestOpen && EscapePressed())
        {
            GameState.QuestOpen = false;
        }
    }

    private static bool NearGuide()
    {
        Transform hero = GameState.HeroTransform;
        WorldLayout layout = WorldBuilder.ActiveLayout();
        if (hero == null || layout == null) return false;

        foreach (NpcDef npc in layout.Npcs)
        {
            if (npc.Sprite == "guide" && Vector2.Distance(hero.position, npc.Position) <= GuideRange)
            {
                return true;
            }
        }
        return false;
    }

    private static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
