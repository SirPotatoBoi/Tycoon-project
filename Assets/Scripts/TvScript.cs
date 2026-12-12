using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class TvScript : MonoBehaviour
{
    public VideoClip[] video;
    private VideoPlayer tvOutput;
    private bool isOn;
    private bool canInteract;
    private int currentChannelNumber;

    private void Start()
    { 
        tvOutput = GetComponentInChildren<VideoPlayer>();
        tvOutput.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isOn)
        { tvOutput.clip = video[currentChannelNumber]; }

        if (canInteract && Keyboard.current.fKey.wasPressedThisFrame)
        { TurnTvOnOff(); }

        if (isOn && canInteract && Keyboard.current.eKey.wasPressedThisFrame)
        { NextChannel(); }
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
        Debug.Log("NextChannel called");

        currentChannelNumber++;

        if (currentChannelNumber >= video.Length)
        {
            currentChannelNumber = 0;
        }
        
        tvOutput.Play();
    }

    private void TurnTvOnOff()
    {
        if (isOn)
        { 
            tvOutput.gameObject.SetActive(false);
            tvOutput.Stop();
            isOn = false;
        }
        else
        {
            tvOutput.gameObject.SetActive(true);
            tvOutput.Play();
            isOn = true;
        }
    }

}