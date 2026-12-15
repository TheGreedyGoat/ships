using System;
using System.Linq;
using StatePattern;
using UnityEngine;

namespace NPCBehaviour
{
    /// <summary>
    /// This script is the core source of truth for a NPCs decision making
    /// </summary>
    public class NPCBrain : MonoContext<NPCGoal>
    {
        [SerializeField]
        float SecondsPerGoalEvaluation = 1f;
        private float evalCounter = 0;

        [SerializeField]
        private BehaviourProfile profile;
        public CombatStyle CombatStyle => profile.combatStyle;

        [SerializeField]
        MonoHittable self;

        private float activeUrgency = 0;

        public EntityAssignment assignment;

        public ThreatAssessment threats;
        private Ship ship;

        public IHittableObject Self => self;
        public CannonStats CannonStats => ship.CannonStats;
        public ShipStatBlock ShipStats => ship.Stats;
        public ShipData ShipData => ship.Data;

        public override void InitializeStates()
        {
            throw new NotImplementedException();
        }

        void Awake()
        {
            ship = GetComponent<Ship>();
            self = ship.HP;
            threats = new(self);

            InitializeStates();
        }

        public override void Update()
        {
            base.Update();
            evalCounter -= Time.deltaTime;
            if (evalCounter <= 0)
            {
                EvaluateGoals();
                evalCounter = SecondsPerGoalEvaluation;
            }
        }

        void EvaluateGoals()
        {
            NPCGoal next = null;
            GoalSuggestion own = EvaluateOwnThreats();
            var choice = own;
            if (assignment != null)
            {
                GoalSuggestion ass = assignment.SuggestGoal();
                choice = ass.urgency > choice.urgency ? ass : own;
            }
            if (choice.goal != ActiveState)
            {
                ActiveState = choice.goal;
                activeUrgency = choice.urgency;
            }
        }

        GoalSuggestion EvaluateOwnThreats()
        {
            switch (profile.onThreat)
            {
                case ThreatResponse.SelfDefence:
                    if (threats.TryGetHighestThreat(out Threat threat))
                    {
                        return new GoalSuggestion(
                            new AttackTarget(threat.source, this),
                            threat.urgency
                        );
                    }
                    else
                    {
                        return new(ActiveState, activeUrgency);
                    }
                case ThreatResponse.Flee:
                    var allThreats = threats.GetThreats();
                    float urgency = allThreats.Aggregate(
                        0f,
                        (prev, element) => prev + element.urgency
                    );
                    return new(
                        new FleeFromThreats(allThreats.ToArray(), this),
                        urgency
                    );
                default:

                    return new(ActiveState, activeUrgency);
            }
        }
    }
}
