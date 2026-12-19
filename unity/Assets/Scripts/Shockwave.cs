using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The wand ground slam (Q14 special): an expanding ring that damages every
/// bad animal it passes through, once each.
/// </summary>
public class Shockwave : MonoBehaviour
{
    private const float Growth = 9f;      // world units per second
    private const float MaxRadius = 3.5f;
    private const float SpriteWorldWidth = 0.3125f; // the 5px spark at 16 PPU

    private int damage;
    private float radius = 0.4f;
    private readonly HashSet<Enemy> alreadyHit = new HashSet<Enemy>();

    public static void Spawn(Sprite sprite, Vector2 position, int damage)
    {
        if (sprite == null) return;
        GameObject wave = new GameObject("Shockwave");
        wave.transform.position = position;
        SpriteRenderer renderer = wave.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = new Color(0.9f, 0.95f, 1f);
        renderer.sortingOrder = 59;
        Shockwave shockwave = wave.AddComponent<Shockwave>();
        shockwave.damage = damage;
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

        radius += Growth * Time.deltaTime;
        float spriteScale = radius * 2f / SpriteWorldWidth;
        transform.localScale = new Vector3(spriteScale, spriteScale, 1f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D hit in hits)
        {
            if (hit.isTrigger) continue;
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy == null || alreadyHit.Contains(enemy)) continue;
            alreadyHit.Add(enemy);
            enemy.TakeDamage(damage);
        }

        if (radius >= MaxRadius) Destroy(gameObject);
    }
}
