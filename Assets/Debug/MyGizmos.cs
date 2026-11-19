using UnityEngine;

static class MyGizmos
{
    public static void DrawCircle(
        Vector3 position,
        float radius,
        int resolution
    )
    {
        const float TAU = 2 * Mathf.PI;
        float deltaAngle = TAU / resolution;
        for (float a = 0; a <= TAU; a += deltaAngle)
        {
            Vector3 start =
                position + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * radius;
            Vector3 end =
                position
                + new Vector3(
                    Mathf.Cos(a + deltaAngle),
                    0,
                    Mathf.Sin(a + deltaAngle)
                ) * radius;
            Gizmos.DrawLine(start, end);
        }
    }
}
