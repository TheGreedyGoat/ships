using UnityEditor.HardwareProfiles;
using UnityEngine;

/// <summary>
/// This NPC just follows a target.
/// It approaches up to a certain DistanceRange.
/// While in range it then tries to align itself with the targets current heading
/// </summary>
public class GoalFollow : NPCGoal
{
    ActionApproach approach;
    ActionAlignWithTarget align;

    ActionDisengage disengage;

    /// <summary>
    /// The target to follow
    /// </summary>
    [SerializeField]
    protected MonoHittable target;

    /// <summary>
    /// The NPC will primarily try staying within this range before aligning it's heading
    /// </summary>
    public DistanceRange DesiredRange;

    /// <summary>
    /// Turns Gizmos on and off
    /// </summary>
    public bool ShowGizmos = true;

    /// <summary>
    /// s
    /// </summary>
    public override void InitializeStates()
    {
        if (statesInitialized)
            return;
        base.InitializeStates();
        approach = new ActionApproach(
            target,
            transform,
            DesiredRange.MedianDistance,
            ActionApproach.ApproachType.Postition
        );

        align = new ActionAlignWithTarget(target, transform, DesiredRange);

        disengage = new ActionDisengage(
            target,
            transform,
            DesiredRange.MedianDistance
        );

        approach.onInRange = align;

        align.OnTooClose = disengage;
        align.OnOutOfRange = approach;

        disengage.onDistanceReached = align;

        ActiveState = approach;
    }

    //
    //  ######   #### ######## ##     ##  #######   ######
    // ##    ##   ##       ##  ###   ### ##     ## ##    ##
    // ##         ##      ##   #### #### ##     ## ##
    // ##   ####  ##     ##    ## ### ## ##     ##  ######
    // ##    ##   ##    ##     ##     ## ##     ##       ##
    // ##    ##   ##   ##      ##     ## ##     ## ##    ##
    //  ######   #### ######## ##     ##  #######   ######
    //

    void OnDrawGizmos()
    {
        if (!ShowGizmos)
            return;
        Gizmos.color = Color.yellow;
        MyGizmos.DrawCircle(target.GetPosition(), DesiredRange.MinDistance, 10);
        MyGizmos.DrawCircle(target.GetPosition(), DesiredRange.MaxDistance, 10);

        Gizmos.color = Color.green;
        MyGizmos.DrawCircle(
            target.GetPosition(),
            DesiredRange.MedianDistance,
            10
        );
    }

    public override void ExitState() { }

    public override void UpdateState() { }
}
