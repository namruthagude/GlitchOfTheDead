using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderboardUI : MonoBehaviour
{
    [SerializeField]
    private List<LeaderboardCell> top10Scores = new List<LeaderboardCell>();
    [SerializeField]
    private LeaderboardCell myscore;
    // Start is called before the first frame update
    void Start()
    {
        TurnOffAllCells();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateTopScores(int index, int rank, string playerName, int score)
    {
        top10Scores[index].gameObject.SetActive(true);
        top10Scores[index].SetData(rank, playerName, score);
    }

    public void UpdatePlayerScore(int rank, string playerName, int score)
    {
        myscore.SetData(rank, playerName, score);
    }

    public void HideLeaderboard()
    {
        LeaderboardManager.Singleton.HideLeaderboard();
    }

    private void TurnOffAllCells()
    {
        foreach (var cell in top10Scores)
        {
            cell.gameObject.SetActive(false);
        }
    }
}
