using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeaderboardCell : MonoBehaviour
{
    [SerializeField]
    private TMP_Text Rank;
    [SerializeField]
    private TMP_Text Name;
    [SerializeField]
    private TMP_Text Score;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetData(int rank, string name, int score)
    {
        SetRank(rank);
        SetName(name);
        SetScore(score);
    }

    private void SetRank(int rank)
    {
        Rank.text = rank.ToString();
    }

    private void SetName(string name)
    {

        Name.text = name;
    }

    private void SetScore(int score)
    {
        Score.text = score.ToString();
    }
}
