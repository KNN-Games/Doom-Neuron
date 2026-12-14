using UnityEngine;

/// <summary>
/// This file contains the navigation logic for the SettingsUI.
/// </summary>
public partial class SettingsUI
{
    /// <summary>
    /// Open the options menu. Used by PlayerUI.cs and MainMenu.cs to open the options menu.
    /// </summary>
    public void OpenOptionsMenu()
    {
        // Make sure the game shows the saved values before we start previewing changes
        SettingsService.Instance.Revert();
        draft = SettingsService.Instance.Current.Clone(); // From now on edit a copy

        optionsMenuCanvas.SetActive(true);
        GameManager.Instance.RequestPause(this);
        generalSettingsButton.Select();
        OpenSettingsPanel(generalSettingsPanel);
        // Always unsubscribe first to guarantee we never subscribe twice)
        InputManager.Instance.OnConfirmPressed -= SaveChanges;
        InputManager.Instance.OnConfirmPressed += SaveChanges;
    }
    /// <summary>
    /// Used by the back button in the options menu. Checks for unsaved changes.
    /// </summary>
    public void BackToMenu()
    {
        if (HasUnsavedChanges())
        {
            saveChangesPrompt.SetActive(true);
            saveChangesConfirmButton.Select();
            return;
        }
        ExitSettings();
    }
    /// <summary>
    /// Opens the specified settings panel and closes the others.
    /// </summary>
    /// <param name="panelToOpen">The settings panel to open.</param>
    public void OpenSettingsPanel(GameObject panelToOpen)
    {
        generalSettingsPanel.SetActive(panelToOpen == generalSettingsPanel);
        graphicsSettingsPanel.SetActive(panelToOpen == graphicsSettingsPanel);
        audioSettingsPanel.SetActive(panelToOpen == audioSettingsPanel);
        controlsSettingsPanel.SetActive(panelToOpen == controlsSettingsPanel);

        if (panelToOpen == graphicsSettingsPanel)
        {
            UpdateAvailableResolutions(); // Technically the monitor may have changed since the last time
        }
        if (panelToOpen == controlsSettingsPanel)
        {
            UpdateKeyRebindButtons();
        }
        RefreshUI();
    }
    /// <summary>
    /// Used by the "Reset to Default" button in the options menu. Saves the defaults immediately.
    /// </summary>
    public void ResetSettings()
    {
        SettingsService.Instance.Save(new GameSettings()); // Applies the defaults to the game and writes them to disk
        draft = SettingsService.Instance.Current.Clone();
        RefreshUI();
        if (controlsSettingsPanel.activeInHierarchy)
        {
            UpdateKeyRebindButtons();
        }
        Debug.Log("Resetting settings to default values");
    }
    /// <summary>
    /// Used by the "Confirm" button in the "Confirm Changes" prompt.
    /// </summary>
    public void Confirm()
    {
        SaveChanges();
        ExitSettings();
    }
    /// <summary>
    /// Used by the "Discard" button in the "Confirm Changes" prompt.
    /// </summary>
    public void Discard()
    {
        SettingsService.Instance.Revert(); // The game goes back to the saved values (the draft is thrown away in ExitSettings)
        ExitSettings();
    }
    /// <summary>
    /// Used by the "Cancel" button in the "Confirm Changes" prompt.
    /// </summary>
    public void Cancel()
    {
        saveChangesPrompt.SetActive(false);
        generalSettingsButton.Select();
    }
    private void ExitSettings()
    {
        draft = null; // The menu is closed, so there is nothing to edit
        saveChangesPrompt.SetActive(false);
        optionsMenuCanvas.SetActive(false);
        GameManager.Instance.ReleasePause(this);
        if (MainMenu.Instance != null) // if in main menu reactivate it.
        {
            MainMenu.Instance.OpenMainMenu();
        }
        InputManager.Instance.OnConfirmPressed -= SaveChanges;
    }
    public void SaveChanges() // Used when the player confirms changes in the prompt OR hits the save button / Confirm key in the options menu
    {
        if (!IsOptionsMenuOpen || !CanEdit) return;
        SettingsService.Instance.Save(draft); // Writes the file and applies everything, including the expensive settings
    }
}