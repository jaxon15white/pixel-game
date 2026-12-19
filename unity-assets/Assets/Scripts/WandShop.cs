using UnityEngine;

/// <summary>
/// The village wand store. Walk to the door and press E to open the shop:
/// wands to equip (all free while testing, Q11), healing potions, heart
/// fragments (Q10: four become one extra heart), and energy charms.
/// </summary>
public class WandShop : MonoBehaviour
{
    private const int PotionPrice = 10;
    private const int PotionHealing = 3;
    private const int FragmentPrice = 15;
    private const int FragmentsPerHeart = 4;
    private const int EnergyCharmPrice = 30;
    private const int MaxHearts = 10;
    private const int MaxEnergyCap = 8;
    private const int MaxRelicLevel = 3;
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

        Rect rect = new Rect((Screen.width - 520f) / 2f, (Screen.height - 500f) / 2f, 520f, 500f);
        GUI.Box(rect, "Wand Shop - Grand Opening: wands FREE today!");

        float y = rect.y + 34f;
        foreach (WandDef wand in WandLibrary.All)
        {
            DrawWandRow(rect, y, wand);
            y += 56f;
        }

        y += 6f;
        DrawItemRow(rect, y, "Healing Potion", "Restores 3 hearts right away.", PotionPrice + " tokens");
        if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f), "Buy")) BuyPotion();

        y += 46f;
        DrawItemRow(rect, y, "Heart Fragment",
            "Collect " + FragmentsPerHeart + " and they fuse into a new max heart. (Have "
            + GameState.HeartFragments + "/" + FragmentsPerHeart + ")",
            FragmentPrice + " tokens");
        if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f),
            GameState.HeroMaxHealth >= MaxHearts ? "Maxed" : "Buy"))
        {
            BuyHeartFragment();
        }

        y += 46f;
        DrawItemRow(rect, y, "Energy Charm",
            "Permanently +1 max energy for bigger spells. (" + GameState.MaxEnergy + "/" + MaxEnergyCap + ")",
            EnergyCharmPrice + " tokens");
        if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f),
            GameState.MaxEnergy >= MaxEnergyCap ? "Maxed" : "Buy"))
        {
            BuyEnergyCharm();
        }

        y += 46f;
        int relicPrice = RelicPrice();
        DrawItemRow(rect, y, "Ember Relic",
            "Fuses into the wand: +1 damage and a hotter gem. (Relic tier "
            + GameState.WandRelicLevel + "/" + MaxRelicLevel + ")",
            relicPrice + " tokens");
        if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f),
            GameState.WandRelicLevel >= MaxRelicLevel ? "Maxed" : "Buy"))
        {
            BuyRelic(relicPrice);
        }

        GUI.Label(new Rect(rect.x + 16f, rect.yMax - 30f, 488f, 22f),
            "Hero: " + GameState.HeroName + "   Tokens: " + GameState.Tokens
            + "   Hearts: " + GameState.HeroHealth + "/" + GameState.HeroMaxHealth
            + "   Energy: " + GameState.Energy + "/" + GameState.MaxEnergy
            + "   Press E or Esc to close.");
    }

    private void DrawWandRow(Rect rect, float y, WandDef wand)
    {
        string price = wand.Locked ? "LOCKED" : wand.Price == 0 ? "FREE" : wand.Price + " tokens";
        GUI.Label(new Rect(rect.x + 16f, y, 350f, 22f), wand.DisplayName + "  (" + price + ")");
        GUI.Label(new Rect(rect.x + 16f, y + 20f, 360f, 22f), wand.Description + "  -  damage " + wand.Damage);

        if (GameState.EquippedWand == wand)
        {
            GUI.Label(new Rect(rect.x + 380f, y + 8f, 120f, 22f), "Equipped");
        }
        else if (!wand.Locked && GameState.OwnsWand(wand.Id))
        {
            if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f), "Equip"))
            {
                GameState.EquippedWand = wand;
            }
        }
        else if (GUI.Button(new Rect(rect.x + 380f, y + 8f, 120f, 26f), wand.Locked ? "Locked" : "Take it"))
        {
            BuyWand(wand);
        }
    }

    private void DrawItemRow(Rect rect, float y, string name, string description, string price)
    {
        GUI.Label(new Rect(rect.x + 16f, y, 350f, 22f), name + "  (" + price + ")");
        GUI.Label(new Rect(rect.x + 16f, y + 20f, 360f, 22f), description);
    }

    private void BuyWand(WandDef wand)
    {
        if (wand.Locked || GameState.Tokens < wand.Price) return;
        GameState.Tokens -= wand.Price;
        GameState.OwnWand(wand.Id);
        GameState.EquippedWand = wand;
        SaveSystem.Save(GameState.CurrentSlot); // Q6: shopping saves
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
        SaveSystem.Save(GameState.CurrentSlot);
    }

    private void BuyHeartFragment()
    {
        if (GameState.HeroMaxHealth >= MaxHearts)
        {
            GameState.ShowMessage("Your heart is as big as it can grow.");
            return;
        }
        if (GameState.Tokens < FragmentPrice)
        {
            GameState.ShowMessage("Not enough tokens for a heart fragment.");
            return;
        }
        GameState.Tokens -= FragmentPrice;
        GameState.HeartFragments += 1;
        if (GameState.HeartFragments >= FragmentsPerHeart)
        {
            GameState.HeartFragments -= FragmentsPerHeart;
            GameState.HeroMaxHealth += 1;
            GameState.HeroHealth += 1;
            GameState.ShowMessage("The fragments fuse - a new heart beats!");
        }
        SaveSystem.Save(GameState.CurrentSlot);
    }

    private void BuyEnergyCharm()
    {
        if (GameState.MaxEnergy >= MaxEnergyCap)
        {
            GameState.ShowMessage("Your energy is as deep as it can go.");
            return;
        }
        if (GameState.Tokens < EnergyCharmPrice)
        {
            GameState.ShowMessage("Not enough tokens for an energy charm.");
            return;
        }
        GameState.Tokens -= EnergyCharmPrice;
        GameState.MaxEnergy += 1;
        GameState.Energy += 1;
        SaveSystem.Save(GameState.CurrentSlot);
    }

    private int RelicPrice()
    {
        return 60 * (GameState.WandRelicLevel + 1);
    }

    private void BuyRelic(int price)
    {
        if (GameState.WandRelicLevel >= MaxRelicLevel) return;
        if (GameState.Tokens < price)
        {
            GameState.ShowMessage("Not enough tokens for the Ember Relic.");
            return;
        }
        GameState.Tokens -= price;
        GameState.WandRelicLevel += 1;
        SaveSystem.Save(GameState.CurrentSlot);
        GameState.ShowMessage("The wand's heart burns hotter! +" + GameState.WandRelicLevel + " damage.");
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
