using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles the main menu, including save slot selection and new game configuration.
/// </summary>
public class MainMenu : Singleton<MainMenu>
{
    // MAIN MENU -> SLOT SELECTION -> GAME CONGIFURATION -> (if new game)INTRO -> GAME
    [Header("References")]
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject saveSlotPanel;
    [SerializeField] private GameObject deleteSavePrompt;
    [SerializeField] private Button yesPromptButton;
    [SerializeField] private GameObject newGameConfigPanel;
    [SerializeField] private GameObject[] saveSlots;
    [SerializeField] private SplashScreen splashScreen;
    [SerializeField] private Button[] mainMenuButtons;
    [SerializeField] private Button[] difficultyButtons; // 0 - easy button, 1 - medium button, 2 - hard button
    [Header("Settings")]
    [SerializeField] private float fadeInDuration;
    [SerializeField] private string firstLevel = "TestArena"; // Scene where a new game starts
    [HideInInspector] public bool isInSplashScreen;
    private SaveManager saveManager;

    protected override void Awake()
    {
        base.Awake();
        // Ensure the GameManager exists in the scene
        if (GameManager.Instance == null)
        {
            GameObject gameManager = Instantiate(gameManagerPrefab);
            gameManager.name = "GameManager"; // Rename the instantiated GameManager for clarity
        }
        // Destroy player if it exists, because the player is not supposed to exist in the main menu
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Destroy(player);
        }
    }

    private void Start() // Technically more efficent than calling instance every time
    {
        saveManager = SaveManager.Instance;
        InputManager.Instance.OnConfirmPressed += EndSplashScreen; // Confirm button can skip splash screen
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnConfirmPressed -= EndSplashScreen;
        }
    }

    #region MAIN MENU
    public void OpenSlotSelection()
    {
        // If 0 save files exist start new game immediately for dramatic effect.
        if (saveManager.GetSaveCount() == 0)
        {
            saveManager.saveSlot = 0;
            OpenNewGameConfiguration();
        }
        else
        {
            saveSlots[0].GetComponent<Button>().Select(); // Select first slot by default for non-mouse navigation
            saveSlotPanel.SetActive(true);
            mainMenuPanel.SetActive(false);
            UpdateSaveSlotUI();
        }
    }
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        OptionsMenu.Instance.OpenOptionsMenu();
    }
    public void StartCreditsSequence() // TODO(#22) "Create credits sequence"
    {
        // Start the credits sequence
        creditsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }
    public void ExitGame()
    {
        Debug.Log("This would exit the game");
        Application.Quit();
    }
    #endregion

    #region SLOT SELECT SCREEN
    public void LoadGame(int slot)
    {
        SaveData data = saveManager.Load(slot);
        saveManager.saveSlot = slot; // VERY IMPORTANT! This is the only place where saveSlot is set
        if (data == null)
        {
            OpenNewGameConfiguration();
            return;
        }
        saveManager.LoadGame(data);
    }
    public void OpenDeleteSavePrompt(int slot)
    {
        deleteSavePrompt.SetActive(true);
        yesPromptButton.Select();
        saveManager.saveSlot = slot; // Slot to delete
    }
    public void CloseDeleteSavePrompt()
    {
        deleteSavePrompt.SetActive(false);
        saveSlots[saveManager.saveSlot].GetComponent<Button>().Select();
        saveManager.saveSlot = -1; // Reset slot
    }
    public void DeleteSave()
    {
        deleteSavePrompt.SetActive(false);
        saveManager.DeleteSave();
        UpdateSaveSlotUI();
        saveSlots[saveManager.saveSlot].GetComponent<Button>().Select();
    }
    #endregion

    #region NEW GAME CONFIG SCREEN
    public void ConfirmGame() // Start new game
    {
        GameManager.Instance.playTime = 0f;
        _ = GameManager.Instance.LoadScene(firstLevel); // Player is created on the level's PlayerSpawn and the game is saved
    }
    public void SetNewGameDifficulty(int difficulty)
    {
        // This will be changed when graphical assets are added, 
        // but for now it will just change the button color to red for the selected difficulty.
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            difficultyButtons[i].image.color = (i + 1 == difficulty) ? Color.red : Color.white;
        }
        GameManager.Instance.SetDifficulty(difficulty);
    }
    #endregion

    public void EndSplashScreen() // Used by SplashScreen.cs
    {
        if (!isInSplashScreen || CheatsManager.Instance.IsConsoleActive) return;
        isInSplashScreen = false;
        splashScreen.gameObject.SetActive(false);
        StartCoroutine(FadeInMainMenu(fadeInDuration));
    }

    private void OpenMainMenu()
    {
        mainMenuPanel.SetActive(true);
        saveSlotPanel.SetActive(false);
        // Select "Start" button by default for non-mouse navigation
        mainMenuButtons[0].Select();
    }

    private IEnumerator FadeInMainMenu(float duration)
    {
        mainMenuPanel.SetActive(true);
        foreach (Button button in mainMenuButtons)
        {
            button.interactable = false;
        }
        CanvasGroup canvasGroup = mainMenuPanel.GetComponent<CanvasGroup>();
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
        foreach (Button button in mainMenuButtons)
        {
            button.interactable = true;
        }
        // Select "Start" button by default for non-mouse navigation
        mainMenuButtons[0].Select();
    }
    public void ReturnToMainMenu() // Used by buttons. Move 1 step backward.
    {
        if (newGameConfigPanel.activeSelf)
        {
            // If no save files exist, return to main menu instead of slots
            if (saveManager.GetSaveCount() == 0)
            {
                newGameConfigPanel.SetActive(false);
                OpenMainMenu();
                return;
            }
            // Move back to slots
            newGameConfigPanel.SetActive(false);
            OpenSlotSelection();
        }
        else // Assume saveSlotPanel is active or going to from options menu - ExitSettings() in OptionsMenu.cs
        {
            OpenMainMenu();
        }
    }
    private void OpenNewGameConfiguration() // No button does this directly, only based on context.
    {
        mainMenuPanel.SetActive(false);
        saveSlotPanel.SetActive(false);
        newGameConfigPanel.SetActive(true);
        // Select medium difficulty by default
        difficultyButtons[1].Select();
        SetNewGameDifficulty(2);
    }
    private void UpdateSaveSlotUI() // Update every slot
    {
        for (int i = 0; i <= 5; i++)
        {
            SaveData data = saveManager.Load(i);
            saveSlots[i].GetComponent<SlotTextHandler>().UpdateSlot(data);
        }
    }
}