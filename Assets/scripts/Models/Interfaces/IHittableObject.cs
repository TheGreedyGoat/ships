using System;
using System.Runtime.Serialization;
using UnityEngine;

/// <summary>
/// Anything in the game that should react to being hit by shots/ ramming, explosions or anything else should implement this interface.
/// </summary>
public interface IHittableObject
{
    public String Name { get; }

    /// <summary>
    /// The current velocity of this instance
    /// For GOs haveing a RigidBody this should most likely be linear velocity
    /// </summary>
    /// <returns></returns>
    public Vector3 GetVelocity();

    /// <summary>
    /// Get the object's current position
    /// </summary>
    /// <returns></returns>
    public Vector3 GetPosition();

    /// <summary>
    /// Get the object's transform
    /// </summary>
    /// <returns></returns>
    public Transform GetTransform();

    /// <summary>
    /// Handle incoming damage
    /// </summary>
    /// <param name="amount">How much damage was recieved</param>
    /// <param name="source">Who attacked me? null means no attacker (eg collided with a rock)</param>
    void TakeDamage(DamageInfo info);

    public String name { get; set; }
}
