using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AggroMap
    : IGamePlayEventListener<EventAttack>,
        IGamePlayEventListener<EventDisabled>,
        IGamePlayEventListener<RequestAggroList>
{
    private IHittableObject self;

    private Dictionary<IHittableObject, float> recentDamages;

    public AggroMap(IHittableObject self)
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
        GameplayEventBus.Register<RequestAggroList>(
            this,
            req => req.aggroOwner == self
        );
    }

    public void AddAggro(IHittableObject source) =>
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

    public List<AggroData> GetAggros()
    {
        List<AggroData> result = new();
        foreach (var entry in recentDamages)
        {
            result.Add(
                new AggroData()
                {
                    aggroOwner = self,
                    target = entry.Key,
                    aggro = entry.Value,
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

    public void OnGameplayEvent(RequestAggroList request) =>
        request.Respond(GetAggros());
}

public struct AggroData
{
    public IHittableObject aggroOwner;
    public IHittableObject target;
    public float aggro;
}
