using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;

    [Header("Sound")]
    public AudioClip buttonClickSFX;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gameOverPanel.SetActive(false);
    }

    // Show game over panel
    public void ShowGameOver()
    {
        Time.timeScale = 0f; // pause game
        gameOverPanel.SetActive(true);
    }

    // ---------------- BUTTONS ----------------
    public void RestartLevel()
    {
        AudioManager.Instance?.PlaySFX(buttonClickSFX);

        Time.timeScale = 1f;

        // 🔧 Re-enable HUD
        HUDManager.Instance?.gameObject.SetActive(true);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void GoToMainMenu()
    {
        AudioManager.Instance?.PlaySFX(buttonClickSFX);

        Time.timeScale = 1f; // resume game
        SceneLoader.Load("MainMenu");
        // SceneManager.LoadScene("MainMenu"); // change to your main menu scene name
    }
}
