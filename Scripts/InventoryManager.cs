using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    // Coins collected in current level (HUD only)
    public int sessionCoins = 0;

    // Coins stored in database (total coins)
    public int totalCoins = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTotalCoinsFromDatabase(); // Load total coins from DB
        ResetSessionCoins();          // HUD starts at 0
    }

    // ---------------- ADD REWARD ----------------
    public void AddReward(string rewardId)
    {
        if (AuthManager.LoggedInUser == null)
        {
            Debug.LogWarning("No logged-in user. Cannot save inventory.");
            return;
        }

        int rewardDbId = MapRewardStringToId(rewardId);
        if (rewardDbId == -1)
        {
            Debug.LogError("Unknown rewardId: " + rewardId);
            return;
        }

        DatabaseManager.Instance.AddInventoryItem(
            AuthManager.LoggedInUser.Id,
            rewardDbId,
            1
        );

        Debug.Log($"Reward added to DB: {rewardId}");
    }

    // ---------------- CHECK QUANTITY ----------------
    public int GetQuantity(string rewardId)
    {
        if (AuthManager.LoggedInUser == null) return 0;

        int rewardDbId = MapRewardStringToId(rewardId);
        if (rewardDbId == -1) return 0;

        Inventory[] items = DatabaseManager.Instance.GetInventory(AuthManager.LoggedInUser.Id);
        foreach (var item in items)
        {
            if (item.RewardId == rewardDbId)
                return item.Quantity;
        }

        return 0;
    }

    // ---------------- REWARD ID MAPPING ----------------
    private int MapRewardStringToId(string rewardId)
    {
        switch (rewardId)
        {
            
            case "Coin01": return 1;
            case "Key01": return 2;
            case "Star01": return 3;
            case "Medal01": return 4;
            default: return -1;
        }
    }

    // ---------------- SESSION COINS ----------------
    public void ResetSessionCoins()
    {
        sessionCoins = 0;
        HUDManager.Instance?.UpdateCoins(sessionCoins);
    }

    public void AddSessionCoins(int amount)
    {
        sessionCoins += amount;
        HUDManager.Instance?.UpdateCoins(sessionCoins);
    }

    public void CommitSessionCoinsToDB()
    {
        if (sessionCoins <= 0) return;

        totalCoins += sessionCoins;

        if (AuthManager.LoggedInUser != null)
        {
            DatabaseManager.Instance.AddInventoryItem(
                AuthManager.LoggedInUser.Id,
                MapRewardStringToId("Coin01"),
                sessionCoins
            );
        }

        LoadTotalCoinsFromDatabase();
        sessionCoins = 0;
    }

    // ---------------- TOTAL COINS ----------------
    public void LoadTotalCoinsFromDatabase()
    {
        totalCoins = DatabaseManager.Instance.GetTotalCoins();
    }

    public bool SpendTotalCoins(int amount)
    {
        if (totalCoins < amount)
        {
            Debug.Log("Not enough coins");
            return false;
        }

        totalCoins -= amount;

        if (AuthManager.LoggedInUser != null)
        {
            DatabaseManager.Instance.AddInventoryItem(
                AuthManager.LoggedInUser.Id,
                MapRewardStringToId("Coin01"),
                -amount
            );
        }

        return true;
    }
}
