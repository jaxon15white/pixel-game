using UnityEngine;

/// <summary>
/// A bad animal: slimes, wolves, bears in the meadow; boars that charge,
/// wasps that fly, and the boss Bramblefang in Darkling Woods. They wander
/// their patch, chase and bite the hero, and pay out tokens when defeated.
/// The spawner brings regular animals back; the boss stays dead (saved).
/// </summary>
public class Enemy : MonoBehaviour
{
    public enum Kind { Slime, Wolf, Bear, Boar, Wasp }

    private const float AggroRange = 4.5f;
    private const float LeashRange = 6.5f;
    private const float BiteRange = 0.6f;
    private const float BiteCooldown = 1.1f;

    private static readonly Color HurtTint = new Color(1f, 0.4f, 0.35f, 1f);
    private static readonly Color ChargeTelegraphTint = new Color(1f, 0.9f, 0.4f);
    private static Sprite coinSprite;

    private Kind kind;
    private int maxHealth = 1;
    private int health;
    private int contactDamage;
    private int tokenReward;
    private float moveSpeed;
    private float scale = 1f;
    private bool flying;
    private bool isBoss;
    private string bossFlag = "";
    private string bossName = "";
    private float bossRoarTimer;

    // Charge behaviour (boars and the boss): 0 none, 1 telegraphing, 2 dashing.
    private int chargeState;
    private float chargeTimer;
    private float chargeCooldown;
    private Vector2 chargeDirection;

    private Vector2 homePosition;
    private Vector2 wanderTarget;
    private float wanderTimer;
    private float biteTimer;
    private float flashTimer;
    private bool dead;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    public string BossName
    {
        get { return bossName; }
    }

    public float HealthPercent
    {
        get { return maxHealth > 0 ? Mathf.Clamp01(health / (float)maxHealth) : 0f; }
    }

    public static Enemy Spawn(Kind kind, Vector2 position, Transform parent = null)
    {
        string spriteName = kind.ToString().ToLower();
        Sprite sprite = Resources.Load<Sprite>("Sprites/" + spriteName);
        if (sprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/" + spriteName + ".png - run export-sprites.ps1");
        }

        GameObject animal = new GameObject(kind.ToString());
        if (parent != null) animal.transform.SetParent(parent);
        animal.transform.position = position;
        SpriteRenderer renderer = animal.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;

        Enemy enemy = animal.AddComponent<Enemy>();
        enemy.kind = kind;
        switch (kind)
        {
            case Kind.Slime:
                enemy.health = 1; enemy.contactDamage = 1; enemy.moveSpeed = 1.4f; enemy.tokenReward = 3; enemy.scale = 1f; enemy.flying = false;
                break;
            case Kind.Wolf:
                enemy.health = 2; enemy.contactDamage = 1; enemy.moveSpeed = 2.7f; enemy.tokenReward = 5; enemy.scale = 1f; enemy.flying = false;
                break;
            case Kind.Bear:
                enemy.health = 4; enemy.contactDamage = 2; enemy.moveSpeed = 2.1f; enemy.tokenReward = 10; enemy.scale = 2f; enemy.flying = false;
                break;
            case Kind.Boar:
                enemy.health = 3; enemy.contactDamage = 2; enemy.moveSpeed = 2.4f; enemy.tokenReward = 8; enemy.scale = 1f; enemy.flying = false;
                break;
            case Kind.Wasp:
                enemy.health = 1; enemy.contactDamage = 1; enemy.moveSpeed = 3.2f; enemy.tokenReward = 6; enemy.scale = 1f; enemy.flying = true;
                break;
        }

        enemy.maxHealth = enemy.health;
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

    /// <summary>Spawns the area boss: huge, tough, charges hard, and summons
    /// wolves with a roar. Stays dead forever once defeated (flag saved).</summary>
    public static Enemy SpawnBoss(Kind kind, Vector2 position, string flagName, Transform parent)
    {
        Enemy enemy = Spawn(kind, position, parent);
        enemy.isBoss = true;
        enemy.bossFlag = flagName;
        enemy.bossName = "Bramblefang";
        enemy.maxHealth = 24;
        enemy.health = 24;
        enemy.contactDamage = 2;
        enemy.tokenReward = 50;
        enemy.moveSpeed = 2.4f;
        enemy.scale = 3f;
        enemy.transform.localScale = new Vector3(3f, 3f, 1f);
        enemy.baseColor = new Color(1f, 0.62f, 0.55f);
        enemy.spriteRenderer.color = enemy.baseColor;
        enemy.spriteRenderer.sortingOrder = WorldBuilder.OrderFor(position.y);
        enemy.bossRoarTimer = 8f;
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
        int coinPops = isBoss ? 4 : 1;
        for (int i = 0; i < coinPops; i++)
        {
            CoinPop.Spawn(coinSprite, (Vector2)transform.position
                + new Vector2(Random.Range(-0.5f, 0.5f), 0.4f + i * 0.2f));
        }

        if (isBoss)
        {
            GameState.SetFlag(bossFlag);
            AreaManager.CurrentBoss = null;
            SaveSystem.Save();
            GameState.ShowMessage(bossName + " is defeated! " + tokenReward + " tokens!");
        }
        Destroy(gameObject);
    }

    private void Update()
    {
        if (GameState.GameplayPaused || dead) return;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) spriteRenderer.color = baseColor;
        }

