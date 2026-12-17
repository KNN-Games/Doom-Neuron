using System;
using System.Collections.Generic;

/// <summary>
/// List of all accessories in the game
/// </summary>
public static class AccessoryRegistry
{
    // Practically converts string in Interactable.GainAccessory() to a real Accessory
    // Maybe I should make this convert an enum to Accessory? Like with settings
    private static readonly Dictionary<string, Func<Accessory>> factories = new()
    {
        { "test", () => new TestAccessory() }
    };

    public static Accessory Create(string id)
    {
        if (factories.TryGetValue(id, out var factory)) return factory();
        UnityEngine.Debug.LogError($"Unknown accessory id: {id}");
        return null;
    }
}
