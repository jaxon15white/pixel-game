using UnityEngine;

/// <summary>
/// Smoothly follows the hero and stays clamped inside the current area so
/// the world edges never show empty background.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float FollowSpeed = 8f;

    private void LateUpdate()
    {
        if (Target == null) return;

        Camera camera = GetComponent<Camera>();
        if (camera == null || !camera.orthographic) return;

        WorldLayout layout = WorldBuilder.ActiveLayout();
        float halfHeight = camera.orthographicSize;
        float halfWidth = halfHeight * camera.aspect;

        float minX = halfWidth;
        float maxX = layout.Bounds.width - halfWidth;
        float x = minX > maxX ? layout.Bounds.width / 2f : Mathf.Clamp(Target.position.x, minX, maxX);

        float minY = halfHeight;
        float maxY = layout.Bounds.height - halfHeight;
        float y = minY > maxY ? layout.Bounds.height / 2f : Mathf.Clamp(Target.position.y, minY, maxY);

        Vector3 desired = new Vector3(x, y, -10f);
        transform.position = Vector3.Lerp(transform.position, desired, Mathf.Min(1f, Time.deltaTime * FollowSpeed));
    }
}
