using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RuntimeDBManager : MonoBehaviour
{
    public static RuntimeDBManager Singleton;
    public string PlayerName;
    public int Level = 1;
    public int ZombiesSurvived;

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
    void Start()
    {
        if (PlayerPrefs.HasKey(PlayerPrefStrings.PLAYERNAME))
        {
            PlayerName = PlayerPrefs.GetString(PlayerPrefStrings.PLAYERNAME);

        }
        else
        {
            //Show a Panel to set Username
            MenuUI.Instance.ShowNamePanel();
        }

        if (PlayerPrefs.HasKey(PlayerPrefStrings.Level))
        {
            Level = PlayerPrefs.GetInt(PlayerPrefStrings.Level);
        }
        else
        {
            Level = 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    public void UpdateLevel()
    {
        Level++;
        PlayerPrefs.SetInt(PlayerPrefStrings.Level, Level);
    }

    public void UpdateUserName(string name)
    {
        PlayerName = name;
        PlayerPrefs.SetString(PlayerPrefStrings.PLAYERNAME, PlayerName);
    }
    public void UpdateZombies(int zombies)
    {
        ZombiesSurvived = zombies;
    }
}
