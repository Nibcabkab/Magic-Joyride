using UnityEngine;

public class CoinCollisionBehavior : MonoBehaviour
{
    private ScoreManager _scoreManager;

    private void Start()
    {
        _scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _scoreManager.IncrementCoins();
            Destroy(gameObject);
        }
    }
}
