using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles the player's UI: Pause menu, HUD, death screen.
/// HUD and death screen follow GameManager.State, the pause menu holds a pause in GameManager while open.
/// </summary>
public class PlayerUI : Singleton<PlayerUI>
{
    [Header("References")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button resumeButton;
    [SerializeField] private GameObject backToMainMenuPrompt;
    [SerializeField] private Button backToMainMenuButton;
    [SerializeField] private TextMeshProUGUI lastSavedText;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private Button respawnButton;
    [SerializeField] private GameObject deviceLostPrompt;
    [SerializeField] private Button deviceLostPromptButton;

    private void Start()
    {
        GameManager.Instance.StateChanged += OnStateChanged;
        OnStateChanged(GameManager.Instance.State);
    }
    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.StateChanged -= OnStateChanged;
        GameManager.Instance.ReleasePause(this); // Player is destroyed with the pause menu open when returning to main menu
    }
    private void OnStateChanged(GameState state)
    {
        hud.SetActive(state == GameState.Playing);
        deathScreen.SetActive(state == GameState.Dead);
        if (state == GameState.Dead) SelectNextFrame(respawnButton);
    }
    // The key that caused the change (e.g. Enter in console) would otherwise click the button in the same frame
    // it's temporary solution before whole UI refactor
    private async void SelectNextFrame(Selectable selectable)
    {
        await Awaitable.NextFrameAsync();
        if (selectable != null) selectable.Select();
    }

    #region PAUSE MENU
    public void TogglePauseMenu()
    {
        if (pauseMenu.activeSelf)
        {
            ClosePauseMenu();
        }
        else if (GameManager.Instance.State == GameState.Playing) // Not while dead, loading or paused by something else
        {
            OpenPauseMenu();
        }
    }
    public void OpenPauseMenu()
    {
        if (SettingsUI.Instance.IsOptionsMenuOpen) return; // If options are active don't do anything
        GameManager.Instance.RequestPause(this);
        PauseGame();
        pauseMenu.SetActive(true);
        resumeButton.Select(); // Select resume button by default for non-mouse navigation
    }
    public void ClosePauseMenu()
    {
        if (SettingsUI.Instance.IsOptionsMenuOpen) return; // If options are active don't do anything
        if (backToMainMenuPrompt.activeSelf)
        {
            backToMainMenuPrompt.SetActive(false);
        }
        UnpauseGame();
        pauseMenu.SetActive(false);
        GameManager.Instance.ReleasePause(this);
    }
    public void OpenSettings() // Activated via Canvas button
    {
        SettingsUI.Instance.OpenOptionsMenu();
    }
    #endregion

    #region BACK TO MENU PROMPT
    public void OpenBackToMainMenuPrompt()
    {
        backToMainMenuPrompt.SetActive(true);
        lastSavedText.text = Format(GameManager.Instance.lastSaved);
        backToMainMenuButton.Select();
    }
    public void ConfirmReturn()
    {
        _ = GameManager.Instance.LoadScene("MainMenu");
    }
    public void CancelReturn()
    {
        backToMainMenuPrompt.SetActive(false);
        resumeButton.Select();
    }
    private static string Format(float seconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(seconds);
        return string.Format
        (
            "{0:D3}:{1:D2}:{2:D2}",
            (int)time.TotalHours,
            time.Minutes,
            time.Seconds
        );
    }
    #endregion

    #region DEATH SCREEN
    public void BackToCheckpoint() // Activated via Canvas button
    {
        PlayerHealth.Instance.Resurrect();
        SaveManager.Instance.LoadGame();
    }
    #endregion

    #region DEVICE LOST PROMPT
    public void OpenDeviceLostPrompt()
    {
        OpenPauseMenu();
        deviceLostPrompt.SetActive(true);
        deviceLostPromptButton.Select();
    }
    public void CloseDeviceLostPrompt()
    {
        deviceLostPrompt.SetActive(false);
        resumeButton.Select();
    }
    #endregion
}
