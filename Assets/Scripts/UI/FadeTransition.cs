using System.Collections;
using UnityEngine;

/// <summary>
/// Fades the screen in and out with its CanvasGroup.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class FadeTransition : UIScreenTransition
{
    [Tooltip("Seconds. Fade in and fade out take the same time.")]
    [SerializeField] private float duration = 0.2f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (canvasGroup == null) return;
        // The screen was hidden, so it starts transparent and fades in
        canvasGroup.alpha = 0f;
    }

    public override IEnumerator PlayShow()
    {
        yield return Fade(1f);
    }

    public override IEnumerator PlayHide()
    {
        yield return Fade(0f);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (canvasGroup == null) yield break;

        // Starts from the current alpha, so a fade interrupted in the middle continues from there
        float startAlpha = canvasGroup.alpha;
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
    }
}
