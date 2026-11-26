using UnityEngine;

public class PolicyPassiveFlee : NPCPolicy
{
    [SerializeField]
    public GoalFlee flee;

    public override void InitializeStates()
    {
        base.InitializeStates();
        flee.Setup();
    }

    public override void OnDamaged(
        float amount,
        IHittableObject source,
        bool critical
    )
    {
        flee.fleeFrom = source;
        ActiveState = flee;
    }
}
