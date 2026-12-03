using System;
using Fleets;
using UnityEngine;

public abstract class MonoHittable : MonoBehaviour, IHittableObject
{
    public abstract bool IsDisabled { get; }

    [SerializeField]
    private String name;
    public String Name
    {
        get => name;
        set => name = value;
    }
    public abstract Vector3 GetPosition();
    public abstract Transform GetTransform();
    public abstract Vector3 GetVelocity();

    public virtual void TakeDamage(DamageInfo info)
    {
        GameplayEventBus.Raise<EventAttack>(new(info));

        // OnDamaged?.Invoke(amount, source, critical);
        if (IsDisabled)
        {
            GameplayEventBus.Raise(
                new EventDisabled() { attacker = info.attacker, victim = this }
            );
        }
    }
}
