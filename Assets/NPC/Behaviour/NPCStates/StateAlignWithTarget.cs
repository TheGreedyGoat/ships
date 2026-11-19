using UnityEngine;

/// <summary>
/// The NPC turns to have the same forward vector as it's target
/// </summary>
public class StateAlignWithTarget : NPCState
{
    private Transform self;
    public IHittableObject target;
    public NPCState OnOutOfRange;
    public NPCState OnTooClose;

    DistanceRange desiredDistance;

    public StateAlignWithTarget(
        IHittableObject target,
        Transform self,
        DistanceRange desiredRange
    )
    {
        this.target = target;
        this.desiredDistance = desiredRange;
        this.self = self;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        var targetTransform = target.GetTransform();
        context.DesiredHeading = targetTransform.forward;

        int rangeCheck = desiredDistance.CheckDistance(
            self.position,
            targetTransform.position
        );

        if (rangeCheck > 0)
        {
            context.CurrentState = OnOutOfRange;
        }
        else if (rangeCheck < 0)
        {
            context.CurrentState = OnTooClose;
        }
    }
}
