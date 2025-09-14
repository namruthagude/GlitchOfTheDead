using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField]
    private GameObject go_GameOverUI;
    [SerializeField]
    private GameObject go_HUDUI;
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnGameOver += Game_OnGameOver;
        GameManager.Instance.OnGamePlaying += Game_OnGamePlaying;
        ShowHUDUI();
    }

    private void Game_OnGamePlaying()
    {
        ShowHUDUI();
    }

    private void Game_OnGameOver()
    {
        ShowGameOverUI();
    }

    private void TurnOffAllPanels()
    {
        go_GameOverUI.SetActive(false);
        go_HUDUI.SetActive(false);
    }

    private void ShowGameOverUI()
    {
        TurnOffAllPanels();
        go_GameOverUI.SetActive(true);
    }

    private  void ShowHUDUI()
    {

        TurnOffAllPanels();
        go_HUDUI.SetActive(true);
    }
}
