
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    [Header("Music Sources")]
    public AudioSource backgroundMusic;
    public AudioSource buttonBought;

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
        buttonBought.volume = SfxVolume;
    }
}