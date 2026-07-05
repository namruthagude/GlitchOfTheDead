using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField]
    private Slider slider_music;
    [SerializeField]
    private Slider slider_sound;
    // Start is called before the first frame update
    void Start()
    {
        slider_music.value = 1f;
        slider_sound.value = 1f;
        slider_music.onValueChanged.AddListener(MusicValueChanged);
        slider_sound.onValueChanged.AddListener(SoundValueChanged);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void MusicValueChanged(float volume)
    {
        AudioManager.Singleton.AdjustMusicVolume(volume);
    }

    private void SoundValueChanged(float volume) {
        AudioManager.Singleton.AdjustSFXVolume(volume);
    }
}
