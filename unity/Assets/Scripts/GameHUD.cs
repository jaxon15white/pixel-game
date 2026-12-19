using UnityEngine;

/// <summary>
/// On-screen status drawn with IMGUI (no UI package needed): hearts for
/// hero health, the token balance, and a hint line that follows the action.
/// </summary>
public class GameHUD : MonoBehaviour
{
    private Vector2 storeDoor;
    private float wildernessStartX;
    private Texture2D heartTexture;
    private Texture2D coinTexture;
    private GUIStyle centeredStyle;

    public static GameHUD Create(WorldLayout world)
    {
        GameHUD hud = new GameObject("GameHUD").AddComponent<GameHUD>();
        hud.storeDoor = world.StoreDoor;
        hud.wildernessStartX = world.WildernessStartX;
        return hud;
    }

    private void Start()
    {
        heartTexture = SpriteTexture("Sprites/heart");
        coinTexture = SpriteTexture("Sprites/coin");
    }

    private static Texture2D SpriteTexture(string path)
    {
        Sprite sprite = Resources.Load<Sprite>(path);
        return sprite != null ? sprite.texture : null;
    }

    private void OnGUI()
    {
        // Hearts.
        if (heartTexture != null)
        {
            for (int i = 0; i < GameState.HeroMaxHealth; i++)
            {
                GUI.color = i < GameState.HeroHealth
                    ? new Color(1f, 0.35f, 0.35f)
                    : new Color(0.4f, 0.35f, 0.4f, 0.75f);
                GUI.DrawTexture(new Rect(14 + i * 26, 12, 22, 22), heartTexture, ScaleMode.ScaleToFit, true);
            }
        }
        GUI.color = Color.white;

        // Token balance.
        float rightX = Screen.width - 210f;
        if (coinTexture != null)
        {
            GUI.DrawTexture(new Rect(rightX, 12, 22, 22), coinTexture, ScaleMode.ScaleToFit, true);
        }
        GUI.Label(new Rect(rightX + 26f, 12f, 180f, 24f), "Tokens: " + GameState.Tokens);

        // Context hint.
        string hint = ComputeHint();
        if (hint.Length == 0) return;
        if (centeredStyle == null)
        {
            centeredStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        }
        GUI.Label(new Rect(Screen.width / 2f - 330f, Screen.height - 36f, 660f, 24f), hint, centeredStyle);
    }

    private string ComputeHint()
    {
        if (GameState.ShopOpen) return "";
        Transform hero = GameState.HeroTransform;
        if (hero == null) return "";
        if (CharacterMover.Selected == null) return "Click the hero to take control.";

        Vector2 position = hero.position;
        if (Vector2.Distance(position, storeDoor) <= WandShopDoorRange) return "Press E to open the Wand Shop - grand opening, everything free!";
        if (position.x >= wildernessStartX) return "Space or J fires your wand. The animals here bite - watch your hearts!";
        return "Arrows or WASD to walk. Follow the path east to hunt for tokens.";
    }

    private const float WandShopDoorRange = 2.2f; // keep in step with WandShop.DoorPromptRange
}
