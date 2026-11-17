using StatePattern;

public abstract class NPCState : IState
{
    protected Behaviour2 context;

    public virtual void Enterstate(IStateContext context)
    {
        this.context = (Behaviour2)context;
    }

    public abstract void ExitState();

    public abstract void UpdateState();
}
