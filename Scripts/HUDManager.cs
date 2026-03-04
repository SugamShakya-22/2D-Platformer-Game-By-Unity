using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("HUD UI")]
    public Text starsText;
    public Text coinsText;
    public Image keyIcon;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RefreshHUD()
    {
        UpdateStars(LevelManager.Instance?.starsCollected ?? 0);
        UpdateCoins(LevelManager.Instance?.coinsCollected ?? 0);
        UpdateKey(LevelManager.Instance?.hasKey ?? false);
    }

    public void UpdateStars(int stars)
    {
        if (starsText != null)
            starsText.text = "" + stars;
    }

    public void UpdateCoins(int coins)
    {
        if (coinsText != null)
            coinsText.text = "" + coins;
    }

    public void UpdateKey(bool hasKey)
    {
        if (keyIcon != null)
            keyIcon.gameObject.SetActive(hasKey);
    }
}