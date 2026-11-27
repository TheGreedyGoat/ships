using UnityEngine;

public class InputMouseDelta : InputGameplayEvent
{
    /// <summary>
    /// The delta value
    /// </summary>
    public Vector2 rawValue;
    public int yFactor = 1;

    public Vector2 GetFinalValue(float sensitivity, bool invertYFactor)
    {
        var value = rawValue;
        value.y *= yFactor * (invertYFactor ? -1 : 1);
        return value * sensitivity;
    }

    public InputMouseDelta(Vector2 value, bool invertY)
    {
        this.rawValue = value;
        yFactor = invertY ? -1 : 1;
    }
}
