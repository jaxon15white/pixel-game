using UnityEngine;

/// <summary>
/// The bad animals and goblins: slimes, wolves, bears in the meadow; headbutt
/// goblins, mace goblins and bow archers in Darkling Woods; and the wand
/// goblin that steals a third of the wand's power when the hero dies.
/// The boss Bramblefang charges, roars for wolves, and stays defeated.
/// </summary>
public class Enemy : MonoBehaviour
{
    public enum Kind { Slime, Wolf, Bear, Boar, Wasp, Goblin, GoblinMace, GoblinArcher, WandGoblin }

    private const float AggroRange = 4.5f;
    private const float LeashRange = 6.5f;
    private const float BiteRange = 0.6f;
    private const float BiteCooldown = 1.1f;

    private static readonly Color HurtTint = new Color(1f, 0.4f, 0.35f, 1f);
    private static readonly Color ChargeTelegraphTint = new Color(1f, 0.9f, 0.4f);
    private static Sprite coinSprite;
    private static Sprite heartSprite;
    private static Sprite bagSprite;
    private static Sprite arrowSprite;
    private static Sprite sparkSprite;

    private Kind kind;
    private int maxHealth = 1;
    private int health;
    private int contactDamage;
    private int tokenReward;
    private float moveSpeed;
    private float scale = 1f;
    private bool flying;
    private bool isBoss;
    private bool canCharge;
    private string bossFlag = "";
    private string bossName = "";
    private float bossRoarTimer;
    private float archerTimer;
    private float lastFacing = 1f; // side-view art faces right; flip when moving left
    private float waddleClock;

    // Charge behaviour: 0 none, 1 telegraphing, 2 dashing.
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
        string spriteName = kind == Kind.GoblinArcher ? "goblinarcher" : kind.ToString().ToLower();
        Sprite sprite = Resources.Load<Sprite>("Sprites/" + spriteName);
        if (sprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/" + spriteName + ".png - run export-sprites.ps1");
        }

