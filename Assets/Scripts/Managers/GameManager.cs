using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Knows what the game is doing (State) and is the only place that loads scenes.
/// Other systems don't call each other on pause/death, they subscribe to StateChanged and react themselves.
/// Also holds variables that don't fit anywhere else.
/// Remember to not directly reference GameManager GameObject in scenes, but instead use GameManager.Instance to access the singleton instance.
/// </summary>
public class GameManager : Singleton<GameManager>
{
    private const string MainMenuScene = "MainMenu";

    public GameState State { get; private set; }
    public event Action<GameState> StateChanged;

    public float playTime; // Total playtime in seconds
    public float lastSaved;
    public Difficulty Difficulty { get; private set; } // current difficulty level
    // Certain options are stored here because:
    // For example FOV must be applied to player camera, but it does not exist in main menu, so the player needs to get it when he gets created.
    [HideInInspector] public float fov;
    [SerializeField] private float fadeDuration = 0.3f;

    // Everyone who currently wants the game paused (pause menu, console, options...). The game is paused while this is not empty.
    private readonly HashSet<object> pauseSources = new();
    private CanvasGroup fader;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return; // duplicate, already destroyed
        DontDestroyOnLoad(gameObject);
        fader = CreateFader();
        SetState(SceneManager.GetActiveScene().name == MainMenuScene ? GameState.MainMenu : GameState.Playing);
    }
    private void Update()
    {
        playTime += Time.deltaTime;
        lastSaved += Time.deltaTime; // SaveManager.Save() and SaveManager.LoadGame() resets this when it saves, so we can use this to determine when to save next
    }

    #region STATE
    /// <summary>
    /// Pause the game on behalf of source (usually the caller: this). Several sources can hold a pause at once,
    /// the game resumes only after all of them call ReleasePause.
    /// </summary>
    public void RequestPause(object source)
    {
        pauseSources.Add(source);
        if (State == GameState.Playing) SetState(GameState.Paused);
    }

    public void ReleasePause(object source)
    {
        pauseSources.Remove(source);
        if (State == GameState.Paused && pauseSources.Count == 0) SetState(GameState.Playing);
    }

    public void PlayerDied()
    {
        SetState(GameState.Dead);
    }

    // @TODO: it's here only for cheats menu's 'whole' command
    public void PlayerRevived()
    {
        if (State == GameState.Dead) SetState(PlayingOrPaused());
    }

    private GameState PlayingOrPaused()
    {
        return pauseSources.Count > 0 ? GameState.Paused : GameState.Playing;
    }

    private void SetState(GameState newState)
    {
        if (State == newState) return;
        State = newState;
        // Time runs only when the player is in control (and in the main menu, which uses it for animations)
        // @TODO: to be discussed if we will have all menus with unscaled animations so timeScale will mean only gameplay time passing.
        Time.timeScale = newState == GameState.Playing || newState == GameState.MainMenu ? 1f : 0f;
        StateChanged?.Invoke(newState);
    }
    #endregion

    #region SCENE LOADING
    /// <summary>
    /// Loads a scene with a fade. The only place that should call SceneManager. Calls made while already loading are ignored.
    /// Order for levels: fade out -> load scene -> restore save (or put the player on PlayerSpawn) -> save -> fade in.
    /// </summary>
    public async Awaitable LoadScene(string scene)
    {
        if (State == GameState.Loading) return;
        SetState(GameState.Loading);
        fader.blocksRaycasts = true;

        try
        {
            await Fade(1f);
            await SceneManager.LoadSceneAsync(scene);
            if (scene == MainMenuScene)
            {
                SetState(GameState.MainMenu);
            }
            else
            {
                // Nothing has to be saved before the old scene is gone (the player survives scene changes).
                // The new scene needs the player in place before the auto-save.
                if (!SaveManager.Instance.ApplyPendingLoad()) PlacePlayerOnSpawn();
                SaveManager.Instance.Save();
                SetState(PlayingOrPaused());
            }
            await Fade(0f);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            fader.blocksRaycasts = false;
        }
    }

    private void PlacePlayerOnSpawn()
    {
        PlayerSpawn spawn = FindAnyObjectByType<PlayerSpawn>();
        if (spawn == null)
        {
            Debug.LogWarning($"No PlayerSpawn in scene {SceneManager.GetActiveScene().name}, the player stays where it was.");
            return;
        }
        spawn.PlacePlayer();
    }

    private async Awaitable Fade(float targetAlpha)
    {
        float startAlpha = fader.alpha;
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime; // time scale is 0 while loading
            fader.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            await Awaitable.NextFrameAsync();
        }
        fader.alpha = targetAlpha;
    }

    private CanvasGroup CreateFader() // Black full-screen image drawn over every other canvas
    {
        GameObject faderObject = new("Fader", typeof(Canvas), typeof(CanvasGroup), typeof(Image));
        faderObject.transform.SetParent(transform, false);
        Canvas canvas = faderObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        faderObject.GetComponent<Image>().color = Color.black;
        CanvasGroup group = faderObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        return group;
    }
    #endregion

    // Sets the difficulty level. Can be called from console or from main menu
    public void SetDifficulty(int newDifficulty)
    {
        SetDifficulty((Difficulty)newDifficulty);
    }
    public void SetDifficulty(Difficulty newDifficulty)
    {
        Difficulty = newDifficulty;
    }
}
public enum Difficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}