        biteTimer -= Time.deltaTime;
        Vector2 position = body.position;
        Transform hero = GameState.HeroTransform;

        // The boss's roar summons two wolves to the fight.
        if (isBoss)
        {
            bossRoarTimer -= Time.deltaTime;
            if (bossRoarTimer <= 0f)
            {
                bossRoarTimer = 12f;
                Transform root = null;
                AreaManager area = AreaManager.Instance;
                if (area != null && area.CurrentAreaRoot != null) root = area.CurrentAreaRoot.transform;
                Spawn(Kind.Wolf, (Vector2)transform.position + new Vector2(-1.5f, 0.5f), root);
                Spawn(Kind.Wolf, (Vector2)transform.position + new Vector2(1.5f, -0.5f), root);
                if (hero != null && Vector2.Distance(transform.position, hero.position) < 12f)
                {
                    GameState.ShowMessage(bossName + " roars and calls wolves!");
                }
            }
        }

        // Chase the hero while he is close and we have not been lured too far.
        Vector2 target = wanderTarget;
        bool chasing = false;
        float currentSpeed = moveSpeed;
        if (hero != null)
        {
            float heroDistance = Vector2.Distance(position, hero.position);
            float distanceFromHome = Vector2.Distance(position, homePosition);
            float aggro = isBoss ? 7f : AggroRange;
            float leash = isBoss ? 9f : LeashRange;
            if (heroDistance <= aggro && distanceFromHome <= leash)
            {
                target = hero.position;
                chasing = true;
            }
        }

        // Boars and the boss charge: pause, telegraph, then dash.
        bool canCharge = kind == Kind.Boar || isBoss;
        if (canCharge && chargeState == 0)
        {
            chargeCooldown -= Time.deltaTime;
            if (chasing && hero != null && chargeCooldown <= 0f)
            {
                float distance = Vector2.Distance(position, hero.position);
                float range = isBoss ? 6f : 4f;
                if (distance >= 1.5f && distance <= range)
                {
                    chargeState = 1;
                    chargeTimer = isBoss ? 0.6f : 0.5f;
                    chargeDirection = ((Vector2)hero.position - position).normalized;
                    spriteRenderer.color = ChargeTelegraphTint;
                }
            }
        }

        if (chargeState == 1)
        {
            chargeTimer -= Time.deltaTime;
            target = position; // freeze while telegraphing
            if (chargeTimer <= 0f)
            {
                chargeState = 2;
                chargeTimer = 0.7f;
                spriteRenderer.color = baseColor;
            }
        }
        else if (chargeState == 2)
        {
            chargeTimer -= Time.deltaTime;
            currentSpeed = isBoss ? 6f : 6.5f;
            target = position + chargeDirection * 4f;
            if (chargeTimer <= 0f)
            {
                chargeState = 0;
                chargeCooldown = isBoss ? 4f : 3f;
            }
        }
        else if (!chasing)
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

        Vector2 newPosition = Vector2.MoveTowards(position, target, currentSpeed * Time.deltaTime);
        if (flying) newPosition.y += Mathf.Sin(Time.time * 5f) * 0.3f;

        WorldLayout layout = WorldBuilder.ActiveLayout();
        newPosition.x = Mathf.Clamp(newPosition.x, 1f, layout.Bounds.width - 1f);
        newPosition.y = Mathf.Clamp(newPosition.y, 1f, layout.Bounds.height - 1f);
        body.MovePosition(flying ? newPosition : CharacterMover.Snap(newPosition));
        spriteRenderer.sortingOrder = WorldBuilder.OrderFor(transform.position.y);

        // Bite on contact, including while charging through the hero.
        if ((chasing || chargeState == 2) && hero != null && biteTimer <= 0f
            && Vector2.Distance(body.position, hero.position) <= BiteRange)
        {
            biteTimer = BiteCooldown;
            Hero heroVitals = hero.GetComponent<Hero>();
            if (heroVitals != null) heroVitals.TakeDamage(contactDamage);
        }
    }
}
