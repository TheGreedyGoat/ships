using StatePattern;
using UnityEngine;

/// <summary>
/// This NPC will approach the player to a given range.
/// When it's close enough it turns to fire.
///
/// After fireing it will disengage until they are on reload and then approach again
/// </summary>
public class GoalAttackTarget : NPCGoal
{
    [HideInInspector]
    ActionApproach approach;

    [HideInInspector]
    ActionPrepareBroadSide prepare;

    [HideInInspector]
    ActionDisengage afterFiring;

    private float maxAttackDistance;

    [SerializeField]
    AttackStrategy strategy = AttackStrategy.StayInRange;

    /// <summary>
    /// The target we want to attack
    /// </summary>
    [SerializeField]
    public MonoHittable Target;

    // /// <summary>
    // /// The target we want to attack
    // /// </summary>
    // public MonoHittable Target => target;

    /// <summary>
    ///
    /// </summary>
    public override void InitializeStates()
    {
        if (statesInitialized)
            return;
        base.InitializeStates();
        if (Target == null)
        {
            Target = Player.Instance.Ship.HP;
        }
        maxAttackDistance = Ship.Data.MaxFireRange;

        approach = new(
            Target,
            transform,
            maxAttackDistance,
            ActionApproach.ApproachType.AimPoint
        );
        prepare = new(Target, transform, maxAttackDistance);
        afterFiring = new(Target, transform);

        approach.onInRange = prepare;
        prepare.onFired = strategy switch
        {
            AttackStrategy.StayInRange => prepare,
            _ => afterFiring,
        };
        prepare.onOutOfRange = approach;

        afterFiring.onDistanceReached = approach;

        ActiveState = approach;
    }

    /// <summary>
    ///
    /// </summary>
    public override void Update()
    {
        base.Update();
        if (
            ActiveState is ActionDisengage
            && !cannons.IsReloading(0)
            && !cannons.IsReloading(1)
        )
        {
            ActiveState = approach;
        }
    }

    public override void ExitState() { }

    public override void UpdateState() { }
}

public enum AttackStrategy
{
    DisengageAfterAttack,
    StayInRange,
}
