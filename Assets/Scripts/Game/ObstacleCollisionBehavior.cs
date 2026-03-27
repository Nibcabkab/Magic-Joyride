using UnityEngine;

public class ObstacleCollisionBehavior : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.GetInstance().ChangeState(GameManager.GameState.GameOver);
        }
    }
}
