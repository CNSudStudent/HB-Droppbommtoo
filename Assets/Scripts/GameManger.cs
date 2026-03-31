using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManger : MonoBehaviour
{

    private Spawner spawner;
    public GameObject title;
    private Vector2 screenBounds;

    public GameObject splash;

    [Header("Player")]
    public GameObject playerPrefab;
    private GameObject player;
    private bool gameStarted = false;
   
    [Header("Score")]
    public TMP_Text scoreText;
    public int pointsWorth = 1;
    private int score;

    private int bestScore = 0;
    public TMP_Text bestScoreText;
    private bool beatBestScore;

    public Color normalColor;
    public Color bestScoreColor;
   
   
   
   
   
   
   
    private void Awake()
    {
        spawner = GameObject.Find("Spawner").GetComponent<Spawner>();
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        scoreText.enabled = false;

        bestScoreText.enabled = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        spawner.active = false;
        title.SetActive(true);
        splash.SetActive(false);
        bestScoreText.enabled = true;
        bestScore = PlayerPrefs.GetInt("BestScore");
        bestScoreText.text = "Best Score: " + bestScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted)
        {
            if (Input.anyKeyDown)
            {
                ResetGame();
            }
        }
        else
        {
            if (!player)
            {
                OnPlayerKilled();
            }
        }

        bestScoreText.enabled = true;

        var nextBomb = GameObject.FindGameObjectsWithTag("Bomb");
        
        foreach (GameObject bombObject in nextBomb) {
           
            if (bombObject.transform.position.y < (-screenBounds.y - 12))
            {
                if (gameStarted)
                {
                    score += pointsWorth;
                    scoreText.text = "Score: " + score.ToString();
                }
                Destroy(bombObject);
            }
        }
    }

    void ResetGame()
    {
        bestScoreText.color = normalColor;

        spawner.active = true;
        title.SetActive(false);

        splash.SetActive(false);

        scoreText.enabled = true;
        score = 0;

        beatBestScore = false;
        bestScoreText.enabled = true;
        
        scoreText.text = "Score: " + score.ToString();
        
        player = Instantiate(playerPrefab,new Vector3(0,0,0), playerPrefab.transform.rotation);
        gameStarted = true;
    }

    void OnPlayerKilled()
    {
        spawner.active = false;
        gameStarted = false;
        bestScoreText.enabled = true;
        splash.SetActive(true);

        Invoke("SplashScreen", 2);

        if(score > bestScore)
        {
            bestScoreText.color = bestScoreColor;
            bestScoreText.enabled = true;
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            beatBestScore = true;
            bestScoreText.text = "Best Score: " + bestScore.ToString();
        }
    }
}