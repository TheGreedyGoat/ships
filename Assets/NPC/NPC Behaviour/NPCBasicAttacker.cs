using System;
using UnityEngine;

class BasicAttacker : NPCBehaviour
{
    [SerializeField, Range(0, 1)]
    float toleranceDeviationPercentace;

    [SerializeField, Range(0, 1)]
    float FireRangePerc = 0.5f;

    Vector3 AimTarget
    {
        get
        {
            var tBody = target.GetComponent<Rigidbody>();
            Vector3 velocity = Vector3.zero;
            if (tBody != null)
            {
                velocity = tBody.linearVelocity;
            }
            return PreAim.PredictPreaimPosition(
                transform,
                target,
                velocity,
                Ship.CannonStats.CannonBallSpeed,
                3
            );
        }
    }

    Vector3 TargetVelocity
    {
        get
        {
            var tBody = target.GetComponent<Rigidbody>();
            Vector3 velocity = Vector3.zero;
            if (tBody != null)
            {
                velocity = tBody.linearVelocity;
            }

            return velocity;
        }
    }

    float AimTargetDistance => Vector3.Distance(AimTarget, transform.position);

    protected override BehaviourState UpdateState()
    {
        BehaviourState nextState = state switch
        {
            BehaviourState.ApproachDistance => OnApproach(),
            BehaviourState.PrepareToFire => OnPerpareFire(),
            _ => BehaviourState.ApproachDistance,
        };

        return nextState;
    }

    BehaviourState OnApproach()
    {
        desiredHeading = AimTarget - transform.position;
        return AimTargetDistance < Ship.Data.MaxFireRange * FireRangePerc
            ? BehaviourState.PrepareToFire
            : BehaviourState.ApproachDistance;
    }

    BehaviourState OnPerpareFire()
    {
        if (AimTargetDistance > Ship.Data.MaxFireRange)
        {
            return BehaviourState.ApproachDistance;
        }
        var aimTarget = AimTarget;
        CannonController.AimAndFire(target.position, TargetVelocity);
        desiredHeading = GetHeadingForClosestBroadSide(aimTarget);

        return BehaviourState.PrepareToFire;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        MyGizmos.DrawCircle(
            target.position,
            Ship.Data.MaxFireRange * FireRangePerc,
            10
        );

        Gizmos.DrawSphere(AimTarget, 0.3f);
    }
}
