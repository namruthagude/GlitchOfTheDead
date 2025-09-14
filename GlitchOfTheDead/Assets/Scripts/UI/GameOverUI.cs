using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]
    TMP_Text text_Level;
    [SerializeField]
    TMP_Text text_Zombies;

    private void OnEnable()
    {
        text_Level.text = RuntimeDBManager.Singleton.Level.ToString();
        text_Zombies.text = RuntimeDBManager.Singleton.ZombiesSurvived.ToString();
    }
    public void OnLeaderboardClick()
    {
        LeaderboardManager.Singleton.ShowLeaderboard();
    }

    public void OnRestartClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnMainMenuClick()
    {
        SceneManager.LoadScene("Menu");
    }
}
