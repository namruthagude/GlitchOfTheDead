using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Singleton;


    public AudioClip clip_background;
    public AudioClip clip_gameover;
    public AudioClip clip_running;
    public AudioClip clip_buttonClip;

    [SerializeField]
    private AudioSource as_background;
    [SerializeField]
    private AudioSource as_gameMusic;
    [SerializeField]
    private AudioSource as_oneShot;
    [SerializeField]
    private GameObject go_Settings;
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

    private void Start()
    {
        HideSettingsUI();
    }
    public void PlayBackgroundMusic()
    {
        
        as_background.Play();
    }

    public void StopBackgroundMusic()
    {
        as_background.Stop();
        
    }
    public void StopGameMusic()
    {
        as_gameMusic.Stop();
        as_gameMusic.enabled = false;
    }

    public void PlayGameMusic()
    {
        as_gameMusic.enabled = true;
        as_gameMusic.Play();
    }

    public void PlayOneShotSFX(AudioClip clip)
    {
        as_oneShot.PlayOneShot(clip);
    }

    public void AdjustMusicVolume(float volume)
    {
        as_background.volume = volume;
        as_gameMusic.volume = volume;
    }

    public void AdjustSFXVolume(float volume)
    {
        as_oneShot.volume = volume;
    }

    public void ShowSettingsUI()
    {
        go_Settings.SetActive(true);
    }

    public void HideSettingsUI()
    {
        go_Settings.SetActive(false);
    }
}
