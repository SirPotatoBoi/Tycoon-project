using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Video;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    [Header("Music Sources")]
    public AudioSource backgroundMusic;
    public AudioSource buttonSound;
    public AudioSource dropperSound;

    [Header("Video Sources")]
    private VideoPlayer tvAudio;

    private void Awake()
    {
        tvAudio = FindAnyObjectByType<VideoPlayer>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);

        if (!PlayerPrefs.HasKey("MasterVolume"))
        {
            PlayerPrefs.SetFloat("MasterVolume", 1f);
            PlayerPrefs.SetFloat("MusicVolume", 0.3f);
            PlayerPrefs.SetFloat("SfxVolume", 0.26f);
            PlayerPrefs.Save();
        }

        ApplyMasterVolume();
        ApplyMusicVolume();
        ApplySfxVolume();
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("MasterVolume", MasterVolume);
        PlayerPrefs.Save();

        ApplyMasterVolume();
    }
    private void ApplyMasterVolume()
    {
        AudioListener.volume = MasterVolume;
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.Save();

        ApplyMusicVolume();
    }
    public void ApplyMusicVolume()
    {
        backgroundMusic.volume = MusicVolume;
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        PlayerPrefs.Save();

        ApplySfxVolume();
    }
    public void ApplySfxVolume()
    {
        buttonSound.volume = SfxVolume;
        dropperSound.volume = SfxVolume;
        tvAudio.SetDirectAudioVolume(0, SfxVolume);
    }

    public void PlayButtonSound()
    { buttonSound.PlayOneShot(buttonSound.clip); }
    public void PlayDropperSound()
    { dropperSound.PlayOneShot(dropperSound.clip);}
}