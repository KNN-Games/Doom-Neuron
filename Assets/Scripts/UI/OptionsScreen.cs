using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>
/// The options window: tabs, language buttons, resolution and window mode.
/// Sliders (SettingSlider) and key buttons (RebindButton) work by themselves.
/// It only changes the values in SettingsService. SettingsApplier and PlayerController use them in the game.
/// </summary>
public class OptionsScreen : UIScreen
{
    [Header("Tabs")]
    [SerializeField] private GameObject generalSettingsPanel;
    [SerializeField] private GameObject graphicsSettingsPanel;
    [SerializeField] private GameObject audioSettingsPanel;
    [SerializeField] private GameObject controlsSettingsPanel;
    [Header("Navigation (keyboard/gamepad)")]
    [Tooltip("Parent of all the buttons on the left.")]
    [SerializeField] private GameObject leftPanel;
    [SerializeField] private Selectable generalTab;
    [SerializeField] private Selectable graphicsTab;
    [SerializeField] private Selectable audioTab;
    [SerializeField] private Selectable controlsTab;
    [Tooltip("The key button and the reset button of the first action. What is above them depends on the device.")]
    [SerializeField] private Selectable[] firstRebindRow;
    [Header("Graphics")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown windowModeDropdown; // 0 = full screen, 1 = maximized, 2 = windowed
    [Header("Controls")]
    [SerializeField] private LocalizeStringEvent deviceDetectedLocalizedText;
    [SerializeField] private GameObject keyboardSection;
    [SerializeField] private GameObject gamepadSection;
    [SerializeField] private Toggle gamepadInvertYToggle;

    private GameSettings Settings => SettingsService.Instance.Current;
    private readonly List<Vector2Int> resolutions = new(); // In the same order as in the dropdown
    private GameObject openPanel;
    private Selectable openTab; // The button on the left that opens openPanel

    private void OnEnable()
    {
        InputManager.Instance.DeviceChanged += OnDeviceChanged;
    }
    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.DeviceChanged -= OnDeviceChanged;
    }

    public override void Show()
    {
        base.Show();
        OpenSettingsPanel(generalSettingsPanel);
    }
    public override void Hide(bool instantly)
    {
        Save(); // Sliders only preview their changes
        base.Hide(instantly);
    }
    public override void Back()
    {
        // The first "back" closes only the expanded list, the next one goes back to the buttons on the left
        if (resolutionDropdown.IsExpanded) resolutionDropdown.Hide();
        else if (windowModeDropdown.IsExpanded) windowModeDropdown.Hide();
        else if (IsSelectionInOpenPanel()) openTab.Select();
        else base.Back();
    }

    public void OpenSettingsPanel(GameObject panelToOpen) // Activated via tab buttons
    {
        generalSettingsPanel.SetActive(panelToOpen == generalSettingsPanel);
        graphicsSettingsPanel.SetActive(panelToOpen == graphicsSettingsPanel);
        audioSettingsPanel.SetActive(panelToOpen == audioSettingsPanel);
        controlsSettingsPanel.SetActive(panelToOpen == controlsSettingsPanel);

        if (panelToOpen == graphicsSettingsPanel) ShowGraphics();
        if (panelToOpen == controlsSettingsPanel) ShowControls();

        openPanel = panelToOpen;
        if (panelToOpen == generalSettingsPanel) openTab = generalTab;
        else if (panelToOpen == graphicsSettingsPanel) openTab = graphicsTab;
        else if (panelToOpen == audioSettingsPanel) openTab = audioTab;
        else openTab = controlsTab;
        UpdateNavigation();
    }
    private void OnDeviceChanged()
    {
        ShowControls();
        UpdateNavigation();
        // The selected slider could be in the section that has just been hidden (keyboard / gamepad)
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected != null && !selected.activeInHierarchy && IsSelectionInOpenPanel()) GetFirstOption().Select();
    }

    // Most of the navigation is set in the inspector. Here is only what changes while the options are open.
    private void UpdateNavigation()
    {
        // "Right" on every button on the left goes to the first option of the open panel
        Selectable firstOption = GetFirstOption();
        foreach (Selectable button in leftPanel.GetComponentsInChildren<Selectable>())
        {
            Navigation navigation = button.navigation; // A struct, so it has to be changed and assigned back
            navigation.selectOnRight = firstOption;
            button.navigation = navigation;
        }

        // "Up" from the first key: the last option of the section above, which is different for a gamepad
        Selectable aboveKeys = InputManager.Instance.IsGamepad
            ? gamepadInvertYToggle
            : keyboardSection.GetComponentInChildren<Selectable>(true);
        foreach (Selectable button in firstRebindRow)
        {
            Navigation navigation = button.navigation;
            navigation.selectOnUp = aboveKeys;
            button.navigation = navigation;
        }
    }
    private Selectable GetFirstOption()
    {
        return openPanel.GetComponentInChildren<Selectable>(); // Skips inactive ones
    }
    private bool IsSelectionInOpenPanel()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        return selected != null && selected.transform.IsChildOf(openPanel.transform);
    }
    private void ShowGraphics()
    {
        resolutions.Clear();
        List<string> labels = new();
        foreach (Resolution resolution in Screen.resolutions)
        {
            Vector2Int size = new(resolution.width, resolution.height);
            if (resolutions.Contains(size)) continue; // The same size is there many times, with different refresh rates
            resolutions.Add(size);
            labels.Add($"{size.x} x {size.y}");
        }
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(labels);

        // 0 = native resolution (same as in SettingsApplier)
        int width = Settings.resolutionWidth > 0 ? Settings.resolutionWidth : Display.main.systemWidth;
        int height = Settings.resolutionHeight > 0 ? Settings.resolutionHeight : Display.main.systemHeight;
        int index = resolutions.IndexOf(new Vector2Int(width, height));
        if (index < 0) index = resolutions.Count - 1; // Not supported by this monitor: show the highest one
        // "WithoutNotify", because otherwise the dropdown would change the resolution
        resolutionDropdown.SetValueWithoutNotify(index);
        windowModeDropdown.SetValueWithoutNotify((int)Settings.windowMode - 1);
    }
    private void ShowControls()
    {
        bool isGamepad = InputManager.Instance.IsGamepad;
        gamepadSection.SetActive(isGamepad);
        keyboardSection.SetActive(!isGamepad);
        deviceDetectedLocalizedText.StringReference.TableEntryReference = isGamepad ? "GAMEPAD DETECTED" : "KEYBOARD AND MOUSE DETECTED";
        deviceDetectedLocalizedText.RefreshString();
        gamepadInvertYToggle.SetIsOnWithoutNotify(Settings.gamepadInvertY);
    }
    private void Save()
    {
        SettingsService.Instance.Save(Settings); // Writes the file and applies everything
    }

    #region ACTIVATED VIA UI ELEMENTS
    public void SetLanguage(string languageCode) // "pl" or "en"
    {
        Settings.language = languageCode;
        Save();
    }
    public void SetResolution(int index)
    {
        Settings.resolutionWidth = resolutions[index].x;
        Settings.resolutionHeight = resolutions[index].y;
        Save();
    }
    public void SetWindowMode(int index)
    {
        Settings.windowMode = (FullScreenMode)(index + 1); // In FullScreenMode: 1 = full screen, 2 = maximized, 3 = windowed
        Save();
    }
    public void SetInvertedLookDirection(bool isOn)
    {
        Settings.gamepadInvertY = isOn;
        Save();
    }
    public void ResetSettings()
    {
        SettingsService.Instance.Save(new GameSettings());
        Close();
    }
    #endregion
}
