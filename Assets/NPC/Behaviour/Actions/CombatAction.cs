using StatePattern;
using UnityEditor.UI;
using UnityEngine;

public abstract class CombatAction : NPCAction
{
    private bool attackCompleted = false;
    protected IHittableObject self;
    protected IHittableObject target;

    public CombatAction(IHittableObject self, IHittableObject target)
    {
        this.self = self;
        this.target = target;
    }

    public override void EnterState(IStateContext context)
    {
        base.EnterState(context);
        attackCompleted = false;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        PerformAttack();
    }

    protected abstract void PerformAttack();
}

public class BroadSideAttack : CombatAction
{
    private CannonStats stats;

    public BroadSideAttack(
        IHittableObject self,
        IHittableObject target,
        CannonStats stats
    )
        : base(self, target)
    {
        this.stats = stats;
    }

    protected override void PerformAttack()
    {
        Vector3 aimPoint = PreAim.PredictPreaimPosition(
            self.GetTransform(),
            target.GetTransform(),
            target.GetVelocity(),
            stats.CannonBallSpeed
        );
    }
}
