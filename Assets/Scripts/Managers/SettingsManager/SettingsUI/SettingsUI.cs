using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

/// <summary>
/// The UI of the options menu
/// It only edits a draft copy of GameSettings. It never touches the audio mixer, camera, screen or URP:
/// SettingsApplier, PlayerController and other listeners do that when SettingsService fires Changed.
/// </summary>
public partial class SettingsUI : Singleton<SettingsUI>
{
    public bool IsOptionsMenuOpen => optionsMenuCanvas.activeSelf;

    [Header("Input action References")]
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private InputActionReference pauseAction;
    [Header("Main UI References")]
    [SerializeField] private GameObject optionsMenuCanvas;
    [SerializeField] private GameObject generalSettingsPanel;
    [SerializeField] private GameObject graphicsSettingsPanel;
    [SerializeField] private GameObject audioSettingsPanel;
    [SerializeField] private GameObject controlsSettingsPanel;
    [SerializeField] private GameObject saveChangesPrompt;
    [SerializeField] private Button saveChangesConfirmButton;
    [SerializeField] private Button generalSettingsButton;
    [Header("Graphics UI References")]
    [SerializeField] private SettingSlider fovSlider;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown windowModeDropdown;
    [SerializeField] private SettingSlider renderScaleSlider;
    [Header("Audio UI References")]
    [SerializeField] private SettingSlider masterVolumeSlider;
    [SerializeField] private SettingSlider musicVolumeSlider;
    [SerializeField] private SettingSlider sfxVolumeSlider;
    [Header("Controls UI References")]
    [SerializeField] private LocalizeStringEvent changeBindingsLocalizedText;
    [SerializeField] private LocalizeStringEvent deviceDetectedLocalizedText;
    [SerializeField] private GameObject keyboardSection;
    [SerializeField] private GameObject gamepadSection;
    [SerializeField] private SettingSlider sensitivitySlider;
    [SerializeField] private Toggle gamepadInvertYToggle;
    // Rebind section
    [SerializeField] private RebindButton jumpButton;
    [SerializeField] private RebindButton interactButton;
    [SerializeField] private RebindButton pauseButton; // as in: pause rebind button

    private static readonly GameSettings Defaults = new(); // Read default values from this.
    private GameSettings draft; // The copy of the settings that the player is editing right now. Null when the menu is closed
    private bool isRefreshing; // True while RefreshUI() moves the controls, so their events are ignored
    private readonly List<Vector2Int> availableResolutions = new(); // Unique width/height pairs, in the same order as the resolution dropdown options

    // The draft exists and we are not in the middle of moving the controls from code
    private bool CanEdit => draft != null && !isRefreshing;

    private void Start()
    {
        InputManager.Instance.DeviceChanged += OnDeviceChanged;

        rebinds.Add(new RebindEntry(jumpAction.action, jumpButton));
        rebinds.Add(new RebindEntry(interactAction.action, interactButton));
        rebinds.Add(new RebindEntry(pauseAction.action, pauseButton));

        UpdateAvailableResolutions();

        //Debug.Log(Application.persistentDataPath);
    }
    private void OnDestroy()
    {
        if (InputManager.Instance != null) // It may already be destroyed when the game closes
        {
            InputManager.Instance.DeviceChanged -= OnDeviceChanged;
            InputManager.Instance.OnConfirmPressed -= SaveChanges;
        }
    }

    // Connect this to all "reset to default" buttons with right string parameter
    public void ResetSetting(string settingName)
    {
        if (!CanEdit) return;
        // This may look bad, but mister magister Godek (shoutout) made us do stuff like this during labs, so it must be ok I guess.
        switch (settingName)
        {
            // I added only cases where it makes sense.
            case nameof(GameSettings.fov): draft.fov = Defaults.fov; break;
            case nameof(GameSettings.renderScale): draft.renderScale = Defaults.renderScale; break;
            case nameof(GameSettings.masterVolume): draft.masterVolume = Defaults.masterVolume; break;
            case nameof(GameSettings.musicVolume): draft.musicVolume = Defaults.musicVolume; break;
            case nameof(GameSettings.sfxVolume): draft.sfxVolume = Defaults.sfxVolume; break;
            case "sensitivity": // One slider for both devices
                if (InputManager.Instance.IsGamepad) draft.gamepadSensitivity = Defaults.gamepadSensitivity;
                else draft.mouseSensitivity = Defaults.mouseSensitivity;
                break;
            default:
                Debug.LogError($"Setting not found: {settingName}");
                return;
        }
        PreviewDraft();
        Debug.Log("Reset setting: " + settingName);
    }
    // Connect these in the Inspector (onValueChanged of the slider/dropdown/toggle, using the "Dynamic" variant of the method).

    #region GENERAL SETTINGS
    public void SetLanguage(string languageCode) // Parameter: language code - "pl" or "en"
    {
        if (!CanEdit) return;
        draft.language = languageCode;
        PreviewDraft();
    }
    #endregion

