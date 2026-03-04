using UnityEngine;

public class InteractiveObject : MonoBehaviour
{
    public enum ObjectType
    {
        Collectable,
        Reward,
        Puzzle,
        Obstacle, 
        Door
    }

    public ObjectType objectType;
    public Puzzle puzzleData;
    public int value;          // points / coins / reward value
    public string objectId;    // later maps to DB (Reward_id / Puzzle_id)
}
