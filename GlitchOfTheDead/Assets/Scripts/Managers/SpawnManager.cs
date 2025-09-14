using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject zombbiePrefab;
    [SerializeField]
    private Collider2D Collider2D;
    private int level = 1;
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnLevelEnded += Game_OnLevelEnded;
        SpawnEnemies();
    }

    private void Game_OnLevelEnded()
    {
        SpawnEnemies();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnEnemies()
    {
        level = RuntimeDBManager.Singleton.Level;
        Debug.Log("Spawning Enemies"+level);
        for (int i = 0; i < level; i++)
        {
            //Spawn enemies
            GameObject zoombie = Instantiate(zombbiePrefab, new Vector3(Random.Range(Collider2D.bounds.min.x, Collider2D.bounds.max.x), Random.Range(Collider2D.bounds.min.y, Collider2D.bounds.max.y), 0f), Quaternion.identity);
            GameManager.Instance.UpdateNumberZombiesSpawned(level);
        }
    }
}
