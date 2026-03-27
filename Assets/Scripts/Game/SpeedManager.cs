using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    [SerializeField] private float _initialSpeed = 1f;
    [SerializeField] private float _speedIncrement = 0.01f;
    [SerializeField] private float _timeInterval = 1.0f;
    
    private static SpeedManager _instance;

    private float speed = 1f;
    private float lastIncrementTime;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        speed = _initialSpeed;
        lastIncrementTime = Time.time;
    }

    void Update()
    {
        if (!GameManager.GetInstance().GamePauseCheck())
        {
            if (Time.time - lastIncrementTime >= _timeInterval)
            {
                speed += _speedIncrement;
                lastIncrementTime = Time.time;
            }
        }
        
    }

    public static SpeedManager GetInstance()
    {
        return _instance;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public void SetSpeed(float speedIn)
    {
        speed = speedIn;
    }

    public float GetInitialSpeed()
    {
        return _initialSpeed;
    }
}
