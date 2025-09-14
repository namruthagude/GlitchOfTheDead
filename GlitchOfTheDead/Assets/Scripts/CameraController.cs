using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    private bool IsGlitching = false;

    public GameObject holder;
   // private Camera _camera;
    public float flickerInterval = 0.2f; // how fast to flicker
    float timer;
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnCameraGlitched += Game_OnCameraGlitched;
        GameManager.Instance.OnLevelEnded += Game_OnLevelEnded;
        GameManager.Instance.OnGameOver += Game_OnLevelEnded;


        //Testing
        //Game_OnCameraGlitched();
    }

    private void Game_OnLevelEnded()
    {
        IsGlitching = false ;
        holder.SetActive(false );
    }

    private void Game_OnCameraGlitched()
    {
        Debug.Log("Glitching");
        IsGlitching = true;
        holder.SetActive(true );
    }

    // Update is called once per frame
    void Update()
    {
        if (IsGlitching)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                if (holder.activeSelf)
                {
                    holder.SetActive(false );
                }
                else
                {
                    holder.SetActive(true);
                }
                timer = flickerInterval;
            }
        }
        
    }

  
}
