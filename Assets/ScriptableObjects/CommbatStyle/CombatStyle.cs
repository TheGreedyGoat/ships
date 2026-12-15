using UnityEngine;

[System.Serializable]
public class CombatStyle
{
    public AttackMode[] availableAttacks;

    public AttackMode ChooseAttack()
    {
        if (availableAttacks.Length == 0)
        {
            throw new System.Exception("No Attacks set for combat style");
        }
        return availableAttacks[Random.Range(0, availableAttacks.Length - 1)];
    }

    public NPCAction GetAction(
        CannonStats stats,
        IHittableObject self,
        IHittableObject target
    )
    {
        // Future plan:
        // Choose AttackMode (random, weighted by certain parameters)
        // eg close to target, high self velocity, already looking in target's direction => ram gets more likely
        //
        // then build related action
        //
        return new BroadSideAttack(self, target, stats);
    }
}

public enum AttackMode
{
    Broadside,
    Ram,
}
