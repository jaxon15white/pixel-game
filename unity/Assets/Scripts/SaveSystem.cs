using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// One saved game: everything the player keeps between sessions
/// (Q7: tokens, wands, areas, hearts, abilities, purchases, bosses).
/// </summary>
[Serializable]
public class SaveData
{
    public string heroName = "";
    public int difficulty = 1;
    public int tokens;
    public int maxHealth = 5;
    public int maxEnergy = 3;
    public int heartFragments;
    public string equippedWandId = "basic";
    public List<string> ownedWandIds = new List<string>();
    public string currentArea = "meadow";
    public List<string> unlockedFlags = new List<string>();
    public bool wandDebuffed;
    public string deathArea = "";
    public float deathX;
    public float deathY;
    public int wandRelicLevel;
    public int questIndex;
    public int questState;
    public int questRemaining;
}

/// <summary>
/// Four save slots (Q9), stored as JSON in the player's data folder
/// (%USERPROFILE%\AppData\LocalLow\DefaultCompany\unity).
/// </summary>
public static class SaveSystem
{
    public const int SlotCount = 4;

    private static string SlotPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, "pixelgame-save-slot" + slot + ".json");
    }

    public static bool HasSave(int slot)
    {
        return File.Exists(SlotPath(slot));
    }

    public static bool AnySave()
    {
        for (int slot = 0; slot < SlotCount; slot++)
        {
            if (HasSave(slot)) return true;
        }
        return false;
    }

    /// <summary>Writes the current GameState to a slot.</summary>
    public static void Save(int slot)
    {
        if (slot < 0) return; // no slot chosen yet - never write a junk save
        SaveData data = new SaveData();
        data.heroName = GameState.HeroName;
        data.difficulty = GameState.Difficulty;
        data.tokens = GameState.Tokens;
        data.maxHealth = GameState.HeroMaxHealth;
        data.maxEnergy = GameState.MaxEnergy;
        data.heartFragments = GameState.HeartFragments;
        data.equippedWandId = GameState.EquippedWand.Id;
        data.ownedWandIds = GameState.OwnedWandIds;
        data.currentArea = GameState.CurrentArea;
        data.unlockedFlags = GameState.UnlockedFlags;
        data.wandDebuffed = GameState.WandDebuffed;
        data.deathArea = GameState.DeathArea;
        data.deathX = GameState.DeathPosX;
        data.deathY = GameState.DeathPosY;
        data.wandRelicLevel = GameState.WandRelicLevel;
        data.questIndex = GameState.QuestIndex;
        data.questState = GameState.QuestState;
        data.questRemaining = GameState.QuestRemaining;
        File.WriteAllText(SlotPath(slot), JsonUtility.ToJson(data));
    }

    public static SaveData Load(int slot)
    {
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(SlotPath(slot)));
    }

    public static void Delete(int slot)
    {
        if (HasSave(slot)) File.Delete(SlotPath(slot));
    }
}
