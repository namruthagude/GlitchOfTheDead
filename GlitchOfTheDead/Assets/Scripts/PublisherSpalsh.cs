using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class PublisherSpalsh : MonoBehaviour
{
    [SerializeField]
    private Image publisherImager;
    // Start is called before the first frame update
    void Start()
    {
        publisherImager.color = new Color(1,1,1,0);
        StartCoroutine(LoadMenuSceneCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator LoadMenuSceneCoroutine()
    {
        publisherImager.DOFade(1f, 2f);
        yield return new WaitForSeconds(4);
        publisherImager.DOFade(0f, 1f);
        yield return new WaitForSeconds(1);

        SceneManager.LoadScene("Menu");
    }
}
