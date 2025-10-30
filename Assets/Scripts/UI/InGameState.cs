using UnityEngine;

public class InGameState : UIState
{
    public InGameState(UIManager manager) : base(manager) { }

    public override void Enter()
    {
        manager.inGameHUDPanel.SetActive(true);
        Time.timeScale = 1f; // el juego corre normalmente
    }

    public override void Exit()
    {
        manager.inGameHUDPanel.SetActive(false);
    }
}
