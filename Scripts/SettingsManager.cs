using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button backButton;
    public Button musicButton;
    public Button soundButton;
    public Button newGameButton;
    public Button logoutButton;

    [Header("Graphics")]
    public Dropdown graphicsDropdown;
    public Image graphicsIcon;
    public Sprite lowSprite;
    public Sprite mediumSprite;
    public Sprite highSprite;

    [Header("Audio")]
    public AudioClip clickSound;

    [Header("Audio Icons")]
    public Image musicIcon;
    public Image soundIcon;

    [Range(0f, 1f)]
    public float dimAlpha = 0.4f;


    const string GRAPHICS_KEY = "GraphicsQuality";

    void Start()
    {
        backButton.onClick.AddListener(BackToMainMenu);
        musicButton.onClick.AddListener(ToggleMusic);
        soundButton.onClick.AddListener(ToggleSound);
        newGameButton.onClick.AddListener(OnNewGameClicked);
        logoutButton.onClick.AddListener(Logout);

        graphicsDropdown.onValueChanged.AddListener(SetGraphicsQuality);

        LoadGraphicsSetting();
        UpdateAudioIcons();
    }

    void LoadGraphicsSetting()
    {
        int value = PlayerPrefs.GetInt(GRAPHICS_KEY, 1);
        graphicsDropdown.value = value;
        graphicsDropdown.RefreshShownValue();
        ApplyGraphics(value);
        UpdateGraphicsIcon(value);
    }

    void SetGraphicsQuality(int value)
    {
        PlayerPrefs.SetInt(GRAPHICS_KEY, value);
        PlayerPrefs.Save();

        ApplyGraphics(value);
        UpdateGraphicsIcon(value);
    }

    void ApplyGraphics(int value)
    {
        if (value == 0) Application.targetFrameRate = 15;
        else if (value == 1) Application.targetFrameRate = 25;
        else Application.targetFrameRate = 60;
    }

    void UpdateGraphicsIcon(int value)
    {
        if (value == 0) graphicsIcon.sprite = lowSprite;
        else if (value == 1) graphicsIcon.sprite = mediumSprite;
        else graphicsIcon.sprite = highSprite;
    }

    void BackToMainMenu()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        SceneManager.LoadScene("MainMenu");
    }

    void ToggleMusic()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        AudioManager.Instance?.ToggleMusic();
        UpdateAudioIcons();
    }

    void ToggleSound()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        AudioManager.Instance?.ToggleSFX();
        UpdateAudioIcons();
    }

    
    void OnNewGameClicked()
    {
        // Reset progress and start fresh
        AudioManager.Instance?.PlaySFX(clickSound);
        DatabaseManager.Instance.ResetProgressForNewGame();
        SceneManager.LoadScene("Level_1");
    }

    void Logout()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        AuthManager.LoggedInUser = null;
        SceneManager.LoadScene("Login");
    }

    void UpdateAudioIcons()
    {
        if (AudioManager.Instance == null) return;

        // Music
        Color musicColor = musicIcon.color;
        musicColor.a = AudioManager.Instance.IsMusicMuted() ? dimAlpha : 1f;
        musicIcon.color = musicColor;

        // Sound
        Color soundColor = soundIcon.color;
        soundColor.a = AudioManager.Instance.IsSFXMuted() ? dimAlpha : 1f;
        soundIcon.color = soundColor;
    }

}
