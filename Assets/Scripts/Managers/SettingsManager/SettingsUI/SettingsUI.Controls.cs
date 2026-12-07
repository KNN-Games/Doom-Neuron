using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DeviceType = InputManager.DeviceType; // Keyboard, Xbox, PlayStation or GenericGamepad. The alias wins over UnityEngine.DeviceType
// Just to be clear UnityEngine.DeviceType is an enum that has nothing to do with the InputSystem, we can't use it to detect the type of gamepad. 

/// <summary>
/// This file contains the logic related to the "Controls" section of the SettingsUI: key rebinding and button icons.
/// </summary>
public partial class SettingsUI
{
    // These dictionaries hold "the input name that Unity will detect", "what to write in the TMPRO text"
    private static readonly Dictionary<string, string> xboxButtonNames = new()
    {
        { "buttonSouth", "<sprite name=\"xbox_a\">" },
        { "buttonNorth", "<sprite name=\"xbox_y\">" },
        { "buttonEast", "<sprite name=\"xbox_b\">" },
        { "buttonWest", "<sprite name=\"xbox_x\">" },
        { "leftShoulder", "<sprite name=\"xbox_lb\">" },
        { "rightShoulder", "<sprite name=\"xbox_rb\">" },
        { "leftTrigger", "<sprite name=\"xbox_lt\">" },
        { "rightTrigger", "<sprite name=\"xbox_rt\">" },
        { "leftStickPress", "<sprite name=\"xbox_ls\">" },
        { "rightStickPress", "<sprite name=\"xbox_rs\">" },
        { "start", "<sprite name=\"xbox_menu\">" },
        { "select", "<sprite name=\"xbox_view\">" },
        { "dpad/up", "<sprite name=\"xbox_dpad_up\">" },
        { "dpad/down", "<sprite name=\"xbox_dpad_down\">" },
        { "dpad/left", "<sprite name=\"xbox_dpad_left\">" },
        { "dpad/right", "<sprite name=\"xbox_dpad_right\">" },
    };
    private static readonly Dictionary<string, string> playstationButtonNames = new()
    {
        { "buttonSouth", "<sprite name=\"ps_cross\">" },
        { "buttonNorth", "<sprite name=\"ps_triangle\">" },
        { "buttonEast", "<sprite name=\"ps_circle\">" },
        { "buttonWest", "<sprite name=\"ps_square\">" },
        { "leftShoulder", "<sprite name=\"ps_l1\">" },
        { "rightShoulder", "<sprite name=\"ps_r1\">" },
        { "leftTrigger", "<sprite name=\"ps_l2\">" },
        { "rightTrigger", "<sprite name=\"ps_r2\">" },
        { "leftStickPress", "<sprite name=\"ps_l3\">" },
        { "rightStickPress", "<sprite name=\"ps_r3\">" },
        { "start", "<sprite name=\"ps_options\">" },
        { "select", "<sprite name=\"ps_share\">" },
        { "dpad/up", "<sprite name=\"ps_dpad_up\">" },
        { "dpad/down", "<sprite name=\"ps_dpad_down\">" },
        { "dpad/left", "<sprite name=\"ps_dpad_left\">" },
        { "dpad/right", "<sprite name=\"ps_dpad_right\">" },
    };

    // Any device type other than Keyboard is a gamepad
    private static string DevicePath(DeviceType device) => device == DeviceType.Keyboard ? "<Keyboard>" : "<Gamepad>"; // Convert DeviceType to string

    // One action together with the button that rebinds it. The same button is used for the keyboard and the gamepad binding (depending on the active device)
    private readonly struct RebindEntry
    {
        public readonly InputAction Action;
        public readonly RebindButton Button;
        public RebindEntry(InputAction action, RebindButton button)
        {
            Action = action;
            Button = button;
        }
    }
    private readonly List<RebindEntry> rebinds = new(); // Filled in Start()

