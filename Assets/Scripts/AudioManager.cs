using UnityEngine;

/// <summary>
/// Persistent singleton managing background music, UI/gameplay SFX, and saved audio/quality preferences.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public const string PrefMasterVolume = "MasterVolume";
    public const string PrefMusicOn = "MusicOn";
    public const string PrefQuality = "Quality";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip collectClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip countdownClip;
    [SerializeField] private AudioClip musicLoopClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApplySavedPreferences();
    }

    private void ApplySavedPreferences()
    {
        float volume = PlayerPrefs.GetFloat(PrefMasterVolume, 0.8f);
        AudioListener.volume = Mathf.Clamp01(volume);

        bool musicOn = PlayerPrefs.GetInt(PrefMusicOn, 1) == 1;
        if (musicSource != null)
        {
            musicSource.mute = !musicOn;
            if (musicLoopClip != null && musicSource.clip != musicLoopClip)
            {
                musicSource.clip = musicLoopClip;
            }
            musicSource.loop = true;
            if (!musicSource.isPlaying && musicSource.clip != null)
            {
                musicSource.Play();
            }
        }

        int defaultQuality = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        int savedQuality = PlayerPrefs.GetInt(PrefQuality, defaultQuality);
        if (QualitySettings.names.Length > 0)
        {
            savedQuality = Mathf.Clamp(savedQuality, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(savedQuality);
        }
    }

    public void SetMasterVolume(float volume)
    {
        float clamped = Mathf.Clamp01(volume);
        AudioListener.volume = clamped;
        PlayerPrefs.SetFloat(PrefMasterVolume, clamped);
        PlayerPrefs.Save();
    }

    public void SetMusicOn(bool isOn)
    {
        if (musicSource != null)
        {
            musicSource.mute = !isOn;
        }
        PlayerPrefs.SetInt(PrefMusicOn, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void PlayClick() => PlaySfx(clickClip, 0.7f);
    public void PlayCollect() => PlaySfx(collectClip, 0.85f);
    public void PlayHit() => PlaySfx(hitClip, 0.9f);
    public void PlayWin() => PlaySfx(winClip, 0.9f);
    public void PlayLose() => PlaySfx(loseClip, 0.9f);
    public void PlayCountdown() => PlaySfx(countdownClip, 0.8f);

    private void PlaySfx(AudioClip clip, float volumeScale)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip, volumeScale);
    }
}
