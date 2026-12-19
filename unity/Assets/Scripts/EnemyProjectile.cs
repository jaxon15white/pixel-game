using UnityEngine;

/// <summary>A goblin arrow: flies straight and hurts the hero on contact.</summary>
public class EnemyProjectile : MonoBehaviour
{
    private const float Speed = 6f;
    private const float Lifetime = 1.6f;
    private const float HitRadius = 0.18f;

    private Vector2 direction;
    private int damage;
    private float lifetime;

    public static void Spawn(Sprite sprite, Vector2 position, Vector2 direction, int damage)
    {
        if (sprite == null) return;
        GameObject arrow = new GameObject("Arrow");
        arrow.transform.position = position;
        SpriteRenderer renderer = arrow.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 58;
        arrow.transform.right = direction; // point the arrow along its flight

        EnemyProjectile projectile = arrow.AddComponent<EnemyProjectile>();
        projectile.direction = direction.normalized;
        projectile.damage = damage;
        projectile.lifetime = Lifetime;
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

        transform.position += (Vector3)(direction * (Speed * Time.deltaTime));
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(transform.position, HitRadius);
        if (hit == null || hit.isTrigger) return;

        Hero hero = hit.GetComponent<Hero>();
        if (hero != null)
        {
            hero.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        if (hit.GetComponent<Enemy>() != null) return; // flies past other goblins
        Destroy(gameObject); // walls, trees and buildings stop it
    }
}
