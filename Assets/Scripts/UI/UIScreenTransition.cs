using System.Collections;
using UnityEngine;

/// <summary>
/// Animation of a UIScreen showing up and hiding (fade, slide...).
/// Without one the screen shows and hides instantly.
/// </summary>
/// <remarks>
/// Use Time.unscaledDeltaTime in the animations: the game is often paused (time scale 0) while a screen is open.
/// </remarks>
public abstract class UIScreenTransition : MonoBehaviour
{
    /// <summary>
    /// Plays when the screen shows up. The screen is already active.
    /// </summary>
    public abstract IEnumerator PlayShow();

    /// <summary>
    /// Plays before the screen hides. The screen gets deactivated when it ends.
    /// </summary>
    public abstract IEnumerator PlayHide();
}
