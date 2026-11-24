using StatePattern;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

/// <summary>
/// THe NPC is just moving closer to it's target
/// </summary>
public class ActionApproach : NPCAction
{
    /// <summary>
    /// Decides if the npc is going to head for the target's position itself or the Aiming Point
    /// </summary>
    public enum ApproachType
    {
        /// <summary>
        /// Heads straight for the target's position itself
        /// </summary>
        Postition,

        /// <summary>
        /// Checks where it would have to praim right now to hit the target and moves towards that point
        /// </summary>
        AimPoint,
    }

    /// <summary>
    /// The object we are approaching
    /// </summary>
    public IHittableObject Target;
    private Transform self;

    /// <summary>
    /// Switches to this state as soon as the desired distance is reached
    /// </summary>
    public NPCAction onInRange;
    private float desiredDistance;

    /// <summary>
    /// Decides if the npc is going to head for the target's position itself or the Aiming Point
    /// </summary>
    public ApproachType approachType;

    /// <summary>
    /// THe NPC is just moving closer to it's target
    /// </summary>
    /// <param name="target">
    /// The object we are approaching</param>
    /// <param name="self">
    /// the NPc's transform
    /// </param>
    /// <param name="desiredDistance">
    ///  As soon as the NPC gets within this range it will stop approaching and switch to tghe next state
    /// </param>
    /// <param name="approachType">
    /// Decides if the npc is going to head for the target's position itself or the Aiming Point
    /// </param>
    public ActionApproach(
        IHittableObject target,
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

    /// <inheritdoc/>
    public override void ExitState() { }

    /// <inheritdoc/>
    public override void UpdateState()
    {
        var targetTransform = Target.GetTransform();
        if (
            Vector3.Distance(self.position, targetTransform.position)
            <= desiredDistance
        )
        {
            context.ActiveState = onInRange;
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