    // The asset that holds all actions. Key bindings are saved to GameSettings as the overrides of this whole asset
    private InputActionAsset InputAsset => jumpAction.action.actionMap.asset;
    private InputActionRebindingExtensions.RebindingOperation rebindOperation; // Null when not rebinding

    /// <summary>
    /// Turns a binding path into text or sprite for the button. 
    /// </summary>
    /// <remarks>
    /// Xbox => xbox sprite
    /// Generic => xbox sprite (because generic gamepads can look very different, so we don't have a special sprite for them)
    /// PlayStation => playstation sprite
    /// Keyboard => "Left Shift" or "E" or whatever the Input System thinks is a readable name
    /// </remarks>
    private string GetBindingDisplayName(string bindingPath) // Input string example: "<Gamepad>/buttonSouth"
    {
        // Gamepad buttons with a sprite for the current gamepad brand (Xbox / PlayStation)
        if (bindingPath.StartsWith("<Gamepad>/"))
        {
            string controlPath = bindingPath["<Gamepad>/".Length..];
            // Honestly idk if there is anything cool to do with generic gemepads because they can all look so different, 
            // using a special sprite doesn't make sense. I made them just use xbox sprites instead.
            var sprites = InputManager.Instance.CurrentDeviceType == DeviceType.PlayStation ? playstationButtonNames : xboxButtonNames;
            if (sprites.TryGetValue(controlPath, out string sprite)) return sprite;
        }
        // Keyboard: let the Input System make a readable name, e.g. "Left Shift"
        return InputControlPath.ToHumanReadableString(bindingPath, InputControlPath.HumanReadableStringOptions.OmitDevice).ToUpper();
        // Why did I spend so much time on this? No one is ever gonna play this game on a gamepad.
    }
    /// <summary>
    /// Find the index of the exact binding based on device
    /// </summary>
    /// <param name="action">The action to search in</param>
    /// <param name="device">Keyboard, or any gamepad type</param>
    /// <returns>the index, or -1 if not found</returns>
    /// <remarks>
    /// Most actions look like this (example: Interact):
    /// [0] "Keyboard/e" on device Keyboard or Mouse (keyboard and mouse are treated as one device)
    /// [1] "Gamepad/buttonWest" on device Gamepad
    /// But the order may be reversed, so we have to look for the right one.
    /// </remarks>
    private int FindBinding(InputAction action, DeviceType device)
    {
        string deviceGroup = DevicePath(device);
        for (int i = 0; i < action.bindings.Count; i++)
        {
            string path = action.bindings[i].path;
            bool matches = device == DeviceType.Keyboard
                ? path.StartsWith("<Keyboard>") || path.StartsWith("<Mouse>")
                : path.StartsWith(deviceGroup);

            if (matches) return i;
        }
        Debug.LogError("Input action path not found!");
        return -1;
    }
    private static bool IsRebound(InputBinding binding) // As in: is the key different from the default one?
    {
        return !string.IsNullOrEmpty(binding.overridePath) && binding.overridePath != binding.path;
    }
    // Reads all overrides from the asset as JSON. Returns "" when nothing is rebound, so "no changes" always looks the same as in the default GameSettings
    private string ReadOverridesJson()
    {
        InputActionAsset asset = InputAsset;
        foreach (var binding in asset.bindings)
        {
            if (binding.hasOverrides) return asset.SaveBindingOverridesAsJson();
        }
        return "";
    }

