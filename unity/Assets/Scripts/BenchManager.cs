using UnityEngine;

/// <summary>
/// Benches around the world (Q6): press E at one to rest - full hearts, full
/// energy, and the game saves.
/// </summary>
public class BenchManager : MonoBehaviour
{
    private const float BenchRange = 1.3f;

    private static BenchManager instance;

    public static void Create()
    {
        instance = new GameObject("BenchManager").AddComponent<BenchManager>();
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;
        if (!GameInput.InteractPressed()) return;

        WorldLayout layout = WorldBuilder.ActiveLayout();
        Transform hero = GameState.HeroTransform;
        if (layout == null || hero == null) return;

        foreach (Vector2 bench in layout.Benches)
        {
            if (Vector2.Distance(hero.position, bench) <= BenchRange)
            {
                GameState.HeroHealth = GameState.HeroMaxHealth;
                GameState.Energy = GameState.MaxEnergy;
                SaveSystem.Save(GameState.CurrentSlot);
                GameState.ShowMessage("Rested by the bench. Game saved.");
                return;
            }
        }
    }
}
