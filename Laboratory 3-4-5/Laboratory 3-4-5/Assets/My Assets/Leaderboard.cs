using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class Leaderboard : MonoBehaviour
{
    private const string ApiUrl = "https://jsonplaceholder.typicode.com/users";

    public GameObject leaderboardEntryUIPrefab, requestButton;
    public Transform contentParent;

    public void FetchDataButtonClick()
    {
        StartCoroutine(FetchLeaderboardData(ApiUrl));
    }

    IEnumerator FetchLeaderboardData(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + webRequest.error);
            }
            else
            {
                string jsonText = webRequest.downloadHandler.text;
                DisplayLeaderboardInUI(jsonText);
            }
        }
    }

    private void DisplayLeaderboardInUI(string jsonString)
    {
        if (requestButton != null) requestButton.SetActive(false);

        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        GameObject headerUIObject = Instantiate(leaderboardEntryUIPrefab, contentParent);
    
        SetEntryText(headerUIObject, "Pos", "Name", "Score");

        string wrappedJson = "{\"users\":" + jsonString + "}";
        
        UserListWrapper dataWrapper = JsonUtility.FromJson<UserListWrapper>(wrappedJson);

        foreach (var user in dataWrapper.users)
        {
            GameObject entryUIObject = Instantiate(leaderboardEntryUIPrefab, contentParent);
            
            int randomScore = Random.Range(100, 2000); 

            SetEntryText(entryUIObject, user.id.ToString(), user.username, randomScore.ToString());
        }
    }

    private void SetEntryText(GameObject obj, string pos, string name, string score)
    {
        TMP_Text posText = obj.transform.Find("Position")?.GetComponent<TMP_Text>();
        TMP_Text nameText = obj.transform.Find("Name")?.GetComponent<TMP_Text>();
        TMP_Text scoreText = obj.transform.Find("Score")?.GetComponent<TMP_Text>();

        if (posText != null) posText.text = pos;
        if (nameText != null) nameText.text = name;
        if (scoreText != null) scoreText.text = score;
    }
}

[System.Serializable]
public class UserListWrapper
{
    public MockUser[] users;
}

[System.Serializable]
public class MockUser
{
    public int id;
    public string name;
    public string username;
    public string email;
}