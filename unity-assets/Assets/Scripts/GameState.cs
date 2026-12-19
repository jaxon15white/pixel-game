using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tiny global state: hero identity, tokens, wands, health, world flags, and
/// whether any menu is pausing gameplay. The HUD and gameplay read this
/// directly; SaveSystem persists the parts that matter between sessions.
/// </summary>
public static class GameState
{
    public static int Tokens;
    public static string HeroName = "";
    public static int HeroMaxHealth = 5;
    public static int HeroHealth = HeroMaxHealth;
    public static WandDef EquippedWand = WandLibrary.Basic;
    public static readonly List<string> OwnedWandIds = new List<string> { WandLibrary.Basic.Id };
    public static readonly List<string> UnlockedFlags = new List<string>();
    public static string CurrentArea = "meadow";

    public static Transform HeroTransform;

    public static bool ShopOpen;
    public static bool NeedsName;
    public static bool ConfirmDeleteSave;

    /// <summary>A short message shown over the HUD, until TransientMessageUntil.</summary>
    public static string TransientMessage = "";
    public static float TransientMessageUntil;

    public static void ShowMessage(string text)
    {
        TransientMessage = text;
        TransientMessageUntil = Time.time + 2.5f;
    }

    /// <summary>True while any menu or panel should freeze gameplay.</summary>
    public static bool GameplayPaused
    {
        get { return ShopOpen || NeedsName || ConfirmDeleteSave; }
    }

    public static bool HasFlag(string flag)
    {
        return UnlockedFlags.Contains(flag);
    }

    public static void SetFlag(string flag)
    {
        if (!UnlockedFlags.Contains(flag)) UnlockedFlags.Add(flag);
    }

    public static bool OwnsWand(string id)
    {
        return OwnedWandIds.Contains(id);
    }

    public static void OwnWand(string id)
    {
        if (!OwnedWandIds.Contains(id)) OwnedWandIds.Add(id);
    }
}
