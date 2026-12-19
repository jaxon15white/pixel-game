using UnityEngine;

/// <summary>
/// Something left on the ground (Q13, Q3): a healing heart, a small bag of
/// tokens, or the Darkling Key from a boss. Touch it to collect; drops
/// disappear after a while, keys wait forever.
/// </summary>
public class Pickup : MonoBehaviour
{
    public enum Type { Heart, Tokens, Key }

    private const float Lifetime = 10f;
    private const float CollectRange = 0.55f;

    private Type type;
    private int tokenAmount;
    private float lifetime;
    private float bobSeed;

    public static void Spawn(Type type, Vector2 position, Sprite sprite, int tokenAmount)
    {
        if (sprite == null) return;
        GameObject drop = new GameObject(type + "Pickup");
        drop.transform.position = position;
        SpriteRenderer renderer = drop.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        if (type == Type.Heart) renderer.color = new Color(1f, 0.4f, 0.45f);
        renderer.sortingOrder = 50;

        Pickup pickup = drop.AddComponent<Pickup>();
        pickup.type = type;
        pickup.tokenAmount = tokenAmount;
        pickup.lifetime = type == Type.Key ? float.MaxValue : Lifetime;
        pickup.bobSeed = Random.value * 10f;
    }

    private void Update()
    {
        if (GameState.GameplayPaused) return;

        lifetime -= Time.deltaTime;
        transform.position += new Vector3(0f, Mathf.Sin(Time.time * 4f + bobSeed) * 0.15f * Time.deltaTime, 0f);
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Transform hero = GameState.HeroTransform;
        if (hero != null && Vector2.Distance(transform.position, hero.position) <= CollectRange)
        {
            if (type == Type.Heart)
            {
                Hero heroVitals = hero.GetComponent<Hero>();
                if (heroVitals != null) heroVitals.Heal(1);
            }
            else if (type == Type.Key)
            {
                GameState.SetFlag("woods_key");
                SaveSystem.Save(GameState.CurrentSlot);
                GameState.ShowMessage("The Darkling Key! The road east is yours.");
            }
            else
            {
                GameState.Tokens += tokenAmount;
            }
            Destroy(gameObject);
        }
    }
}
