using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Optional, put it next to a UIScreen to hook things up in the inspector when the screen shows up or hides
/// (play a sound, start an animation, open another screen...).
/// </summary>
/// <remarks>
/// Works also without a UIScreenTransition, start and end are then called right after each other.
/// An end event isn't called when its animation gets interrupted, e.g. the screen closes while it's still fading in.
/// </remarks>
public class UIScreenTransitionEvents : MonoBehaviour
{
    [Tooltip("The screen is active, its show animation is about to play.")]
    [SerializeField] private UnityEvent onShowStart;
    [Tooltip("The show animation ended, the screen is fully visible.")]
    [SerializeField] private UnityEvent onShowEnd;
    [Tooltip("The hide animation is about to play, the screen is still visible.")]
    [SerializeField] private UnityEvent onHideStart;
    [Tooltip("The hide animation ended, the screen is already inactive.")]
    [SerializeField] private UnityEvent onHideEnd;

    // Called by UIScreen
    public void ShowStart() => onShowStart?.Invoke();
    public void ShowEnd() => onShowEnd?.Invoke();
    public void HideStart() => onHideStart?.Invoke();
    public void HideEnd() => onHideEnd?.Invoke();
}
