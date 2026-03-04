using UnityEngine;
using UnityEngine.UI;

public class PuzzleUIManager : MonoBehaviour
{
    public static PuzzleUIManager Instance { get; private set; }

    [Header("Sound Effects")]
    public AudioClip puzzleOpenClip;
    public AudioClip puzzleSolvedClip;
    public AudioClip puzzleWrongClip;
    public AudioClip timerClip;

    [Header("UI References")]
    public GameObject puzzlePanel;    // PuzzleUI panel (root)
    public Text questionText;         // Question text

    [Header("Option Buttons")]
    public Button optionAButton;
    public Button optionBButton;
    public Button optionCButton;
    public Button optionDButton;

    public Text optionAText;
    public Text optionBText;
    public Text optionCText;
    public Text optionDText;

    public Button cancelButton;       // Cancel button

    private Puzzle currentPuzzle;

    [Header("Hint")]
    public Button hintButton;
    public int hintCost = 10;
    public Text coinsText;

    [Header("Puzzle Timer")]
    public float puzzleTimeLimit = 10f; // seconds
    private float timer;
    private bool timerRunning = false;
    public Text timerText;
    

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (puzzlePanel != null) puzzlePanel.SetActive(false);
    }

    /// <summary>
    /// Opens a puzzle with multiple-choice options
    /// </summary>
    public void OpenPuzzle(Puzzle puzzle)
    {
        if (puzzle == null || puzzle.solved) return;

        InventoryManager.Instance.LoadTotalCoinsFromDatabase();
        RefreshCoinsUI();

        currentPuzzle = puzzle;
        puzzlePanel.SetActive(true);
        AudioManager.Instance?.PlaySFX(puzzleOpenClip);

        questionText.text = puzzle.question;

        // Setup options array
        string[] options = new string[4] { puzzle.optionA, puzzle.optionB, puzzle.optionC, puzzle.optionD };
        int correctIndex = puzzle.correctOptionIndex;

        // Shuffle options
        // ShuffleOptions(options);

        // Assign shuffled options to buttons
        optionAText.text = options[0];
        optionBText.text = options[1];
        optionCText.text = options[2];
        optionDText.text = options[3];

        // Remove previous listeners
        optionAButton.onClick.RemoveAllListeners();
        optionBButton.onClick.RemoveAllListeners();
        optionCButton.onClick.RemoveAllListeners();
        optionDButton.onClick.RemoveAllListeners();

        // Add new listeners
        optionAButton.onClick.AddListener(() => OnOptionSelected(options[0], options[correctIndex]));
        optionBButton.onClick.AddListener(() => OnOptionSelected(options[1], options[correctIndex]));
        optionCButton.onClick.AddListener(() => OnOptionSelected(options[2], options[correctIndex]));
        optionDButton.onClick.AddListener(() => OnOptionSelected(options[3], options[correctIndex]));

        // Enable Hint
        hintButton.gameObject.SetActive(!puzzle.hintUsed);
        hintButton.onClick.RemoveAllListeners();
        hintButton.onClick.AddListener(UseHint);


        // Cancel button
        cancelButton.onClick.RemoveAllListeners();
        cancelButton.onClick.AddListener(ClosePanel);

        // Start timer
        timer = puzzleTimeLimit;
        timerRunning = true;

        // Lock player movement
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.movementLocked = true;
    }

    private float tickTimer = 0f;

    void Update()
    {
        if (!timerRunning) return;

        timer -= Time.deltaTime;
        tickTimer -= Time.deltaTime;

        // Play tick sound once every second
        if (tickTimer <= 0f)
        {
            AudioManager.Instance?.PlaySFX(timerClip);
            tickTimer = 1f; // reset for next second
        }

        if (timerText != null)
            timerText.text = Mathf.Ceil(timer).ToString();

        if (timer <= 3f)
            timerText.color = Color.red;

        if (timer <= 0f)
        {
            timerRunning = false;
            ClosePanel();
            LevelManager.Instance.GameOver();
        }
    }


    /// <summary>
    /// Called when player selects an option
    /// </summary>
    private void OnOptionSelected(string selectedOption, string correctOption)
    {
        if (currentPuzzle == null) return;

        if (string.Equals(selectedOption, correctOption, System.StringComparison.OrdinalIgnoreCase))
        {
            timerRunning = false;
            AudioManager.Instance?.PlaySFX(puzzleSolvedClip);

            // Mark puzzle solved
            currentPuzzle.MarkSolved();

            // Reward player (key, points, achievements)
            LevelManager.Instance?.CollectKey();
            if (!string.IsNullOrEmpty(currentPuzzle.rewardId))
                InventoryManager.Instance?.AddReward(currentPuzzle.rewardId);
            if (!string.IsNullOrEmpty(currentPuzzle.achievementId))
                AchievementManager.Instance?.UnlockAchievement(currentPuzzle.achievementId);

            ClosePanel();
        }
        else
        {
            timerRunning = false;
            AudioManager.Instance?.PlaySFX(puzzleWrongClip);
            ClosePanel();
            LevelManager.Instance.GameOver();
        }
    }

    private void UseHint()
    {
        if (currentPuzzle == null || currentPuzzle.hintUsed) return;

        if (!InventoryManager.Instance.SpendTotalCoins(hintCost))
            return;

        currentPuzzle.hintUsed = true;
        hintButton.gameObject.SetActive(false);

        InventoryManager.Instance.LoadTotalCoinsFromDatabase();
        RefreshCoinsUI();

        int correct = currentPuzzle.correctOptionIndex;

        // Disable two wrong buttons
        DisableWrongOption(optionAButton, 0, correct);
        DisableWrongOption(optionBButton, 1, correct);
        DisableWrongOption(optionCButton, 2, correct);
        DisableWrongOption(optionDButton, 3, correct);
    }

    private void DisableWrongOption(Button btn, int index, int correct)
    {
        if (index != correct && Random.value > 0.5f)
            btn.interactable = false;
    }


    /// <summary>
    /// Close the puzzle panel and unlock player movement
    /// </summary>
    public void ClosePanel()
    {
        timerRunning = false;
        currentPuzzle = null;
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.movementLocked = false;

        puzzlePanel.SetActive(false);

        optionAButton.interactable = true;
        optionBButton.interactable = true;
        optionCButton.interactable = true;
        optionDButton.interactable = true;
    }

    private void RefreshCoinsUI()
    {
        if (coinsText != null && InventoryManager.Instance != null)
        {
            coinsText.text = InventoryManager.Instance.totalCoins.ToString();
        }
    }


    /// <summary>
    /// Fisher-Yates shuffle
    /// </summary>
    // private void ShuffleOptions(string[] array)
    // {
    //     for (int i = 0; i < array.Length; i++)
    //     {
    //         int rnd = Random.Range(i, array.Length);
    //         string temp = array[rnd];
    //         array[rnd] = array[i];
    //         array[i] = temp;
    //     }
    // }
}
