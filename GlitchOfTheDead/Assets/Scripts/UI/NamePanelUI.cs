using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NamePanelUI : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField input_name;
    // Start is called before the first frame update
    void Start()
    {
        input_name.text = GeneratePlayerName();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private string GeneratePlayerName()
    {
        string name = "Guest" + Random.Range(1000, 9999).ToString();
        return name;
    }

    public void OnSaveClicked()
    {
        RuntimeDBManager.Singleton.UpdateUserName(input_name.text);
        MenuUI.Instance.HideNamePanel();
        LeaderboardManager.Singleton.SaveScore(0);
    }
}
