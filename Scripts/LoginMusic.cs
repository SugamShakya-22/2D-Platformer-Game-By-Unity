using UnityEngine;

public class LoginMusic : MonoBehaviour
{
    public AudioClip loginMusic;

    void Start()
    {
        AudioManager.Instance?.PlayMusic(loginMusic, true); // force restart
    }
}
