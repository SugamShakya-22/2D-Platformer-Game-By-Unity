using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Buttons
    public Button playButton;
    public Button settingsButton;
    public Button exitButton;
    public Button achievementsButton;

    // Player Info Texts (linked to icons)
    public Text usernameText;
    public Text coinsText;
    public Text starsText;
    public Text levelText;
    public AudioClip buttonSound;

    void Start()
    {
        // Assign button click events
        playButton.onClick.AddListener(OnPlayClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        exitButton.onClick.AddListener(OnExitClicked);

        // Load player info from database
        LoadPlayerInfo();
    }

    void LoadPlayerInfo()
    {
        usernameText.text = DatabaseManager.Instance.GetCurrentUsername();
        coinsText.text = DatabaseManager.Instance.GetTotalCoins().ToString();
        starsText.text = DatabaseManager.Instance.GetTotalStars().ToString();
        levelText.text = DatabaseManager.Instance.GetHighestLevelCompleted().ToString();
    }

    void OnPlayClicked()
    {
        // Load last unlocked level
        AudioManager.Instance?.PlaySFX(buttonSound);
        int lastLevel = DatabaseManager.Instance.GetCurrentLevel();
        SceneManager.LoadScene("LevelSelection"); // Example: Level1, Level2
    }


    void OnSettingsClicked()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneManager.LoadScene("Settings");
    }

    public void OpenAchievements()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneManager.LoadScene("Achievements");
    }

    void OnExitClicked()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        Application.Quit();
    }
}