    /// <summary>
    /// Perform an interactive rebind
    /// </summary>
    /// <remarks>
    /// We allow to bind multiple keys to the same actions because its funny
    /// </remarks>
    private void BeginRebind(RebindEntry entry, DeviceType device)
    {
        if (rebindOperation != null) return;
        int bindingIndex = FindBinding(entry.Action, device);
        if (bindingIndex < 0) return;
        // ADD HERE: Some UI element should appear that blocks all other buttons and tells the player to press a key or button.
        // DO THIS ONCE Dawid CHANGES GAME MANAGER PREFAB, SO IT DOESN"T GET OVERWRITTEN

        string cancelKey = device == DeviceType.Keyboard ? "<Keyboard>/escape" : "<Gamepad>/select";
        bool wasEnabled = entry.Action.enabled;
        rebindOperation = entry.Action.PerformInteractiveRebinding(bindingIndex); // Initialize the rebind operation
        ChangeBindingsText(true);
        entry.Action.Disable();

        // Perform an interactive rebind. Look at the Unity documentation.
        rebindOperation
            .WithControlsHavingToMatchPath(DevicePath(device))
            .WithCancelingThrough(cancelKey)
            .OnComplete(operation =>
            {
                FinishRebind(operation, entry, wasEnabled);
                Debug.Log($"{entry.Action.name} rebound to {entry.Action.bindings[bindingIndex].effectivePath}");
                if (draft == null) return; // The menu was closed during the rebind (should not be possible), REMOVE WHEN UI BLOCKER ADDED
                InputBinding binding = entry.Action.bindings[bindingIndex];
                if (binding.overridePath == binding.path) entry.Action.RemoveBindingOverride(bindingIndex); // Same as default
                draft.bindingOverridesJson = ReadOverridesJson(); // The new key is now a part of the draft
                PreviewDraft();
                UpdateKeyRebindButtons();
            })
            .OnCancel(operation =>
            {
                FinishRebind(operation, entry, wasEnabled);
                Debug.Log("Rebinding cancelled.");
            })
            .Start();
    }
    private void FinishRebind(InputActionRebindingExtensions.RebindingOperation operation, RebindEntry entry, bool wasEnabled)
    {
        operation.Dispose();
        if (wasEnabled) entry.Action.Enable();
        ChangeBindingsText(false);
        rebindOperation = null;
    }
    /// <summary>
    /// Set one key back to the default (used by the reset button next to the rebind button)
    /// </summary>
    private void ResetBinding(RebindEntry entry, DeviceType device)
    {
        if (!CanEdit || rebindOperation != null) return;
        int bindingIndex = FindBinding(entry.Action, device);
        if (bindingIndex < 0) return;

        entry.Action.RemoveBindingOverride(bindingIndex);
        draft.bindingOverridesJson = ReadOverridesJson();
        PreviewDraft();
        UpdateKeyRebindButtons();
    }
    private void ChangeBindingsText(bool rebindStatus)
    {
        string newText = rebindStatus ? "REBIND" : "CHANGE BINDINGS";
        changeBindingsLocalizedText.StringReference.TableEntryReference = newText;
        changeBindingsLocalizedText.RefreshString();
    }
    public void UpdateKeyRebindButtons()
    {
        DeviceType activeDevice = InputManager.Instance.CurrentDeviceType;
        bool isGamepad = InputManager.Instance.IsGamepad;
        // Handle Rebind section
        deviceDetectedLocalizedText.StringReference.TableEntryReference = isGamepad ? "GAMEPAD DETECTED" : "KEYBOARD AND MOUSE DETECTED";
        foreach (var rebind in rebinds)
        {
            int bindingIndex = FindBinding(rebind.Action, activeDevice);
            if (bindingIndex < 0) continue;

            // The live action already contains the previewed keys, so we can read the state straight from it
            InputBinding binding = rebind.Action.bindings[bindingIndex];
            rebind.Button.ChangeOnClickAction(
                () => BeginRebind(rebind, activeDevice),
                () => ResetBinding(rebind, activeDevice));
            rebind.Button.UpdateButton(GetBindingDisplayName(binding.effectivePath), IsRebound(binding));
        }
        deviceDetectedLocalizedText.RefreshString();
        // Decide which section (keyboard or gamepad) to show
        gamepadSection.SetActive(isGamepad);
        keyboardSection.SetActive(!isGamepad);
    }
    // Refresh the buttons when the player switches between keyboard and gamepad (or between two gamepad brands) with the controls panel open
    private void OnDeviceChanged()
    {
        if (!controlsSettingsPanel.activeInHierarchy) return; // Menu closed or another panel is open
        UpdateKeyRebindButtons();
        RefreshUI();
    }
}