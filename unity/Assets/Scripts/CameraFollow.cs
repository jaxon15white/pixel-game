using UnityEngine;

/// <summary>
/// Smoothly follows the hero and stays clamped inside the map so the
/// world edges never show empty background.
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

        float halfHeight = camera.orthographicSize;
        float halfWidth = halfHeight * camera.aspect;

        float minX = halfWidth;
        float maxX = WorldBuilder.WidthTiles - halfWidth;
        float x = minX > maxX ? WorldBuilder.WidthTiles / 2f : Mathf.Clamp(Target.position.x, minX, maxX);

        float minY = halfHeight;
        float maxY = WorldBuilder.HeightTiles - halfHeight;
        float y = minY > maxY ? WorldBuilder.HeightTiles / 2f : Mathf.Clamp(Target.position.y, minY, maxY);

        Vector3 desired = new Vector3(x, y, -10f);
        transform.position = Vector3.Lerp(transform.position, desired, Mathf.Min(1f, Time.deltaTime * FollowSpeed));
    }
}
