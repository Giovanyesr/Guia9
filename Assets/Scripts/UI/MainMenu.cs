using UnityEngine;

public class MainMenuState : UIState
{
    public MainMenuState(UIManager manager) : base(manager) { }

    public override void Enter()
    {
        manager.mainMenuPanel.SetActive(true);
    }

    public override void Exit()
    {
        manager.mainMenuPanel.SetActive(false);
    }
}
