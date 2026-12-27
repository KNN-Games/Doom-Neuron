using System;
using TMPro;
using UnityEngine;

/// <summary>
/// "Are you sure?" prompt before going back to the main menu. Shows the time since the last save.
/// </summary>
public class ReturnToMainMenuPrompt : UIScreen
{
    [SerializeField] private TextMeshProUGUI lastSavedText;

    public override void Show()
    {
        base.Show();
        lastSavedText.text = Format(GameManager.Instance.lastSaved);
    }

    public void Confirm() // Activated via Canvas button
    {
        _ = GameManager.Instance.LoadScene("MainMenu");
    }

    private static string Format(float seconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(seconds);
        return string.Format
        (
            "{0:D3}:{1:D2}:{2:D2}",
            (int)time.TotalHours,
            time.Minutes,
            time.Seconds
        );
    }
}
