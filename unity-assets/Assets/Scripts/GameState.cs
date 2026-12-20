using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tiny global state: hero identity, tokens, wands, energy, hearts, world
/// flags, difficulty, and whether any menu is pausing gameplay. SaveSystem
/// persists the parts that matter between sessions.
/// </summary>
public static class GameState
{
    /// <summary>The save slot in play; -1 until the player picks one.</summary>
    public static int CurrentSlot = -1;

    public static int Difficulty = 1; // 0 easy, 1 medium, 2 hard

    public static string HeroName = "";
    public static int Tokens;
    public static int HeroMaxHealth = 5;
    public static int HeroHealth = HeroMaxHealth;
    public static int HeartFragments;      // 4 fragments become +1 max heart
    public static int MaxEnergy = 3;
    public static int Energy = MaxEnergy;
    public static WandDef EquippedWand = WandLibrary.Basic;
    public static readonly List<string> OwnedWandIds = new List<string> { WandLibrary.Basic.Id };
    public static readonly List<string> UnlockedFlags = new List<string>();
    public static string CurrentArea = "meadow";
    public static bool WandDebuffed;       // the wand lost a third of its power
    public static string DeathArea = "";   // where the wand goblin waits
    public static float DeathPosX;
    public static float DeathPosY;
    public static int WandRelicLevel;      // Ember Relics owned (Q12): +1 damage each

    public static int QuestIndex;          // which bounty the Guide is offering
    public static int QuestState;          // 0 none, 1 accepted, 2 ready to claim
    public static int QuestRemaining;

    public static Transform HeroTransform;

    public static bool ShowSlotPicker;
    public static bool NeedsName;
    public static bool NeedsDifficulty;
    public static bool IntroPending;
    public static bool ConfirmDeleteSave;
    public static bool ShopOpen;
    public static bool QuestOpen;
    public static bool SlotListDirty = true;

    /// <summary>A short message shown over the HUD, until TransientMessageUntil.</summary>
    public static string TransientMessage = "";
    public static float TransientMessageUntil;

    public static void ShowMessage(string text)
    {
        TransientMessage = text;
        TransientMessageUntil = Time.time + 3.5f;
    }

    /// <summary>True while any menu or panel should freeze gameplay.</summary>
    public static bool GameplayPaused
    {
        get { return ShowSlotPicker || NeedsName || NeedsDifficulty || IntroPending || ConfirmDeleteSave || ShopOpen || QuestOpen; }
    }

    public static string DifficultyName(int difficulty)
    {
        if (difficulty == 0) return "Easy";
        if (difficulty == 2) return "Hard";
        return "Medium";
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
