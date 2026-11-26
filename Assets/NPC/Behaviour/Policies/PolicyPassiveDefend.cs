public class PassiveDefend : NPCPolicy
{
    public GoalAttackTarget attack;

    public override void InitializeStates()
    {
        base.InitializeStates();

        attack.Setup();
    }

    public override void OnDamaged(
        float amount,
        IHittableObject source,
        bool critical
    )
    {
        if (source is HitPoints)
        {
            var hp = source as HitPoints;
            attack.Target = hp;
            ActiveState = attack;
            hp.OnDestroyed += () =>
            {
                ActiveState = InitialGoal;
            };
        }
    }
}
