using NPCBehaviour;
using StatePattern;

public abstract class NPCGoal : StateContext<NPCAction>, IState
{
    protected IHittableObject self => brain.Self;
    protected NPCBrain brain;

    protected NPCGoal(NPCBrain brain)
    {
        this.brain = brain;
    }

    public virtual void EnterState(IStateContext context)
    {
        if (context is not NPCBrain)
        {
            throw new System.Exception();
        }
        brain = context as NPCBrain;
    }

    public abstract void ExitState();
    public abstract void UpdateState();
}
