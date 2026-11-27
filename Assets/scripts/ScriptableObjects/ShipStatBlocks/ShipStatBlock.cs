using System;
using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShipStatBlock",
    menuName = "Scriptable Objects/ShipStatBlock"
)]
[Serializable]
public class ShipStatBlock : ScriptableObject
{
    [Header("Mobility")]
    [SerializeField]
    [Range(0f, 5.0f)]
    public float lateralFrictionFactor = 1;

    [SerializeField]
    [Range(0f, 1.0f)]
    public float longitudalFrictionFactor = 0.2f;

    [SerializeField]
    public float turningAgility = 2f;

    [SerializeField]
    public float acceleration = 1f;

    [SerializeField]
    [Range(0, 30)]
    public float MinPropulsionAngle = 15;

    [SerializeField, Range(0, 1)]
    public float RammingDamageFactor;

    public ShipStatBlock CopyWith(
        float? lateralFrictionFactor = null,
        float? longitudalFrictionFactor = null,
        float? turningAgility = null,
        float? acceleration = null,
        float? MinPropulsionAngle = null
    ) =>
        new()
        {
            lateralFrictionFactor =
                lateralFrictionFactor ?? this.lateralFrictionFactor,
            longitudalFrictionFactor =
                longitudalFrictionFactor ?? this.longitudalFrictionFactor,
            turningAgility = turningAgility ?? this.turningAgility,
            acceleration = acceleration ?? this.acceleration,
            MinPropulsionAngle = MinPropulsionAngle ?? this.MinPropulsionAngle,
        };

    [Header("Survivalbility")]
    [Min(1)]
    public int MaxHP = 100;
}
