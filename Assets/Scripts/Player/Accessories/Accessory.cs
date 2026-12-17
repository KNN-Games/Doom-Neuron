using UnityEngine;
using UnityEngine.Localization;

/// <summary>
/// Base class for all accessories. Every accessory is an asset (Create -> Accessories -> ...) that has to be added to the AccessoryDatabase.
/// </summary>
/// <remarks>
/// The asset file name is the accessory's Name and it is also the key used in saves and console commands,
/// so do not rename accessory assets after players could have saved them.
/// Assets are shared, so OnEquip/OnUnequip must not keep runtime state in fields.
/// </remarks>
public abstract class Accessory : ScriptableObject
{
    public AccessoryType type;
    public Sprite icon; // for UI
    public LocalizedString displayName;
    public abstract void OnEquip();
    public abstract void OnUnequip();
    public virtual void Tick(float deltaTime) { } // Called every frame while equipped
    public override string ToString()
    {
        return $"{type}: {name}";
    }
    private void OnValidate()
{
    if (type == AccessoryType.None) Debug.LogWarning($"Accessory {name} has no slot type set.", this);
}
}