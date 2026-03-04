using System;
using UnityEngine;

[System.Serializable]
public class PlayerProgress
{
    public int PlayerId;
    public int PuzzleId;
    public bool IsCompleted;
    public int PointsEarned;
    public DateTime Timestamp;
}

public class PlayerProgressManager : MonoBehaviour
{
    // This method will be called when a puzzle is submitted
    public void UpdatePlayerProgress(int playerId, int puzzleId, bool isCompleted, int pointsEarned)
    {
        PlayerProgress progress = new PlayerProgress
        {
            PlayerId = playerId,
            PuzzleId = puzzleId,
            IsCompleted = isCompleted,
            PointsEarned = pointsEarned,
            Timestamp = DateTime.Now
        };

        Debug.Log($"PlayerProgress updated: Player {playerId}, Puzzle {puzzleId}, Completed: {isCompleted}, Points: {pointsEarned}");
        
    }
}
