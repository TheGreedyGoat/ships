using UnityEngine;

namespace NPCBehaviour
{
    public class GuardianAssignment : EntityAssignment
    {
        private float preferredDistance;

        private float minFollowUrgency = 0.3f;

        private float fullUrgencyDistance;

        private float fullUrgencyThreat;
        private ThreatAssessment targetThreats;

        public GuardianAssignment(
            IHittableObject target,
            IHittableObject self,
            float priortity,
            NPCBrain brain
        )
            : base(target, priortity, brain)
        {
            targetThreats = RequestThreatAssessment.EnsuredResponseRequest(
                target
            );
        }

        public override GoalSuggestion SuggestGoal()
        {
            NPCGoal goal = targetThreats.TryGetHighestThreat(out var threat)
                ? new AttackTarget(threat.source, brain)
                : new FollowTarget(assignmentTarget, 30, brain);

            float urgency =
                goal is AttackTarget
                    ? threat.urgency
                    : Mathf.Max(
                        Mathf.InverseLerp(
                            preferredDistance,
                            fullUrgencyDistance,
                            Vector3.Distance(
                                brain.Self.GetPosition(),
                                assignmentTarget.GetPosition()
                            )
                        ),
                        minFollowUrgency
                    );

            return new GoalSuggestion(goal, urgency * priority);
        }
    }
}
