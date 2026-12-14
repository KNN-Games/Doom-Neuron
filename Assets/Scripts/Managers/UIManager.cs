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

    public bool IsAnyScreenOpen => openScreens.Count > 0;
    private UIScreen TopScreen => IsAnyScreenOpen ? openScreens[openScreens.Count - 1] : null;

    public void Open(UIScreen screen)
    {
        if (openScreens.Contains(screen)) return;
        if (IsAnyScreenOpen) TopScreen.RememberSelection();
        openScreens.Add(screen);
        if (screen.PausesGame) GameManager.Instance.RequestPause(screen);
        screen.Show();
        screen.RestoreSelection();
    }

    /// <summary>
    /// Closes the screen and every screen opened on top of it.
    /// </summary>
    public void Close(UIScreen screen)
    {
        int index = openScreens.IndexOf(screen);
        if (index < 0) return;
        while (openScreens.Count > index)
        {
            UIScreen closed = TopScreen;
            Remove(closed);
            closed.Hide();
        }
        if (IsAnyScreenOpen) TopScreen.RestoreSelection();
    }

    /// <summary>
    /// "Back" input: the top screen decides what to do (usually closes itself).
    /// </summary>
    public void Back()
    {
        if (IsAnyScreenOpen) TopScreen.Back();
    }

    /// <summary>
    /// Removes a destroyed screen without touching it.
    /// </summary>
    public void OnScreenDestroyed(UIScreen screen)
    {
        if (openScreens.Contains(screen)) Remove(screen);
    }

    private void Remove(UIScreen screen)
    {
        openScreens.Remove(screen);
        if (screen.PausesGame && GameManager.Instance != null) GameManager.Instance.ReleasePause(screen);
    }
}
