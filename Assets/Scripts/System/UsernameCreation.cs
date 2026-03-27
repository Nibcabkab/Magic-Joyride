using TMPro;
using UnityEngine;

public class UsernameCreation : MonoBehaviour
{
    [SerializeField] private TMP_InputField _usernameInput;
    //[SerializeField] private GameObject _inputField;

    private DatabaseManager _databaseManager;
    private ScoreManager _scoreManager;
    private UIManager _uiManager;

    private void Start()
    {
        _databaseManager = DatabaseManager.GetInstance();
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _uiManager = FindFirstObjectByType<UIManager>();
    }

    public void SubmitUsername()
    {
        _databaseManager.UpdateCurrentEntry(
            _usernameInput.text,
            _scoreManager.GetHighScore(),
            _scoreManager.GetTotalCoins());
        _uiManager.ShowLeaderboardUI();
    }
}
