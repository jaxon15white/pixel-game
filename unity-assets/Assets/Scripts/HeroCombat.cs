using UnityEngine;

/// <summary>
/// Fires the equipped wand for the hero with the three-move kit:
/// quick shot (Space/J), three-way spread (K), and a big slow blast (L).
/// Active only while the hero is selected and no menu is open.
/// </summary>
public class HeroCombat : MonoBehaviour
{
    private const float MediumCooldown = 1.5f;
    private const float SpecialCooldown = 5f;
    private const float MediumSpreadAngle = 14f;

    private CharacterMover mover;
    private Sprite sparkSprite;
    private float basicTimer;
    private float mediumTimer;
    private float specialTimer;

    private void Awake()
    {
        mover = GetComponent<CharacterMover>();
        sparkSprite = Resources.Load<Sprite>("Sprites/spark");
        if (sparkSprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/spark.png - run export-sprites.ps1");
        }
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;
        if (CharacterMover.Selected == null || CharacterMover.Selected != mover) return;

        basicTimer -= Time.deltaTime;
        mediumTimer -= Time.deltaTime;
        specialTimer -= Time.deltaTime;

        WandDef wand = GameState.EquippedWand;
        Collider2D shooter = GetComponent<Collider2D>();

        if (basicTimer <= 0f && BasicPressed())
        {
            Fire(wand, mover.Facing, 1f, wand.Damage, wand.ProjectileSpeed, 0f, shooter);
            basicTimer = wand.AttackCooldown;
        }

        if (mediumTimer <= 0f && MediumPressed())
        {
            foreach (float angle in new float[] { -MediumSpreadAngle, 0f, MediumSpreadAngle })
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * mover.Facing;
                Fire(wand, direction, 1f, wand.Damage, wand.ProjectileSpeed, 0f, shooter);
            }
            mediumTimer = MediumCooldown;
        }

        if (specialTimer <= 0f && SpecialPressed())
        {
            Fire(wand, mover.Facing, 2.2f, wand.Damage * 3, wand.ProjectileSpeed * 0.8f, 1.1f, shooter);
            specialTimer = SpecialCooldown;
        }
    }

    private void Fire(WandDef wand, Vector2 direction, float scale, int damage, float speed,
        float lifetime, Collider2D shooter)
    {
        if (sparkSprite == null) return;
        Vector2 origin = (Vector2)transform.position + direction.normalized * 0.45f;
        Projectile.Spawn(sparkSprite, origin, direction, wand, shooter, scale, damage, speed, lifetime);
    }

    private static bool BasicPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.jKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J);
#endif
    }

    private static bool MediumPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.kKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.K);
#endif
    }

    private static bool SpecialPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.lKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.L);
#endif
    }
}
