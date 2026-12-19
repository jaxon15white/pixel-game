using UnityEngine;

/// <summary>
/// One wand type: its shop identity and its attack numbers. Every wand shares
/// the same single attack for now; basic/medium/special kits arrive in Phase 2.
/// </summary>
public class WandDef
{
    public readonly string Id;
    public readonly string DisplayName;
    public readonly string Description;
    public readonly int Damage;
    public readonly float AttackCooldown;
    public readonly float ProjectileSpeed;
    public readonly Color Tint;
    public readonly int Price;   // 0 = free (the store's grand opening, for now)
    public readonly bool Locked; // shown in the shop but not buyable yet

    public WandDef(string id, string displayName, string description, int damage,
        float attackCooldown, float projectileSpeed, Color tint, int price, bool locked)
    {
        Id = id;
        DisplayName = displayName;
        Description = description;
        Damage = damage;
        AttackCooldown = attackCooldown;
        ProjectileSpeed = projectileSpeed;
        Tint = tint;
        Price = price;
        Locked = locked;
    }
}

/// <summary>The wands the store sells. Tune numbers here.</summary>
public static class WandLibrary
{
    public static readonly WandDef Basic = new WandDef("basic", "Basic Wand",
        "A birchwood wand that breathes wind.", 1, 0.45f, 9f,
        new Color(0.85f, 0.95f, 1f), 0, false);

    public static readonly WandDef Ember = new WandDef("ember", "Ember Wand",
        "Hot orange bolts. Heavier hit, slower reload.", 2, 0.6f, 10f,
        new Color(1f, 0.55f, 0.15f), 0, false);

    public static readonly WandDef Frost = new WandDef("frost", "Frost Wand",
        "Quick icy sparks. Light hit, very fast reload.", 1, 0.22f, 11f,
        new Color(0.55f, 0.85f, 1f), 0, false);

    public static readonly WandDef Dragon = new WandDef("dragon", "Dragon Wand",
        "The legendary wand. Needs materials from the endgame area.", 4, 0.3f, 12f,
        new Color(1f, 0.35f, 0.25f), 999, true);

    public static readonly WandDef[] All = { Basic, Ember, Frost, Dragon };

    public static WandDef ById(string id)
    {
        foreach (WandDef wand in All)
        {
            if (wand.Id == id) return wand;
        }
        return null;
    }
}
