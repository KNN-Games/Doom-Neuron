using UnityEngine;

/// <summary>
/// Buttons of the main menu.
/// </summary>
public class MainMenuScreen : UIScreen
{
    public void ExitGame() // Activated via Canvas button
    {
        Debug.Log("This would exit the game");
        Application.Quit();
    }
}
