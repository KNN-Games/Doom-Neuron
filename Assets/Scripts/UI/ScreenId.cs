using System;

/// <summary>
/// Names of the screens. Which prefab is behind a name is set only in UISettings.
/// </summary>
/// <remarks>
/// Unity saves the numbers in prefabs: add new screens with a new number, don't change the old ones.
/// </remarks>
[Serializable]
public enum ScreenId
{
    Splash = 0,
    MainMenu = 1,
    SaveSlots = 2,
    Credits = 3,
    Options = 4,
    PauseMenu = 5,
    Console = 6,
    ReturnToMainMenu = 7,
    DeviceLost = 8
}
