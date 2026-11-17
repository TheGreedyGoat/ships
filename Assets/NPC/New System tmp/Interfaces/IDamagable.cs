using UnityEngine;

public interface IDamagable
{
    public Vector3 GetVelocity();
    public Vector3 GetPosition();
    public Transform GetTransform();
    void TakeDamage(float amount);
}
