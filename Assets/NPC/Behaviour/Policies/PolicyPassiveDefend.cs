public class PassiveDefend : NPCPolicy
{
    public GoalAttackTarget attack;

    public override void InitializeStates()
    {
        base.InitializeStates();

        attack.Setup();
    }

    public override void OnDamaged(float amount, IHittableObject source)
    {
        if (source is MonoHittable)
            attack.Target = source as MonoHittable;
        ActiveState = attack;
    }
}
