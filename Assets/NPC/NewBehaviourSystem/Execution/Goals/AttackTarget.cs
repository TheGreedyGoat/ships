using System;
using NPCBehaviour;
using StatePattern;

public class AttackTarget : NPCGoal
{
    public IHittableObject target;

    public AttackTarget(IHittableObject target, NPCBrain brain)
        : base(brain)
    {
        this.target = target;
    }

    public override void ExitState() { }

    public override void UpdateState()
    {
        // Get into your preferred fighting range
        // let combatstyle choose an attack and perform it
        // if you are currently in an attack, check if it's completed.
        // if so, decide what to do next
        //
    }

    public override void InitializeStates() { }

    void RequestNewAction()
    {
        ActiveState = brain.CombatStyle.GetAction(
            brain.CannonStats,
            brain.Self,
            target
        );
    }
}
