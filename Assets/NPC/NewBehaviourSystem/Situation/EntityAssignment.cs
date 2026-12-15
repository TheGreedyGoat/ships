using System;
using UnityEngine;

namespace NPCBehaviour
{
    /// <summary>
    /// Use to make the behaviour of the NPC dependent of another entity, eg as a guard for it or as a main attack target
    /// </summary>
    public abstract class EntityAssignment
    {
        [
            SerializeField,
            Min(0),
            Tooltip(
                "Determines how important this assignment is to the NPC compared to it's own threats. values < 1 mean it will rather do it'S own things instead of fulfilling it's assignment. Values > 1 will do the opposite"
            )
        ]
        protected float priority;
        protected IHittableObject assignmentTarget;
        protected NPCBrain brain;

        public EntityAssignment(
            IHittableObject target,
            float priority,
            NPCBrain brain
        )
        {
            assignmentTarget = target;
            this.priority = priority;
            this.brain = brain;
        }

        public abstract GoalSuggestion SuggestGoal();
    }
}
