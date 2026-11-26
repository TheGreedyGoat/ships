public class EventAttack : IGameplayEvent
{
    public IHittableObject attacker;
    public IHittableObject victim;

    public float damage;
    public bool wasCrit;
}
