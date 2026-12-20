using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The trial grounds (Q20): spawns the two trial beasts - a wolf and a bear -
/// and when both fall, the great gate to the village opens (saved as a flag).
/// </summary>
public class TrialWatcher : MonoBehaviour
{
    private readonly List<Enemy> beasts = new List<Enemy>();
    private bool completed;

    public static TrialWatcher Create(GameObject root)
    {
        TrialWatcher watcher = root.AddComponent<TrialWatcher>();
        watcher.beasts.Add(Enemy.Spawn(Enemy.Kind.Wolf, new Vector2(11f, WorldBuilder.GroundTop + 0.6f), root.transform));
        watcher.beasts.Add(Enemy.Spawn(Enemy.Kind.Bear, new Vector2(16f, WorldBuilder.GroundTop + 0.7f), root.transform));
        return watcher;
    }

    private void Update()
    {
        if (completed || GameState.GameplayPaused) return;

        foreach (Enemy beast in beasts)
        {
            if (beast != null) return; // destroyed enemies read as null
        }

        completed = true;
        GameState.SetFlag("trial_done");
        GameState.ShowMessage("The great gate grinds open! Walk east and press E at the gate.");
        SaveSystem.Save(GameState.CurrentSlot);
    }
}
