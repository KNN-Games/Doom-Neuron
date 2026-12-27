/// <summary>
/// HUD as a screen: the bottom one while playing a level. The back input (Esc / Start) on the HUD opens the pause menu.
/// Turn on "Hide When Covered" to hide it under the pause menu, leave it off to keep it visible.
/// </summary>
public class PlayerHUD : UIScreen
{
    public override void Back()
    {
        if (GameManager.Instance.State != GameState.Playing) return; // Not while loading
        UIManager.Instance.Open(ScreenId.PauseMenu);
    }
}
