using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// List of all accessories in the game. Used to turn a name (from a save or the console) into a real Accessory asset.
/// </summary>
/// <remarks>
/// Every accessory asset needs to be listed in this asset
/// </remarks>
[CreateAssetMenu(menuName = "Accessories/Database")]
public class AccessoryDatabase : ScriptableObject
{
    [SerializeField] private List<Accessory> accessories = new();
    private Dictionary<string, Accessory> lookup;

    public IReadOnlyList<Accessory> All => accessories;

    /// <summary>
    /// Returns the accessory with the given name (case insensitive) or null if there is none.
    /// </summary>
    public Accessory Get(string accessoryName)
    {
        if (string.IsNullOrEmpty(accessoryName)) return null;
        lookup ??= BuildLookup();
        return lookup.TryGetValue(accessoryName, out Accessory a) ? a : null;
    }

    private Dictionary<string, Accessory> BuildLookup()
    {
        var result = new Dictionary<string, Accessory>(StringComparer.OrdinalIgnoreCase);
        foreach (Accessory a in accessories)
        {
            if (a == null) continue;
            if (!result.TryAdd(a.name, a))
            {
                Debug.LogError($"Duplicate accessory name in database: {a.name}");
            }
        }
        return result;
    }

    // Rebuild the lookup after the list was edited in the Inspector
    private void OnValidate()
    {
        lookup = null;
    }
}