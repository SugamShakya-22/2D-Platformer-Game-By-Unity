using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background / Music")]
    public AudioSource musicSource;

    [Header("Sound Effects")]
    public AudioSource sfxSource;

      private bool musicMuted = false;
    private bool sfxMuted = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // -------- MUSIC --------
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null) return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = loop;

        if (!musicMuted)
            musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void ToggleMusic()
    {
        musicMuted = !musicMuted;

        if (musicMuted)
            musicSource.Stop();
        else if (musicSource.clip != null)
            musicSource.Play();
    }

    // -------- SFX --------
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxMuted) return;
        sfxSource.PlayOneShot(clip);
    }

    public void ToggleSFX()
    {
        sfxMuted = !sfxMuted;
    }

    public bool IsMusicMuted() => musicMuted;

    public bool IsSFXMuted()
{
    return sfxMuted;
}

}
