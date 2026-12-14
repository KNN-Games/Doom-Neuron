using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One UI panel (pause menu, prompt, options...). Put it on the panel root and open it through Open() / UIManager.
/// It doesn't know about other screens: UIManager decides what is on top and where "back" goes.
/// </summary>
public class UIScreen : MonoBehaviour
{
    [Tooltip("Selected when the screen opens (gamepad/keyboard navigation).")]
    [SerializeField] private Selectable defaultSelection;
    [Tooltip("Game is paused while this screen is open.")]
    [SerializeField] private bool pausesGame = true;

    public bool PausesGame => pausesGame;
    private GameObject lastSelected; // Remembered when another screen covers this one

    private void OnDestroy()
    {
        if (UIManager.Instance != null) UIManager.Instance.OnScreenDestroyed(this); // e.g. the scene with this screen unloads
    }

    // Methods for buttons (UnityEvents), UIManager lives in another prefab so it can't be referenced directly
    public void Open()
    {
        UIManager.Instance.Open(this);
    }
    public void Close()
    {
        UIManager.Instance.Close(this);
    }

    /// <summary>
    /// Called by UIManager on the "back" input (Esc / B) when this screen is on top. Override to e.g. ask about unsaved changes.
    /// </summary>
    public virtual void Back()
    {
        Close();
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }
    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    public void RememberSelection()
    {
        lastSelected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
    }
    /// <summary>
    /// Selects the button that was selected before this screen got covered, or the default one.
    /// </summary>
    public void RestoreSelection()
    {
        if (lastSelected != null && lastSelected.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
        }
        else if (defaultSelection != null)
        {
            defaultSelection.Select();
        }
        lastSelected = null;
    }
}
