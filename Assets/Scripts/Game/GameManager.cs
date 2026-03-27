using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public UnityEvent resetEvent;
    public enum GameState
    {
        GameSetup,
        GameStartIdle,
        IntroCutscene,
        GameInProgress,
        GamePaused,
        GameOver,
        GameEnd
    }

    private static GameManager _instance;

    private SpeedManager _speedManager;
    private UIManager _uiManager;
    private AdsManager _adsManager;
    private ScoreManager _scoreManager;
    private GameState _currentState;
    private bool _isInputActive = true;
    private bool _gameIsPaused = false;
    private float _lastSpeed;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public static GameManager GetInstance()
    {
        return _instance;
    }

    public bool IsInputActive()
    {
        return _isInputActive;
    }

    private void Start()
    {
        _speedManager = SpeedManager.GetInstance();
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _uiManager = FindFirstObjectByType<UIManager>();
        _adsManager = FindFirstObjectByType<AdsManager>();
        ChangeState(GameState.GameSetup);
    }

    public void ChangeState(GameState state)
    {
        _currentState = state;

        switch (_currentState)
        {
            case GameState.GameSetup:
                GameSetup();
                break;
            case GameState.GameStartIdle:
                GameStartIdle();
                break;
            case GameState.GameInProgress:
                GameInProgress();
                break;
            case GameState.GamePaused:
                GamePaused();
                break;
            case GameState.GameOver:
                GameOver();
                break;
            case GameState.GameEnd:
                GameEnd();
                break;
            default:
                Debug.LogError("Error! No valid state!");
                break;
        }
    }

    #region Game States
    private void GameSetup()
    {
        Debug.Log("Setting up game state");
        resetEvent.Invoke();
        Time.timeScale = 1.0f;
        _lastSpeed = _speedManager.GetInitialSpeed();
        _speedManager.SetSpeed(0);
        _isInputActive = true;
        ChangeState(GameState.GameStartIdle);
    }

    private void GameStartIdle()
    {
        Debug.Log("Start Menu is Active");
        _gameIsPaused = true;
    }

    private void GameInProgress()
    {
        Debug.Log("Game is now running");

        _isInputActive = true;
        _gameIsPaused = false;
        Time.timeScale = 1.0f;
        _speedManager.SetSpeed(_lastSpeed);
        _uiManager.HidePauseGameUI();
        _uiManager.HideGameOverUI();
    }

    private void GamePaused()
    {
        Debug.Log("Game is paused");

        _isInputActive = false;
        _gameIsPaused = true;
        Time.timeScale = 0;
        _lastSpeed = _speedManager.GetSpeed();
        _speedManager.SetSpeed(0);

        _uiManager.ShowPauseGameUI();
    }

    private void GameOver()
    {
        _isInputActive = false;
        _gameIsPaused = true;
        Time.timeScale = 0;
        _lastSpeed = _speedManager.GetSpeed();
        _speedManager.SetSpeed(0);

        _uiManager.ShowGameOverUI();
        _scoreManager.UpdateScoresToDatabase();
        
        Debug.Log("Game Over, player has died");
    }
    private void GameEnd()
    {
        Debug.Log("Game end state");
    }
    #endregion

    public void StartGame()
    {
        _uiManager.StartGameUI();
        _gameIsPaused = false;
        ChangeState(GameState.GameInProgress);
    }

    public void PauseGame()
    {
        ChangeState(GameState.GamePaused);
    }

    public void ResumeGame()
    {
        ChangeState(GameState.GameInProgress);
    }

    public void ContinueGame()
    {
        if (!_adsManager.GetAdPlayed())
        {
            _adsManager.PlayRewardAd();
        }

        //ResumeGame();
        //PauseGame();
        _adsManager.ResetAds();
    }

    public void ResetGame()
    {
        ChangeState(GameState.GameSetup);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game!");
        //EditorApplication.ExitPlaymode();
        //Application.Quit();
        _uiManager.ResetGameUI();
        _adsManager.ResetAds();
        ChangeState(GameState.GameSetup);
    }

    public bool GamePauseCheck()
    {
        return _gameIsPaused;
    }
}
