using Firebase.Database;
using Firebase.Extensions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class UserIDData
{
    public string userID;
}

public class DatabaseManager : MonoBehaviour
{
    const string rootPath = "scores";
    const string TestUserID = "testID";
    const string TestUserDisplayName = "Nick";
    const float TestUserHighScore = 1000;
    const int TestUserCoins = 10;

    
    public LeaderboardEntryData _currentPlayerEntry;

    private ScoreManager _scoreManager;
    private DatabaseReference _databaseReference;
    private string _currentUserID = "null";
    private bool _userIDCreated = false;

    private static DatabaseManager _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public static DatabaseManager GetInstance()
    {
        return _instance;
    }

    void Start()
    {
        _scoreManager = FindFirstObjectByType<ScoreManager>();
        _databaseReference = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;
        CheckForUserID();

        //CreateNewEntry(TestUserID, TestUserDisplayName, TestUserHighScore, TestUserCoins);
        //StartCoroutine(ReadScoreEntry(_currentUserID));
        //StartCoroutine(ReadDisplayNameEntry(_currentUserID));
        //StartCoroutine(ReadCoinsEntry(_currentUserID));
        //UpdateEntry(TestUserID, "John", 9999, 99);
    }

    private void CheckForUserID()
    {
        if (!PlayerPrefs.HasKey("UserID"))
        {
            Debug.Log("No UUID found, creating new db entry for user!");
            StartCoroutine(CreateUserID());
        }
        else
        {
            Debug.Log("UUID found!");
            _currentUserID = PlayerPrefs.GetString("UserID");
            ReadUserEntryFromDatabase(_currentUserID);
        }
        Debug.Log(_currentUserID);
    }

    private IEnumerator CreateUserID()
    {
        UnityWebRequest request = UnityWebRequest.Get("https://collect.analytics.unity3d.com/api/analytics/collect/v1/uuid");
        request.SendWebRequest();

        while (!request.isDone)
        {
            yield return new WaitForSeconds(0.2f);
        }

        if (request != null && request.isDone)
        {
            if (!_userIDCreated)
            {
                UserIDData user_data = JsonUtility.FromJson<UserIDData>(request.downloadHandler.text);
                _currentUserID = user_data.userID;
                Debug.Log($"New UUID created: {_currentUserID}");
                _userIDCreated = true;
                CreateNewEntry(_currentUserID, "Default User", 0, 0);
            }
        }
    }

    public string GetCurrentUserID()
    {
        return _currentUserID;
    }

    private void CreateNewEntry(string userID, string displayName, float highScore, int coins)
    {
        LeaderboardEntryData entryData = new LeaderboardEntryData(displayName, highScore, coins);
        var jsonData = JsonUtility.ToJson(entryData);
        _databaseReference.Child(rootPath).Child(userID).SetRawJsonValueAsync(jsonData);
        _currentPlayerEntry = entryData;
    }

    public void UpdateCurrentEntry(string displayName, float highScore, int coins)
    {
        Dictionary<string, object> newEntries = new Dictionary<string, object>();
        newEntries.Add(_currentUserID, new LeaderboardEntryData(displayName, highScore, coins).ToDictionary());
        _databaseReference.Child(rootPath).UpdateChildrenAsync(newEntries);
        _currentPlayerEntry = new LeaderboardEntryData(displayName, highScore, coins);
    }

    public void ReadUserEntryFromDatabase(string userID)
    {
        Debug.Log("Reading user data from db!");
        _databaseReference
            .Child(rootPath)
            .Child(userID)
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.Log("Failed to read entry!");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                _currentPlayerEntry = JsonUtility.FromJson<LeaderboardEntryData>(snapshot.GetRawJsonValue());
                _scoreManager.UpdateScoresFromDatabase();
            }
        });
    }
    /*
    private IEnumerator ReadScoreEntry(string userID)
    {
        var databaseTask = ReadUserEntryFromDatabase(userID);
        while (databaseTask.IsCompleted == false)
        {
            yield return new WaitForSeconds(0.2f);
        }
        if (_currentPlayerEntry != null )
        {
            Debug.Log(_currentPlayerEntry.highScore);
        }
    }

    private IEnumerator ReadCoinsEntry(string userID)
    {
        var databaseTask = ReadUserEntryFromDatabase(userID);
        while (databaseTask.IsCompleted == false)
        {
            yield return new WaitForSeconds(0.2f);
        }
        if (_currentPlayerEntry != null)
        {
            Debug.Log(_currentPlayerEntry.coins);
        }
    }

    private IEnumerator ReadDisplayNameEntry(string userID)
    {
        var databaseTask = ReadUserEntryFromDatabase(userID);
        while (databaseTask.IsCompleted == false)
        {
            yield return new WaitForSeconds(0.2f);
        }
        if (_currentPlayerEntry != null)
        {
            Debug.Log(_currentPlayerEntry.displayName);
            //yield return _currentEntry.displayName;
        }
    }
    */

    public string GetDBUsername()
    {
        return _currentPlayerEntry.displayName;
    }

    public float GetDBHighScore()
    {
        return _currentPlayerEntry.highScore;
    }

    public int GetDBCoinCount()
    {
        return _currentPlayerEntry.coins;
    }
}
