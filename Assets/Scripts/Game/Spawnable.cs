using UnityEngine;

public class Spawnable : MonoBehaviour
{
    [SerializeField] private float _minYPos;
    [SerializeField] private float _maxYPos;
    //[SerializeField] public float _minObstacleScaleY;
    //[SerializeField] public float _maxObstacleScaleY;
    [SerializeField] private float _minSpawnableSpacing;
    [SerializeField] private float _maxSpawnableSpacing;
    [SerializeField] private float _length;

    void Update()
    {
        transform.position += Vector3.left * SpeedManager.GetInstance().GetSpeed() * Time.deltaTime;
        CheckPosition();
    }

    private void CheckPosition()
    {
        if (transform.position.x + _length <= -15)
        {
            Destroy(gameObject);
        }
    }

    public float GetMinYPos()
    {
        return _minYPos;
    }

    public float GetMaxYPos()
    {
        return _maxYPos;
    }

    public float GetMinSpawnableSpacing()
    {
        return _minSpawnableSpacing;
    }

    public float GetMaxSpawnableSpacing()
    {
        return _maxSpawnableSpacing;
    }
}
