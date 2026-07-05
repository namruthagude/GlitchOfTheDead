using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField]
    private float EnemySpeed;
    [SerializeField]
    private float SurvivalTime = 60f;
    [SerializeField]
    private Image sliderImage;

    [SerializeField]
    private Rigidbody2D _rigidbody;

    private float totalTime;
    private float initialSpeed;
    // Start is called before the first frame update
    void Start()
    {
        totalTime = SurvivalTime;
        initialSpeed = EnemySpeed;
        _rigidbody = GetComponent<Rigidbody2D>();
        GameManager.Instance.OnZombieRelived += Game_OnZombieRelived;
        GameManager.Instance.OnZombieDied += Game_OnZombieDied;
        GameManager.Instance.OnZombieSpeedIncreased += Game_OnZombieSpeedIncreased;
        GameManager.Instance.OnZombieSpeedDecreased += Game_OnZombieSpeedDecreased;
        GameManager.Instance.OnResettingRandomBugs += Game_OnResettingRandomBugs;
        GameManager.Instance.OnGameOver += Game_OnGameOver;
    }

    private void Game_OnGameOver()
    {
        if (!this.IsDestroyed())
        {
            Destroy(this.gameObject);
        }
        
    }

    private void Game_OnResettingRandomBugs()
    {
        EnemySpeed = initialSpeed;
    }

    private void Game_OnZombieSpeedDecreased()
    {
        EnemySpeed /= 2;
    }

    private void Game_OnZombieSpeedIncreased()
    {
        EnemySpeed *= 2;
    }

    private void Game_OnZombieDied()
    {
        SurvivalTime = 0;
    }

    private void Game_OnZombieRelived()
    {
        SurvivalTime = totalTime;
    }

    private void FixedUpdate()
    {
        SurvivalTime -= Time.deltaTime;
        sliderImage.fillAmount = (SurvivalTime / totalTime);
        if (SurvivalTime < 0)
        {
            GameManager.Instance.UpdateZombiesSurvived();
            // Update zombies survived
            Destroy(this.gameObject);
        }

        Vector2 current = _rigidbody.position;
        Vector2 target = PlayerController.Instance.transform.position;
        Vector2 direction = (target - current).normalized;
        Vector2 newPos = current + direction * EnemySpeed * Time.deltaTime;
        _rigidbody.MovePosition(newPos);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _rigidbody.rotation = angle;

    }
}
