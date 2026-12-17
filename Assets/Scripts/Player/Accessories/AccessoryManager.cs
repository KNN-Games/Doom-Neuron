using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Handles accessories that are in inventory and equipping them
/// </summary>
/// <remarks>
/// Equipping an accessory into an occupied slot first unequips the old one.
/// Put this on the player prefab. Use AccessoryManager.Instance to access it.
/// Expected Accessory API: public AccessoryType type; public abstract void OnEquip(); public abstract void OnUnequip();
/// </remarks>
public class AccessoryManager : Singleton<AccessoryManager>
{
    /// <summary>
    /// Invoked after a slot changed. The accessory is the new one, or null if the slot became empty.
    /// </summary>
    public event Action<AccessoryType, Accessory> SlotChanged;

    // One entry per occupied slot. A missing key means the slot is empty.
    private readonly Dictionary<AccessoryType, Accessory> slots = new();
    // All accessories in inventory. Used by UI to check unlocked accessories
    private readonly List<Accessory> inventory = new();
    public IReadOnlyList<Accessory> Inventory => inventory;

    /// <summary>
    /// Equips the accessory in the slot matching its type. If that slot is taken, the old accessory is unequipped first.
    /// </summary>
    public void EquipAccessory(Accessory a) // Used by UI
    {
        if (a == null)
        {
            Debug.LogError("Cannot equip a null accessory.");
            return;
        }
        if (!inventory.Contains(a))
        {
            Debug.LogError($"Cannot equip {a.Name}, it is not in the inventory.");
            return;
        }
        if (slots.TryGetValue(a.Type, out Accessory current) && current == a) return; // Already equipped

        UnequipAccessory(a.Type); // Free the slot (does nothing if it is empty)

        slots[a.Type] = a;
        a.OnEquip();
        SlotChanged?.Invoke(a.Type, a);
    }

    /// <summary>
    /// Unequips whatever is in the given slot. Does nothing if the slot is empty.
    /// </summary>
    /// <returns>The accessory that was removed, or null if the slot was empty.</returns>
    public Accessory UnequipAccessory(AccessoryType type)
    {
        if (!slots.TryGetValue(type, out Accessory removed)) return null;

        slots.Remove(type);
        removed.OnUnequip();
        SlotChanged?.Invoke(type, null);
        return removed;
    }

    /// <summary>
    /// Unequips the given accessory, but only if it is really the one worn in its slot.
    /// </summary>
    public bool UnequipAccessory(Accessory a)
    {
        if (a == null || !IsEquipped(a)) return false;
        UnequipAccessory(a.Type);
        return true;
    }

    /// <summary>
    /// Unequips everything. Useful for e.g. a full reset.
    /// </summary>
    public void UnequipAll()
    {
        // Copy the keys first, because UnequipAccessory modifies the dictionary
        foreach (AccessoryType type in new List<AccessoryType>(slots.Keys))
        {
            UnequipAccessory(type);
        }
    }

    /// <summary>
    /// Returns the accessory in the given slot, or null if the slot is empty.
    /// </summary>
    public Accessory GetAccessory(AccessoryType type)
    {
        return slots.TryGetValue(type, out Accessory a) ? a : null;
    }

    public bool IsSlotFree(AccessoryType type) => !slots.ContainsKey(type);

    public bool IsEquipped(Accessory a)
    {
        return a != null && slots.TryGetValue(a.Type, out Accessory current) && current == a;
    }
    public string GetEquippedAccessoriesInfo()
    {
        return string.Join("\n", slots.Values.Select(a => a.ToString()));
    }
    #region INVENTORY
    public bool PutAccessoryInInventory(Accessory a) // Used by Interactable.cs and cheats
    {
        if (a == null || inventory.Contains(a)) return false;
        inventory.Add(a);
        if (IsSlotFree(a.Type)) EquipAccessory(a); // Auto-equip into an empty slot
        return true;
    }
    #endregion
}