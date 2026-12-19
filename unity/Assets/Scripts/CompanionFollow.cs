using UnityEngine;

/// <summary>
/// The fox trails the hero around like a loyal companion - unless the player
/// selects the fox to move it directly.
/// </summary>
public class CompanionFollow : MonoBehaviour
{
    public Transform Target;
    public float StopDistance = 1.2f;
    public float Speed = 3f;

    private void Update()
    {
        if (Target == null || GameState.GameplayPaused) return;

        CharacterMover self = GetComponent<CharacterMover>();
        if (self != null && CharacterMover.Selected == self) return; // being moved by hand

        float distance = Vector2.Distance(transform.position, Target.position);
        if (distance > StopDistance)
        {
            Vector2 next = Vector2.MoveTowards(transform.position, Target.position, Speed * Time.deltaTime);
            transform.position = CharacterMover.Snap(next);
        }
    }
}
