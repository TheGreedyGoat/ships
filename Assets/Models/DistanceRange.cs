using System;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class DistanceRange
{
    [SerializeField]
    private float minDistance;

    [SerializeField]
    private float maxDistance;
    public float MinDistance => minDistance;
    public float MaxDistance => maxDistance;

    public float DesiredDistance =>
        minDistance + (maxDistance - minDistance) * 0.5f;

    /// <summary>
    /// define the range by a median distance and a max deviation.
    /// </summary>
    /// <param name="desiredDist">
    /// The ideal distance
    /// </param>
    /// <param name="tolerance">
    /// </param>
    public static DistanceRange FromTolerance(
        float desiredDist,
        float tolerance
    )
    {
        return new(
            Mathf.Max(desiredDist - tolerance, 0),
            desiredDist + tolerance
        );
    }

    public static DistanceRange MinMax(float minDistance, float maxDistance) =>
        new(minDistance, maxDistance);

    private DistanceRange(float minDistance, float maxDistance)
    {
        this.minDistance = minDistance;
        this.maxDistance = maxDistance;
    }

    /// <summary>
    /// Returns
    /// 0 if the distance between a and b are within this range,
    /// 1 if they are further away,
    /// -1 if they are closer
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public int CheckDistance(Vector3 a, Vector3 b)
    {
        float dSqr = (b - a).sqrMagnitude;
        return dSqr > Mathf.Pow(MinDistance, 2) ? 1
            : dSqr < MathF.Pow(MaxDistance, 2) ? -1
            : 0;
    }
}
