using UnityEngine;

/// <summary>
/// One selectable, movable character. Only the currently selected
/// character responds to movement keys. Selected character is tinted.
/// Remembers the last walk direction so attacks know where to fire.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class CharacterMover : MonoBehaviour
{
    public static CharacterMover Selected { get; private set; }

    [SerializeField] private float speed = 4f;

    private static readonly Color SelectedTint = new Color(1f, 0.92f, 0.55f, 1f);

    private SpriteRenderer spriteRenderer;
    private Color naturalColor;
    private Rigidbody2D body;
    private Vector2 facing = new Vector2(0f, -1f);

    // Dash (Q3): learned from the Ability Orb, bursts forward, shrugs off bites.
    private const float DashSpeed = 14f;
    private const float DashDuration = 0.16f;
    private const float DashCooldown = 1.2f;
    private const float DashInvulnerableTime = 0.3f;
    private float dashTimer;
    private float dashingTimer;
    private Vector2 dashDirection;

    /// <summary>The direction this character last walked (starts facing the camera).</summary>
    public Vector2 Facing
    {
        get { return facing; }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        naturalColor = spriteRenderer.color;
        body = GetComponent<Rigidbody2D>();
    }

    /// <summary>Snaps a position to the sprite pixel grid (16 px per unit) so
    /// movement stays on the pixel-art lattice.</summary>
    public static Vector2 Snap(Vector2 position)
    {
        return new Vector2(Mathf.Round(position.x * 16f) / 16f, Mathf.Round(position.y * 16f) / 16f);
    }

    public void Select()
    {
        if (Selected != null && Selected != this)
        {
            Selected.RestoreColor();
        }

        Selected = this;
        spriteRenderer.color = SelectedTint;
    }

    public void Deselect()
    {
        if (Selected != this) return;
        Selected = null;
        RestoreColor();
    }

    private void RestoreColor()
    {
        spriteRenderer.color = naturalColor;
    }

    private void Update()
    {
        if (Selected != this) return;
        if (GameState.GameplayPaused) return;

        dashTimer -= Time.deltaTime;

        if (dashingTimer > 0f)
        {
            dashingTimer -= Time.deltaTime;
            Vector2 dashStep = dashDirection * (DashSpeed * Time.deltaTime);
            if (body != null) body.MovePosition(body.position + dashStep);
            else transform.position += (Vector3)dashStep;
        }
        else
        {
            Vector2 direction = ReadMovementInput();
            if (direction.sqrMagnitude > 0f)
            {
                facing = direction.normalized;
                Vector2 delta = facing * (speed * Time.deltaTime);
                if (body != null)
                {
                    // Physics move so trees, houses and fences actually block.
                    body.MovePosition(Snap(body.position + delta));
                }
                else
                {
                    transform.position += (Vector3)delta;
                }
            }

            if (DashPressed() && dashTimer <= 0f && GameState.HasFlag("dash"))
            {
                dashDirection = facing;
                dashingTimer = DashDuration;
                dashTimer = DashCooldown;
                Hero vitals = GetComponent<Hero>();
                if (vitals != null) vitals.GrantBriefInvulnerability(DashInvulnerableTime);
            }
        }

        spriteRenderer.sortingOrder = WorldBuilder.OrderFor(transform.position.y);
    }

    private static bool DashPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.leftShiftKey.wasPressedThisFrame || keyboard.cKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.C);
#endif
    }

    private static Vector2 ReadMovementInput()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null) return Vector2.zero;

        Vector2 direction = Vector2.zero;
        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) direction.x -= 1f;
        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) direction.x += 1f;
        if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed) direction.y += 1f;
        if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed) direction.y -= 1f;
        return direction;
#else
        Vector2 direction = Vector2.zero;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) direction.x -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) direction.x += 1f;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) direction.y += 1f;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) direction.y -= 1f;
        return direction;
#endif
    }
}
