using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void UnlockAchievement(string achievementId)
    {
        // Check if already unlocked
        if (PlayerPrefs.GetInt(achievementId, 0) == 1)
        {
            Debug.Log($"Achievement already unlocked: {achievementId}");
            return;
        }

        // Mark as unlocked
        PlayerPrefs.SetInt(achievementId, 1);
        PlayerPrefs.Save();

        Debug.Log($"Achievement unlocked: {achievementId} 🎉");
    }

    public bool IsUnlocked(string achievementId)
    {
        return PlayerPrefs.GetInt(achievementId, 0) == 1;
    }
}
