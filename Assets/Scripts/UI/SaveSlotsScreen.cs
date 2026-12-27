using UnityEngine;

/// <summary>
/// Save slot selection: starts or loads a game in the chosen slot, deletes saves.
/// </summary>
public class SaveSlotsScreen : UIScreen
{
    [Tooltip("In the order of save slots: 0, 1, 2...")]
    [SerializeField] private SlotTextHandler[] slots;
    [Tooltip("'Are you sure?' prompt inside this prefab.")]
    [SerializeField] private UIScreen deleteSavePrompt;

    private int slotToDelete;

    public override void Show()
    {
        base.Show();
        UpdateSlots();
    }

    public void LoadGame(int slot) // Activated via Canvas button
    {
        SaveData data = SaveManager.Instance.Load(slot);
        if (data == null)
        {
            GameManager.Instance.StartNewGame(slot); // No save in this slot
            return;
        }
        SaveManager.Instance.saveSlot = slot;
        SaveManager.Instance.LoadGame(data);
    }

    public void OpenDeleteSavePrompt(int slot) // Called by SlotTextHandler
    {
        slotToDelete = slot;
        deleteSavePrompt.Open();
    }

    public void DeleteSave() // Activated via Canvas button (prompt: yes). The "no" button calls Close() of the prompt
    {
        SaveManager.Instance.DeleteSave(slotToDelete);
        UpdateSlots();
        deleteSavePrompt.Close();
    }

    private void UpdateSlots()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].UpdateSlot(SaveManager.Instance.Load(i));
        }
    }
}
