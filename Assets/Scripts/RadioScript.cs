using UnityEngine;
using UnityEngine.InputSystem;

public class RadioScript : MonoBehaviour
{
    public AudioClip[] songs;

    private int currentSong = 1;
    public bool canInteract { get; private set; } = false;
    public bool isPaused { get; private set; }
    private AudioManager audioManager;

    void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    void Update()
    {
        audioManager.backgroundMusic.volume = audioManager.MusicVolume;

        if (!audioManager.backgroundMusic.isPlaying && !isPaused) // Auto - Play
            NextSong();

        if (canInteract && Keyboard.current.rKey.wasPressedThisFrame) // Next
        NextSong();

        if (canInteract && Keyboard.current.eKey.wasPressedThisFrame) // Pause
        {
            if (audioManager.backgroundMusic.isPlaying)
               { audioManager.backgroundMusic.Pause(); isPaused = true; }
            else
                { audioManager.backgroundMusic.UnPause(); isPaused = false; }
        }

        if (canInteract && Keyboard.current.qKey.wasPressedThisFrame) // Previous
        { PreviousSong(); }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            canInteract = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            canInteract = false;
    }

    void NextSong()
    {
        if (currentSong < songs.Length - 1)
            currentSong++;
        else
            currentSong = 0;

        audioManager.backgroundMusic.clip = songs[currentSong];
        audioManager.backgroundMusic.Play();
    }

    void PreviousSong()
    {
        if (currentSong > 0)
            currentSong--;
        else
            currentSong = songs.Length - 1;

        audioManager.backgroundMusic.clip = songs[currentSong];
        audioManager.backgroundMusic.Play();
    }
}