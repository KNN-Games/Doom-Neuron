using System.Collections;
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
    [Tooltip("On: opens by itself when the scene starts. Off: hidden until something calls Open(). " +
             "The object has to be active in the scene, an inactive one always waits for Open().")]
    [SerializeField] private bool openAtStart = true;

    public bool PausesGame => pausesGame;
    public bool DestroyWhenClosed { get; set; } // Set by UIManager for screens it created from a prefab
    private GameObject lastSelected; // Remembered when another screen covers this one
    private CanvasGroup cg;
    protected UIScreenTransition transition; // Optional, null = show and hide instantly
    private UIScreenTransitionEvents transitionEvents; // Optional, events set in the inspector
    private Coroutine runningTransition;
    private bool isOpen;
    private bool isCovered; // Another screen is open on top of this one
    private bool isHiding;  // The hide animation is playing

    virtual protected void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.ignoreParentGroups = true;
        transition = GetComponent<UIScreenTransition>();
        transitionEvents = GetComponent<UIScreenTransitionEvents>();
    }

    // In Start, because UIManager may not exist yet in Awake
    protected virtual void Start()
    {
        if (openAtStart) Open(); // Does nothing if it's already open
        // A screen that was inactive in the scene gets its Start only after it's opened, it can't be hidden then
        else if (!isOpen) gameObject.SetActive(false);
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

    /// <summary>
    /// Called by UIManager when the screen opens.
    /// </summary>
    public virtual void Show()
    {
        isOpen = true;
        isCovered = false;
        SetVisible(true, false);
    }
    /// <summary>
    /// Called by UIManager when the screen closes. Instantly = without the hide animation.
    /// </summary>
    public virtual void Hide(bool instantly)
    {
        isOpen = false;
        SetVisible(false, instantly);
    }

    /// <summary>
    /// Creates the other screen from its prefab in UISettings and opens it.
    /// </summary>
    public void OpenOther(ScreenId id)
    {
        UIManager.Instance.Open(id);
    }

    /// <summary>
    /// Called by UIManager when another screen opens on top of this one (true) or the one on top closes (false).
    /// A covered screen can't be clicked or navigated to with a gamepad.
    /// </summary>
    public void SetCovered(bool covered)
    {
        isCovered = covered;
        UpdateCanvasGroup();
        if (hideWhenCovered) SetVisible(!covered, false);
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

    private void SetVisible(bool visible, bool instantly)
    {
        // Stop the animation that is still playing, e.g. the screen opens again while it's hiding
        if (runningTransition != null) StopCoroutine(runningTransition);
        runningTransition = null;

        if (visible)
        {
            isHiding = false;
            gameObject.SetActive(true);
            UpdateCanvasGroup();
            if (transitionEvents != null) transitionEvents.ShowStart();
            if (transition != null) runningTransition = StartCoroutine(ShowWithTransition());
            else if (transitionEvents != null) transitionEvents.ShowEnd();
            return;
        }

        // No events for a screen that is already hidden, and no second start when it's already hiding
        bool wasActive = gameObject.activeSelf;
        if (transitionEvents != null && wasActive && !isHiding) transitionEvents.HideStart();

        // A coroutine can't run on an inactive object, so a screen that is already hidden is just deactivated
        if (instantly || transition == null || !gameObject.activeInHierarchy)
        {
            FinishHiding(wasActive);
        }
        else
        {
            isHiding = true;
            UpdateCanvasGroup();
            runningTransition = StartCoroutine(HideAfterTransition());
        }
    }

    private IEnumerator ShowWithTransition()
    {
        yield return transition.PlayShow();
        runningTransition = null;
        if (transitionEvents != null) transitionEvents.ShowEnd();
    }

    private IEnumerator HideAfterTransition()
    {
        yield return transition.PlayHide();
        runningTransition = null;
        FinishHiding(true);
    }

    private void FinishHiding(bool callEvents)
    {
        isHiding = false;
        gameObject.SetActive(false);
        if (transitionEvents != null && callEvents) transitionEvents.HideEnd();
        OnHidden();
        // A screen that is only covered (hideWhenCovered) is hidden but still open, it will come back
        if (DestroyWhenClosed && !isOpen) Destroy(gameObject);
    }

    /// <summary>
    /// Called when the screen is fully hidden (after the hide animation).
    /// </summary>
    protected virtual void OnHidden()
    {
    }

    private void UpdateCanvasGroup()
    {
        // The screen can be used only when nothing covers it and it isn't hiding
        bool usable = !isCovered && !isHiding;
        cg.interactable = usable;
        cg.blocksRaycasts = usable;
    }
}
