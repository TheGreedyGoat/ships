using System;
using UnityEngine;

public abstract class MonoHittable : MonoBehaviour, IHittableObject
{
    // public event Action<float, IHittableObject, bool> OnDamaged;s
    public abstract bool IsDisabled { get; }

    // public event Action OnDestroyed;s
    public abstract Vector3 GetPosition();
    public abstract Transform GetTransform();
    public abstract Vector3 GetVelocity();

    public virtual void TakeDamage(
        float amount,
        IHittableObject source,
        bool critical
    )
    {
        GameplayEventBus.Raise<EventAttack>(
            new()
            {
                attacker = source,
                victim = this,
                damage = amount,

                wasCrit = critical,
            }
        );

        // OnDamaged?.Invoke(amount, source, critical);
        if (IsDisabled)
        {
            GameplayEventBus.Raise(
                new EventDisabled() { attacker = source, victim = this }
            );
        }
    }
}
