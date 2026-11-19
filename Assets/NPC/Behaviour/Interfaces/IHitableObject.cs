using System;
using UnityEngine;

public interface IHittableObject
{
    public Vector3 GetVelocity();
    public Vector3 GetPosition();
    public Transform GetTransform();
    void TakeDamage(float amount);
}
