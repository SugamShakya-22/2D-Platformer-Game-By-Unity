using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int levelNumber;
    public Button button;
    public GameObject lockedIcon;
    public GameObject unlockedIcon;
    public GameObject completedIcon;
    public Text levelText;

    public void SetLocked()
    {
        button.interactable = false;
        lockedIcon.SetActive(true);
        unlockedIcon.SetActive(false);
        completedIcon.SetActive(false);
        levelText.text = levelNumber.ToString();
    }

    public void SetUnlocked()
    {
        button.interactable = true;
        lockedIcon.SetActive(false);
        unlockedIcon.SetActive(true);
        completedIcon.SetActive(false);
        levelText.text = levelNumber.ToString();
    }

    public void SetCompleted()
    {
        button.interactable = true;
        lockedIcon.SetActive(false);
        unlockedIcon.SetActive(false);
        completedIcon.SetActive(true);
        levelText.text = levelNumber.ToString();
    }

    public void Setup(int level, System.Action onClick)
    {
        levelNumber = level;
        levelText.text = level.ToString();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }
}
