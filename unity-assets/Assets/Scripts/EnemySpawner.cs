using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps an area stocked: when a regular animal dies, a new one of the same
/// kind wanders back into the same spot a little later. Bosses are spawned
/// once by the AreaManager, not here.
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
    private GameObject areaRoot;

    public static EnemySpawner Create(GameObject parent, WorldLayout layout)
    {
        EnemySpawner spawner = parent.AddComponent<EnemySpawner>();
        spawner.areaRoot = parent;
        foreach (SpawnDef def in layout.Enemies)
        {
            spawner.AddPoint(def.Kind, def.Position);
        }
        return spawner;
    }

    private void AddPoint(Enemy.Kind kind, Vector2 position)
    {
        SpawnPoint point = new SpawnPoint();
        point.Kind = kind;
        point.Position = position;
        point.Current = Enemy.Spawn(kind, position, areaRoot != null ? areaRoot.transform : null);
        points.Add(point);
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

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
                point.Current = Enemy.Spawn(point.Kind, point.Position, areaRoot != null ? areaRoot.transform : null);
            }
        }
    }
}
