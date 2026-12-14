/// <summary>
/// RESETABLE Setting types used in SettingsService.ResetSettings()
/// </summary>
public enum SettingType
{
    // I skipped those settings that cannot be reset. Add them if nessesary.
    FOV,
    RenderScale,
    MasterVolume,
    MusicVolume,
    SFXVolume,
    Sensitivity // mouse or gamepad, depending on the current input device
}