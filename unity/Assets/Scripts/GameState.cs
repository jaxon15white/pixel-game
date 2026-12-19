using UnityEngine;

/// <summary>
/// Tiny global state: tokens, the equipped wand, and hero health. The HUD and
/// gameplay read this directly. A later phase can move this into save data.
/// </summary>
public static class GameState
{
    public static int Tokens;

    public static WandDef EquippedWand = WandLibrary.Basic;

    public static int HeroMaxHealth = 5;
    public static int HeroHealth = HeroMaxHealth;

    /// <summary>The hero GameObject, set by GameBootstrap at startup.</summary>
    public static Transform HeroTransform;

    /// <summary>True while the wand shop window is open (pauses gameplay input).</summary>
    public static bool ShopOpen;
}
