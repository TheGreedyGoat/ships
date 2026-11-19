using UnityEditor.HardwareProfiles;
using UnityEngine;

public class Follower : NPCBehaviour
{
    StateApproach approach;
    StateAlignWithTarget align;

    StateDisengage disengage;

    [SerializeField]
    protected MonoHittable target;

    public DistanceRange DesiredRange;

    public bool ShowGizmos = true;

    public override void InitializeStates()
    {
        approach = new StateApproach(
            target,
            transform,
            DesiredRange.DesiredDistance,
            StateApproach.ApproachType.Postition
        );

        align = new StateAlignWithTarget(target, transform, DesiredRange);

        disengage = new StateDisengage(
            target,
            transform,
            DesiredRange.DesiredDistance
        );

        approach.onInRange = align;

        align.OnTooClose = disengage;
        align.OnOutOfRange = approach;

        disengage.onDistanceReached = align;

        CurrentState = approach;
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
            DesiredRange.DesiredDistance,
            10
        );
    }
}
