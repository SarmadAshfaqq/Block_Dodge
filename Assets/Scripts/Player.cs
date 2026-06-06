using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public GameManager gameManager;
    public Rigidbody2D RB;
    public UiManager uiManager;

    public float BaseSpeed;
    bool StopPlayer = false;


    // Start is called before the first frame update
    void Start()
    {
        RB = GetComponent<Rigidbody2D>();
        uiManager = gameManager.GetComponent<UiManager>();

    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
    }

    void PlayerMove()
    {
        if (Input.GetMouseButton(0) && !StopPlayer)
        {
            Vector2 TapPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (TapPos.x < 0)
            {
                RB.AddForce(Vector2.left * BaseSpeed);
            }
            else
            {
                RB.AddForce(Vector2.right * BaseSpeed);
            }
        }
        else
        {
            RB.velocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Box")
        {
            uiManager.HitSound();
            uiManager.GamePnl();
            Box.Check = true;
            StopPlayer = true;
            gameManager.StopSpawning();
            gameManager.SetHighScore();
        }
    }
}
