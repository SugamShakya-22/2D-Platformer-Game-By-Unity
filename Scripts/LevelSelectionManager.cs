using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Top Info UI")]
    public Text userNameText;
    public Text coinsText;
    public Text starsText;
    public Text levelText;

    [Header("Level Buttons")]
    public Transform levelButtonContainer;
    public LevelButton levelButtonPrefab;
    public int totalLevels = 10;

    [Header("Audio")]
    public AudioClip buttonSound;

    void Start()
    {
        UpdatePlayerInfo();
        GenerateLevelButtons();
    }

    void UpdatePlayerInfo()
    {
        var db = DatabaseManager.Instance;

        userNameText.text = db.GetCurrentUsername();
        coinsText.text = db.GetTotalCoins().ToString();
        starsText.text = db.GetTotalStars().ToString();
        levelText.text = db.GetHighestLevelCompleted().ToString();
    }

    void GenerateLevelButtons()
    {
        int userId = DatabaseManager.Instance.CurrentUserId;

        // Clear old buttons
        foreach (Transform child in levelButtonContainer)
            Destroy(child.gameObject);

        for (int i = 1; i <= totalLevels; i++)
        {
            LevelButton btn = Instantiate(levelButtonPrefab, levelButtonContainer);
            int levelIndex = i;

            btn.Setup(levelIndex, () => LoadLevel(levelIndex));

            var progress = DatabaseManager.Instance.GetProgress(userId, levelIndex);

            if (i == 1)
            {
                if (progress != null && progress.IsCompleted)
                    btn.SetCompleted();
                else
                    btn.SetUnlocked();
            }
            else
            {
                bool prevCompleted = IsPreviousLevelCompleted(i);

                if (prevCompleted)
                {
                    if (progress != null && progress.IsCompleted)
                        btn.SetCompleted();
                    else
                        btn.SetUnlocked();
                }
                else
                {
                    btn.SetLocked();
                }
            }
        }
    }

    bool IsPreviousLevelCompleted(int level)
    {
        if (level <= 1) return true;
        var prev = DatabaseManager.Instance.GetProgress(DatabaseManager.Instance.CurrentUserId, level - 1);
        return prev != null && prev.IsCompleted;
    }

    void LoadLevel(int level)
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneLoader.Load("Level_" + level);
        // SceneManager.LoadScene("Level_" + level);
    }

    public void BackToMainMenu()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneManager.LoadScene("MainMenu");
    }
}
