using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Shows and changes the key of one action. Only the action has to be set in the inspector, it does the rest by itself.
/// It changes the key of the device that is used now (gamepad or keyboard).
/// </summary>
public class RebindButton : MonoBehaviour
{
    [SerializeField] private InputActionReference action;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private GameObject resetButton;
    private int bindingIndex; // An action has several keys (bindings), this is the one for the current device
    private InputActionRebindingExtensions.RebindingOperation rebinding; // null = not waiting for a key

    // Keys that click and move between buttons in menus (see the UI map in InputSystem_Actions)
    private static readonly string[] MenuKeys =
    {
        "*/{Submit}", // Enter, A / Cross
        "<Keyboard>/w", "<Keyboard>/a", "<Keyboard>/s", "<Keyboard>/d",
        "<Keyboard>/upArrow", "<Keyboard>/downArrow", "<Keyboard>/leftArrow", "<Keyboard>/rightArrow",
        "<Mouse>/leftButton", "<Mouse>/press",
        "<Gamepad>/dpad", "<Gamepad>/leftStick", "<Gamepad>/rightStick",
        "<Keyboard>/anyKey", // Pressed together with every key, without this it would be assigned instead of e.g. Enter
    };
    private static bool isWaitingForKey;
    private static int lastRebindFrame = -1;
    // Also true in the frame when the rebinding ends, so Esc that cancels it doesn't close the options too
    public static bool IsRebinding => isWaitingForKey || lastRebindFrame == Time.frameCount;

    private void Awake()
    {
        button.onClick.AddListener(StartRebinding);
    }
    private void OnEnable()
    {
        InputManager.Instance.DeviceChanged += OnDeviceChanged;
        SettingsService.Instance.Changed += OnSettingsChanged;
        OnDeviceChanged();
    }
    private void OnDisable()
    {
        rebinding?.Cancel(); // The options were closed while waiting for a key
        SettingsService.Instance.Changed -= OnSettingsChanged;
        if (InputManager.Instance != null) InputManager.Instance.DeviceChanged -= OnDeviceChanged;
    }

    public void ResetSetting() // Activated via reset button
    {
        rebinding?.Cancel();
        action.action.RemoveBindingOverride(bindingIndex);
        SaveKeys();
        button.Select();
    }

    private void StartRebinding()
    {
        if (isWaitingForKey) return; // This or another button, otherwise one key would be assigned to both
        isWaitingForKey = true;
        keyText.text = "...";
        bool isGamepad = InputManager.Instance.IsGamepad;
        bool wasEnabled = action.action.enabled;
        action.action.Disable(); // An enabled action can't be rebound

        // Unity waits for a key and assigns it to the action. Look at the Unity documentation
        rebinding = action.action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath(isGamepad ? "<Gamepad>" : "<Keyboard>")
            .WithCancelingThrough(isGamepad ? "<Gamepad>/select" : "<Keyboard>/escape")
            .OnComplete(_ =>
            {
                EndRebinding(wasEnabled);
                SaveKeys();
            })
            .OnCancel(_ => EndRebinding(wasEnabled));
        // Global actions work in menus too (pause = back), so one key would e.g. click a button and close the screen at once
        if (action.action.actionMap.name == "Global")
        {
            foreach (string path in MenuKeys) rebinding.WithControlsExcluding(path);
        }
        rebinding.Start();
    }
    private void EndRebinding(bool enableAction)
    {
        rebinding.Dispose();
        rebinding = null;
        isWaitingForKey = false;
        lastRebindFrame = Time.frameCount;
        if (enableAction) action.action.Enable();
        ShowKey();
    }
    private void SaveKeys()
    {
        GameSettings settings = SettingsService.Instance.Current;
        settings.bindingOverridesJson = action.asset.SaveBindingOverridesAsJson(); // The changed keys of all actions
        SettingsService.Instance.Save(settings);
    }

    private void OnDeviceChanged()
    {
        rebinding?.Cancel(); // It was waiting for a key of the previous device
        bindingIndex = FindBinding();
        ShowKey();
    }
    private void OnSettingsChanged(GameSettings settings, bool isPreview)
    {
        if (rebinding == null) ShowKey(); // e.g. after resetting all settings
    }
    private void ShowKey()
    {
        InputBinding binding = action.action.bindings[bindingIndex];
        keyText.text = KeyNames.GetDisplayName(binding.effectivePath); // effectivePath = the changed key, or the default one
        resetButton.SetActive(binding.effectivePath != binding.path);
    }
    private int FindBinding()
    {
        for (int i = 0; i < action.action.bindings.Count; i++)
        {
            if (action.action.bindings[i].path.StartsWith("<Gamepad>") == InputManager.Instance.IsGamepad) return i;
        }
        Debug.LogError($"The action {action.action.name} has no key for this device", this);
        return 0;
    }
}
