using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps the wilderness stocked: when a bad animal dies, a new one of the
/// same kind wanders back into the same spot a little later.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    private const float RespawnDelay = 10f;

    private class SpawnPoint
    {
        public Enemy.Kind Kind;
        public Vector2 Position;
        public Enemy Current;
        public float RespawnAt = -1f;
    }

    private readonly List<SpawnPoint> points = new List<SpawnPoint>();

    public static EnemySpawner Create()
    {
        return new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
    }

    public void AddPoint(Enemy.Kind kind, Vector2 position)
    {
        SpawnPoint point = new SpawnPoint();
        point.Kind = kind;
        point.Position = position;
        point.Current = Enemy.Spawn(kind, position);
        points.Add(point);
    }

    private void Update()
    {
        if (GameState.ShopOpen) return;

        foreach (SpawnPoint point in points)
        {
            if (point.Current != null) continue;

            if (point.RespawnAt < 0f)
            {
                point.RespawnAt = Time.time + RespawnDelay;
            }
            else if (Time.time >= point.RespawnAt)
            {
                point.RespawnAt = -1f;
                point.Current = Enemy.Spawn(point.Kind, point.Position);
            }
        }
    }
}
