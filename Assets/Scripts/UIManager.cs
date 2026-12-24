using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UIs")]
    public GameObject hudMenu;
    public GameObject pauseMenu;

    [Header("HUD Elements")]
    public TMP_Text moneyTrackerLabel;
    public TMP_Text rebirthTrackerLabel;
    public TMP_Text boostTrackerLabel;
    public TMP_Text songInformationLabel;
    public GameObject InteractionPanel;
    public TMP_Text interactionLabel;

    [Header("Sensitivity Settings")]
    public Slider sensitivitySlider;
    public float minSensitivity = 10f;
    public float maxSensitivity = 60f;
    public float defaultSensitivity = 40f;

    [Header("Settings Elements")]
    public TMP_Text sensitvityPercentageLabel;
    public TMP_Text masterVolPercentage;
    public TMP_Text musicVolPercentage;
    public TMP_Text sfxVolPercentage;

    [Header("Volume Settings")]
    public Slider masterVolSlider;
    public Slider musicVolSlider;
    public Slider sfxVolSlider;

    [Header("Keybinds")]
    public Key pauseButton = Key.Escape;

    [Header("References")]
    private PlayerWallet wallet;
    private PlayerCamera cameraSensitivity;
    private TvScript tvInteraction;
    private RadioScript radioInteraction;

    bool isPaused;
    float playerSensitivity { get; set; }

    private void Start()
    {
        hudMenu.SetActive(true);
        pauseMenu.SetActive(false);
        InteractionPanel.SetActive(false);

        wallet = FindAnyObjectByType<PlayerWallet>();
        cameraSensitivity = FindAnyObjectByType<PlayerCamera>();
        tvInteraction = FindAnyObjectByType<TvScript>();
        radioInteraction = FindAnyObjectByType<RadioScript>();

        if (sensitivitySlider != null && masterVolSlider != null && musicVolSlider != null && sfxVolSlider != null)
        {
            sensitivitySlider.minValue = minSensitivity;
            sensitivitySlider.maxValue = maxSensitivity;
            sensitivitySlider.SetValueWithoutNotify(defaultSensitivity);

            masterVolSlider.value = PlayerPrefs.GetFloat("MasterVolume", 50f);
            musicVolSlider.value = PlayerPrefs.GetFloat("MusicVolume", 25f);
            sfxVolSlider.value  = PlayerPrefs.GetFloat("SfxVolume", 25f);
        }
        else
            Debug.Log("UIMANAGER: MISSING SLIDER");

        ApplySensitivity();
        boostTrackerLabel.text = "";
    }

    void Update()
    {
        // compared to .isPressed, .wasPrerssedThisFrame will only
        // check once per press, instead of looping if you hold down the key
        if (Keyboard.current[pauseButton].wasPressedThisFrame)
        {
            if(!isPaused)
                Pause();
            else
                Resume();
        }
        UpdateTrackers();
    }

    public void SetPlayerSens(float sensitivity)
    {
        playerSensitivity = Mathf.Clamp(sensitivity, minSensitivity, maxSensitivity);

        PlayerPrefs.SetFloat("PlayerSensitivity", playerSensitivity);
        PlayerPrefs.Save();

        ApplySensitivity();
    }

    private void ApplySensitivity()
    {
        if (cameraSensitivity != null)
            cameraSensitivity.mouseSens = playerSensitivity;
        else
            Debug.Log("UIMANAGER: MISSING PLAYER CAMERA");
    }

    void Pause()
    {
        Time.timeScale = 0f; // pauses time
        isPaused = true;
        pauseMenu.SetActive(true);
        hudMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.None; // unlocks cursor
        Cursor.visible = true;
    }

    public void Resume()
    {
        Time.timeScale = 1f; // resumes time
        isPaused = false;
        pauseMenu.SetActive(false);
        hudMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked; // locks cursor
        Cursor.visible = false;
    }

    public void Quit()
    { Application.Quit(); }

    public void UpdateTrackers()
    {
        moneyTrackerLabel.text = $"{(wallet.hasInfMoney? "$INFINITE" : wallet.money.ToString("$#,##0"))}";
        rebirthTrackerLabel.text = $"Rebirth {wallet.rebirthLevel}\n Current boost: x{wallet.rebirthLevel+1}";
        
        sensitvityPercentageLabel.text = $"{sensitivitySlider.value:f2}"; //f2 >> 2 decimal places

        masterVolPercentage.text = $"{masterVolSlider.value * 100:f0}%";
        musicVolPercentage.text = $"{musicVolSlider.value * 100:f0}%";
        sfxVolPercentage.text = $"{sfxVolSlider.value * 100:f0}%";

        if (wallet.moneyBoostActive)
        {
            TimeSpan time = TimeSpan.FromSeconds(wallet.timer);
            string formattedTime = time.ToString(@"m\:ss");

            boostTrackerLabel.text = $"{wallet.moneyBoostMult}x Money - {formattedTime}";
            boostTrackerLabel.color = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.5f, 1f), 1f, 1f);
        }
        else
            boostTrackerLabel.text = "";

        if (tvInteraction.canInteract)
        {
            InteractionPanel.SetActive(true);
            interactionLabel.text = tvInteraction.isOn ? $"[E] Next Channel \n[F] Turn Off" : $"[F] Turn On"; // is on // is off
        }
        else if (!tvInteraction.canInteract)
        {
            InteractionPanel.SetActive(false);
        }

        if (radioInteraction.canInteract)
        {
            InteractionPanel.SetActive(true);
            interactionLabel.text = $"[R] Next Song\n {(radioInteraction.isPaused ? "[E] Unpause" : "[E] Pause")}\n [Q] Previous Song";
        }

        if (radioInteraction.wasUsed)
        {
            songInformationLabel.text = radioInteraction.ToString();
            songInformationLabel.color = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.5f, 1f), 1f, 1f);
        }
        else
            songInformationLabel.text = "";
    }
}
