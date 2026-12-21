using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A slider that shows and changes one setting. Choose the setting in the inspector, it does the rest by itself.
/// The change is heard right away (preview), OptionsScreen saves it to disk when the options close.
/// </summary>
[RequireComponent(typeof(Slider))]
public class SettingSlider : MonoBehaviour
{
    [SerializeField] private SettingType settingName;
    [Tooltip("Written after the value")]
    [SerializeField] private string suffix = "%";
    [Tooltip("Only for the displayed text, e.g. 0.1 shows the value 15 as 1.5")]
    [SerializeField] private float displayMultiplier = 1f;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private GameObject resetButton;

    private static readonly GameSettings Defaults = new(); // Read default values from this

    private void Awake()
    {
        slider.onValueChanged.AddListener(ChangeSetting);
    }
    private void OnEnable()
    {
        SettingsService.Instance.Changed += ShowValue;
        ShowValue(SettingsService.Instance.Current, true);
    }
    private void OnDisable()
    {
        SettingsService.Instance.Changed -= ShowValue;
    }

    public void ResetSetting() // Activated via reset button
    {
        ChangeSetting(GetSliderValue(Defaults));
        slider.Select();
    }

    private void ChangeSetting(float sliderValue)
    {
        GameSettings settings = SettingsService.Instance.Current;
        SetFromSlider(settings, sliderValue);
        settings.Validate();
        SettingsService.Instance.Preview(settings); // Calls ShowValue too
    }
    private void ShowValue(GameSettings settings, bool isPreview)
    {
        float value = GetSliderValue(settings);
        slider.SetValueWithoutNotify(value); // "slider.value = " would change the setting again
        text.text = (value * displayMultiplier).ToString("0.#") + suffix;
        resetButton.SetActive(!Mathf.Approximately(value, GetSliderValue(Defaults)));
    }

    // The slider uses whole numbers, the settings don't: 50% on the slider is 0.5 in GameSettings
    private float GetSliderValue(GameSettings settings)
    {
        switch (settingName)
        {
            case SettingType.FOV: return settings.fov;
            case SettingType.RenderScale: return settings.renderScale * 100f;
            case SettingType.MasterVolume: return settings.masterVolume * 100f;
            case SettingType.MusicVolume: return settings.musicVolume * 100f;
            case SettingType.SFXVolume: return settings.sfxVolume * 100f;
            case SettingType.MouseSensitivity: return settings.mouseSensitivity * 10f;
            case SettingType.GamepadSensitivity: return settings.gamepadSensitivity * 10f;
            default: return 0f;
        }
    }
    private void SetFromSlider(GameSettings settings, float value)
    {
        switch (settingName)
        {
            case SettingType.FOV: settings.fov = value; break;
            case SettingType.RenderScale: settings.renderScale = value / 100f; break;
            case SettingType.MasterVolume: settings.masterVolume = value / 100f; break;
            case SettingType.MusicVolume: settings.musicVolume = value / 100f; break;
            case SettingType.SFXVolume: settings.sfxVolume = value / 100f; break;
            case SettingType.MouseSensitivity: settings.mouseSensitivity = value / 10f; break;
            case SettingType.GamepadSensitivity: settings.gamepadSensitivity = value / 10f; break;
        }
    }
}