        GameObject animal = new GameObject(kind.ToString());
        if (parent != null) animal.transform.SetParent(parent);
        animal.transform.position = position;
        // The sprite lives on a child so the waddle tilt never fights physics.
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(animal.transform);
        visual.transform.localPosition = Vector3.zero;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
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
            case Kind.Boar:
                enemy.health = 3; enemy.contactDamage = 2; enemy.moveSpeed = 2.4f; enemy.tokenReward = 8; enemy.scale = 1f;
                enemy.canCharge = true;
                break;
            case Kind.Wasp:
                enemy.health = 1; enemy.contactDamage = 1; enemy.moveSpeed = 3.2f; enemy.tokenReward = 6; enemy.scale = 1f;
                enemy.flying = true;
                break;
            case Kind.Goblin:
                enemy.health = 2; enemy.contactDamage = 2; enemy.moveSpeed = 2.6f; enemy.tokenReward = 12; enemy.scale = 1f;
                enemy.canCharge = true; // the headbutt
                break;
            case Kind.GoblinMace:
                enemy.health = 3; enemy.contactDamage = 2; enemy.moveSpeed = 2.2f; enemy.tokenReward = 14; enemy.scale = 1f;
                break;
            case Kind.GoblinArcher:
                enemy.health = 2; enemy.contactDamage = 1; enemy.moveSpeed = 2f; enemy.tokenReward = 15; enemy.scale = 1f;
                enemy.archerTimer = 1.5f;
                break;
            case Kind.WandGoblin:
                enemy.health = 2; enemy.contactDamage = 1; enemy.moveSpeed = 1.6f; enemy.tokenReward = 10; enemy.scale = 1f;
                break;
        }

        // Difficulty scaling (Q22): Easy softens animals, Hard toughens them.
        if (GameState.Difficulty == 0)
        {
            enemy.health = Mathf.Max(1, Mathf.RoundToInt(enemy.health * 0.7f));
            enemy.contactDamage = Mathf.Max(1, enemy.contactDamage - 1);
        }
        else if (GameState.Difficulty == 2)
        {
            enemy.health = Mathf.Max(1, Mathf.RoundToInt(enemy.health * 1.5f));
            enemy.contactDamage += 1;
        }

        enemy.maxHealth = enemy.health;
        animal.transform.localScale = new Vector3(enemy.scale, enemy.scale, 1f);
        enemy.spriteRenderer = renderer;
        renderer.sortingOrder = WorldBuilder.OrderFor(position.y);
        enemy.baseColor = renderer.color;
        enemy.homePosition = position;
        enemy.wanderTarget = position;
        enemy.body = animal.AddComponent<Rigidbody2D>();
        enemy.body.gravityScale = enemy.flying ? 0f : 1f; // side view: gravity pulls everyone down but flyers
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
        enemy.canCharge = true;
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
        Quests.OnKill(kind);
        if (coinSprite == null) coinSprite = Resources.Load<Sprite>("Sprites/coin");
        int coinPops = isBoss ? 4 : 1;
        for (int i = 0; i < coinPops; i++)
        {
            CoinPop.Spawn(coinSprite, (Vector2)transform.position
                + new Vector2(Random.Range(-0.5f, 0.5f), 0.4f + i * 0.2f));
        }

        // Q13: animals sometimes drop a healing heart or a little token bag.
        if (!isBoss)
        {
            if (heartSprite == null) heartSprite = Resources.Load<Sprite>("Sprites/heart");
            if (bagSprite == null) bagSprite = Resources.Load<Sprite>("Sprites/bag");
            float roll = Random.value;
            if (roll < 0.10f) Pickup.Spawn(Pickup.Type.Heart, (Vector2)transform.position + new Vector2(0.3f, 0.3f), heartSprite, 0);
            else if (roll < 0.18f) Pickup.Spawn(Pickup.Type.Tokens, (Vector2)transform.position + new Vector2(-0.3f, 0.3f), bagSprite, 3);
        }

        if (kind == Kind.WandGoblin)
        {
            GameState.WandDebuffed = false;
            GameState.DeathArea = "";
            SaveSystem.Save(GameState.CurrentSlot);
            GameState.ShowMessage("The wand goblin pops! Your wand hums back to full power.");
        }

        if (isBoss)
        {
            GameState.SetFlag(bossFlag);
            AreaManager.CurrentBoss = null;
            SaveSystem.Save(GameState.CurrentSlot);
            GameState.ShowMessage(bossName + " is defeated! " + tokenReward + " tokens!");

            // Q3: the boss drops the Darkling Key and the Ability Orb that
            // teaches Dash - key and art together open the road east.
            if (keySprite == null) keySprite = Resources.Load<Sprite>("Sprites/key");
            if (sparkSprite == null) sparkSprite = Resources.Load<Sprite>("Sprites/spark");
            Pickup.Spawn(Pickup.Type.Key, (Vector2)transform.position + new Vector2(-0.6f, 0.8f), keySprite, 0);
            Pickup.Spawn(Pickup.Type.AbilityOrb, (Vector2)transform.position + new Vector2(0.6f, 0.8f), sparkSprite, 0);
        }
        Destroy(gameObject);
    }

    private static Sprite keySprite;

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
        float heroDistance = float.MaxValue;
        if (hero != null)
        {
            heroDistance = Vector2.Distance(position, hero.position);
            float distanceFromHome = Vector2.Distance(position, homePosition);
            float aggro = isBoss ? 7f : AggroRange;
            float leash = isBoss ? 9f : LeashRange;
            if (heroDistance <= aggro && distanceFromHome <= leash)
            {
                // Side view: ground animals chase along the ground, flyers fly.
                target = flying ? (Vector2)hero.position : new Vector2(hero.position.x, position.y);
                chasing = true;
            }
        }

        // Archers hold their ground and shoot; they back away if the hero closes in.
        if (kind == Kind.GoblinArcher && chasing)
        {
            if (arrowSprite == null) arrowSprite = Resources.Load<Sprite>("Sprites/arrow");
            if (heroDistance < 2f)
            {
                float away = Mathf.Sign(position.x - hero.position.x);
                target = new Vector2(position.x + away * 2f, position.y);
            }
            else if (heroDistance <= 6.5f)
            {
                target = position; // hold and shoot
                archerTimer -= Time.deltaTime;
                if (archerTimer <= 0f)
                {
                    archerTimer = 2f;
                    Vector2 aim = new Vector2(Mathf.Sign(hero.position.x - position.x), 0f);
                    EnemyProjectile.Spawn(arrowSprite, position + aim * 0.6f + Vector2.up * 0.3f, aim, contactDamage);
                }
            }
        }

        // Chargers (boars, headbutt goblins, the boss) pause, telegraph, dash.
        if (canCharge && chargeState == 0)
        {
            chargeCooldown -= Time.deltaTime;
            if (chasing && hero != null && chargeCooldown <= 0f)
            {
                float range = isBoss ? 6f : kind == Kind.Goblin ? 3f : 4f;
            if (heroDistance >= 1.5f && heroDistance <= range)
            {
                chargeState = 1;
                chargeTimer = isBoss ? 0.6f : kind == Kind.Goblin ? 0.45f : 0.5f;
                chargeDirection = new Vector2(Mathf.Sign(hero.position.x - position.x), 0f);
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
            currentSpeed = isBoss ? 6f : kind == Kind.Goblin ? 5.5f : 6.5f;
            target = position + chargeDirection * 4f;
            if (chargeTimer <= 0f)
            {
                chargeState = 0;
                chargeCooldown = isBoss ? 4f : kind == Kind.Goblin ? 3.5f : 3f;
            }
        }
        else if (!chasing)
        {
            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0f)
            {
                wanderTimer = Random.Range(1.5f, 3.5f);
                bool idle = Random.Range(0f, 1f) < 0.35f;
                wanderTarget = idle
                    ? homePosition
                    : new Vector2(homePosition.x + Random.Range(-1.6f, 1.6f), homePosition.y);
            }
            target = wanderTarget;
        }

        // Side-view movement: gravity owns Y, we steer X (flyers steer both).
        Vector2 desired = Vector2.MoveTowards(position, target, currentSpeed * Time.deltaTime);
        if (flying) desired.y += Mathf.Sin(Time.time * 5f) * 0.3f;

        WorldLayout layout = WorldBuilder.ActiveLayout();
        desired.x = Mathf.Clamp(desired.x, 1f, layout.Bounds.width - 1f);
        if (flying)
        {
            desired.y = Mathf.Clamp(desired.y, 3.6f, layout.Bounds.height - 1f);
            body.MovePosition(desired);
        }
        else
        {
            float stepX = desired.x - position.x;
            float vx = Mathf.Clamp(stepX / Mathf.Max(Time.deltaTime, 0.0001f), -currentSpeed, currentSpeed);
            body.linearVelocity = new Vector2(vx, body.linearVelocity.y);
        }

        if (desired.x > position.x + 0.01f) lastFacing = 1f;
        else if (desired.x < position.x - 0.01f) lastFacing = -1f;
        spriteRenderer.flipX = lastFacing < 0f;
        spriteRenderer.sortingOrder = WorldBuilder.OrderFor(transform.position.y);

        // A little waddle while walking (flyers glide instead).
        if (!flying && Mathf.Abs(body.linearVelocity.x) > 0.2f)
        {
            waddleClock += Time.deltaTime * 11f;
            spriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(waddleClock) * 5f);
        }
        else
        {
            spriteRenderer.transform.localRotation = Quaternion.identity;
        }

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
