namespace NPCBehaviour
{
    public struct GoalSuggestion
    {
        public NPCGoal goal;
        public float urgency;
        public IHittableObject target;

        public GoalSuggestion(
            NPCGoal goal,
            float urgency,
            IHittableObject target = null
        )
        {
            this.goal = goal;
            this.urgency = urgency;
            this.target = target;
        }
    }
}
