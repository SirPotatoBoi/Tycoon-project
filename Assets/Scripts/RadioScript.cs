using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RadioScript : MonoBehaviour
{
    public AudioClip[] songs;

    private int currentSong = 1;
    public bool canInteract { get; private set; } = false;
    public bool wasUsed {  get; private set; }
    public bool isPaused = false;
    private bool hasFocus = true;
    private AudioManager audioManager;

    float holdDuration = 2.0f;

    void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    void Update()
    {
        audioManager.backgroundMusic.volume = audioManager.MusicVolume;

        if (!audioManager.backgroundMusic.isPlaying && !isPaused && hasFocus) // Auto - Play
        { NextSong(); }

        if (canInteract && Keyboard.current.rKey.wasPressedThisFrame) // Next
        { NextSong(); }

        if (canInteract && Keyboard.current.eKey.wasPressedThisFrame) // Pause
        { 
            if (isPaused)
            { UnPauseSong(); }
            else
            { PauseSong(); }
        }

        if (canInteract && Keyboard.current.qKey.wasPressedThisFrame) // Previous
        { PreviousSong(); }

        if (wasUsed)
        {
            holdDuration -= Time.deltaTime;

            if (holdDuration <= 0)
            {  
                holdDuration = 2.0f; 
                wasUsed = false;
            }
        } // cooldown thing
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

    private void OnApplicationFocus(bool focusStatus)
    {
        hasFocus = focusStatus;
    }

    public void PauseSong()
    {
        audioManager.backgroundMusic.Pause(); isPaused = true;
    }

    public void UnPauseSong()
    {
        audioManager.backgroundMusic.UnPause(); isPaused = false;
    }

    void NextSong()
    {
        if (currentSong < songs.Length - 1)
            currentSong++;
        else
            currentSong = 0;

        audioManager.backgroundMusic.clip = songs[currentSong];
        audioManager.backgroundMusic.Play();
        wasUsed = true;
    }

    void PreviousSong()
    {
        if (currentSong > 0)
            currentSong--;
        else
            currentSong = songs.Length - 1;

        audioManager.backgroundMusic.clip = songs[currentSong];
        audioManager.backgroundMusic.Play();
        wasUsed = true;
    }

    public override string ToString()
    {
        return $"Now Playing: {audioManager.backgroundMusic.clip.name}";
    }
}