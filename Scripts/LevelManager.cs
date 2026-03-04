using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level State")]
    public bool hasKey = false;
    public int starsCollected = 0;
    public int coinsCollected = 0;
    public int maxStars = 3;

    [Header("Level Info")]
    public int currentLevel = 1;
    public int finalLevel = 10; // ✅ ADD (no logic change)

    [Header("Sound Effects")]
    public AudioClip gameOverClip;
    public AudioClip levelCompleteClip;        // normal levels
    public AudioClip finalLevelCompleteClip;   // ✅ ADD

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ResetLevelStats();

        if (DatabaseManager.Instance.CurrentUserId > 0)
        {
            DatabaseManager.Instance.AddInventoryItem(
                DatabaseManager.Instance.CurrentUserId,
                rewardId: 1,
                quantity: 0
            );
        }
    }

    // ---------------- STARS ----------------
    public void AddStar()
    {
        starsCollected = Mathf.Clamp(starsCollected + 1, 0, maxStars);
        HUDManager.Instance?.UpdateStars(starsCollected);
    }

    // ---------------- COINS ----------------
    public void AddCoin(int amount)
    {
        coinsCollected += amount;
        HUDManager.Instance?.UpdateCoins(coinsCollected);

        if (DatabaseManager.Instance.CurrentUserId > 0)
        {
            DatabaseManager.Instance.AddInventoryItem(
                DatabaseManager.Instance.CurrentUserId,
                rewardId: 1,
                quantity: amount
            );
        }
    }

    // ---------------- KEYS ----------------
    public void CollectKey()
    {
        hasKey = true;
        HUDManager.Instance?.UpdateKey(true);
    }

    // ---------------- GAME OVER ----------------
    public void GameOver()
    {
        AudioManager.Instance?.PlaySFX(gameOverClip);

        ResetLevelStats();
        HUDManager.Instance?.gameObject.SetActive(false);
        GameOverManager.Instance?.ShowGameOver();

        PlayerController.Instance.movementLocked = true;
        Time.timeScale = 0f;
    }

    // ---------------- LEVEL COMPLETE ----------------
    public void LevelComplete()
    {
        AudioManager.Instance?.StopMusic();

        // ✅ ONLY FIX: use MUSIC channel + final level check
        if (currentLevel == finalLevel)
            AudioManager.Instance?.PlayMusic(finalLevelCompleteClip, false);
        else
            AudioManager.Instance?.PlayMusic(levelCompleteClip, false);

        int userId = DatabaseManager.Instance.CurrentUserId;

        if (userId > 0)
        {
            DatabaseManager.Instance.SaveProgress(
                userId,
                currentLevel,
                starsCollected
            );

            if (starsCollected == maxStars)
            {
                DatabaseManager.Instance.UnlockAchievement(
                    userId,
                    $"Perfect Stars Level {currentLevel}",
                    "Collected all stars!",
                    10
                );
            }
        }

        LevelCompleteUI.Instance?.Show(starsCollected);
        ResetLevelStats();
    }

    // ---------------- RESET ----------------
    public void ResetLevelStats()
    {
        starsCollected = 0;
        coinsCollected = 0;
        hasKey = false;

        HUDManager.Instance?.UpdateStars(0);
        HUDManager.Instance?.UpdateCoins(0);
        HUDManager.Instance?.UpdateKey(false);
    }
}
