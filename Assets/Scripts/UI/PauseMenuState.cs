using UnityEngine;

public class PauseMenuState : UIState
{
    public PauseMenuState(UIManager manager) : base(manager) { }

    public override void Enter()
    {
        manager.pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // pausa el juego
    }

    public override void Exit()
    {
        manager.pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
