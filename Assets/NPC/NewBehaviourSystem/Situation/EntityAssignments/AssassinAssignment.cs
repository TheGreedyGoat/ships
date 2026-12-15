namespace NPCBehaviour
{
    public class AssassinAssignment : EntityAssignment
    {
        public AssassinAssignment(
            IHittableObject target,
            IHittableObject self,
            float priority,
            NPCBrain brain
        )
            : base(target, priority, brain) { }

        public override GoalSuggestion SuggestGoal()
        {
            return new(new AttackTarget(assignmentTarget, brain), priority);
        }
    }
}
