using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UIs")]
    public GameObject hudMenu;
    public GameObject pauseMenu;

    [Header("HUD Elements")]
    public TextMeshProUGUI moneyTrackertext;
    public TextMeshProUGUI rebirthTrackerText;

    [Header("Keybinds")]
    public Key pauseButton = Key.Escape;

    [Header("References")]
    public PlayerMovement player;
    public PlayerWallet wallet;

    bool isPaused;

    private void Start()
    {
        hudMenu.SetActive(true);
        pauseMenu.SetActive(false);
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
        Mouse.current.WarpCursorPosition(new Vector2(0, 0));
    }

    public void Quit()
    { Application.Quit(); }

    public void UpdateTrackers()
    {
        moneyTrackertext.text = $"${wallet.money}";
        rebirthTrackerText.text = $"Rebirth {wallet.rebirthLevel}\n Current boost: x{wallet.rebirthLevel+1}";
    }
}
