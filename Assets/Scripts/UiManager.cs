using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{

    public GameObject GameImg;
    public GameObject TapImg;
    public GameManager game_manager;
    public Text ScoreTxt;
    public Text HScoreTxt;
    public GameObject GameOverPnl;
    public Animator EndPanelAnim;
    public AudioClip HitAudio;
    public AudioSource GameAudio;
    public Animator FadePnl;


    private void Awake()
    {
        game_manager = GetComponent<GameManager>();
        EndPanelAnim = GameOverPnl.GetComponent<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        FadePnl.SetTrigger("Fade_In");
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GamePnl()
    {
        GameOverPnl.SetActive(true);
        EndPanelAnim.SetTrigger("GameOver");
    }

    public void PlayAgainFn()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void HighScoreUpdate()
    {
        ScoreTxt.text = game_manager.score.ToString();
        HScoreTxt.text = game_manager.HighScore.ToString();
    }

    public void HideUi()
    {
        GameImg.SetActive(false);
        TapImg.SetActive(false);
    }

    public void HitSound()
    {
        GameAudio.PlayOneShot(HitAudio);
    }
}
