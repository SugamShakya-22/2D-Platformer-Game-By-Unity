using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AchievementsSceneManager : MonoBehaviour
{
    public GameObject achievementItemPrefab;
    public Transform contentParent;

    [Header("Audio")]
    public AudioClip clickSound;

    void Start()
    {
        LoadAchievements();
    }

    void LoadAchievements()
    {
        int userId = DatabaseManager.Instance.CurrentUserId;

        if (userId <= 0)
        {
            CreateItem("No user logged in");
            return;
        }

        Achievement[] achievements =
            DatabaseManager.Instance.GetAchievements(userId);

        if (achievements.Length == 0)
        {
            CreateItem("No achievements unlocked yet!");
            return;
        }

        foreach (var a in achievements)
        {
            CreateItem(
                $"{a.Title}\n{a.Description} (+{a.Points})"
            );
        }
    }

    void CreateItem(string text)
    {
        GameObject item = Instantiate(
            achievementItemPrefab,
            contentParent
        );
        item.SetActive(true);
        item.GetComponent<Text>().text = text;
    }

    public void BackToMainMenu()
    {
        AudioManager.Instance?.PlaySFX(clickSound);
        SceneManager.LoadScene("MainMenu");
    }
}
