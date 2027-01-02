using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Stores all save slot info
/// </summary>
[Serializable]
public class SaveData
{
    // Do not add a constructor! It will break SaveManager.Load()
    public int saveSlot; // Save slot number
    public float playTime; // Total playtime in seconds
    public long lastPlayed; // Last time the game was played in ticks
    // Game state information
    public string sceneName; // Current scene
    public Vector3 playerPosition;
    public Vector3 playerRotation;
    // Accessories
    public List<string> equippedAccessories;
    public List<string> inventoryAccessories;

    public void CollectData()
    {
        saveSlot = SaveManager.Instance.saveSlot;
        playTime = GameManager.Instance.playTime;
        lastPlayed = DateTime.Now.Ticks;
        sceneName = SceneManager.GetActiveScene().name;
        playerPosition = PlayerController.Instance.transform.position;
        playerRotation = PlayerController.Instance.GetRotation();

        equippedAccessories = AccessoryManager.Instance.GetEquippedNames();
        inventoryAccessories = AccessoryManager.Instance.GetInventoryNames();
    }
    public void PrintSaveInfo()
    {
        Debug.Log(
        $"Save slot {saveSlot} values:\n" +
        $"playTime: {playTime}\n" +
        $"lastPlayed: {lastPlayed}\n" +
        $"sceneName: {sceneName}\n" +
        $"playerLocation: {playerPosition}\n" +
        $"playerRotation: {playerRotation}");
    }
}
