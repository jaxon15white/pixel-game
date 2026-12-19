using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// One saved game: everything the player keeps between sessions.
/// </summary>
[Serializable]
public class SaveData
{
    public string heroName = "";
    public int tokens;
    public int maxHealth = 5;
    public string equippedWandId = "basic";
    public List<string> ownedWandIds = new List<string>();
    public string currentArea = "meadow";
    public List<string> unlockedFlags = new List<string>();
}

/// <summary>
/// Saves and loads the single save slot as JSON in the player's data folder
/// (%USERPROFILE%\AppData\LocalLow\DefaultCompany\unity).
/// </summary>
public static class SaveSystem
{
    private static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "pixelgame-save.json"); }
    }

    public static bool HasSave()
    {
        return File.Exists(FilePath);
    }

    /// <summary>Writes the current GameState to the save slot.</summary>
    public static void Save()
    {
        SaveData data = new SaveData();
        data.heroName = GameState.HeroName;
        data.tokens = GameState.Tokens;
        data.maxHealth = GameState.HeroMaxHealth;
        data.equippedWandId = GameState.EquippedWand.Id;
        data.ownedWandIds = GameState.OwnedWandIds;
        data.currentArea = GameState.CurrentArea;
        data.unlockedFlags = GameState.UnlockedFlags;
        File.WriteAllText(FilePath, JsonUtility.ToJson(data));
    }

    public static SaveData Load()
    {
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
    }

    public static void Delete()
    {
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }
}
