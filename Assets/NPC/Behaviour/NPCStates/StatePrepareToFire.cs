using StatePattern;
using UnityEngine;

public class StatePrepareBroadSide : NPCState
{
    public IHittableObject target;
    private Transform self;
    private float maxDistance;
    public NPCState onFired;
    public NPCState onOutOfRange;

    public StatePrepareBroadSide(
        IHittableObject target,
        Transform self,
        float maxDistance
    )
    {
        this.target = target;
        this.self = self;
        this.maxDistance = maxDistance;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        if (Vector3.Distance(self.position, target.GetPosition()) > maxDistance)
        {
            context.CurrentState = onOutOfRange;
            return;
        }
        if (
            context.CannonController.AimAndFire(
                target.GetPosition(),
                target.GetVelocity()
            )
        )
        {
            context.CurrentState = onFired;
        }
        context.DesiredHeading = context.GetHeadingForClosestBroadSide(
            context.GetAimPoint(target)
        );
    }
}
