using UnityEngine;

/// <summary>
/// Global UI settings and prefabs of the main screens. One asset (Assets/Settings/UISettings), referenced by UIManager.
/// Edit it in Project Settings > _GAME > UI or directly in the Inspector.
/// </summary>
[CreateAssetMenu(fileName = "UISettings", menuName = "Game/UI Settings")]
public class UISettings : ScriptableObject
{
    [Header("Canvas scaling")]
    [Tooltip("CanvasScaler 'Scale With Screen Size': UI is designed for this resolution and scaled to FHD, 2K, 4K.")]
    [SerializeField] private Vector2 referenceResolution = new(1920f, 1080f);
    [Tooltip("0 = match width, 1 = match height.")]
    [Range(0f, 1f)]
    [SerializeField] private float matchWidthOrHeight = 0.5f;

    [Header("Transitions")]
    [Tooltip("Black fade between scenes (now GameManager.fadeDuration).")]
    [SerializeField] private float sceneFadeDuration = 0.3f;
    [Tooltip("Main menu fade in after the splash screen (now MainMenu.fadeInDuration).")]
    [SerializeField] private float menuFadeInDuration = 1f;

    [Header("Colors")]
    [Tooltip("Highlight of a chosen option, e.g. difficulty (now Color.red in MainMenu).")]
    [SerializeField] private Color chosenOptionColor = Color.red;

    [Header("Screen prefabs")]
    // Typed as screens, so only a prefab with that script on its root can be assigned and Instantiate returns the script
    [SerializeField] private SplashScreen splashPrefab;
    [SerializeField] private UIScreen mainMenuPrefab;
    [SerializeField] private UIScreen creditsPrefab;
    [SerializeField] private UIScreen pauseMenuPrefab;
    [SerializeField] private UIScreen optionsMenuPrefab;
    [SerializeField] private UIScreen consolePrefab;
    [SerializeField] private UIScreen saveSlotsPrefab;
    [SerializeField] private UIScreen returnToMainMenuPrefab;
    [SerializeField] private UIScreen deviceLostPrefab;
    [Tooltip("Reusable 'are you sure?' prompt.")]
    [SerializeField] private GameObject promptPrefab; // TODO(#42): UIScreen when UI_Prompt gets its screen script

    public Vector2 ReferenceResolution => referenceResolution;
    public float MatchWidthOrHeight => matchWidthOrHeight;
    public float SceneFadeDuration => sceneFadeDuration;
    public float MenuFadeInDuration => menuFadeInDuration;
    public Color ChosenOptionColor => chosenOptionColor;
    public GameObject PromptPrefab => promptPrefab;

    /// <summary>
    /// The only place that connects a screen's name with its prefab. Used by UIManager.Open(ScreenId).
    /// </summary>
    public UIScreen GetScreenPrefab(ScreenId id)
    {
        switch (id)
        {
            case ScreenId.Splash: return splashPrefab;
            case ScreenId.MainMenu: return mainMenuPrefab;
            case ScreenId.SaveSlots: return saveSlotsPrefab;
            case ScreenId.Credits: return creditsPrefab;
            case ScreenId.Options: return optionsMenuPrefab;
            case ScreenId.PauseMenu: return pauseMenuPrefab;
            case ScreenId.Console: return consolePrefab;
            case ScreenId.ReturnToMainMenu: return returnToMainMenuPrefab;
            case ScreenId.DeviceLost: return deviceLostPrefab;
            default: return null;
        }
    }
}
