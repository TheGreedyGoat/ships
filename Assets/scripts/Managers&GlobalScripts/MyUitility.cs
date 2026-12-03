using UnityEngine;

public static class MyUtility
{
    public const float TAU = Mathf.PI * 2;
    public static Vector3 RandomDirectionXZ
    {
        get
        {
            var angle = Random.Range(0.0f, 360.0f);
            return new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
        }
    }
}
