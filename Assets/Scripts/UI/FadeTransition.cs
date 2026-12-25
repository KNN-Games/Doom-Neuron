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

    /// <summary>
    /// Can be changed from code, also during a fade: the rest of it then plays at the new speed (e.g. skipping the splash).
    /// </summary>
    public float Duration { get => duration; set => duration = value; }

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
        float progress = 0f; // 0 = start, 1 = end
        while (duration > 0f && progress < 1f)
        {
            progress += Time.unscaledDeltaTime / duration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
    }
}
