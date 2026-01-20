using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("UI Screens")]
    public GameObject startScreen;
    public GameObject pauseScreen;
    public GameObject winScreen;
    public GameObject loseScreen;

    [Header("Game Settings")]
    public float survivalTimeToWin = 40f;

    private float survivalTimer = 0f;
    private bool isGameRunning = false;
    private bool isPaused = false;
    private bool gameOver = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        ShowStartScreen();
    }

  

  

    public void ShowStartScreen()
    {
        Time.timeScale = 0f;
        startScreen.SetActive(true);
        pauseScreen.SetActive(false);
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
    }

    public void StartGame()
    {
        startScreen.SetActive(false);
        Time.timeScale = 1f;
        isGameRunning = true;
        survivalTimer = 0f;
    }

    public void PauseGame()
    {
        if (gameOver) return;

        isPaused = true;
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    public void WinGame()
    {
        gameOver = true;
        winScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        gameOver = true;
        Time.timeScale = 1f;  
        StartCoroutine(LoseSequence());
    }

    private IEnumerator LoseSequence()
    {
        
        yield return new WaitForSecondsRealtime(3f);

        loseScreen.SetActive(true);
        Time.timeScale = 0f;  
    }


    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}