using UnityEngine;

[CreateAssetMenu(
    fileName = "BehaviourProfile",
    menuName = "Scriptable Objects/BehaviourProfile"
)]
public class BehaviourProfile : ScriptableObject
{
    [SerializeField]
    private NPCBehaviour idleBehaviour;

    [SerializeField]
    private ThreatResponse onThreat;

    [SerializeField]
    private CombatStyle combatStyle;
}

public enum NPCBehaviour
{
    Passive,
    Follow,
    Aggressive,
    Flee,
    Patrol,
}

public enum ThreatResponse
{
    Ignore,
    Flee,
    Defend,
}
