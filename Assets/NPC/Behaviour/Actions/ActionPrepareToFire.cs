using StatePattern;
using UnityEngine;

public class ActionPrepareBroadSide : NPCAction
{
    public IHittableObject target;
    private Transform self;
    private float maxDistance;
    public NPCAction onFired;
    public NPCAction onOutOfRange;

    public ActionPrepareBroadSide(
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
            context.ActiveState = onOutOfRange;
            return;
        }
        if (
            context.CannonController.AimAndFire(
                target.GetPosition(),
                target.GetVelocity()
            )
        )
        {
            context.ActiveState = onFired;
        }
        context.DesiredHeading = context.GetHeadingForClosestBroadSide(
            context.GetAimPoint(target)
        );
    }
}
