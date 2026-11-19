using System;
using UnityEngine;

public class HitPoints : MonoHittable
{
    public int max;

    private float current;

    public float Current => current;

    void Start()
    {
        current = max;
    }

    public override Vector3 GetPosition() => transform.position;

    public override Transform GetTransform() => transform;

    public override Vector3 GetVelocity()
    {
        var body = GetComponent<Rigidbody>();
        return body == null ? Vector3.zero : body.linearVelocity;
    }

    public override void TakeDamage(float amount)
    {
        current = Math.Min(current - amount, 0);
    }

    public void Restore(float amount)
    {
        current = Math.Min(current + amount, max);
    }

    public void RestoreFull()
    {
        current = max;
    }
}
