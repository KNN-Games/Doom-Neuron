using System.Collections;
using UnityEngine;

/// <summary>
/// Logos shown when the game starts. Closes itself after a while, or earlier on confirm / back.
/// It doesn't know what comes next, MainMenuStartup decides that.
/// </summary>
public class SplashScreen : UIScreen
{
    [Tooltip("Seconds from opening (fade in included) until the splash closes by itself.")]
    [SerializeField] private float closeAfter = 3f;
    [Tooltip("Seconds of the fade out when the player skips the splash. Without skipping it takes as long as set in the transition.")]
    [SerializeField] private float skipDuration = 0.7f;

    public override void Show()
    {
        base.Show();
        InputManager.Instance.OnConfirmPressed -= OnConfirm; // Not twice if it was already subscribed
        InputManager.Instance.OnConfirmPressed += OnConfirm; // Confirm skips the splash
        StartCoroutine(CloseAfterDelay());
    }

    public override void Back() // Esc / B
    {
        Skip();
    }

    /// <summary>
    /// Closes the splash with a shorter fade out. Also activated via the EventTrigger (click).
    /// </summary>
    public void Skip()
    {
        if (transition is FadeTransition fade) fade.Duration = skipDuration;
        Close();
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.OnConfirmPressed -= OnConfirm;
    }

    private void OnConfirm()
    {
        if (CheatsManager.Instance.IsConsoleActive) return;
        Skip();
    }

    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSecondsRealtime(closeAfter);
        Close();
    }
}
