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

    [Header("Settings")]
    public Slider sensitivitySlider;
    public float minSensitivity = 10f;
    public float maxSensitivity = 60f;
    public float defaultSensitivity = 40f;

    [Header("Settings Elements")]
    public TMP_Text sensitvityPercentageLabel;

    [Header("Keybinds")]
    public Key pauseButton = Key.Escape;

    [Header("References")]
    public PlayerWallet wallet;
    public PlayerCamera cameraSensitivity;

    bool isPaused;
    float playerSensitivity { get; set; }

    private void Start()
    {
        PlayerPrefs.DeleteKey("PlayerSensitivity");
        hudMenu.SetActive(true);
        pauseMenu.SetActive(false);

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = minSensitivity;
            sensitivitySlider.maxValue = maxSensitivity;
            sensitivitySlider.SetValueWithoutNotify(defaultSensitivity);
        }

        ApplySensitivity();
        Debug.Log($"Default: {defaultSensitivity}");
        Debug.Log($"Loaded: {playerSensitivity}");
        Debug.Log($"Slider: {sensitivitySlider.value}");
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
        moneyTrackerLabel.text = $"${wallet.money}";
        rebirthTrackerLabel.text = $"Rebirth {wallet.rebirthLevel}\n Current boost: x{wallet.rebirthLevel+1}";
        sensitvityPercentageLabel.text = $"{sensitivitySlider.value:f2}"; //f2 >> 2 decimal places
    }
}
