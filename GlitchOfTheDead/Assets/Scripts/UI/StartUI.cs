using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartUI : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPlayButtonClicked()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnLeaderboardClicked()
    {
        LeaderboardManager.Singleton.ShowLeaderboard();
    }

    public void OnSettingsClicked()
    {
        AudioManager.Singleton.ShowSettingsUI();
    }
}
