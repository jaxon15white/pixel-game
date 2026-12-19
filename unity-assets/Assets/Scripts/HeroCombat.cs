using UnityEngine;

/// <summary>
/// Fires the equipped wand for the hero. Active only while the hero is
/// selected and the wand shop is closed.
/// </summary>
public class HeroCombat : MonoBehaviour
{
    private const string SparkSpritePath = "Sprites/spark";

    private CharacterMover mover;
    private Sprite sparkSprite;
    private float cooldownTimer;

    private void Awake()
    {
        mover = GetComponent<CharacterMover>();
        sparkSprite = Resources.Load<Sprite>(SparkSpritePath);
        if (sparkSprite == null)
        {
            Debug.LogWarning("Missing sprite Assets/Resources/Sprites/spark.png - run export-sprites.ps1");
        }
    }

    private void Update()
    {
        if (GameState.ShopOpen) return;
        if (CharacterMover.Selected == null || CharacterMover.Selected != mover) return;

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer > 0f) return;
        if (!AttackPressed()) return;

        WandDef wand = GameState.EquippedWand;
        Vector2 origin = (Vector2)transform.position + mover.Facing * 0.45f;
        if (sparkSprite != null)
        {
            Projectile.Spawn(sparkSprite, origin, mover.Facing, wand, GetComponent<Collider2D>());
        }
        cooldownTimer = wand.AttackCooldown;
    }

    private static bool AttackPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.jKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J);
#endif
    }
}
