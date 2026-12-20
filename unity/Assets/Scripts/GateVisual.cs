using UnityEngine;

/// <summary>
/// The drawn gate of one doorway. Call Open() and it slides down into the
/// ground over half a second, leaving the way visibly clear.
/// </summary>
public class GateVisual : MonoBehaviour
{
    private const float SlideSpeed = 4f;
    private const float SlideDistance = 2.3f;

    private Vector3 closedPosition;
    private float opened;
    private bool opening;

    private void Awake()
    {
        closedPosition = transform.position;
    }

    public void Open()
    {
        opening = true;
    }

    private void Update()
    {
        if (!opening) return;

        opened = Mathf.MoveTowards(opened, SlideDistance, SlideSpeed * Time.deltaTime);
        transform.position = closedPosition + new Vector3(0f, -opened, 0f);
        if (opened >= SlideDistance)
        {
            SpriteRenderer renderer = GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.enabled = false;
            opening = false;
        }
    }
}
