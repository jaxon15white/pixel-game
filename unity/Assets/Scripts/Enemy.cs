using UnityEngine;

/// <summary>
/// A bad animal in the wilderness: slimes, wolves and bears. They wander
/// their patch of the meadow, chase and bite the hero when he comes close,
/// turn back if he lures them too far from home, and pay out tokens when
/// defeated. The spawner brings them back after a while.
/// </summary>
public class Enemy : MonoBehaviour
{
    public enum Kind { Slime, Wolf, Bear }

    private const float AggroRange = 4.5f;
    private const float LeashRange = 6.5f;
    private const float BiteRange = 0.6f;
    private const float BiteCooldown = 1.1f;

    private static readonly Color HurtTint = new Color(1f, 0.4f, 0.35f, 1f);
    private static Sprite coinSprite;

    private Kind kind;
    private int health;
    private int contactDamage;
    private int tokenReward;
    private float moveSpeed;
    private float scale = 1f;

    private Vector2 homePosition;
    private Vector2 wanderTarget;
    private float wanderTimer;
    private float biteTimer;
    private float flashTimer;
    private bool dead;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    public static Enemy Spawn(Kind kind, Vector2 position)
    {
        string spriteName = kind.ToString().ToLower();
        Sprite sprite = Resources.Load<Sprite>("Sprites/" + spriteName);
        if (sprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/" + spriteName + ".png - run export-sprites.ps1");
        }

        GameObject animal = new GameObject(kind.ToString());
        animal.transform.position = position;
        SpriteRenderer renderer = animal.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;

        Enemy enemy = animal.AddComponent<Enemy>();
        enemy.kind = kind;
        switch (kind)
        {
            case Kind.Slime:
                enemy.health = 1; enemy.contactDamage = 1; enemy.moveSpeed = 1.4f; enemy.tokenReward = 3; enemy.scale = 1f;
                break;
            case Kind.Wolf:
                enemy.health = 2; enemy.contactDamage = 1; enemy.moveSpeed = 2.7f; enemy.tokenReward = 5; enemy.scale = 1f;
                break;
            case Kind.Bear:
                enemy.health = 4; enemy.contactDamage = 2; enemy.moveSpeed = 2.1f; enemy.tokenReward = 10; enemy.scale = 2f;
                break;
        }

        animal.transform.localScale = new Vector3(enemy.scale, enemy.scale, 1f);
        enemy.spriteRenderer = renderer;
        renderer.sortingOrder = WorldBuilder.OrderFor(position.y);
        enemy.baseColor = renderer.color;
        enemy.homePosition = position;
        enemy.wanderTarget = position;
        enemy.body = animal.AddComponent<Rigidbody2D>();
        enemy.body.gravityScale = 0f;
        enemy.body.freezeRotation = true;

        BoxCollider2D collider = animal.AddComponent<BoxCollider2D>();
        if (sprite != null) collider.size = sprite.bounds.size;
        return enemy;
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;

        health -= amount;
        flashTimer = 0.12f;
        spriteRenderer.color = HurtTint;
        if (health <= 0) Die();
    }

    private void Die()
    {
        dead = true;
        GameState.Tokens += tokenReward;
        if (coinSprite == null) coinSprite = Resources.Load<Sprite>("Sprites/coin");
        CoinPop.Spawn(coinSprite, (Vector2)transform.position + new Vector2(0f, 0.4f));
        Destroy(gameObject);
    }

    private void Update()
    {
        if (GameState.ShopOpen || dead) return;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) spriteRenderer.color = baseColor;
        }

        biteTimer -= Time.deltaTime;
        Vector2 position = body.position;
        Transform hero = GameState.HeroTransform;

        // Chase the hero while he is close and we have not been lured too far.
        Vector2 target = wanderTarget;
        bool chasing = false;
        if (hero != null)
        {
            float heroDistance = Vector2.Distance(position, hero.position);
            float distanceFromHome = Vector2.Distance(position, homePosition);
            if (heroDistance <= AggroRange && distanceFromHome <= LeashRange)
            {
                target = hero.position;
                chasing = true;
            }
        }

        if (!chasing)
        {
            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0f)
            {
                wanderTimer = Random.Range(1.5f, 3.5f);
                bool idle = Random.Range(0f, 1f) < 0.35f;
                wanderTarget = idle ? homePosition : homePosition + Random.insideUnitCircle * 1.6f;
            }
            target = wanderTarget;
        }

        Vector2 newPosition = Vector2.MoveTowards(position, target, moveSpeed * Time.deltaTime);
        newPosition.x = Mathf.Clamp(newPosition.x, 1f, WorldBuilder.WidthTiles - 1f);
        newPosition.y = Mathf.Clamp(newPosition.y, 1f, WorldBuilder.HeightTiles - 1f);
        body.MovePosition(CharacterMover.Snap(newPosition));
        spriteRenderer.sortingOrder = WorldBuilder.OrderFor(transform.position.y);

        // Bite on contact.
        if (chasing && hero != null && biteTimer <= 0f
            && Vector2.Distance(body.position, hero.position) <= BiteRange)
        {
            biteTimer = BiteCooldown;
            Hero heroVitals = hero.GetComponent<Hero>();
            if (heroVitals != null) heroVitals.TakeDamage(contactDamage);
        }
    }
}
