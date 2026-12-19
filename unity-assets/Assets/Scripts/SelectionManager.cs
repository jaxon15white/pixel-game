using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Click a character to select it. Clicking empty space or pressing
/// ESC clears the selection.
/// </summary>
public class SelectionManager : MonoBehaviour
{
    private void Update()
    {
        if (GameState.GameplayPaused) return;

        if (WasClickPressed())
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(ReadMousePosition());
            Collider2D hit = Physics2D.OverlapPoint(worldPoint);
            CharacterMover mover = hit ? hit.GetComponent<CharacterMover>() : null;

            if (mover != null)
            {
                mover.Select();
            }
            else if (CharacterMover.Selected != null)
            {
                CharacterMover.Selected.Deselect();
            }
        }

        if (WasEscapePressed() && CharacterMover.Selected != null)
        {
            CharacterMover.Selected.Deselect();
        }
    }

    private static bool WasClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        Mouse mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static Vector2 ReadMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static bool WasEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
