using UnityEngine;

/// <summary>
/// A wand bolt. Flies straight, damages the first bad animal it touches,
/// and pops against walls, trees and buildings. Never hurts the shooter.
/// </summary>
public class Projectile : MonoBehaviour
{
    private const float HitRadius = 0.22f;
    private const float MaxLifetime = 1.6f; // range cap so bolts never cross the whole map

    private Vector2 direction;
    private float speed;
    private int damage;
    private float lifetime;
    private Collider2D shooter;

    public static void Spawn(Sprite sprite, Vector2 position, Vector2 direction, WandDef wand, Collider2D shooter)
    {
        GameObject bolt = new GameObject("WandBolt");
        bolt.transform.position = position;
        SpriteRenderer renderer = bolt.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = wand.Tint;
        renderer.sortingOrder = 60;

        Projectile projectile = bolt.AddComponent<Projectile>();
        projectile.direction = direction.normalized;
        projectile.speed = wand.ProjectileSpeed;
        projectile.damage = wand.Damage;
        projectile.lifetime = MaxLifetime;
        projectile.shooter = shooter;
    }

    private void Update()
    {
        if (GameState.ShopOpen) return;

        transform.position += (Vector3)(direction * (speed * Time.deltaTime));
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(transform.position, HitRadius);
        if (hit == null || hit.isTrigger || hit == shooter) return;

        Enemy enemy = hit.GetComponent<Enemy>();
        if (enemy != null) enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
