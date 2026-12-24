using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class TvScript : MonoBehaviour
{
    public VideoClip[] videos;
    public VideoClip[] trollVideos;
    public int probabilityOfTrollVideo = 25;
    private RadioScript audio;
    private VideoPlayer tvOutput;
    private bool trollVideoActive;
    public bool isOn { get; private set; }
    public bool canInteract { get; private set; }
    private int currentTrollNumber;
    private int currentChannelNumber;

    private void Start()
    { 
        tvOutput = GetComponentInChildren<VideoPlayer>();
        tvOutput.clip = videos[0];
        tvOutput.gameObject.SetActive(false);
        audio = FindAnyObjectByType<RadioScript>();
    }

    private void Update()
    {
        if (canInteract && Keyboard.current.fKey.wasPressedThisFrame)
        { TurnTvOnOff(); }

        if (isOn && canInteract && Keyboard.current.eKey.wasPressedThisFrame)
        { NextChannel(); }

        if (isOn && trollVideoActive)
        { tvOutput.clip = trollVideos[currentTrollNumber]; }

        else if (isOn)
        { tvOutput.clip = videos[currentChannelNumber]; }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
        }
    }

    private void NextChannel()
    {
        if (currentChannelNumber < videos.Length - 1)
        {
            if (Random.Range(0, 100) < probabilityOfTrollVideo)
            {
                trollVideoActive = true;
                currentTrollNumber = Random.Range(0, trollVideos.Length);
            }
            else
            {
                trollVideoActive = false;
                currentChannelNumber++;
            }
        }
        else
            currentChannelNumber = 1;
        
        tvOutput.Play();
    }

    private void TurnTvOnOff()
    {
        if (isOn)
        {
            currentChannelNumber = 0;
            tvOutput.gameObject.SetActive(false);
            isOn = false;
            audio.UnPauseSong();
        }
        else
        {
            tvOutput.gameObject.SetActive(true);
            isOn = true;
            audio.PauseSong();
        }
    }

}