using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject mainMenuPanel;
    public GameObject pauseMenuPanel;
    public GameObject inGameHUDPanel;

    private UIState currentState;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ChangeState(new MainMenuState(this));
    }

    public void ChangeState(UIState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    // Eventos de botones
    public void OnPlayButtonClicked() => ChangeState(new InGameState(this));
    public void OnPauseButtonClicked() => ChangeState(new PauseMenuState(this));
    public void OnResumeButtonClicked() => ChangeState(new InGameState(this));
    public void OnExitButtonClicked() => Application.Quit();
}
