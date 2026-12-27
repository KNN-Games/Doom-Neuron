using System.Collections.Generic;
using UnityEngine.InputSystem;
using DeviceType = InputManager.DeviceType; // There is also UnityEngine.DeviceType, which has nothing to do with the Input System

/// <summary>
/// Changes a key path from the Input System (e.g. "Gamepad/buttonSouth") to the text or icon shown to the player.
/// </summary>
public static class KeyNames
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

    /// <remarks>
    /// Xbox => xbox sprite
    /// Generic => xbox sprite (because generic gamepads can look very different, so we don't have a special sprite for them)
    /// PlayStation => playstation sprite
    /// Keyboard => "LEFT SHIFT" or "E" or whatever the Input System thinks is a readable name
    /// </remarks>
    public static string GetDisplayName(string bindingPath) // Input string example: "<Gamepad>/buttonSouth"
    {
        if (bindingPath.StartsWith("<Gamepad>/"))
        {
            string controlPath = bindingPath["<Gamepad>/".Length..];
            var sprites = InputManager.Instance.CurrentDeviceType == DeviceType.PlayStation ? playstationButtonNames : xboxButtonNames;
            if (sprites.TryGetValue(controlPath, out string sprite)) return sprite;
        }
        return InputControlPath.ToHumanReadableString(bindingPath, InputControlPath.HumanReadableStringOptions.OmitDevice).ToUpper();
    }
}
