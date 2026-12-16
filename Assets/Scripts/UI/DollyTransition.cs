using UnityEngine;

/// <summary>
/// Like the Unity splash screen in the "Dolly" mode: fades in and out, and all the time slowly zooms in,
/// as if the camera was moving closer. Use it instead of a FadeTransition, it already does the fading.
/// </summary>
public class DollyTransition : FadeTransition
{
    [Tooltip("Zoomed around its pivot. Pick a child of the screen, the scale of the Canvas itself is controlled by Unity.")]
    [SerializeField] private RectTransform zoomTarget;
    [Tooltip("How much the scale grows every second, e.g. 0.05 = 5% of the original size.")]
    [SerializeField] private float zoomPerSecond = 0.05f;

    // In Update and not in PlayShow / PlayHide, because the zoom doesn't stop between the fade in and the fade out
    private void Update()
    {
        zoomTarget.localScale += Vector3.one * (zoomPerSecond * Time.unscaledDeltaTime);
    }

    private void OnDisable()
    {
        zoomTarget.localScale = Vector3.one; // Back to the original size for the next time
    }
}
