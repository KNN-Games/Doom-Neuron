using UnityEngine;

/// <summary>
/// Opens the screen chosen in the inspector. Call Open() from any event: a button's OnClick,
/// UIScreenTransitionEvents, HoldButton, Interactable...
/// </summary>
/// <remarks>
/// It exists because events in the inspector can't pass a ScreenId to a method, but a field can be a dropdown.
/// </remarks>
public class ScreenOpener : MonoBehaviour
{
    [SerializeField] private ScreenId screen;

    public void Open()
    {
        UIManager.Instance.Open(screen);
    }
}
