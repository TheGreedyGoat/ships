using UnityEngine;
using UnityEngine.EventSystems;

public class NPCMasterController : MonoBehaviour
{
    private NPCMovementController movement;
    private NPCCannonController cannons;

    public void SteerTowardsTarget(Transform target)
    {
        movement.SteerTowardsHeading(target.position - transform.position);
    }

    public void PointBroadSideAtDirection(
        Vector3 directionWorldSpace,
        BroadSide broadSide
    )
    {
        if (broadSide == BroadSide.Closest)
        {
            var right = new Vector2(transform.right.x, transform.right.z);
            var left = -right;
            var rAngle = Vector2.Angle(right, directionWorldSpace);
            var lAngle = Vector2.Angle(left, directionWorldSpace);

            broadSide = rAngle < lAngle ? BroadSide.Right : BroadSide.Left;
        }

        Vector3 heading = new(
            directionWorldSpace.z * (broadSide == BroadSide.Right ? 1 : -1),
            0,
            directionWorldSpace.x * (broadSide == BroadSide.Left ? 1 : -1)
        );

        movement.SteerTowardsHeading(heading);
    }
}

public enum BroadSide
{
    Left,
    Right,
    Closest,
}
