using UnityEngine;

/// <summary>
/// The hero's health: hurt flash, brief invulnerability after each bite,
/// and respawn at the village well when the hearts run out.
/// </summary>
public class Hero : MonoBehaviour
{
    public Vector2 RespawnPoint;

    private const float InvulnerableTime = 0.9f;
    private static readonly Color HurtTint = new Color(1f, 0.45f, 0.4f, 1f);

    private float invulnerableTimer;
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void TakeDamage(int amount)
    {
        if (invulnerableTimer > 0f) return;

        GameState.HeroHealth -= amount;
        invulnerableTimer = InvulnerableTime;
        spriteRenderer.color = HurtTint;

        if (GameState.HeroHealth <= 0)
        {
            GameState.HeroHealth = GameState.HeroMaxHealth;
            if (body != null) body.position = RespawnPoint;
            transform.position = new Vector3(RespawnPoint.x, RespawnPoint.y, 0f);
        }
    }

    private void Update()
    {
        if (GameState.ShopOpen) return;

        if (invulnerableTimer > 0f)
        {
            invulnerableTimer -= Time.deltaTime;
            if (invulnerableTimer <= 0f) spriteRenderer.color = baseColor;
        }
    }
}
