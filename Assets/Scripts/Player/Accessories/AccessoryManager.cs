using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Handles accessories that are in inventory and equipping them
/// </summary>
/// <remarks>
/// The inventory holds accessory PREFABS. Equipping spawns the prefab as a child of the player and unequipping destroys it,
/// so an accessory object exists (and its Update runs) only while it is worn, and it always starts from a clean state.
/// Equipping an accessory into an occupied slot first unequips the old one. Accessories never leave the inventory.
/// Every accessory prefab must be added to allAccessories.
/// </remarks>
public class AccessoryManager : Singleton<AccessoryManager>
{
    /// <summary>
    /// Invoked after a slot changed. The accessory is the new one (a prefab from the inventory), or null if the slot became empty.
    /// </summary>
    public event Action<AccessoryType, Accessory> SlotChanged;

    [Tooltip("Every accessory prefab in the game. Used to turn a name (from a save or the console) into a prefab.")]
    [SerializeField] private Accessory[] allAccessories;

    // One entry per occupied slot. A missing key means the slot is empty.
    // prefab = the asset (what the inventory and the UI know), instance = the live object spawned from it
    private readonly Dictionary<AccessoryType, (Accessory prefab, Accessory instance)> slots = new();
    // All accessories the player owns (prefabs). Used by UI to check unlocked accessories
    private readonly List<Accessory> inventory = new(); // Internal, can be changed
    public IReadOnlyList<Accessory> Inventory => inventory; // Readonly for public

    /// <summary>
    /// Returns the accessory prefab with the given name (case insensitive) or null. Used by the console and saves.
    /// </summary>
    public Accessory FindByName(string accessoryName)
    {
        if (string.IsNullOrEmpty(accessoryName)) return null;
        // A plain search is enough: there are few accessories and this runs only when loading a save or using the console
        return allAccessories.FirstOrDefault(a => a != null && string.Equals(a.name, accessoryName, StringComparison.OrdinalIgnoreCase));
    }

    #region EQUIPPING
    /// <summary>
    /// Equips the accessory in the slot matching its type. If that slot is taken, the old accessory is unequipped first.
    /// </summary>
    /// <param name="prefab">An accessory from the inventory (not a spawned object)</param>
    public void EquipAccessory(Accessory prefab) // Used by UI
    {
        if (!inventory.Contains(prefab)) // Also catches null
        {
            Debug.LogError($"Cannot equip an accessory that is not in the inventory: {prefab}");
            return;
        }
        if (IsEquipped(prefab)) return;

        UnequipAccessory(prefab.type); // Free the slot (does nothing if it is empty)

        Accessory instance = Instantiate(prefab, transform); // Awake() of the accessory runs here, Start() only on the next frame
        slots[prefab.type] = (prefab, instance);
        instance.OnEquip();
        SlotChanged?.Invoke(prefab.type, prefab);
    }

    /// <summary>
    /// Unequips whatever is in the given slot. Does nothing if the slot is empty.
    /// </summary>
    public void UnequipAccessory(AccessoryType type)
    {
        if (!slots.TryGetValue(type, out var slot)) return;

        slots.Remove(type);
        slot.instance.OnUnequip();
        // Destroy() happens only at the end of the frame, so deactivate first. Otherwise an Update() that still runs
        // this frame could apply the accessory's effect again after OnUnequip() removed it, and nothing would ever remove it.
        slot.instance.gameObject.SetActive(false);
        Destroy(slot.instance.gameObject);
        SlotChanged?.Invoke(type, null);
    }

    public void UnequipAll()
    {
        foreach (AccessoryType type in slots.Keys.ToList()) // Copy, because UnequipAccessory modifies the dictionary
        {
            UnequipAccessory(type);
        }
    }

    public bool IsEquipped(Accessory prefab)
    {
        return prefab != null && slots.TryGetValue(prefab.type, out var slot) && slot.prefab == prefab;
    }

    public string GetEquippedAccessoriesInfo()
    {
        if (slots.Count == 0) return "No accessories equipped";
        return string.Join("\n", slots.Values.Select(s => s.prefab.ToString()));
    }
    #endregion

    #region INVENTORY
    public bool PutAccessoryInInventory(Accessory prefab) // Used by Interactable.cs and CheatsManager.cs
    {
        if (!AddToInventory(prefab)) return false;

        bool autoEquip = !slots.ContainsKey(prefab.type);
        if (autoEquip) EquipAccessory(prefab); // Auto-equip into an empty slot
        Debug.Log($"Gained accessory {prefab}" + (autoEquip ? " and auto-equipped it" : ""));
        return true;
    }

    // Returns false if the player already has this accessory or the prefab is not valid.
    private bool AddToInventory(Accessory prefab)
    {
        if (prefab == null || inventory.Contains(prefab)) return false;
        if (prefab.type == AccessoryType.None)
        {
            Debug.LogError($"Accessory {prefab.name} has no slot type set.");
            return false;
        }
        // Saves and the console find accessories by name, so an accessory that is not in allAccessories could never be loaded.
        // This also rejects spawned objects (their name ends with "(Clone)").
        if (FindByName(prefab.name) != prefab)
        {
            Debug.LogError($"{prefab.name} is not a prefab from allAccessories. Add it there first.");
            return false;
        }
        inventory.Add(prefab);
        return true;
    }
    #endregion

    #region SAVING
    // Accessories are saved as lists of names, because JsonUtility cannot save assets or dictionaries.
    public List<string> GetInventoryNames()
    {
        return inventory.Select(a => a.name).ToList();
    }

    public List<string> GetEquippedNames()
    {
        return slots.Values.Select(s => s.prefab.name).ToList();
    }

    /// <summary>
    /// Replaces the current inventory and equipped accessories with the saved ones. Lists can be null (old saves).
    /// Used by SaveManager. The player can survive loading a save, so everything is unequipped first to undo old effects.
    /// </summary>
    public void LoadFromSave(List<string> inventoryNames, List<string> equippedNames)
    {
        UnequipAll();
        inventory.Clear();

        foreach (string accessoryName in inventoryNames ?? new List<string>())
        {
            Accessory prefab = FindByName(accessoryName);
            if (prefab == null) Debug.LogWarning($"Accessory from save not found: {accessoryName}");
            else AddToInventory(prefab); // No auto-equip, the saved equipment is restored below
        }
        foreach (string accessoryName in equippedNames ?? new List<string>())
        {
            EquipAccessory(FindByName(accessoryName)); // Logs an error if the save is inconsistent
        }
    }
    #endregion
}