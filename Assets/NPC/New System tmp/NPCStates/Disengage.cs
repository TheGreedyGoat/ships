using StatePattern;
using UnityEditor.UI;
using UnityEngine;

public class DisengageState : NPCState
{
    public IDamagable target;
    private float? desiredDistance;
    public NPCState onDistanceReached;
    private Transform self;

    public DisengageState(
        IDamagable target,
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
