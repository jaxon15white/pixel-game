using UnityEngine;

/// <summary>
/// Fires the equipped wand for the hero with the three-move kit (Q14):
/// wind shot (Space/J), three wind bullets (K, costs 1 energy), and the
/// ground-slam shockwave (L, costs 2 energy). Dying leaves the wand weak
/// (Q21) until the wand goblin falls. Active only while the hero is
/// selected and no menu is open.
/// </summary>
public class HeroCombat : MonoBehaviour
{
    private const float MediumCooldown = 1.5f;
    private const float SpecialCooldown = 5f;
    private const float MediumSpreadAngle = 14f;
    private const int MediumEnergyCost = 1;
    private const int SpecialEnergyCost = 2;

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

    /// <summary>The wand's current damage, after the death debuff (Q21) and
    /// with each Ember Relic adding +1 (Q12).</summary>
    private static int EffectiveDamage(int baseDamage)
    {
        int damage = baseDamage + GameState.WandRelicLevel;
        return GameState.WandDebuffed ? Mathf.Max(1, Mathf.RoundToInt(damage * 2f / 3f)) : damage;
    }

    /// <summary>The bolt colour shifts hotter as relic tiers climb (Q12).</summary>
    private static Color BoltTint(WandDef wand)
    {
        return Color.Lerp(wand.Tint, new Color(1f, 0.25f, 0.15f), 0.3f * GameState.WandRelicLevel);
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

        // Left click shoots toward the cursor (and turns the hero to face it);
        // Space/J keeps shooting straight ahead from the keyboard.
        bool mouseShot = MouseClicked();
        Vector2 aim = mouseShot ? AimDirection() : mover.Facing;

        if (basicTimer <= 0f && (mouseShot || BasicPressed()))
        {
            if (mouseShot) mover.FaceDirection(aim);
            Fire(wand, aim, 1f, EffectiveDamage(wand.Damage), shooter);
            basicTimer = wand.AttackCooldown;
        }

        if (mediumTimer <= 0f && MediumPressed())
        {
            if (GameState.Energy < MediumEnergyCost)
            {
                GameState.ShowMessage("Not enough energy for the wind burst!");
            }
            else
            {
                GameState.Energy -= MediumEnergyCost;
                foreach (float angle in new float[] { -MediumSpreadAngle, 0f, MediumSpreadAngle })
                {
                    Vector2 direction = Quaternion.Euler(0f, 0f, angle) * mover.Facing;
                    Fire(wand, direction, 1f, EffectiveDamage(wand.Damage), shooter);
                }
                mediumTimer = MediumCooldown;
            }
        }
        // (relic tint applied in Fire)

        if (specialTimer <= 0f && SpecialPressed())
        {
            if (GameState.Energy < SpecialEnergyCost)
            {
                GameState.ShowMessage("Not enough energy for the ground slam!");
            }
            else
            {
                GameState.Energy -= SpecialEnergyCost;
                Shockwave.Spawn(sparkSprite, (Vector2)transform.position + new Vector2(0f, -0.2f),
                    EffectiveDamage(wand.Damage) * 2);
                specialTimer = SpecialCooldown;
            }
        }
    }

    private void Fire(WandDef wand, Vector2 direction, float scale, int damage, Collider2D shooter)
    {
        if (sparkSprite == null) return;
        Vector2 origin = (Vector2)transform.position + direction.normalized * 0.45f;
        Projectile.Spawn(sparkSprite, origin, direction, wand, shooter, scale, damage, 0f, 0f, BoltTint(wand));
    }

    /// <summary>The direction from the hero toward the mouse cursor.</summary>
    private Vector2 AimDirection()
    {
        Vector3 mouse = ReadMousePosition();
        Camera camera = Camera.main;
        if (camera == null) return mover.Facing;
        Vector2 aim = (Vector2)camera.ScreenToWorldPoint(mouse) - (Vector2)transform.position;
        return aim.sqrMagnitude < 0.01f ? mover.Facing : aim.normalized;
    }

    private static Vector3 ReadMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Mouse mouse = UnityEngine.InputSystem.Mouse.current;
        return mouse != null ? mouse.position.ReadValue() : Vector3.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static bool MouseClicked()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Mouse mouse = UnityEngine.InputSystem.Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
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
