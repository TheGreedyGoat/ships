using System;
using System.Collections.Generic;
using System.Data;
using NUnit.Framework.Constraints;
using UnityEngine;

namespace NPCBehaviour
{
    /// <summary>
    /// Gives information about threats towards this NPC itself
    /// </summary>
    public class ThreatAssessment
        : IGamePlayEventListener<RequestThreatAssessment>
    {
        private DamageTracker dmgTracker;

        public ThreatAssessment(IHittableObject self)
        {
            dmgTracker = new(self);
        }

        /// <summary>
        /// Returns false if ther is no thread right now
        /// </summary>
        /// <param name="threat"></param>
        /// <returns></returns>
        public bool TryGetHighestThreat(out Threat threat)
        {
            threat = null;
            var all = GetThreats();
            if (all.Count == 0)
                return false;
            threat = all[0];
            for (int i = 1; i < all.Count; i++)
            {
                var current = all[i];
                if (current.urgency > threat.urgency)
                {
                    threat = current;
                }
            }
            return true;
        }

        public List<Threat> GetThreats()
        {
            return dmgTracker
                .GetTrackedDamages()
                .ConvertAll(data => new Threat(data));
        }

        public void OnGameplayEvent(RequestThreatAssessment gameplayEvent)
        {
            gameplayEvent.Respond(this);
        }
    }

    public class Threat
    {
        public IHittableObject source;
        public float urgency;

        public Threat(DamageTrackerData data)
        {
            source = data.attacker;
            float fullUrgencyDamage = 15; //???
            urgency = Mathf.InverseLerp(0, fullUrgencyDamage, data.damage);
        }
    }
}
