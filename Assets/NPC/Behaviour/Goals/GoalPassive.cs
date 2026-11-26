using System.Numerics;

class GoalPassive : NPCGoal
{
    public override void InitializeStates()
    {
        if (statesInitialized)
            return;
        base.InitializeStates();
        ActiveState = new ActionPassive();
        // DesiredHeading = transform.forward;s
    }

    public override void UpdateState() { }
}
