using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    public int levelNumber;

    void Start()
    {
        LevelManager.Instance.currentLevel = levelNumber;
    }
}
