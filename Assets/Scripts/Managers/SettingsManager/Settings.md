## How to add a new setting

1. GameSettings: Add a field with it's default value. Modify Validate() to Clamp its value from minimum to maximum.
2. SettingsUI: 
   - Add a `[SerializeField] private` reference to the UI
   - Add a public Set method. Connect that method to the UI object in inspector. 
   - Modify `RefreshUI()` to also reflect the new setting.
   - Modify `ResetSetting(string settingName)` to have a case for the new setting.
3. Add a method that is a listener to where that setting should be applied (SettingsApplier for generic)

## How settings work:

When the game starts it reads a saved GameSettings and creates a new, default one if it doesn't exist.

When opening settings menu:

1. A `draft` is created (copy of `Current` settings).
2. Every time you change something only the `draft` is modified, its values are immediately applied to game (not all values work with draft because either rapid changes would cause lag or it doesn't make sense)
3. If you save the `draft` is set as the new true source of setting values and saved to disk. `draft` becomes the new `Current`.
4. If you discard the `draft` the values are set to those from `Current` and `draft` is discarded.
