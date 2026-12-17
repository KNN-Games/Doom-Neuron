using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

/// <summary>
/// Use this to update the values in SelectFile prefab
/// </summary>
public class SlotTextHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject noSaveText;
    [SerializeField] private GameObject yesSaveText;
    [SerializeField] private TMP_Text playTimeText;
    [SerializeField] private TMP_Text lastPlayedText;
    private int slot = -1;
    
    public void UpdateSlot(SaveData data)
    {
        // If no file found
        if (data == null)
        {
            yesSaveText.SetActive(false);
            noSaveText.SetActive(true);
            return;
        }

        slot = data.saveSlot;
        yesSaveText.SetActive(true);
        noSaveText.SetActive(false);

        // Update time played text
        playTimeText.text = Format(data.playTime);

        // Update last played text
        DateTime lastPlayed = new(data.lastPlayed); // Conversion: long -> DateTime
        lastPlayedText.text = lastPlayed.ToShortDateString();
    }
    public void DeleteSave()
    {
        if(slot < 0 || slot > 6)
        {
            Debug.LogError("wrong slot: " + slot);
        }
        GetComponentInParent<SaveSlotsScreen>().OpenDeleteSavePrompt(slot);
    }
    private static string Format(float seconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(seconds);
        return string.Format
        (
            "{0:D3}:{1:D2}:{2:D2}",
            (int)time.TotalHours,
            time.Minutes,
            time.Seconds
        );
    }
}
