using System.IO;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

[CreateAssetMenu(
    fileName = "CannonStats",
    menuName = "Scriptable Objects/CannonStats"
)]
public class CannonStats : ScriptableObject
{
    public CannonBall CannonBall;

    [Min(1)]
    public float CannonBallSpeed;
    public float ReloadTimeSeconds = 5;

    [Range(0, 90)]
    public float ElevationLimitDeg = 10f;

    [Range(0, 90)]
    public float TraversalLimitDeg = 10f;

    [Range(0, 10)]
    public float SpreadDeg = 3;

    [Min(1)]
    public float BaseDamage = 1;

    [Min(0)]
    public float RandomDamageBonus;

    [Range(0, 1)]
    public float CritChance;

    [Min(0.1f)]
    public float CritBonusMultiplier;

    public float RollDamage(out bool isCrit)
    {
        float noCrit = BaseDamage + Random.Range(0, RandomDamageBonus);
        float critRoll = Random.Range(0f, 1f);
        isCrit = critRoll < CritChance;
        Debug.Log(critRoll);
        if (isCrit)
        {
            Debug.Log("CRIT!!!");
        }
        float critMult = isCrit ? CritBonusMultiplier : 0;
        return noCrit * (1 + critMult);
    }
}
