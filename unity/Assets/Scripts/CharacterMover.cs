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

        spriteRenderer.sortingOrder = WorldBuilder.OrderFor(transform.position.y);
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
