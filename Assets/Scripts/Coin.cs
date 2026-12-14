
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int scoreValue = 5;

    private SpriteRenderer[] sprites;
    private Collider2D[] coinColliders;
    private bool collected;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        coinColliders = GetComponentsInChildren<Collider2D>(true);
    }

    private void OnEnable()
    {
        collected = false;

        if (sprites != null)
        {
            foreach (SpriteRenderer sprite in sprites)
                sprite.enabled = true;
        }

        if (coinColliders != null)
        {
            foreach (Collider2D coinCollider in coinColliders)
                coinCollider.enabled = true;
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.IsRunning) return;

        transform.position += Vector3.left *
            GameManager.Instance.WorldSpeed * Time.deltaTime;

        if (transform.position.x < -14f)
        {
            HideCoin();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !GameManager.Instance.IsRunning) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.Instance.AddScore(scoreValue);
            HideCoin();
        }
    }

    private void HideCoin()
    {
        foreach (SpriteRenderer sprite in sprites)
            sprite.enabled = false;

        foreach (Collider2D coinCollider in coinColliders)
            coinCollider.enabled = false;
    }
}
