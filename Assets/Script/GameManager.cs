using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public enum GAME_STATE { PLAY,OVER};

    public GAME_STATE gameState;
    [Header("Counting Manager")]
    public int score;
    public int lives;
    int highScore;
    [Header("Text Manager")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI highScoreText;

    bool gameOverBool = false;

    [Header("Laucher Specification For Sprites")]
    public SpriteRenderer launcher;
    public Sprite brokenCannonSprite;
    HitEffect cannonHitEffect;
    private void Awake()
    {
        instance = this;
        gameState = GAME_STATE.OVER;
    }
    // Start is called before the first frame update
    void Start()
    {
        score = 0;
        highScore = PlayerPrefs.GetInt("HighScore");
        cannonHitEffect = FindObjectOfType<HitEffect>();
    }
    // Update is called once per frame
    void Update()
    {
        if (gameState == GAME_STATE.OVER)
            return;
        scoreText.text = score.ToString();
        livesText.text = "Lives: " + lives.ToString();
        if (lives <= 0 && !gameOverBool)
        {
            GameOver();
            
            gameOverBool = true;
        }
    }
    void GameOver()
    {
        if(score>highScore)
            PlayerPrefs.SetInt("HighScore",score);
        highScore = PlayerPrefs.GetInt("HighScore");
        highScoreText.text = $"High Score: {highScore}";
        gameState = GAME_STATE.OVER;
        GetComponent<MenuManager>().gameOverPanel.SetActive(true);
        SoundManager.instance.PlayGameOverEffect();
        CursorManager.instance.DisableVirtualCursor();
        launcher.sprite = brokenCannonSprite;
        cannonHitEffect.HalfPartSpawner();
        Debug.Log("Game Over");
    }
}
