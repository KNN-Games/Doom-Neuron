using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Handles accessories that are in inventory and equipping them
/// </summary>
/// <remarks>
/// Equipping an accessory into an occupied slot first unequips the old one.
/// Accessories never leave the inventory once they are in it.
/// </remarks>
public class AccessoryManager : Singleton<AccessoryManager>
{
    /// <summary>
    /// Invoked after a slot changed. The accessory is the new one, or null if the slot became empty.
    /// </summary>
    public event Action<AccessoryType, Accessory> SlotChanged;

    [SerializeField] private AccessoryDatabase database;

    // One entry per occupied slot. A missing key means the slot is empty.
    private readonly Dictionary<AccessoryType, Accessory> slots = new();
    // All accessories in inventory. Used by UI to check unlocked accessories
    private readonly List<Accessory> inventory = new(); // Internal, can be changed
    public IReadOnlyList<Accessory> Inventory => inventory; // Readonly for public

    private void Update() // Simulate Update() in each inventory. This looks kinda dumb, might change it later
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        foreach (Accessory a in slots.Values)
        {
            a.Tick(Time.deltaTime);
        }
    }
    private void OnDestroy()
    {
        DestroyInventory(); // Instantiated assets are not freed automatically
    }
    /// <summary>
    /// Returns the accessory with the given name from the database or null. Used by CheatsManager.cs
    /// </summary>
    public Accessory FindByName(string accessoryName)
    {
        if (database == null)
        {
            Debug.LogError("AccessoryDatabase is not assigned in AccessoryManager.");
            return null;
        }
        return database.Get(accessoryName);
    }

    #region EQUIPPING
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
            Debug.LogError($"Cannot equip {a.name}, it is not in the inventory.");
            return;
        }
        if (IsEquipped(a)) return; // Already equipped

        UnequipAccessory(a.type); // Free the slot (does nothing if it is empty)

        slots[a.type] = a;
        a.OnEquip();
        SlotChanged?.Invoke(a.type, a);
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
        UnequipAccessory(a.type);
        return true;
    }

    /// <summary>
    /// Unequips everything.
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
        return a != null && slots.TryGetValue(a.type, out Accessory current) && current == a;
    }

    public string GetEquippedAccessoriesInfo()
    {
        if (slots.Count == 0) return "No accessories equipped";
        return string.Join("\n", slots.Values.Select(a => a.ToString()));
    }
    #endregion

    #region INVENTORY
    public bool PutAccessoryInInventory(Accessory template) // Used by Interactable.cs and CheatsManager.cs. Gets an asset from the database
    {
        Accessory a = AddToInventory(template);
        if (a == null) return false;
        if (IsSlotFree(a.type)) EquipAccessory(a); // Auto-equip into an empty slot
        return true;
    }

    // Adds a copy of the template. Returns the copy, or null if the player already has this accessory.
    private Accessory AddToInventory(Accessory template)
    {
        if (template == null || FindInInventory(template.name) != null) return null;
        Accessory a = Instantiate(template);
        a.name = template.name; // Instantiate adds "(Clone)", but the name is the save key
        inventory.Add(a);
        return a;
    }

    private Accessory FindInInventory(string accessoryName)
    {
        return inventory.Find(a => string.Equals(a.name, accessoryName, StringComparison.OrdinalIgnoreCase));
    }

    private void DestroyInventory()
    {
        foreach (Accessory a in inventory) Destroy(a);
        inventory.Clear();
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
        return slots.Values.Select(a => a.name).ToList();
    }

    /// <summary>
    /// Replaces the current inventory and equipped accessories with the saved ones. Lists can be null (old saves).
    /// Used by SaveManager. The player can survive loading a save, so everything is unequipped first to undo old effects.
    /// </summary>
    public void LoadFromSave(List<string> inventoryNames, List<string> equippedNames)
    {
        UnequipAll();
        DestroyInventory();

        if (inventoryNames != null)
        {
            foreach (string accessoryName in inventoryNames)
            {
                Accessory template = FindByName(accessoryName);
                if (template == null)
                {
                    Debug.LogWarning($"Accessory from save not found: {accessoryName}");
                    continue;
                }
                AddToInventory(template); // No auto-equip, the saved equipment is restored below
            }
        }
        if (equippedNames != null)
        {
            foreach (string accessoryName in equippedNames)
            {
                Accessory a = FindInInventory(accessoryName);
                if (a != null) EquipAccessory(a);
            }
        }
    }
    #endregion
}