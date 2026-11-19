using StatePattern;
using UnityEditor.UI;
using UnityEngine;

public class StateDisengage : NPCState
{
    public IHittableObject target;
    private float? desiredDistance;
    public NPCState onDistanceReached;
    private Transform self;

    public StateDisengage(
        IHittableObject target,
        Transform self,
        float? desiredDistance = null
    )
    {
        this.target = target;
        this.self = self;
        this.desiredDistance = desiredDistance;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        var targetTransform = target.GetTransform();
        if (
            desiredDistance != null
            && Vector3.Distance(self.position, targetTransform.position)
                > desiredDistance
        )
        {
            context.CurrentState = onDistanceReached;
        }
    }
}
