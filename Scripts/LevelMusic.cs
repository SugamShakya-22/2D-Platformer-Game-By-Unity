using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    public AudioClip levelMusic;

    void Start()
    {
        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlayMusic(levelMusic, true); // force restart
    }
}
