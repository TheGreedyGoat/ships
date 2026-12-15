using StatePattern;

namespace NPCBehaviour
{
    public class FleeFromThreats : NPCGoal
    {
        public Threat[] threats;

        public FleeFromThreats(Threat[] threats, NPCBrain brain)
            : base(brain)
        {
            this.threats = threats;
        }

        public override void ExitState()
        {
            throw new System.NotImplementedException();
        }

        public override void InitializeStates()
        {
            throw new System.NotImplementedException();
        }

        public override void UpdateState()
        {
            throw new System.NotImplementedException();
        }
    }
}
