// using UnityEngine;

// public class Puzzle : MonoBehaviour
// {
//     [Header("Puzzle Data")]
//     public string puzzleId;      // optional unique id
//     [TextArea(2,6)]
//     public string question;
//     public string answer;        // expected answer text (case-insensitive check)
//     public int points = 0;

//     [Header("Optional Reward")]
//     public string rewardId;  // e.g. "Key01" or "Medal"

//     [Header("Optional Achievement")]
//     public string achievementId;


//     [HideInInspector]
//     public bool solved = false;  // set true after solved
//     public bool givesKey = false; // set true if solving gives a key

//     // optional: disable trigger so it can't be re-triggered
//     public void MarkSolved()
//     {
//         solved = true;

//         // disable collider to prevent retriggering
//         var col = GetComponent<Collider2D>();
//         if (col != null) col.enabled = false;

//         // Optionally hide the puzzle marker:
//         var rend = GetComponent<SpriteRenderer>();
//         if (rend != null) rend.enabled = false;
//     }
// }



using UnityEngine;

public class Puzzle : MonoBehaviour
{
    [Header("Puzzle Data")]
    public string puzzleId;      // optional unique id
    [TextArea(2,6)]
    public string question;
    [Header("Options")]
    [TextArea(1, 3)] public string optionA;
    [TextArea(1, 3)] public string optionB;
    [TextArea(1, 3)] public string optionC;
    [TextArea(1, 3)] public string optionD;

    [Tooltip("0 = A, 1 = B, 2 = C, 3 = D")]
    public int correctOptionIndex;
    public int points = 0;

    [Header("Hint Settings")]   
    public bool hintUsed = false;


    [Header("Optional Reward")]
    public string rewardId;  // e.g. "Key01" or "Medal"

    [Header("Optional Achievement")]
    public string achievementId;


    [HideInInspector]
    public bool solved = false;  // set true after solved
    public bool givesKey = false; // set true if solving gives a key

    // optional: disable trigger so it can't be re-triggered
    public void MarkSolved()
    {
        solved = true;

        // disable collider to prevent retriggering
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Optionally hide the puzzle marker:
        var rend = GetComponent<SpriteRenderer>();
        if (rend != null) rend.enabled = false;
    }
}
