using StatePattern;

/// <summary>
/// classses inheriting form this should tell an NPC what it is doing right now
/// </summary>
public abstract class NPCAction : IState
{
    /// <summary>
    /// The context this state belongs to
    /// </summary>
    protected NPCGoal context;

    /// <summary>
    /// Called whenever the State Machine switches TO this state
    /// </summary>
    /// <param name="context"></param>
    public virtual void EnterState(IStateContext context)
    {
        this.context = (NPCGoal)context;
    }

    /// <summary>
    /// Called whenever the State Machine switches FROM this state
    /// </summary>
    public abstract void ExitState();

    /// <summary>
    /// Called Every frame while this state is active
    /// </summary>
    public abstract void UpdateState();
}
