using StatePattern;

public abstract class Policy2 : MonoContext<NPCGoal>
{
    public abstract NPCGoal InitialState { get; }

    void Awake()
    {
        ActiveState = InitialState;
    }
}
