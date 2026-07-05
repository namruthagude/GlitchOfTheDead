using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Core;
using System;
using Newtonsoft.Json;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Singleton;

    public const string LeaderboardName = "ZombieSurvival";

    [SerializeField]
    private GameObject go_leaderboard;
    [SerializeField]
    private LeaderboardUI LeaderboardUI;

    private void Awake()
    {
        if(Singleton == null)
        {
            Singleton = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    // Start is called before the first frame update
    async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            Debug.Log("Player signedin ");
            GetPlayerScore();
            AuthenticationService.Instance.SignInFailed += Player_SignInFailed;
            AuthenticationService.Instance.SignedIn += Player_SignedIn;


        }
        catch(AuthenticationException exp)
        {

        }
    }

    private void Player_SignedIn()
    {
        Debug.Log("Player signedin ");
        
    }

    private void Player_SignInFailed(RequestFailedException obj)
    {
        Debug.Log("Player signin failed");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowLeaderboard()
    {
        go_leaderboard.SetActive(true);
    }

    public void HideLeaderboard()
    {
        go_leaderboard.SetActive(false);
    }

    public async void SaveScore(int score)
    {
        Debug.Log("Saving score");
        try
        {
            var metadata = new PlayerMetaData()
            {
                PlayerName = RuntimeDBManager.Singleton.PlayerName
            };
            var options = new AddPlayerScoreOptions
            {
                Metadata = metadata
            };


            var response = await LeaderboardsService.Instance.AddPlayerScoreAsync(LeaderboardName, score, options);
            Debug.Log("Score Submitted");
        }
        catch(Exception ex)
        {
            Debug.LogException(ex);
        }
        GetPlayerScore();
    }

    public async void GetTop10Scores()
    {
        try
        {
            var option = new GetScoresOptions()
            {
                Limit = 10,
                IncludeMetadata = true
            };
            var response = await LeaderboardsService.Instance.GetScoresAsync(LeaderboardName, option);
            for(int i = 0; i< response.Results.Count; i++)
            {
                string playerName;
                if (response.Results[i].Metadata == null)
                {
                    playerName = response.Results[i].PlayerName;
                }
                else
                {
                    
                    PlayerMetaData data = JsonConvert.DeserializeObject<PlayerMetaData>(response.Results[i].Metadata);
                    playerName = data.PlayerName.ToString();
                }
                LeaderboardUI.UpdateTopScores(i, response.Results[i].Rank + 1, playerName, (int)response.Results[i].Score);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Exception" + ex.Message);
        }

       // GetPlayerScore();
    }

    public async void GetPlayerScore()
    {
        try
        {
            var response = await LeaderboardsService.Instance.GetPlayerScoreAsync(LeaderboardName);
            if (response != null)
            {
                string playerName;
                if (response.Metadata == null)
                {
                    playerName = RuntimeDBManager.Singleton.PlayerName;
                }
                else
                {
                    Debug.Log(response.Metadata);
                    Debug.Log(response.PlayerId);
                    Dictionary<string, object> dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(response.Metadata);
                    playerName = dict["PlayerName"].ToString();
                }

                playerName += " (You)";

                LeaderboardUI.UpdatePlayerScore(response.Rank + 1, playerName, (int)response.Score);
                Debug.Log("Updated playerscore");
            }
        }
        catch (Exception ex)
        {
            SaveScore(0);
            
        }
        
       
        GetTop10Scores();
    }
}

[System.Serializable]
public class PlayerMetaData
{
    public string PlayerName;
}
