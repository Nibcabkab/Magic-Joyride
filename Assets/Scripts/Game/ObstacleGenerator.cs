using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] _obstacles;

    private GameObject _previousObstacle;
    private GameObject _currentObstacle;

    private float _spacing;

    void Start()
    {
        GenerateObstacle(_obstacles[Random.Range(0, _obstacles.Length)]);
        GameManager.GetInstance().resetEvent.AddListener(ResetObstacles);
    }

    void Update()
    {
        if (_spacing <= 0)
        {
            GenerateObstacle(_obstacles[Random.Range(0, _obstacles.Length)]);
        }
        _spacing -= SpeedManager.GetInstance().GetSpeed() * Time.deltaTime;
    }

    private void GenerateObstacle(GameObject obstacle)
    {
        _previousObstacle = _currentObstacle;
        _currentObstacle = Instantiate(obstacle, this.transform);
        Spawnable obstacleSettings = _currentObstacle.GetComponent<Spawnable>();
        _currentObstacle.transform.position = new Vector3(transform.position.x, Mathf.Round(Random.Range(obstacleSettings.GetMinYPos(), obstacleSettings.GetMaxYPos()) * 2) / 2, 0);

        _spacing += Random.Range(obstacleSettings.GetMinSpawnableSpacing(), obstacleSettings.GetMaxSpawnableSpacing());
    }

    public void ResetObstacles()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        _spacing = 0;
    }
}
