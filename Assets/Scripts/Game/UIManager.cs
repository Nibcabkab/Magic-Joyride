using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _currentScoreText;
    [SerializeField] private Canvas _startMenuCanvas;
    [SerializeField] private Canvas _inGameUICanvas;
    [SerializeField] private Canvas _pauseGameCanvas;

    [Header("Game Over UI Elements")]
    [SerializeField] private Canvas _gameOverCanvas;
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _highScoreText;
    [SerializeField] private TMP_Text _coinCountText;

    [Header("Leaderboard UI Elements")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _createUsernamePanel;
    [SerializeField] private GameObject _leaderboardPanel;
    [SerializeField] private Leaderboard _leaderboard;

    private ScoreManager _scoreManager;
    private AdsManager _adsManager;

    private void Start()
    {
        _adsManager = FindFirstObjectByType<AdsManager>();
        _scoreManager = GetComponent<ScoreManager>();
        SetScreenRotation();
    }

    private void SetScreenRotation()
    {
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }

    public void UpdateCurrentScore(float score)
    {
        _currentScoreText.text = $"Distance: {Mathf.Round(score)}";
    }

    public void UpdateCoinCount(int coinCount)
    {
        _coinCountText.text = coinCount.ToString();
    }
    
    public void StartGameUI()
    {
        _startMenuCanvas.GetComponent<Animator>().SetBool("Activated", true);
        _inGameUICanvas.enabled = true;
    }

    public void ResetGameUI()
    {
        Debug.Log("Resetting UI");
        _startMenuCanvas.enabled = true;
        _startMenuCanvas.GetComponent<Animator>().SetBool("Activated", false);
        HideInGameUI();
        HideGameOverUI();
        HidePauseGameUI();
    }

    public void HideInGameUI()
    {
        _inGameUICanvas.enabled = false;
    }

    public void ShowPauseGameUI()
    {
        _pauseGameCanvas.enabled = true;
    }

    public void HidePauseGameUI()
    {
        _pauseGameCanvas.enabled = false;
    }

    public void ShowGameOverUI()
    {
        _finalScoreText.text = $"Distance Traveled: {Mathf.Round(_scoreManager.GetCurrentScore())}";
        _scoreManager.CheckHighScore();
        _highScoreText.text = $"High Score: {Mathf.Round(_scoreManager.GetHighScore())}";

        _gameOverCanvas.enabled = true;
    }

    public void HideGameOverUI()
    {
        _gameOverCanvas.enabled = false;
    }

    public void ShowLeaderboardUI()
    {
        _gameOverPanel.SetActive(false);
        if (DatabaseManager.GetInstance().GetDBUsername() == "Default User")
        {
            _createUsernamePanel.SetActive(true);
        }
        else
        {
            _createUsernamePanel.SetActive(false);
            _leaderboardPanel.SetActive(true);
            _leaderboard.ReadFullLeaderboard();
        }
    }

    public void CloseLeaderboardUI()
    {
        _createUsernamePanel?.SetActive(false);
        _leaderboardPanel?.SetActive(false);
        _leaderboard.ResetLeaderboard();

        _gameOverPanel.SetActive(true);
    }
}
