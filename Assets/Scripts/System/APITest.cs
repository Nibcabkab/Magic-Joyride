using UnityEngine;
using UnityEngine.Networking;

public class APITestData
{
    public string[] categories;
    public string created_at;
    public string icon_url;
    public string id;
    public string updated_at;
    public string url;
    public string value;
}

public class APITest : MonoBehaviour
{
    UnityWebRequest request;
    bool printed = false;
    void Start()
    {
        request = UnityWebRequest.Get("https://api.chucknorris.io/jokes/random");
        request.SendWebRequest();
        
    }

    private void Update()
    {
        if (request != null && request.isDone) {
            if (!printed)
            {
                APITestData test_data = JsonUtility.FromJson<APITestData>(request.downloadHandler.text);
                Debug.Log(test_data.value);
                printed = true;
            }
        }
    }
}
