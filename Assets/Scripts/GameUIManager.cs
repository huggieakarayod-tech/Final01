using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject pausePanel;

    private bool isPaused = false;
    private bool gameEnded = false;

    void Update()
    {
        // Press Escape to pause or resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Don't allow pausing after winning or dying
            if (gameEnded)
                return;

            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (gameEnded || isPaused)
            return;

        isPaused = true;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (gameEnded || !isPaused)
            return;

        isPaused = false;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        gameEnded = true;
        isPaused = false;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowWin()
    {
        gameEnded = true;
        isPaused = false;

        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
