using UnityEngine;

/// <summary>
/// The village wand store. Walk to the door and press E to open the shop:
/// wands to equip (all free while testing), healing potions, and permanent
/// heart containers. Prices and Tokens are ready for the real economy.
/// </summary>
public class WandShop : MonoBehaviour
{
    private const int PotionPrice = 10;
    private const int PotionHealing = 3;
    private const int HeartContainerPrice = 40;
    private const int MaxHearts = 10;
    private const float DoorPromptRange = 2.2f;

    public static WandShop Instance;

    private Vector2 doorPosition;
    private bool hasDoor;
    private bool nearDoor;

    public static WandShop Create()
    {
        GameObject shopObject = new GameObject("WandShop");
        WandShop shop = shopObject.AddComponent<WandShop>();
        Instance = shop;
        return shop;
    }

    public void SetDoor(Vector2 door)
    {
        doorPosition = door;
        hasDoor = true;
    }

    public void ClearDoor()
    {
        hasDoor = false;
        nearDoor = false;
    }

    private void Update()
    {
        Transform hero = GameState.HeroTransform;
        nearDoor = hasDoor && hero != null && Vector2.Distance(hero.position, doorPosition) <= DoorPromptRange;

        if (GameInput.InteractPressed())
        {
            if (GameState.ShopOpen) GameState.ShopOpen = false;
            else if (nearDoor && !GameState.GameplayPaused) GameState.ShopOpen = true;
        }
        else if (GameState.ShopOpen && EscapePressed())
        {
            GameState.ShopOpen = false;
        }
    }

    private void OnGUI()
    {
        if (!GameState.ShopOpen) return;

        Rect rect = new Rect((Screen.width - 500f) / 2f, (Screen.height - 440f) / 2f, 500f, 440f);
        GUI.Box(rect, "Wand Shop - Grand Opening: wands FREE today!");

        float y = rect.y + 34f;
        foreach (WandDef wand in WandLibrary.All)
        {
            DrawWandRow(rect, y, wand);
            y += 56f;
        }

        y += 8f;
        DrawItemRow(rect, y, "Healing Potion", "Restores 3 hearts right away.",
            PotionPrice + " tokens", GameState.HeroMaxHealth >= MaxHearts ? "Maxed" : "Buy");
        if (GUI.Button(new Rect(rect.x + 360f, y + 8f, 120f, 26f), "Buy")) BuyPotion();

        y += 46f;
        DrawItemRow(rect, y, "Heart Container", "Permanently +1 max heart (up to " + MaxHearts + ").",
            HeartContainerPrice + " tokens", GameState.HeroMaxHealth >= MaxHearts ? "Maxed" : "Buy");
        if (GameState.HeroMaxHealth < MaxHearts && GUI.Button(new Rect(rect.x + 360f, y + 8f, 120f, 26f), "Buy"))
        {
            BuyHeartContainer();
        }

        GUI.Label(new Rect(rect.x + 16f, rect.yMax - 30f, 468f, 22f),
            "Hero: " + GameState.HeroName + "   Tokens: " + GameState.Tokens + "   Press E or Esc to close.");
    }

    private void DrawWandRow(Rect rect, float y, WandDef wand)
    {
        string price = wand.Locked ? "LOCKED" : wand.Price == 0 ? "FREE" : wand.Price + " tokens";
        GUI.Label(new Rect(rect.x + 16f, y, 330f, 22f), wand.DisplayName + "  (" + price + ")");
        GUI.Label(new Rect(rect.x + 16f, y + 20f, 340f, 22f), wand.Description + "  -  damage " + wand.Damage);

        if (GameState.EquippedWand == wand)
        {
            GUI.Label(new Rect(rect.x + 360f, y + 8f, 120f, 22f), "Equipped");
        }
        else if (!wand.Locked && GameState.OwnsWand(wand.Id))
        {
            if (GUI.Button(new Rect(rect.x + 360f, y + 8f, 120f, 26f), "Equip"))
            {
                GameState.EquippedWand = wand;
            }
        }
        else if (GUI.Button(new Rect(rect.x + 360f, y + 8f, 120f, 26f), wand.Locked ? "Locked" : "Take it"))
        {
            BuyWand(wand);
        }
    }

    private void DrawItemRow(Rect rect, float y, string name, string description, string price, string buttonText)
    {
        GUI.Label(new Rect(rect.x + 16f, y, 330f, 22f), name + "  (" + price + ")");
        GUI.Label(new Rect(rect.x + 16f, y + 20f, 340f, 22f), description);
    }

    private void BuyWand(WandDef wand)
    {
        if (wand.Locked || GameState.Tokens < wand.Price) return;
        GameState.Tokens -= wand.Price;
        GameState.OwnWand(wand.Id);
        GameState.EquippedWand = wand;
        SaveSystem.Save();
    }

    private void BuyPotion()
    {
        if (GameState.Tokens < PotionPrice)
        {
            GameState.ShowMessage("Not enough tokens for a potion.");
            return;
        }
        if (GameState.HeroHealth >= GameState.HeroMaxHealth)
        {
            GameState.ShowMessage("Already at full hearts.");
            return;
        }
        GameState.Tokens -= PotionPrice;
        Hero hero = GameState.HeroTransform != null ? GameState.HeroTransform.GetComponent<Hero>() : null;
        if (hero != null) hero.Heal(PotionHealing);
        SaveSystem.Save();
    }

    private void BuyHeartContainer()
    {
        if (GameState.HeroMaxHealth >= MaxHearts) return;
        if (GameState.Tokens < HeartContainerPrice)
        {
            GameState.ShowMessage("Not enough tokens for a heart container.");
            return;
        }
        GameState.Tokens -= HeartContainerPrice;
        GameState.HeroMaxHealth += 1;
        GameState.HeroHealth += 1;
        SaveSystem.Save();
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
