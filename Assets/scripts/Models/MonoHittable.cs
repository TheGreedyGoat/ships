using System;
using UnityEngine;

public abstract class MonoHittable : MonoBehaviour, IHittableObject
{
    public event Action<float, IHittableObject, bool> OnDamaged;
    public abstract bool IsDestroyed { get; }
    public event Action OnDestroyed;
    public abstract Vector3 GetPosition();
    public abstract Transform GetTransform();
    public abstract Vector3 GetVelocity();

    public virtual void TakeDamage(
        float amount,
        IHittableObject source,
        bool critical
    )
    {
        OnDamaged?.Invoke(amount, source, critical);
        if (IsDestroyed)
        {
            OnDestroyed?.Invoke();
            print("I#m down!");
            Debug.Break();
        }
    }
}
