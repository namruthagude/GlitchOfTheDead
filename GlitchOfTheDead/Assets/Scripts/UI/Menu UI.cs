using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public static MenuUI Instance;
    [SerializeField]
    private GameObject go_StartPanel;
    [SerializeField]
    private GameObject go_NamePanel;
    [SerializeField]
    private GameObject go_SettingsPanel;
    [SerializeField]
    private GameObject go_LeaderboardPanel;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        ShowStartPanel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void TurnOffAllPanels()
    {
        go_StartPanel.SetActive(false);
        go_NamePanel.SetActive(false);
        go_SettingsPanel.SetActive(false);
        
    }

    public void ShowStartPanel()
    {
        TurnOffAllPanels();
        go_StartPanel.SetActive(true);
    }

    public void ShowNamePanel()
    {
       // TurnOffAllPanels();
        go_NamePanel.SetActive(true);
    }

    public void HideNamePanel()
    {
        go_NamePanel.SetActive(false);
    }
    public void ShowSettingsPanel()
    {

        TurnOffAllPanels();
        go_SettingsPanel.SetActive(true);
    }
    public void ShowLeaderboardPanel()
    {
        LeaderboardManager.Singleton.ShowLeaderboard();
    }
}
