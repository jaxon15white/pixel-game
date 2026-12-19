using UnityEngine;

/// <summary>
/// The relic gem on the hero's wand (Q12): visible proof of each Ember Relic,
/// changing colour as the relic tiers climb. Hidden until the first relic.
/// </summary>
public class WandGem : MonoBehaviour
{
    private static readonly Color[] GemColors =
    {
        new Color(1f, 0.25f, 0.2f),   // Ember Relic: red-hot
        new Color(1f, 0.55f, 0.1f),   // second tier: molten orange
        new Color(1f, 0.9f, 0.45f),   // third tier: white-gold
    };

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        bool visible = GameState.WandRelicLevel > 0;
        if (spriteRenderer.enabled != visible) spriteRenderer.enabled = visible;
        if (!visible) return;

        int tier = Mathf.Min(GameState.WandRelicLevel - 1, GemColors.Length - 1);
        spriteRenderer.color = GemColors[tier];
    }
}
