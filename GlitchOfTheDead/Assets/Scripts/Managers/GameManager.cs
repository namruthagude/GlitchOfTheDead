using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    #region Events
    public event Action OnGameOver;
    public event Action OnGamePlaying;
    public event Action OnLevelEnded;
    public event Action<int> OnZombieSurvived;
    public event Action OnControlsInverted;
    public event Action OnCameraGlitched;
    public event Action OnNormalControls;
    public event Action OnPlayerSpeedIncreased;
    public event Action OnPlayerSpeedDecreased;
    public event Action OnZombieRelived;
    public event Action OnZombieDied;
    public event Action OnZombieSpeedIncreased;
    public event Action OnZombieSpeedDecreased;
    public event Action OnResettingRandomBugs;
    #endregion


    private int numberOfZombiesSpawned;
    private int numberofZombiesSurvived;
    public enum GameState
    {
        None,
        Playing,
        GameOver
    }

    public enum LevelBugs
    {
        None = 0,
        GCamera = 1,
        IControls = 2,
        Both
    }

    public enum RandomBugs
    {
        None = 0,
        ISpeed = 1,
        DSpeed = 2,
        LZombie = 3,
        KZombie = 4,
        IZombieSpeed = 5,
        DZombieSpeed = 6,
    }

    public LevelBugs levelBugs;
    public RandomBugs randomBugs;
    private GameState state;
    private void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
        UpdateGameState(GameState.Playing);
        ChooseLevlBugs();
        ChooseRandomBugs();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateGameState(GameState state)
    {
        this.state = state;
        ManageGameStates(state);
    }

    private void ManageGameStates(GameState state)
    {
        switch (state)
        {
            case GameState.Playing:
                //AudioManager.Singleton.PlayGameMusic();
                OnGamePlaying?.Invoke();
                break;
            case GameState.GameOver:
                RuntimeDBManager.Singleton.UpdateZombies(numberofZombiesSurvived);
                //AudioManager.Singleton.StopGameMusic();
                AudioManager.Singleton.PlayOneShotSFX(AudioManager.Singleton.clip_gameover);
                OnGameOver?.Invoke();
                LeaderboardManager.Singleton.SaveScore(numberofZombiesSurvived);
                LeaderboardManager.Singleton.GetPlayerScore();
                break;
        }
    }

    public void UpdateNumberZombiesSpawned(int level)
    {
        numberOfZombiesSpawned = level;
    }

    public void UpdateZombiesSurvived()
    {
        numberofZombiesSurvived++;
        OnZombieSurvived?.Invoke(numberofZombiesSurvived);
        numberOfZombiesSpawned --;
        if(numberOfZombiesSpawned <= 0)
        {
            //Level ended spawn Zombies again
            RuntimeDBManager.Singleton.UpdateLevel();
            OnLevelEnded?.Invoke();
            ChooseLevlBugs();
        }
    }

    public void ChooseLevlBugs()
    {
        int count = System.Enum.GetNames(typeof(LevelBugs)).Length;
        if(RuntimeDBManager.Singleton.Level > 15)
        {
            int val = UnityEngine.Random.Range(0, count);
            levelBugs = (LevelBugs)val;
        }
        else if(RuntimeDBManager.Singleton.Level > 10)
        {
            int val = UnityEngine.Random.Range(0, count - 1);
            levelBugs = (LevelBugs)val;
        }
        else if(RuntimeDBManager.Singleton.Level > 5)
        {
            int val = UnityEngine.Random.Range(0, count-2);
            levelBugs = (LevelBugs)val;
        }
        else
        {
            levelBugs = LevelBugs.None;
        }

        ManageLevelBugs(levelBugs);
    }

    public void ManageLevelBugs(LevelBugs levelBugs)
    {
        switch (levelBugs)
        {
            case LevelBugs.None:
                OnNormalControls?.Invoke();
                break;
            case LevelBugs.GCamera:
                OnNormalControls?.Invoke();
                OnCameraGlitched?.Invoke();
                break;
            case LevelBugs.IControls:
                OnControlsInverted?.Invoke(); break;
            case LevelBugs.Both:
                OnCameraGlitched?.Invoke();
                OnControlsInverted?.Invoke();
                break;

        }
    }

    public void ChooseRandomBugs()
    {
        if(state != GameState.Playing)
        {
            return;
        }
        int count = System.Enum.GetNames(typeof(RandomBugs)).Length;
        int val = UnityEngine.Random.Range(0, count);
        randomBugs = (RandomBugs)val;
        ManageRandomBugs(randomBugs);
    }

    public void ManageRandomBugs(RandomBugs randomBugs)
    {
        switch (randomBugs)
        {
            case RandomBugs.None:
                OnResettingRandomBugs?.Invoke();
                break;
            case RandomBugs.ISpeed:
                OnPlayerSpeedIncreased?.Invoke();
                break;
            case RandomBugs.DSpeed:
                OnPlayerSpeedDecreased?.Invoke();
                break;
            case RandomBugs.LZombie:
                OnZombieRelived?.Invoke();
                break;
            case RandomBugs.KZombie:
                OnZombieDied?.Invoke();
                break;
            case RandomBugs.IZombieSpeed:
                OnZombieSpeedIncreased?.Invoke();
                break;
            case RandomBugs.DZombieSpeed:
                OnZombieSpeedDecreased?.Invoke();
                break;
        }

        StartCoroutine(WaitingRandomBugComplete());
    }

    private IEnumerator WaitingRandomBugComplete()
    {
        yield return new WaitForSeconds(5);
        OnResettingRandomBugs?.Invoke();
        ChooseRandomBugs();
    }
}
