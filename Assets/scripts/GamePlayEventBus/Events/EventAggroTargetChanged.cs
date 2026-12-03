public class EventAggroTargetChanged : IGameplayEvent
{
    /// <summary>
    /// The hittable that changed it'S aggro
    /// </summary>
    public IHittableObject aggroOwner;

    /// <summary>
    /// The new aggro Target
    /// </summary>
    public IHittableObject aggroTarget;

    public EventAggroTargetChanged(
        IHittableObject aggroOwner,
        IHittableObject aggroTarget
    )
    {
        this.aggroOwner = aggroOwner;
        this.aggroTarget = aggroTarget;
    }
}
