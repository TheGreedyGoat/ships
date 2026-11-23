using UnityEngine;

/// <summary>
/// This NPC will approach the player to a given range.
/// When it's close enough it turns to fire.
///
/// After fireing it will disengage until they are on reload and then approach again
/// </summary>
public class AttackAndDisengage : NPCGoal
{
    [HideInInspector]
    StateApproach approach;

    [HideInInspector]
    StatePrepareBroadSide prepare;

    [HideInInspector]
    StateDisengage disengage;

    private float maxAttackDistance;

    /// <summary>
    /// The target we want to attack
    /// </summary>
    [SerializeField]
    protected MonoHittable target;

    /// <summary>
    /// The target we want to attack
    /// </summary>
    public MonoHittable Target => target;

    /// <summary>
    ///
    /// </summary>
    public override void InitializeStates()
    {
        if (target == null)
        {
            target = Player.Instance.Ship.HP;
        }
        maxAttackDistance = Ship.Data.MaxFireRange;

        approach = new(
            target,
            transform,
            maxAttackDistance * 0.8f,
            StateApproach.ApproachType.AimPoint
        );
        prepare = new(target, transform, maxAttackDistance);
        disengage = new(target, transform);

        approach.onInRange = prepare;
        prepare.onFired = disengage;
        prepare.onOutOfRange = approach;

        disengage.onDistanceReached = approach;

        ActiveState = approach;
    }

    /// <summary>
    ///
    /// </summary>
    public override void Update()
    {
        base.Update();
        if (
            ActiveState is StateDisengage
            && !cannons.IsReloading(0)
            && !cannons.IsReloading(1)
        )
        {
            ActiveState = approach;
        }
    }
}
