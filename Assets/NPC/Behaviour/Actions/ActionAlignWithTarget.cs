using UnityEngine;

/// <summary>
/// The NPC turns to have the same forward vector as it's target
/// </summary>
public class ActionAlignWithTarget : NPCAction
{
    private Transform self;

    /// <summary>
    /// The Object to align with
    /// </summary>
    public IHittableObject target;

    /// <summary>
    /// Will sitch to this state as soon as it get's out of range
    /// </summary>
    public NPCAction OnOutOfRange;

    /// <summary>
    /// Will sitch to this state as soon as it get's to close to the target
    /// </summary>
    public NPCAction OnTooClose;

    DistanceRange desiredDistance;

    /// <summary>
    /// The NPC turns to have the same forward vector as it's target
    ///
    /// !!! Set OnOutOfRange and OnTooClose after construction
    /// </summary>
    /// <param name="target">The Object to align with</param>
    /// <param name="self">The transform the state will use to compare with target's transform</param>
    /// <param name="desiredRange">
    ///  The range within the NPC should keep aligning it's direction.Out of this range it will trigger the corresponding
    /// </param>
    public ActionAlignWithTarget(
        IHittableObject target,
        Transform self,
        DistanceRange desiredRange
    )
    {
        this.target = target;
        this.desiredDistance = desiredRange;
        this.self = self;
    }

    /// <inheritdoc/>
    public override void ExitState() { }

    /// <inheritdoc/>
    public override void UpdateState()
    {
        // var targetTransform = target.GetTransform();
        // context.DesiredHeading = targetTransform.forward;

        // int rangeCheck = desiredDistance.CheckDistance(
        //     self.position,
        //     targetTransform.position
        // );

        // if (rangeCheck > 0)
        // {
        //     context.ActiveState = OnOutOfRange;
        // }
        // else if (rangeCheck < 0)
        // {
        //     context.ActiveState = OnTooClose;
        // }
    }
}
