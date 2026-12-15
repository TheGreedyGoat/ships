using UnityEngine;

namespace NPCBehaviour
{
    [CreateAssetMenu(
        fileName = "BehaviourProfile",
        menuName = "Scriptable Objects/BehaviourProfile"
    )]
    public class BehaviourProfile : ScriptableObject
    {
        [SerializeField]
        public NPCBehaviour idleBehaviour;

        [SerializeField]
        public ThreatResponse onThreat;

        [SerializeField]
        public CombatStyle combatStyle;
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
        SelfDefence,
    }
}