    #region GRAPHICS SETTINGS
    public void SetResolution(int index) // Parameter: index of the option in the dropdown (same as in availableResolutions)
    {
        if (!CanEdit) return;
        if (index < 0 || index >= availableResolutions.Count)
        {
            Debug.LogError($"Wrong resolution index: {index}");
            return;
        }
        draft.resolutionWidth = availableResolutions[index].x;
        draft.resolutionHeight = availableResolutions[index].y;
        PreviewDraft(); // The resolution itself is applied only on Save, SettingsApplier ignores it in a preview
    }
    public void SetWindowMode(int index) // Parameter: 0 = full screen, 1 = maximized, 2 = windowed
    {
        if (!CanEdit) return;
        // In FullScreenMode: 1 = FullScreenWindow, 2 = MaximizedWindow, 3 = Windowed, so we add 1 to the dropdown index
        draft.windowMode = (FullScreenMode)(index + 1);
        PreviewDraft();
    }
    public void SetRenderScale(float percent) // Parameter: 10-200 -> 0.1-2.0
    {
        if (!CanEdit) return;
        draft.renderScale = percent / 100f;
        PreviewDraft();
    }
    public void SetFOV(float newFov) // Parameter: 30-120
    {
        if (!CanEdit) return;
        draft.fov = newFov;
        PreviewDraft();
    }
    #endregion

    #region AUDIO SETTINGS
    public void SetMasterVolume(float volume) // Parameter: 0-100 -> 0-1
    {
        if (!CanEdit) return;
        draft.masterVolume = volume / 100f;
        PreviewDraft();
    }
    public void SetMusicVolume(float volume) // Parameter: 0-100 -> 0-1
    {
        if (!CanEdit) return;
        draft.musicVolume = volume / 100f;
        PreviewDraft();
    }
    public void SetSFXVolume(float volume) // Parameter: 0-100 -> 0-1
    {
        if (!CanEdit) return;
        draft.sfxVolume = volume / 100f;
        PreviewDraft();
    }
    #endregion

    #region CONTROLS SETTINGS
    public void SetSensitivity(float sensitivity) // Parameter: 1-30 -> 0.1-3.0. Edits the value of the active device
    {
        if (!CanEdit) return;
        if (InputManager.Instance.IsGamepad) draft.gamepadSensitivity = sensitivity / 10f;
        else draft.mouseSensitivity = sensitivity / 10f;
        PreviewDraft();
    }
    public void SetInvertedLookDirection(bool isOn)
    {
        if (!CanEdit) return;
        draft.gamepadInvertY = isOn;
        PreviewDraft();
    }
    // Rebinds are handled in SettingsUI.Controls.cs (buttons are connected from code, not from the Inspector)
    #endregion

    #region INTERNAL METHODS
    // Sends the draft to everyone who listens (live preview, nothing is saved) and updates the controls
    private void PreviewDraft()
    {
        SettingsService.Instance.Preview(draft);
        RefreshUI();
    }

    // Moves all sliders, dropdowns and toggles to match the draft, without firing their events
    private void RefreshUI()
    {
        if (draft == null) return;
        isRefreshing = true;
        try
        {
            // Graphics
            RefreshSlider(fovSlider, s => s.fov); // 30-120
            RefreshSlider(renderScaleSlider, s => s.renderScale, 100f, "0'%'"); // 0.1-2.0 -> 10-200%
            windowModeDropdown.SetValueWithoutNotify(Mathf.Clamp((int)draft.windowMode - 1, 0, 2));
            if (availableResolutions.Count > 0)
            {
                resolutionDropdown.SetValueWithoutNotify(FindResolutionIndex(draft));
            }

            // Audio
            RefreshSlider(masterVolumeSlider, s => s.masterVolume, 100f, "0'%'"); // 0-1 -> 0-100%
            RefreshSlider(musicVolumeSlider, s => s.musicVolume, 100f, "0'%'"); // 0-1 -> 0-100%
            RefreshSlider(sfxVolumeSlider, s => s.sfxVolume, 100f, "0'%'"); // 0-1 -> 0-100%

            // Controls
            bool keyboard = InputManager.Instance.CurrentDeviceType == InputManager.DeviceType.Keyboard;
            RefreshSlider(sensitivitySlider, s => keyboard ? s.mouseSensitivity : s.gamepadSensitivity, 10f);
            gamepadInvertYToggle.SetIsOnWithoutNotify(draft.gamepadInvertY);
        }
        finally
        {
            isRefreshing = false; // Even if something above throws, the menu must not stay locked
        }
    }

    // I am very smart. Refreshes a single slider, using a selector to get the value from the draft and the default settings.
    private void RefreshSlider(SettingSlider slider, Func<GameSettings, float> selector, float scale = 1f, string format = "0.#")
    {
        float value = selector(draft);
        float shown = value * scale;
        bool notDefault = !Mathf.Approximately(value, selector(Defaults));

        slider.UpdateSlider(shown, shown.ToString(format), notDefault);
    }
    private void UpdateAvailableResolutions() // Rebuilds availableResolutions and the dropdown options
    {
        availableResolutions.Clear();
        var labels = new List<string>(); // the labels for the dropdown options
        var seen = new HashSet<Vector2Int>();
        // Screen.resolutions returns every resolution once per refresh rate, so we keep only unique width/height pairs
        foreach (var res in Screen.resolutions)
        {
            var size = new Vector2Int(res.width, res.height);
            if (!seen.Add(size)) continue;
            availableResolutions.Add(size);
            labels.Add($"{size.x} x {size.y}");
        }
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(labels);
    }
    private int FindResolutionIndex(GameSettings settings)
    {
        // 0 means "use native resolution" (same rule as in SettingsApplier)
        int width = settings.resolutionWidth > 0 ? settings.resolutionWidth : Display.main.systemWidth;
        int height = settings.resolutionHeight > 0 ? settings.resolutionHeight : Display.main.systemHeight;
        int index = availableResolutions.FindIndex(r => r.x == width && r.y == height);
        return index >= 0 ? index : availableResolutions.Count - 1; // Not supported by this monitor: show the highest one
    }
    private bool HasUnsavedChanges()
    {
        return draft != null && !draft.IsSameAs(SettingsService.Instance.Current);
    }
    #endregion
}