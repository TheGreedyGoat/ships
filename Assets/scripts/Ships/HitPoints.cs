using System;
using UnityEngine;

public class HitPoints : MonoHittable
{
    private int max;

    public int Max
    {
        get => max;
        set
        {
            max = value;
            current = value; // Mathf.Min(current, value);
        }
    }

    void Start()
    {
        current = max;
    }

    [SerializeField]
    private float current;

    public float Current => current;

    public event Action<float, IHittableObject> OnDamaged;
    public event Action OnDestroyed;

    public override Vector3 GetPosition() => transform.position;

    public override Transform GetTransform() => transform;

    public override Vector3 GetVelocity()
    {
        var body = GetComponent<Rigidbody>();
        return body == null ? Vector3.zero : body.linearVelocity;
    }

    public override void TakeDamage(float amount, IHittableObject source = null)
    {
        current = Math.Max(current - amount, 0);
        if (current == 0)
        {
            OnDestroyed?.Invoke();
        }
        else
        {
            OnDamaged?.Invoke(amount, source);
        }
    }

    public void Restore(float amount)
    {
        current = Math.Min(current + amount, Max);
    }

    public void RestoreFull()
    {
        current = Max;
    }
}
