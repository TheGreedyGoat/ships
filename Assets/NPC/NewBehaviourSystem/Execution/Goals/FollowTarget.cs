using System;
using StatePattern;
using UnityEngine;

namespace NPCBehaviour
{
    public class FollowTarget : NPCGoal
    {
        public IHittableObject target;
        float preferredDistance;

        public FollowTarget(
            IHittableObject target,
            float preferredDistance,
            NPCBrain brain
        )
            : base(brain)
        {
            this.target = target;
            this.preferredDistance = preferredDistance;
        }

        public override void ExitState() { }

        public override void InitializeStates()
        {
            throw new NotImplementedException();
        }

        public override void UpdateState()
        {
            throw new NotImplementedException();
        }
    }
}
