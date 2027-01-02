using UnityEngine;
using UnityEngine.Localization;

/// <summary>
/// Base class for all accessories
/// </summary>
/// <remarks>
/// Each accessory is a prefab added to the player prefab OnEquip()
/// </remarks>
public abstract class Accessory : MonoBehaviour
{
    public AccessoryType type;
    public Sprite icon; // for UI
    public LocalizedString displayName;
    public abstract void OnEquip();
    public abstract void OnUnequip();
    public override string ToString()
    {
        return $"{type}: {displayName}";
    }
    private void Start()
    {
        if (type == AccessoryType.None) Debug.LogWarning($"Accessory {name} has no slot type set.", this);
    }
}