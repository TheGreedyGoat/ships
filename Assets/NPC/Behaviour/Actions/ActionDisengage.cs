using StatePattern;
using UnityEditor.UI;
using UnityEngine;

public class ActionDisengage : NPCAction
{
    public IHittableObject target;
    private float? desiredDistance;
    public NPCAction onDistanceReached;
    private IHittableObject self;

    public ActionDisengage(
        IHittableObject target,
        IHittableObject self,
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
            && Vector3.Distance(self.GetPosition(), targetTransform.position)
                > desiredDistance
        )
        {
            // context.ActiveState = onDistanceReached;
        }
    }
}
