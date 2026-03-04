using UnityEngine;
using System.IO;
using SQLite;
using System;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance;

    public string dbName = "gameDatabase.db";
    private SQLiteConnection db;
    public int CurrentUserId { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeDatabase();
    }

    void InitializeDatabase()
    {
        string dbPath = Path.Combine(Application.persistentDataPath, dbName); //Finds or creates the database file
        db = new SQLiteConnection(dbPath);

        // Create tables
        db.CreateTable<User>();
        db.CreateTable<PlayerProgressData>();
        db.CreateTable<Inventory>();
        db.CreateTable<Achievement>();

        Debug.Log("Database initialized at: " + dbPath);
    }

    public SQLiteConnection GetConnection() => db; //Provides access to the database connection

    // ---------------- USER ----------------
    public bool RegisterUser(string username, string password)
    {
        if (db.Find<User>(u => u.Username == username) != null)
        {
            Debug.LogWarning("Username exists!");
            return false;
        }

        string hashedPassword = PasswordHasher.Hash(password);

        db.Insert(new User
        {
            Username = username,
            Password = hashedPassword
        });
        return true;
    }

    // public User LoginUser(string username, string password)
    // {
    //     return db.Find<User>(u => u.Username == username && u.Password == password);
    // }

    public User LoginUser(string username, string password)
    {
        User user = db.Find<User>(u => u.Username == username);
        if (user == null) return null;

        string hashedInput = PasswordHasher.Hash(password);

        if (user.Password == hashedInput)
            return user;

        return null;
    }

    // Set after login
    public void SetCurrentUser(int userId)
    {
        CurrentUserId = userId;
    }

    // ---------------- PLAYER PROGRESS ----------------
    public void SaveProgress(int userId, int level, int newStars)
    {
        var progress = db.Find<PlayerProgressData>(
            p => p.UserId == userId && p.Level == level
        );

        if (progress == null)
        {
            // First time completing level
            db.Insert(new PlayerProgressData
            {
                UserId = userId,
                Level = level,
                StarsCollected = newStars,
                IsCompleted = true
            });
        }
        else
        {
            // Replay: update ONLY if better
            // if (newStars > progress.StarsCollected)
            // {
            //     progress.StarsCollected = newStars;
            //     db.Update(progress);
            // }
            if (newStars > progress.StarsCollected)
            {
                progress.StarsCollected = newStars;
            }

            progress.IsCompleted = true;
            db.Update(progress);

        }

        Debug.Log($"Level {level} saved with stars: {newStars}");
    }


    public PlayerProgressData GetProgress(int userId, int level)
    {
        return db.Find<PlayerProgressData>(p => p.UserId == userId && p.Level == level);
    }

    // ---------------- INVENTORY ----------------
    public void AddInventoryItem(int userId, int rewardId, int quantity)
    {
        // Ensure row exists
        var item = db.Find<Inventory>(i => i.UserId == userId && i.RewardId == rewardId);
        if (item == null)
        {
            item = new Inventory { UserId = userId, RewardId = rewardId, Quantity = 0 };
            db.Insert(item);
        }

        // Increment and update
        item.Quantity += quantity;
        db.Update(item);

        Debug.Log($"Inventory updated: User {userId}, Reward {rewardId}, Total {item.Quantity}");
    }

    public Inventory[] GetInventory(int userId)
    {
        return db.Table<Inventory>().Where(i => i.UserId == userId).ToArray();
    }

    // ---------------- ACHIEVEMENTS ----------------
    public void UnlockAchievement(int userId, string title, string description, int points)
    {
        if (db.Find<Achievement>(a => a.UserId == userId && a.Title == title) != null)
            return;

        db.Insert(new Achievement
        {
            UserId = userId,
            Title = title,
            Description = description,
            Points = points
        });

        Debug.Log($"Achievement unlocked: {title} for user {userId}");
    }

    public Achievement[] GetAchievements(int userId)
    {
        return db.Table<Achievement>().Where(a => a.UserId == userId).ToArray();
    }

    public int GetTotalStars(int userId)
    {
        var progresses = db.Table<PlayerProgressData>()
                        .Where(p => p.UserId == userId)
                        .ToArray();

        int total = 0;
        foreach (var p in progresses)
            total += p.StarsCollected;

        return total;
    }

    // ---------------- MAIN MENU HELPERS ----------------

    // Get username of current logged-in user
    public string GetCurrentUsername()
    {
        var user = db.Find<User>(u => u.Id == CurrentUserId);
        return user != null ? user.Username : "Guest";
    }

    // Get total coins for user (assuming RewardId 1 = coins)
    public int GetTotalCoins()
    {
        var coinItem = db.Find<Inventory>(i => i.UserId == CurrentUserId && i.RewardId == 1);
        return coinItem != null ? coinItem.Quantity : 0;
    }

    // Get total stars collected
    public int GetTotalStars()
    {
        return GetTotalStars(CurrentUserId);
    }

    // Get highest level completed
    public int GetHighestLevelCompleted()
    {
        var progresses = db.Table<PlayerProgressData>()
            .Where(p => p.UserId == CurrentUserId && p.IsCompleted)
            .ToArray();

        if (progresses.Length == 0)
            return 0;   // 🔥 IMPORTANT FIX

        int maxLevel = 0;
        foreach (var p in progresses)
            if (p.Level > maxLevel)
                maxLevel = p.Level;

        return maxLevel;
    }
 

    // Reset progress for New Game
    public void ResetProgressForNewGame()
    {
        // Delete all PlayerProgressData for this user
        var progresses = db.Table<PlayerProgressData>().Where(p => p.UserId == CurrentUserId).ToArray();
        foreach (var p in progresses)
            db.Delete(p);

        // Reset inventory (optional)
        var items = db.Table<Inventory>().Where(i => i.UserId == CurrentUserId).ToArray();
        foreach (var i in items)
        {
            i.Quantity = 0;
            db.Update(i);
        }

        Debug.Log("Progress reset for New Game");
    }

    // Get current level to load (last unlocked)
    public int GetCurrentLevel()
    {
        return GetHighestLevelCompleted();
    }


}

// ---------------- DATABASE TABLES ----------------
public class User
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Unique, NotNull] public string Username { get; set; }
    [NotNull] public string Password { get; set; }
}

public class PlayerProgressData
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    [Indexed(Name = "UX_User_Level", Unique = true)]
    public int UserId { get; set; }

    [Indexed(Name = "UX_User_Level", Unique = true)]
    public int Level { get; set; }

    public int StarsCollected { get; set; }
    public bool IsCompleted { get; set; }
}


public class Inventory
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull] public int UserId { get; set; }
    [NotNull] public int RewardId { get; set; }
    public int Quantity { get; set; }
}

public class Achievement
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull] public int UserId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Points { get; set; }
}
