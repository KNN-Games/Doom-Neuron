using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps the open screens in a stack. Opening a screen puts it on top, going back closes the top one
/// and returns to the one below (with its selected button). Screens that pause the game hold a pause in GameManager while open.
/// Lives in the GameManager prefab.
/// </summary>
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private UISettings settings;
    public UISettings Settings => settings;

    // Open screens in the order they were opened. The last one is on top (visible, has the selection).
    private readonly List<UIScreen> openScreens = new();

    // Sorting order of the first screen's canvas, the next ones get +1, +2... Canvases that aren't screens yet
    // (e.g. options in GameManager with 100) stay above them.
    private const int FirstSortingOrder = 10;

    public bool IsAnyScreenOpen => openScreens.Count > 0;
    private UIScreen TopScreen => IsAnyScreenOpen ? openScreens[openScreens.Count - 1] : null;

    /// <summary>
    /// Creates the screen from its prefab in UISettings and opens it. It's destroyed when it closes.
    /// Returns the created screen, or null if there is no prefab for it.
    /// </summary>
    public UIScreen Open(ScreenId id)
    {
        UIScreen prefab = settings.GetScreenPrefab(id);
        if (prefab == null)
        {
            Debug.LogError($"No prefab for the {id} screen in UISettings", settings);
            return null;
        }
        UIScreen screen = Instantiate(prefab);
        screen.name = prefab.name; // Without "(Clone)"
        screen.DestroyWhenClosed = true;
        Open(screen);
        return screen;
    }

    /// <summary>
    /// Opens a screen that already exists, e.g. a prompt inside another screen.
    /// </summary>
    public void Open(UIScreen screen)
    {
        if (openScreens.Contains(screen)) return;
        if (IsAnyScreenOpen)
        {
            TopScreen.RememberSelection();
            TopScreen.SetCovered(true);
        }
        openScreens.Add(screen);
        if (screen.PausesGame) GameManager.Instance.RequestPause(screen);
        screen.Show();
        screen.SetSortingOrder(FirstSortingOrder + openScreens.Count - 1);
        screen.RestoreSelection();
    }

    /// <summary>
    /// Closes the screen and every screen opened on top of it.
    /// </summary>
    public void Close(UIScreen screen)
    {
        int index = openScreens.IndexOf(screen);
        if (index < 0) return;
        // Only the closed screen plays its hide animation. The ones above it disappear instantly: they can be inside it
        // (the prompt is inside the pause menu) and an animation stopped by deactivating the parent would never finish.
        while (openScreens.Count > index + 1)
        {
            UIScreen above = TopScreen;
            Remove(above);
            above.Hide(true);
        }
        Remove(screen);
        if (IsAnyScreenOpen)
        {
            TopScreen.SetCovered(false);
            TopScreen.RestoreSelection();
        }
        // At the end, because the hide events can open another screen (it lands on top of the one below)
        screen.Hide(false);
    }

    /// <summary>
    /// "Back" input: the top screen decides what to do (usually closes itself).
    /// </summary>
    public void Back()
    {
        if (IsAnyScreenOpen) TopScreen.Back();
    }

    /// <summary>
    /// Covers or uncovers the screen on top by hand.
    /// TODO(#42): remove when OptionsMenu is a UIScreen, until then it isn't in the stack and has to do it itself.
    /// </summary>
    public void SetTopCovered(bool covered)
    {
        if (!IsAnyScreenOpen) return;
        if (covered) TopScreen.RememberSelection();
        TopScreen.SetCovered(covered);
        if (!covered) TopScreen.RestoreSelection();
    }

    /// <summary>
    /// Removes a destroyed screen without touching it.
    /// </summary>
    public void OnScreenDestroyed(UIScreen screen)
    {
        if (!openScreens.Contains(screen)) return;
        bool wasTop = screen == TopScreen;
        Remove(screen);
        if (wasTop && IsAnyScreenOpen) TopScreen.SetCovered(false); // The screen below is on top now
    }

    private void Remove(UIScreen screen)
    {
        openScreens.Remove(screen);
        if (screen.PausesGame && GameManager.Instance != null) GameManager.Instance.ReleasePause(screen);
    }
}
