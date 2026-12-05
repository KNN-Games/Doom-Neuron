# How to add a new setting

1. GameSettings: Add a field with it's default value. Modify Validate() to Clamp it's value from minimum to maximum.
2. 



/// Flow:
/// - Opening the menu creates the draft (a copy of SettingsService.Current).
/// - Every Set... method (connected to the controls in the Inspector) changes the draft and calls SettingsService.Preview(),
///   so the player sees/hears the change immediately, but nothing is saved.
/// - Save writes the draft to disk (SettingsService.Save). Discard calls SettingsService.Revert() and throws the draft away.
///
/// When adding a new setting you have to:
/// 1. Add the field to GameSettings (and clamp it in GameSettings.Validate()).
/// 2. Add the UI reference here and a public Set... method. Connect that method to the control in the Inspector.
/// 3. Show the value in RefreshUI().
/// 4. Make a listener (SettingsApplier, PlayerController...) apply the value in its Apply method.
/// </remarks>