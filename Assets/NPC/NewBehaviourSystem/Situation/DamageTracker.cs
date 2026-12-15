using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NPCBehaviour
{
    public class DamageTracker
        : IGamePlayEventListener<EventAttack>,
            IGamePlayEventListener<EventDisabled>,
            IGamePlayEventListener<RequestDamageDataList>
    {
        private IHittableObject self;

        private Dictionary<IHittableObject, float> recentDamages;

        public DamageTracker(IHittableObject self)
        {
            this.self = self;
            recentDamages = new();
            GameplayEventBus.Register<EventAttack>(
                this,
                attack =>
                {
                    return attack.info.victim == self; // && attack.info.victimFleet;
                }
            );
            GameplayEventBus.Register<EventDisabled>(this);
            GameplayEventBus.Register<RequestDamageDataList>(
                this,
                req => req.victim == self
            );
        }

        public void AddDamageSource(IHittableObject source) =>
            recentDamages.TryAdd(source, 0);

        public void Update()
        {
            DecayDamage();
        }

        void DecayDamage()
        {
            var damageSnapshot = recentDamages.ToDictionary(
                entry => entry.Key,
                entry => entry.Value
            );
            foreach (var hittable in damageSnapshot.Keys)
            {
                // Decay Damage
                float damage = damageSnapshot[hittable];
                // How much % we want to decay this frame
                float perc =
                    Mathf.InverseLerp(0, 1, Time.deltaTime)
                    * GameSettings.Instance.AggroDamageDecayFactor;
                float newDamageValue = damage * (1 - perc);
                recentDamages[hittable] = newDamageValue;
            }
        }

        public List<DamageTrackerData> GetTrackedDamages()
        {
            List<DamageTrackerData> result = new();
            foreach (var entry in recentDamages)
            {
                result.Add(
                    new DamageTrackerData()
                    {
                        victim = self,
                        attacker = entry.Key,
                        damage = entry.Value,
                    }
                );
            }

            return result;
        }

        public void OnGameplayEvent(EventAttack attackEvent)
        {
            new RequestFleetStance(
                self,
                attackEvent.info.attacker,
                response =>
                {
                    if (response.Stance != Stance.Friendly)
                    {
                        recentDamages.TryAdd(attackEvent.info.attacker, 0);
                        recentDamages[attackEvent.info.attacker] += attackEvent
                            .info
                            .damage;
                    }
                }
            ).Raise();
        }

        public void OnGameplayEvent(EventDisabled disableEvent)
        {
            if (disableEvent.victim == self)
            {
                GameplayEventBus.UnregisterAllOf(this);
                return;
            }
            recentDamages.Remove(disableEvent.victim);
        }

        public void OnGameplayEvent(RequestDamageDataList request) =>
            request.Respond(GetTrackedDamages());
    }

    public struct DamageTrackerData
    {
        public IHittableObject victim;
        public IHittableObject attacker;
        public float damage;
    }
}
