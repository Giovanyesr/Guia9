using UnityEngine;

public abstract class UIState
{
    protected UIManager manager;

    public UIState(UIManager manager)
    {
        this.manager = manager;
    }

    public abstract void Enter();
    public abstract void Exit();
}
