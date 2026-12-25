using UnityEngine;

/// <summary>
/// Opens the death screen when the player dies and closes it when the game goes on (see GameManager.State).
/// </summary>
public class PlayerUI : MonoBehaviour
{
    [SerializeField] private UIScreen deathScreen;

    private void Start()
    {
        GameManager.Instance.StateChanged += OnStateChanged;
    }
    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
    }
    private void OnStateChanged(GameState state)
    {
        if (state == GameState.Dead) deathScreen.Open();
        else deathScreen.Close(); // Does nothing if it's not open
    }

    public void BackToCheckpoint() // Activated via Canvas button
    {
        PlayerHealth.Instance.Resurrect();
        SaveManager.Instance.LoadGame();
    }
}
