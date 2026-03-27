using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private float _currentScore;
    private float _highScore;
    private int _currentCoins;
    private int _totalCoins;

    private UIManager _uiManager;
    private DatabaseManager _databaseManager;

    private void Start()
    {
        _uiManager = GetComponent<UIManager>();
        _databaseManager = DatabaseManager.GetInstance();
        GameManager.GetInstance().resetEvent.AddListener(ResetCurrentRun);
    }

    private void Update()
    {
        if (!GameManager.GetInstance().GamePauseCheck())
        {
            _currentScore += SpeedManager.GetInstance().GetSpeed() * Time.deltaTime;
            _uiManager.UpdateCurrentScore(_currentScore);
        }
    }

    public float GetCurrentScore()
    {
        return _currentScore;
    }

    public void SetCurrentScore(float currentScore)
    {
        _currentScore = currentScore;
    }

    public float GetHighScore()
    {
        return _highScore;
    }

    public void CheckHighScore()
    {
        if (_currentScore > _highScore)
        {
            _highScore = _currentScore;
        }
    }

    public void UpdateScoresToDatabase()
    {
        _databaseManager.UpdateCurrentEntry(_databaseManager.GetDBUsername(), _highScore, _totalCoins);
    }

    public void UpdateScoresFromDatabase() 
    { 
        _highScore = _databaseManager.GetDBHighScore();
        _totalCoins = _databaseManager.GetDBCoinCount();
    }

    public void ResetCurrentRun()
    {
        SetCurrentScore(0);
        _uiManager?.UpdateCurrentScore(_currentScore);

        _currentCoins = 0;
        _uiManager.UpdateCoinCount(_currentCoins);
    }

    public void IncrementCoins()
    {
        _currentCoins += 1;
        _totalCoins += 1;
        _uiManager.UpdateCoinCount(_currentCoins);
    }

    public int GetCurrentCoins()
    {
        return _currentCoins;
    }

    public int GetTotalCoins()
    {
        return _totalCoins;
    }
}
