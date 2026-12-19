using UnityEngine;

/// <summary>
/// The village wand store. Walk to the door and press E to open the shop
/// window and take a wand. Prices are all free for now (grand opening!);
/// when the economy lands, Price and Tokens start to matter.
/// </summary>
public class WandShop : MonoBehaviour
{
    private const float DoorPromptRange = 2.2f;

    public static WandShop Instance;

    private Vector2 doorPosition;
    private bool nearDoor;

    public static WandShop Create(Vector2 door)
    {
        GameObject shopObject = new GameObject("WandShop");
        shopObject.transform.position = door;
        WandShop shop = shopObject.AddComponent<WandShop>();
        shop.doorPosition = door;
        Instance = shop;
        return shop;
    }

    private void Update()
    {
        Transform hero = GameState.HeroTransform;
        nearDoor = hero != null && Vector2.Distance(hero.position, doorPosition) <= DoorPromptRange;

        if (OpenPressed())
        {
            if (GameState.ShopOpen) GameState.ShopOpen = false;
            else if (nearDoor) GameState.ShopOpen = true;
        }
        else if (GameState.ShopOpen && EscapePressed())
        {
            GameState.ShopOpen = false;
        }
    }

    private void OnGUI()
    {
        if (!GameState.ShopOpen) return;

        Rect rect = new Rect((Screen.width - 480f) / 2f, (Screen.height - 340f) / 2f, 480f, 340f);
        GUI.Box(rect, "Wand Shop - Grand Opening: everything FREE!");

        float y = rect.y + 36f;
        foreach (WandDef wand in WandLibrary.All)
        {
            string price = wand.Locked ? "LOCKED" : wand.Price == 0 ? "FREE" : wand.Price + " tokens";
            GUI.Label(new Rect(rect.x + 16f, y, 320f, 22f), wand.DisplayName + "  (" + price + ")");
            GUI.Label(new Rect(rect.x + 16f, y + 20f, 330f, 22f),
                wand.Description + "  -  damage " + wand.Damage);

            if (GameState.EquippedWand == wand)
            {
                GUI.Label(new Rect(rect.x + 360f, y + 8f, 100f, 22f), "Equipped");
            }
            else if (GUI.Button(new Rect(rect.x + 360f, y + 8f, 100f, 26f), wand.Locked ? "Locked" : "Take it"))
            {
                Buy(wand);
            }
            y += 56f;
        }

        GUI.Label(new Rect(rect.x + 16f, rect.yMax - 34f, 448f, 22f),
            "Press E or Esc to close.   Tokens: " + GameState.Tokens);
    }

    private void Buy(WandDef wand)
    {
        if (wand.Locked) return;
        if (GameState.Tokens < wand.Price) return;

        GameState.Tokens -= wand.Price;
        GameState.EquippedWand = wand;
    }

    private static bool OpenPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.eKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return);
#endif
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
