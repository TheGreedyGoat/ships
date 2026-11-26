public class EventAttack : IGameplayEvent
{
    public DamageInfo info;

    public EventAttack(DamageInfo info)
    {
        this.info = info;
    }
}
