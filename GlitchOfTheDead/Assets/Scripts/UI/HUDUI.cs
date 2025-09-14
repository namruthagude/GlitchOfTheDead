using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUDUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text_Level;
    [SerializeField]
    private TMP_Text text_NoOfZombies;
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnLevelEnded += Game_OnLevelEnded;
        GameManager.Instance.OnZombieSurvived += Game_OnZombieSurvived;
        UpdateLevel();
    }

    private void Game_OnZombieSurvived(int value)
    {
       UpdateZombies(value);
    }

    private void Game_OnLevelEnded()
    {
        UpdateLevel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateLevel()
    {
        text_Level.text = RuntimeDBManager.Singleton.Level.ToString();

    }

    private void UpdateZombies(int value)
    {
        text_NoOfZombies.text = value.ToString();
    }
}
