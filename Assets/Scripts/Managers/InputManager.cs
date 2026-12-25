using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

/// <summary>
/// Handles the PlayerInput component. Make sure that component uses functions only from this script
/// </summary>
[RequireComponent(typeof(PlayerInput))]
public class InputManager : Singleton<InputManager>
{
    public event Action DeviceChanged; // Fired when the player switches between keyboard and gamepad
    public event Action OnConfirmPressed;
    // DEVICE TYPE
    public enum DeviceType { Keyboard, Xbox, PlayStation, GenericGamepad, }
    public DeviceType CurrentDeviceType { get; private set; }
    public bool IsGamepad => CurrentDeviceType != DeviceType.Keyboard; // Shortcut for "any gamepad"

    private bool IsPlayerPresent => playerController != null;
    private PlayerInput playerInput;
    private PlayerController playerController;
    private UIScreen deviceLostPrompt; // null = not open

    protected override void Awake()
    {
        base.Awake();
        playerInput = GetComponent<PlayerInput>();
    }
    private void Start()
    {
        GameManager.Instance.StateChanged += OnStateChanged;
        OnStateChanged(GameManager.Instance.State);

        // Try to find player
        if (!IsPlayerPresent)
        {
            GameObject potentialPlayer = GameObject.FindWithTag("Player");
            if (potentialPlayer != null)
            {
                SetPlayer(potentialPlayer);
            }
        }
    }
    
    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
    }

    public void SetPlayer(GameObject player)
    {
        playerController = player.GetComponent<PlayerController>();
    }

    private void OnStateChanged(GameState state)
    {
        SetActiveInputMap(state == GameState.Playing ? "Gameplay" : "UI");
        UpdateCursorState();
    }

    // Use this instead of playerInput.SwitchCurrentActionMap() to prevent Global from being disabled
    public void SetActiveInputMap(string name)
    {
        switch (name)
        {
            case "Gameplay":
                playerInput.actions.FindActionMap("Gameplay").Enable();
                playerInput.actions.FindActionMap("UI").Disable();
                //Debug.Log("Gameplay map enabled");
                break;
            case "UI":
                playerInput.actions.FindActionMap("UI").Enable();
                playerInput.actions.FindActionMap("Gameplay").Disable();
                //Debug.Log("UI map enabled");
                break;
            default:
                Debug.LogError("Action map not found");
                break;
        }
    }
    public void UpdateCursorState()
    {
        bool showCursor = (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) && !IsGamepad;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }
    #region DEVICE MANAGEMENT
    public void OnDeviceLost()
    {
        if (IsPlayerPresent && deviceLostPrompt == null)
        {
            deviceLostPrompt = UIManager.Instance.Open(ScreenId.DeviceLost);
        }
        Debug.Log("Device lost");
    }
    public void OnDeviceRegained()
    {
        Debug.Log("Device regained");
    }
    public void OnDeviceChange()
    {
        if (playerInput == null) return;

        DeviceType newType = GetInputDeviceType();
        if (newType == CurrentDeviceType) return; // Nothing changed

        CurrentDeviceType = newType;
        UpdateCursorState();
        DeviceChanged?.Invoke();

        Debug.Log($"Device change: {CurrentDeviceType}");
    }
    private DeviceType GetInputDeviceType()
    {
        if (playerInput.currentControlScheme != "Gamepad") return DeviceType.Keyboard;

        // Assume that gamepad is used. Decide which type.
        var pad = Gamepad.current;
        if (pad == null)
        {
            Debug.LogWarning("Control scheme is Gamepad, but no gamepad found, assuming keyboard");
            return DeviceType.Keyboard;
        }

        // Check the type of the gamepad using the Input System's device classes
        if (pad is XInputController) return DeviceType.Xbox;
        if (pad is DualShockGamepad) return DeviceType.PlayStation;

        // Fallback: check by name/manufacturer reported by the system
        string name = pad.device.description.product ?? string.Empty;
        string manufacturer = pad.device.description.manufacturer ?? string.Empty;

        if (name.Contains("Xbox", StringComparison.OrdinalIgnoreCase)) return DeviceType.Xbox;

        // Check for PlayStation controllers by name or manufacturer
        if (name.Contains("DualSense", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Wireless Controller", StringComparison.OrdinalIgnoreCase) ||
            manufacturer.Contains("Sony", StringComparison.OrdinalIgnoreCase))
            return DeviceType.PlayStation;

        return DeviceType.GenericGamepad;
    }
    #endregion

    #region GAMEPLAY MAP
    // these do not check if player does not exist so that Unity throws an error if u forget to disable this map when player doesn't exist.
    public void OnMove(InputAction.CallbackContext context)
    {
        playerController.moveInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        playerController.Jump();
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        playerController.lookInput = context.ReadValue<Vector2>();
    }
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        playerController.Interact();
    }
    #endregion

    #region UI MAP
    public void OnConfirm(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        OnConfirmPressed?.Invoke();

        // Debug: print the list of subscribers to OnConfirmPressed
        
        //var handlers = OnConfirmPressed?.GetInvocationList();
        //var sb = new System.Text.StringBuilder($"OnConfirmPressed subscribers: {handlers?.Length ?? 0}");
        //if (handlers != null) { foreach (var h in handlers) { sb.Append($"\n - {h.Target}.{h.Method.Name}"); }} Debug.Log(sb.ToString());
    }
    #endregion

    #region GLOBAL MAP
    public void OnTogglePauseMenu(InputAction.CallbackContext context)
    {
        if (!context.started || CheatsManager.Instance.IsConsoleActive || RebindButton.IsRebinding) return;
        UIManager.Instance.Back(); // The screen on top decides what to do (PlayerHUD opens the pause menu)
    }
    public void OnToggleConsole(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        CheatsManager.Instance.ToggleConsole();
    }
    #endregion
}
