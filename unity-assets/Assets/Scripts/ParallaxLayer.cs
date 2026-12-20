using UnityEngine;

/// <summary>
/// Depth for the side view: this layer's X follows the camera at a fraction
/// of its speed, so everything on it scrolls slower than the gameplay ground
/// (FollowFactor 1 = same speed as the world, 0 = glued to the camera).
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float FollowFactor = 0.75f;

    private void LateUpdate()
    {
        Camera camera = Camera.main;
        if (camera == null) return;

        Vector3 position = transform.position;
        position.x = camera.transform.position.x * FollowFactor;
        transform.position = position;
    }
}
