using UnityEngine;

/// <summary>
/// A little coin that pops out of a defeated bad animal, floats up, and fades.
/// Purely visual - the tokens are already counted in GameState.
/// </summary>
public class CoinPop : MonoBehaviour
{
    private const float Lifetime = 0.7f;

    private Vector2 velocity;
    private float lifetime;

    public static void Spawn(Sprite sprite, Vector2 position)
    {
        if (sprite == null) return;
        GameObject coin = new GameObject("CoinPop");
        coin.transform.position = position;
        SpriteRenderer renderer = coin.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 55;

        CoinPop pop = coin.AddComponent<CoinPop>();
        pop.velocity = new Vector2(Random.Range(-0.5f, 0.5f), 2.2f);
        pop.lifetime = Lifetime;
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

        lifetime -= Time.deltaTime;
        velocity.y -= 4f * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        if (lifetime <= 0f) Destroy(gameObject);
    }
}
