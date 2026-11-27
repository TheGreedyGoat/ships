using UnityEngine;

public class InputSteer : InputGameplayEvent
{
    public float value;

    public InputSteer(float value)
    {
        Debug.Log(value);
        this.value = value;
    }
}
