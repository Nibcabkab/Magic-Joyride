using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[System.Serializable]
public class LeaderboardData
{
    const string rootPath = "scores";
    static DatabaseReference dbRef;

    public Action<LeaderboardEntryData> onEntryAdded;
    public Action<Dictionary<string, object>> onEntryUpdated;
    public Action<string> onEntryRemoved;
    public Action<LeaderboardEntryData> onEntryRead;

    static public Action<LeaderboardData> onAllEntriesRead;
    static public Action<LeaderboardData> noLeaderboardFound;

    public Dictionary<string, object> scores;

    public LeaderboardData()
    {
        dbRef = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;
    }

    public LeaderboardData (Dictionary<string, object> rawLeaderboardObject)
    {
        dbRef = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;
        this.scores = rawLeaderboardObject;
        //scores = rawLeaderboardObject[rootPath] as Dictionary<string, object>;
    }
    
    public Dictionary<string, object> ToDictionary()
    {
        Dictionary<string, object> result = new Dictionary<string, object>();
        result[rootPath] = scores;
        return result;
    }

    public void AddEntry(string userID, string displayName, float highScore, int coins)
    {
        LeaderboardEntryData entry = new LeaderboardEntryData(displayName, highScore, coins);
        var json = JsonUtility.ToJson(entry);
        dbRef.Child(rootPath).Child(userID).SetRawJsonValueAsync(json);

        onEntryAdded?.Invoke(entry);
    }

    public void RemoveEntry(string userID)
    {
        dbRef.Child(rootPath).Child(userID).RemoveValueAsync();

        onEntryRemoved?.Invoke(userID);
    }

    public void UpdateEntry(string userID, string displayName, float highScore, int coins)
    {
        Dictionary<string, object> newEntries = new Dictionary<string, object>();
        newEntries.Add(userID, new LeaderboardEntryData(displayName, highScore, coins).ToDictionary());
        dbRef.Child(rootPath).UpdateChildrenAsync(newEntries);

        onEntryUpdated?.Invoke(newEntries);
    }

    public void GetEntry(string userID)
    {
        dbRef
            .Child(rootPath)
            .Child(userID)
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.Log("Failed to read score entry!");
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    if (snapshot != null)
                    {
                        onEntryRead?.Invoke(JsonUtility.FromJson<LeaderboardEntryData>(snapshot.GetRawJsonValue()));
                    }
                    else
                    {
                        Debug.LogWarning($"Warning: No entry found for used ID: {userID}!");
                    }
                }
            });
    }

    public static void GetAllEntries()
    {
        Debug.Log("Getting all leaderboard entries!");
        
        dbRef = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;

        if (dbRef != null)
        {
            dbRef
                .GetValueAsync()
                .ContinueWithOnMainThread(task =>
                {
                    if (task.IsFaulted)
                    {
                        Debug.Log("Failed to read db!");
                    }
                    else if (task.IsCompleted)
                    {
                        DataSnapshot snapshot = task.Result;
                        if (snapshot != null)
                        {
                            Debug.Log(snapshot.GetRawJsonValue());
                            onAllEntriesRead?.Invoke(JsonConvert.DeserializeObject<LeaderboardData>(snapshot.GetRawJsonValue()));
                        }
                        else
                        {
                            Debug.LogWarning($"Warning: Leaderboard is empty!");
                            noLeaderboardFound?.Invoke(new LeaderboardData());
                        }
                    }
                });
        }
    }
}

[System.Serializable]
public class LeaderboardFull
{
    public Dictionary<string, object> scores;


    public Dictionary<string, object> ToDictionary()
    {
        Dictionary<string, object> result = new Dictionary<string, object>();
        result["scores"] = scores;
        return result;
    }
}

[System.Serializable]
public class LeaderboardEntryData
{
    public string displayName;
    public float highScore;
    public int coins;

    public LeaderboardEntryData(string displayName, float highScore, int coins)
    {
        this.displayName = displayName;
        this.highScore = highScore;
        this.coins = coins;
    }

    public LeaderboardEntryData(Dictionary<string, object> rawLeaderboardData)
    {
        this.displayName = rawLeaderboardData["displayName"] as string;
        this.highScore = (float)rawLeaderboardData["highScore"];
        this.coins = (int)rawLeaderboardData["coins"];
    }

    public Dictionary<string, object> ToDictionary()
    {
        Dictionary<string, object> result = new Dictionary<string, object>();
        result["displayName"] = displayName;
        result["highScore"] = highScore;
        result["coins"] = coins;
        return result;
    }
}

