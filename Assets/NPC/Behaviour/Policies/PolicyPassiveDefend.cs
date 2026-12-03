public class PassiveDefend : NPCPolicy
{
    public GoalAttackTarget attack;

    public override void InitializeStates()
    {
        InitialGoal = new GoalPassive();
        attack = new GoalAttackTarget();
        base.InitializeStates();

        attack.Setup();
    }
}
