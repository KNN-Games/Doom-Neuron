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

    public override void Show()
    {
        base.Show();
        InputManager.Instance.OnConfirmPressed -= OnConfirm; // Not twice if it was already subscribed
        InputManager.Instance.OnConfirmPressed += OnConfirm; // Confirm skips the splash
        StartCoroutine(CloseAfterDelay());
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.OnConfirmPressed -= OnConfirm;
    }

    private void OnConfirm()
    {
        if (CheatsManager.Instance.IsConsoleActive) return;
        Close();
    }

    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSecondsRealtime(closeAfter);
        Close();
    }
}
