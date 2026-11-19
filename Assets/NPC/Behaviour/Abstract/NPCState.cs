using StatePattern;

public abstract class NPCState : IState
{
    protected NPCBehaviour context;

    public virtual void Enterstate(IStateContext context)
    {
        this.context = (NPCBehaviour)context;
    }

    public abstract void ExitState();

    public abstract void UpdateState();
}
