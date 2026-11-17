using StatePattern;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class ApproachState : NPCState
{
    /// <summary>
    /// Decides if the npc is going to head for the target's position itself or the Aiming Point
    /// </summary>
    public enum ApproachType
    {
        Postition,
        AimPoint,
    }

    public IDamagable Target;
    private Transform self;
    public NPCState onInRange;
    private float desiredDistance;
    public ApproachType approachType;

    public ApproachState(
        IDamagable target,
        Transform self,
        float desiredDistance,
        ApproachType approachType
    )
    {
        Target = target;
        this.self = self;
        this.desiredDistance = desiredDistance;
        this.approachType = approachType;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        Debug.Log(desiredDistance);
        var targetTransform = Target.GetTransform();
        if (
            Vector3.Distance(self.position, targetTransform.position)
            <= desiredDistance
        )
        {
            context.CurrentState = onInRange;
            return;
        }
        Vector3 position = Vector3.zero;
        switch (approachType)
        {
            case ApproachType.Postition:
                position = targetTransform.position;
                break;
            case ApproachType.AimPoint:
                position = context.GetAimPoint(Target);
                break;
        }

        context.DesiredHeading = position - self.position;
    }
}
