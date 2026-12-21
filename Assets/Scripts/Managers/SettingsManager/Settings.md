## How to add a new setting

1. GameSettings: add a field with its default value. Modify Validate() to clamp its value from minimum to maximum.
2. Use the setting in the game: add it to SettingsApplier, or (like PlayerController) listen to `SettingsService.Instance.Changed`.
3. Add a control to the `UI_Settings` prefab:
   - A slider: add the setting to SettingType and to both methods at the bottom of SettingSlider. Then put a `UI_SettingsSlider` in the prefab and choose the setting in the inspector.
   - Anything else (toggle, dropdown, button): add a method to OptionsScreen that changes `Settings` and calls `Save()`. Connect it in the inspector. Show the current value in `ShowGraphics()` or `ShowControls()`.

## How settings work

When the game starts, SettingsService reads the saved GameSettings from a file (or creates default ones).

The options window (OptionsScreen) changes `SettingsService.Instance.Current`:

1. Sliders call `Preview()` while they move: everyone who listens to `Changed` uses the new value, but nothing is saved yet. The render scale waits for saving, because changing it all the time causes lag.
2. Toggles, dropdowns, languages and keys call `Save()` right away.
3. Closing the window calls `Save()`: the file is written and everything is applied.
