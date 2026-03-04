using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelCompleteUI : MonoBehaviour
{
    public static LevelCompleteUI Instance;

    [Header("UI")]
    public GameObject panel;
    public GameObject hudGroup; 

    public Image[] stars; // size = 3
    public Sprite starFilled;
    public Sprite starEmpty;
    public AudioClip buttonClickSFX;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show(int starsCollected)
    {
        panel.SetActive(true);
        hudGroup.SetActive(false);

        for (int i = 0; i < stars.Length; i++)
        {
            if (i < starsCollected)
                stars[i].sprite = starFilled;
            else
                stars[i].sprite = starEmpty;
        }
    }

    public void OnRetry()
    {
        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlaySFX(buttonClickSFX);

        Time.timeScale = 1f;

        // 🔧 Re-enable HUD
        HUDManager.Instance?.gameObject.SetActive(true);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnNextLevel()
    {
        AudioManager.Instance?.PlaySFX(buttonClickSFX);
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextIndex);
    }

        public void OnMainMenu()
    {
        AudioManager.Instance?.PlaySFX(buttonClickSFX);
        SceneLoader.Load("MainMenu");
        // SceneManager.LoadScene("MainMenu");
    }
}
