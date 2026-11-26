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
    public override bool IsDisabled => current <= 0;

    void Start()
    {
        current = max;
    }

    [SerializeField]
    private float current;

    public float Current => current;

    public override Vector3 GetPosition() => transform.position;

    public override Transform GetTransform() => transform;

    public override Vector3 GetVelocity()
    {
        var body = GetComponent<Rigidbody>();
        return body == null ? Vector3.zero : body.linearVelocity;
    }

    public override void TakeDamage(DamageInfo info)
    {
        if (IsDisabled)
            return;
        current = Math.Max(current - info.damage, 0);
        base.TakeDamage(info);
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
