using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Describes a min and max distance from a point.
/// </summary>
[Serializable]
public class DistanceRange
{
    [SerializeField]
    private float minDistance;

    [SerializeField]
    private float maxDistance;

    /// <summary>
    /// The minimum distance two points need in order to CheckDistance returning true
    /// </summary>
    public float MinDistance => minDistance;

    /// <summary>
    /// The maximum distance two points need in order to CheckDistance returning true
    /// </summary>
    public float MaxDistance => maxDistance;

    /// <summary>
    /// The distance right between min and max
    /// </summary>
    public float MedianDistance =>
        minDistance + (maxDistance - minDistance) * 0.5f;

    /// <summary>
    /// define the range by a median distance and a max deviation.
    /// </summary>
    /// <param name="desiredDist">
    /// The ideal distance
    /// </param>
    /// <param name="tolerance">
    /// how far the min and max distances shold be from the desired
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

    /// <summary>
    /// Define the range directly by it's min and max values
    /// </summary>
    /// <param name="minDistance"></param>
    /// <param name="maxDistance"></param>
    /// <returns></returns>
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
