using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

/// <summary>
/// Starts the MainMenu scene: makes sure the GameManager exists, then shows the splash (once) and the main menu.
/// Lives in the scene and not in a screen prefab, because screens are created by UIManager, which is in the GameManager.
/// </summary>
public class MainMenuStartup : MonoBehaviour
{
    [SerializeField] private GameObject gameManagerPrefab;

    // Static = shared by the whole game, not reset when the MainMenu scene loads again (e.g. back from a level)
    private static bool wasSplashShown;

    private void Awake()
    {
        if (GameManager.Instance == null)
        {
            GameObject gameManager = Instantiate(gameManagerPrefab);
            gameManager.name = "GameManager"; // Rename the instantiated GameManager for clarity
        }
        // Destroy player if it exists, because the player is not supposed to exist in the main menu
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) Destroy(player);
    }

    private IEnumerator Start()
    {
        if (!wasSplashShown)
        {
            wasSplashShown = true;
            UIScreen splash = UIManager.Instance.Open(ScreenId.Splash);
            while (splash != null) yield return null; // Wait until it closes, it's destroyed then
        }
        // Texts are loaded in the background. Without waiting, the menu would show the texts from the prefab
        // ("Button") for a moment. It takes only a few frames, the screen is empty then.
        yield return LocalizationSettings.InitializationOperation; // Also when the language has just been changed
        yield return LocalizationSettings.StringDatabase.GetAllTables(); // Of the selected language
        yield return null;
        UIManager.Instance.Open(ScreenId.MainMenu);
    }
}
