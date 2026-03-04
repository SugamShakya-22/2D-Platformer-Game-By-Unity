using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("Audio")]
    public AudioClip clickSound;

    [Header("UI")]
    public GameObject pausePanel;
    public GameObject hudGroup;

    [Header("Audio Icons")]
    public Image musicIcon;
    public Image sfxIcon;
    [Range(0f, 1f)]
    public float dimAlpha = 0.4f;

    private bool isPaused = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ---------- PAUSE / RESUME ----------
    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;

        AudioManager.Instance?.PlaySFX(clickSound);

        pausePanel.SetActive(true);
        hudGroup.SetActive(false);

        UpdateAudioIcons(); // 🔥 IMPORTANT
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        AudioManager.Instance?.PlaySFX(clickSound);

        pausePanel.SetActive(false);
        hudGroup.SetActive(true);
    }

    // ---------- AUDIO ----------
    public void ToggleMusic()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        AudioManager.Instance?.ToggleMusic();
        UpdateAudioIcons();
    }

    public void ToggleSFX()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        AudioManager.Instance?.ToggleSFX();
        UpdateAudioIcons();
    }

    void UpdateAudioIcons()
    {
        if (AudioManager.Instance == null) return;

        // Music icon
        Color musicColor = musicIcon.color;
        musicColor.a = AudioManager.Instance.IsMusicMuted() ? dimAlpha : 1f;
        musicIcon.color = musicColor;

        // SFX icon
        Color sfxColor = sfxIcon.color;
        sfxColor.a = AudioManager.Instance.IsSFXMuted() ? dimAlpha : 1f;
        sfxIcon.color = sfxColor;
    }

    // ---------- GAME FLOW ----------
    public void RestartLevel()
    {
        AudioManager.Instance?.PlaySFX(clickSound);

        Time.timeScale = 1f;
        LevelManager.Instance.ResetLevelStats();

        HUDManager.Instance?.gameObject.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlaySFX(clickSound);
        SceneLoader.Load("MainMenu");
        // SceneManager.LoadScene("MainMenu");
    }
}
