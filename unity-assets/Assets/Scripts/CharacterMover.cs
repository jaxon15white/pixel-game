using UnityEngine;

/// <summary>
/// The hero, seen from the side: walk left/right (arrows or WASD), jump
/// (W or Up), attack in the direction you face. Dash (Shift/C, once learned)
/// bursts forward with a brief dodge window. Physics-driven so gravity and
/// the ground do their jobs.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class CharacterMover : MonoBehaviour
{
    public static CharacterMover Selected { get; private set; }

    [SerializeField] private float speed = 4.5f;

    private static readonly Color SelectedTint = new Color(1f, 0.92f, 0.55f, 1f);

    // Dash (Q3): learned from the Ability Orb, bursts forward, shrugs off bites.
    private const float DashSpeed = 13f;
    private const float DashDuration = 0.18f;
    private const float DashCooldown = 1.2f;
    private const float DashInvulnerableTime = 0.3f;
    private const float JumpVelocity = 8.5f;
    // Variable jump (owner request, 2026-12-20): releasing the key while
    // still rising cuts the jump short, so taps are small precise hops.
    private const float JumpReleaseCut = 0.45f;

    private SpriteRenderer spriteRenderer;
    private Color naturalColor;
    private Rigidbody2D body;
    private BoxCollider2D solidCollider;
    private Vector2 facing = Vector2.right;

    private float dashTimer;
    private float dashingTimer;
    private Vector2 dashDirection;
    private bool jumpLocked; // set on jump, cleared on landing: no double jumps

    /// <summary>The direction the hero faces (+1 right, -1 left); attacks fire this way.</summary>
    public Vector2 Facing
    {
        get { return facing; }
    }

    /// <summary>True while the hero stands on something solid (the animator reads this).</summary>
    public bool Grounded { get; private set; }

    /// <summary>Turns the hero toward a world direction (mouse aiming).</summary>
    public void FaceDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) < 0.01f) return;
        facing = new Vector2(Mathf.Sign(direction.x), 0f);
        spriteRenderer.flipX = facing.x < 0f;
    }

    private void Awake()
    {
        // The sprite lives on the Visual child; the root's own renderer (if
        // Unity auto-added one) is an empty stale layer and must be ignored.
        Transform visual = transform.Find("Visual");
        spriteRenderer = visual != null
            ? visual.GetComponent<SpriteRenderer>()
            : GetComponent<SpriteRenderer>();
        naturalColor = spriteRenderer.color;
        body = GetComponent<Rigidbody2D>();
        solidCollider = GetComponent<BoxCollider2D>();
    }

    /// <summary>Kept for older callers; in side view positions stay unsnapped.</summary>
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
            if (body != null)
            {
                body.linearVelocity = new Vector2(dashDirection.x * DashSpeed, body.linearVelocity.y);
            }
        }
        else
        {
            float inputX = ReadHorizontalInput();
            if (Mathf.Abs(inputX) > 0.01f)
            {
                facing = new Vector2(Mathf.Sign(inputX), 0f);
                spriteRenderer.flipX = inputX < 0f; // art faces right by default
            }

            if (body != null)
            {
                // "Grounded" is deliberately strict: touching standable ground
                // AND not moving upward. Any jump sets upward speed instantly,
                // so a jump can never re-arm while airborne - even if the foot
                // probe grazes a platform or prop near the top of the arc.
                bool grounded = IsGrounded();
                Grounded = grounded;

                if (grounded)
                {
                    jumpLocked = false;
                }

                if (grounded && !jumpLocked && JumpPressed())
                {
                    body.linearVelocity = new Vector2(body.linearVelocity.x, JumpVelocity);
                    jumpLocked = true;
                }
                else if (JumpReleased() && body.linearVelocity.y > 0f)
                {
                    body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * JumpReleaseCut);
                }
                body.linearVelocity = new Vector2(inputX * speed, body.linearVelocity.y);
            }
            else
            {
                transform.position += new Vector3(inputX * speed * Time.deltaTime, 0f, 0f);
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

    /// <summary>A small probe under the feet. Counts only solid STATIC world
    /// geometry (ground, platforms, buildings) - never characters - and the
    /// hero must not be moving upward. Together these make mid-air jumps
    /// impossible without depending on any project layer settings.</summary>
    private bool IsGrounded()
    {
        if (body == null || solidCollider == null) return false;
        if (body.linearVelocity.y > 0.05f) return false; // rising: not grounded, full stop
        Vector2 probeCenter = body.position + new Vector2(0f, -(solidCollider.size.y / 2f) - 0.08f);
        Vector2 probeSize = new Vector2(solidCollider.size.x * 0.8f, 0.14f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(probeCenter, probeSize, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit.isTrigger) continue;                    // friends and pickups
            if (hit.attachedRigidbody != null) continue;    // anything dynamic: characters
            return true;                                    // solid static world: standable
        }
        return false;
    }

    private static float ReadHorizontalInput()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null) return 0f;

        float input = 0f;
        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) input -= 1f;
        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) input += 1f;
        return input;
#else
        float input = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) input -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) input += 1f;
        return input;
#endif
    }

    private static bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
#endif
    }

    private static bool JumpReleased()
    {
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.spaceKey.wasReleasedThisFrame || keyboard.wKey.wasReleasedThisFrame || keyboard.upArrowKey.wasReleasedThisFrame);
#else
        return Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow);
#endif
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
}