public class Leaderboard : MonoBehaviour
{
    LeaderboardFull data;
    
    public RectTransform content;
    public GameObject entryPrefab;

    string rootPath = "scores";

    private bool _leaderboardLoaded = false;

    DatabaseReference dbRef;


    void Start()
    {
        dbRef = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;

        //Functions using the LeaderboardData class
        //LeaderboardData.onAllEntriesRead += LoadLeaderboardData;
        //LeaderboardData.noLeaderboardFound += CreateNewLeaderboard;
        //LeaderboardData.GetAllEntries();

        //ReadFullLeaderboard();
    }

    public Task ReadFullLeaderboard()
    {
        if (_leaderboardLoaded)
        {
            return null;
        }
        
        dbRef = FirebaseDatabase.GetInstance("https://magic-joyride-default-rtdb.firebaseio.com/").RootReference;

        return dbRef
            .GetValueAsync()
            .ContinueWithOnMainThread(task => {
                if (task.IsFaulted)
                {
                    Debug.Log("Failed to read scoreboard!");
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    LeaderboardFull test = JsonConvert.DeserializeObject<LeaderboardFull>(snapshot.GetRawJsonValue());
                    if (test != null)
                    {
                        Debug.Log(test.scores == null);
                        Debug.Log(test.scores.Count);
                    }

                    LoadLeaderboardFromSnapshot(snapshot);
                    //LoadLeaderboardData(test);
                }
            });
    }

    public void AddEntry(string entryName, float entryScore)
    {
        Debug.Log($"Adding entry to leaderboard: {entryName} {entryScore}");
        GameObject entryInstance = Instantiate(entryPrefab, content);
        Debug.Log("Entry instantiated");
        entryInstance.GetComponent<LeaderboardEntry>().SetData(entryName, entryScore);
        Debug.Log("Entry data set");
    }

    private void LoadLeaderboardFromSnapshot(DataSnapshot snapshot)
    {
        List<LeaderboardEntryData> leaderboardEntryList = new List<LeaderboardEntryData>();
        
        foreach (DataSnapshot childSnapshot in snapshot.Child("scores").Children)
        {
            //Get entry data from each child
            string displayName = childSnapshot.Child("displayName").Value.ToString();
            float highScore = float.Parse(childSnapshot.Child("highScore").Value.ToString());
            int coins = int.Parse(childSnapshot.Child("coins").Value.ToString());

            //Create list of entries
            leaderboardEntryList.Add(new LeaderboardEntryData(displayName, highScore, coins));
        }

        //Sort list of entries by highScore and add to Leaderboard
        foreach (LeaderboardEntryData leaderboardEntryData in SortLeaderboardEntryList(leaderboardEntryList))
        {
            AddEntry(leaderboardEntryData.displayName, leaderboardEntryData.highScore);
        }

        _leaderboardLoaded = true;
    }

    private List<LeaderboardEntryData> SortLeaderboardEntryList(List<LeaderboardEntryData> listIn)
    {
        listIn = listIn.OrderByDescending(entry => entry.highScore).ToList();
        return listIn;
    }

    public void ResetLeaderboard()
    {
        foreach (Transform child in content.transform)
        {
            GameObject.Destroy(child.gameObject);
        }

        _leaderboardLoaded = false;
    }

    private void LoadLeaderboardData(LeaderboardFull dat)
    {
        Debug.Log($"Data found! {dat.scores.ToString()}");

        data = dat;
        
        foreach (var entry in data.scores)
        {
            Debug.Log("Loading leaderboard entry!");
            Debug.Log(entry.ToString());

            //string leaderboardEntry = JsonConvert.DeserializeObject<string>((string)entry.Value);

            //var test = JsonConvert.SerializeObject(entry);
            //Debug.Log(JsonConvert.DeserializeObject<LeaderboardEntryData>((string)entry.Value));
            LeaderboardEntryData leaderboardEntry = JsonConvert.DeserializeObject<LeaderboardEntryData>((string)entry.Value);
            //LeaderboardEntryData leaderboardEntry = new LeaderboardEntryData(JsonConvert.DeserializeObject<Dictionary<string, object>>((string)entry.Value));

            Debug.Log(leaderboardEntry.displayName);

            //AddEntry(leaderboardEntry.displayName, leaderboardEntry.highScore);
            AddEntry("Name", 0);
        }
    }

    private void CreateNewLeaderboard(LeaderboardFull dat)
    {
        Debug.Log("Creating new leaderboard!");

        data = dat;

        Debug.Log(data.ToDictionary());
    }
}
