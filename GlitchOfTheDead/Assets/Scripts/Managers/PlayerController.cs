using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    public float PlayerSpeed = 5;
    private Vector3 mousePos;

    public float MaxYPos;
    public float MinYPos;
    public float MaxXPos;
    public float MinXPos;

    private bool isInverted = false;

    private float intialSpeed;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnControlsInverted += Game_OnControlsInverted;
        GameManager.Instance.OnNormalControls += Game_OnNormalControls;
        GameManager.Instance.OnPlayerSpeedDecreased += Game_OnPlayerSpeedDecreased;
        GameManager.Instance.OnPlayerSpeedIncreased += Game_OnPlayerSpeedIncreased;
        GameManager.Instance.OnResettingRandomBugs += Game_OnResettingLevelBugs;

        //Testing 
        //Game_OnControlsInverted();
        intialSpeed = PlayerSpeed;
    }

    private void Game_OnResettingLevelBugs()
    {
        PlayerSpeed = intialSpeed;
    }

    private void Game_OnPlayerSpeedIncreased()
    {
        PlayerSpeed *= 2;
    }

    private void Game_OnPlayerSpeedDecreased()
    {
        PlayerSpeed /= 2;
    }

    private void Game_OnNormalControls()
    {
        isInverted = false ;
    }

    private void Game_OnControlsInverted()
    {
        isInverted = true ;
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = Input.mousePosition;
        
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, Camera.main.nearClipPlane));


        Vector2 direction = (mouseWorldPos - transform.position);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        

        transform.rotation = Quaternion.Euler(0, 0, angle);



        if (Input.GetMouseButton(0))
        {

            Vector2 newVector;
            if (isInverted)
            {
                newVector = Vector2.left;
            }
            else
            {
                newVector = Vector2.right;
            }
            transform.Translate(newVector * PlayerSpeed * Time.deltaTime);

            Vector3 clampedPos = transform.position;
            clampedPos.x = Mathf.Clamp(clampedPos.x, MinXPos, MaxXPos);
            clampedPos.y = Mathf.Clamp(clampedPos.y, MinYPos, MaxYPos);
            transform.position = clampedPos;



        }
    }

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Zombie")
        {
            //Game Over
            GameManager.Instance.UpdateGameState(GameManager.GameState.GameOver);
            Destroy(this.gameObject);
        }
        
    }
}
