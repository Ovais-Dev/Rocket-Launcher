using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{

    // Start is called before the first frame update
    public GameObject gameOverPanel;
    public GameObject menuPanel;
    private void Awake()
    {
        float height = Screen.height;
        float width = 16 * height / 9;
        Screen.SetResolution((int)width, (int)height, true);
        Debug.Log($"Current Resolution {width} x {height}");
        gameOverPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play()
    {
        menuPanel.SetActive(false);
        GameManager.instance.gameState = GameManager.GAME_STATE.PLAY;
        CursorManager.instance.EnableVirtualCursor();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
