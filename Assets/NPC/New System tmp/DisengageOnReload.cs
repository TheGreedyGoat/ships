using UnityEngine;

/// <summary>
/// This NPC will approach the player to a given range.
/// When it's close enough it turns to fire.
///
/// After fireing it will disengage until they are on reload and then approach again
/// </summary>
public class AttackAndDisengage : Behaviour2
{
    [HideInInspector]
    ApproachState approach;

    [HideInInspector]
    PrepareBroadSide prepare;

    [HideInInspector]
    DisengageState disengage;

    private float maxAttackDistance;

    protected IDamagable target;

    public IDamagable Target => target;

    public override void InitializeStates()
    {
        if (target == null)
        {
            target = Player.Instance.Ship;
        }
        maxAttackDistance = Ship.Data.MaxFireRange;

        approach = new(
            target,
            transform,
            maxAttackDistance * 0.8f,
            ApproachState.ApproachType.AimPoint
        );
        prepare = new(target, transform, maxAttackDistance);
        disengage = new(target, transform);

        approach.onInRange = prepare;
        prepare.onFired = disengage;
        prepare.onOutOfRange = approach;

        disengage.onDistanceReached = approach;

        CurrentState = approach;
    }

    public override void Update()
    {
        base.Update();
        if (
            CurrentState is DisengageState && cannons.IsReloading(0)
            || cannons.IsReloading(1)
        )
        {
            CurrentState = approach;
        }
    }
}
