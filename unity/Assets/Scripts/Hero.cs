using UnityEngine;

/// <summary>
/// The hero's health: hurt flash, brief invulnerability after each bite,
/// and respawn at the village well when the hearts run out.
/// </summary>
public class Hero : MonoBehaviour
{
    public Vector2 RespawnPoint;
    public string RespawnArea = "meadow";

    private const float InvulnerableTime = 0.9f;
    private static readonly Color HurtTint = new Color(1f, 0.45f, 0.4f, 1f);

    private float invulnerableTimer;
    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        Transform visual = transform.Find("Visual");
        spriteRenderer = visual != null
            ? visual.GetComponent<SpriteRenderer>()
            : GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    /// <summary>Heals the hero up to his max (used by shop potions).</summary>
    public void Heal(int amount)
    {
        GameState.HeroHealth = Mathf.Min(GameState.HeroMaxHealth, GameState.HeroHealth + amount);
    }

    /// <summary>Short dodge window used by the dash - bites during it do nothing.</summary>
    public void GrantBriefInvulnerability(float duration)
    {
        invulnerableTimer = Mathf.Max(invulnerableTimer, duration);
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

            // Q21: dying cracks the wand - a third of its power is gone until
            // the wand goblin waiting at the death spot is defeated.
            if (!GameState.WandDebuffed)
            {
                GameState.WandDebuffed = true;
                GameState.DeathArea = GameState.CurrentArea;
                GameState.DeathPosX = transform.position.x;
                GameState.DeathPosY = transform.position.y;
                GameState.ShowMessage("Your wand cracks! A wand goblin runs off with its power...");
            }
            SaveSystem.Save(GameState.CurrentSlot);

            if (AreaManager.Instance != null)
            {
                AreaManager.SwitchTo(RespawnArea, RespawnPoint);
            }
            else
            {
                if (body != null) body.position = RespawnPoint;
                transform.position = new Vector3(RespawnPoint.x, RespawnPoint.y, 0f);
            }
        }
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

        if (invulnerableTimer > 0f)
        {
            invulnerableTimer -= Time.deltaTime;
            if (invulnerableTimer <= 0f) spriteRenderer.color = baseColor;
        }

        // Energy slowly returns (Q10): one point every four seconds.
        energyTimer -= Time.deltaTime;
        if (energyTimer <= 0f)
        {
            energyTimer = 4f;
            if (GameState.Energy < GameState.MaxEnergy) GameState.Energy += 1;
        }
    }

    private float energyTimer;
}
