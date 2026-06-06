using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    public UiManager uiManager;
    public GameObject Box;
    public TextMeshProUGUI ScoreTxt;

    bool GameStart = false;
    public int score = 0;
    public int HighScore;


    private void Awake()
    {
        uiManager = GetComponent<UiManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        HighScore = PlayerPrefs.GetInt("High_Score", 0);
    }

    // Update is called once per frame
    void Update()
    {
        CheckStart();
    }

    void BoxSpawner()
    {
        Vector2 SpawnPos = new Vector2(Random.Range(-2.03f, 2.03f), 5.73f);
        Instantiate(Box, SpawnPos, Quaternion.identity);
        UpdateScore();
    }

    void StartSpawning()
    {
        InvokeRepeating("BoxSpawner", 0.5f, 1);
    }

    void CheckStart()
    {
        if (Input.GetMouseButtonDown(0) && !GameStart)
        {
            StartSpawning();
            GameStart = true;
            uiManager.HideUi();
        }
    }

    public void StopSpawning()
    {
        CancelInvoke("BoxSpawner");
    }

    void UpdateScore()
    {
        score++;
        ScoreTxt.text = score.ToString();
    }

    public void SetHighScore()
    {
        if (score > HighScore)
        {
            HighScore = score;
            PlayerPrefs.SetInt("High_Score", HighScore);
            uiManager.HighScoreUpdate();
        }
        else
        {
            uiManager.HighScoreUpdate();
        }
    }
}
