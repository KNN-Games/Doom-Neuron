using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One UI panel (pause menu, prompt, options...). Put it on the panel root and open it through Open() / UIManager.
/// It doesn't know about other screens: UIManager decides what is on top and where "back" goes.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIScreen : MonoBehaviour
{
    [Tooltip("Selected when the screen opens (gamepad/keyboard navigation).")]
    [SerializeField] private Selectable defaultSelection;
    [Tooltip("Game is paused while this screen is open.")]
    [SerializeField] private bool pausesGame = true;
    [Tooltip("The back input (Esc / B) closes this screen. Turn off for screens like the main menu or the death screen.")]
    [SerializeField] private bool closeOnBack = true;
    [Tooltip("Hidden while another screen is open on top of it (e.g. the HUD under the pause menu). " +
             "Don't use it on a screen that has other screens inside it, they would be hidden too.")]
    [SerializeField] private bool hideWhenCovered;

    public bool PausesGame => pausesGame;
    private GameObject lastSelected; // Remembered when another screen covers this one
    private CanvasGroup cg;

    virtual protected void Awake()
    {
        cg = GetComponent<CanvasGroup>();
    }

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
        if (closeOnBack) Close();
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }
    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Called by UIManager when another screen opens on top of this one (true) or the one on top closes (false).
    /// A covered screen can't be clicked or navigated to with a gamepad.
    /// </summary>
    public void SetCovered(bool covered)
    {
        cg.interactable = !covered;
        if (hideWhenCovered) gameObject.SetActive(!covered);
    }

    /// <summary>
    /// Screens with their own Canvas are drawn in the order they were opened. Screens without one are drawn
    /// in the hierarchy order of their parent canvas.
    /// </summary>
    public void SetSortingOrder(int order)
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) return;
        canvas.overrideSorting = true;
        canvas.sortingOrder = order;
    }

    public void RememberSelection()
    {
        lastSelected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
    }
    /// <summary>
    /// Selects the button that was selected before this screen got covered, or the default one.
    /// Waits one frame: the key that opened the screen (e.g. Enter in the console) would otherwise click the selected button right away.
    /// </summary>
    public async void RestoreSelection()
    {
        await Awaitable.NextFrameAsync();
        // During that frame the screen could get destroyed (this == null in Unity), closed or covered by another one
        if (this == null || !gameObject.activeInHierarchy || !cg.interactable) return;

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
