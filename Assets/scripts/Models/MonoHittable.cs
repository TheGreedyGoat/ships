using UnityEngine;

public abstract class MonoHittable : MonoBehaviour, IHittableObject
{
    public abstract Vector3 GetPosition();
    public abstract Transform GetTransform();
    public abstract Vector3 GetVelocity();
    public abstract void TakeDamage(float amount, IHittableObject source);
}
