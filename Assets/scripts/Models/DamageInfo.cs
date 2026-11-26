using Fleets;

public class DamageInfo
{
    public float damage;
    public bool critical;
    public IHittableObject attacker;
    public IHittableObject victim;

    public Fleet attackerFleet;
    public Fleet victimFleet;

    public DamageInfo(
        float damage,
        bool critical,
        IHittableObject attacker,
        IHittableObject victim,
        Fleet attackerFleet = null,
        Fleet victimFleet = null
    )
    {
        this.damage = damage;
        this.critical = critical;
        this.attacker = attacker;
        this.victim = victim;
        this.attackerFleet = attackerFleet;
        this.victimFleet = victimFleet;
    }
}
