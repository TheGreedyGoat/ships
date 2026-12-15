using UnityEngine;

public class NPCMovementController : MonoBehaviour
{
    [SerializeField]
    private float yawGain;

    [SerializeField]
    private float maxYawSpeed;

    [SerializeField]
    private float rateErrorForFullSteer;

    private Rigidbody body;
    private Sail sail;
    private ShipMovement movement;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        movement = GetComponent<ShipMovement>();

        sail = GetComponentInChildren<Sail>();
    }

    public void SteerTowardsHeading(Vector3 desiredHeading)
    {
        Vector2 desired2D = new(desiredHeading.x, desiredHeading.z);
        Vector2 forward = new(transform.forward.x, transform.forward.z);

        float deltaAngle = Vector2.SignedAngle(forward, desired2D);
        int sailState = Mathf.Abs(deltaAngle) > 30 ? 1 : 2;
        SetSailState(sailState);

        float currentYawSpeed = Mathf.Rad2Deg * body.angularVelocity.y;
        float desiredYawSpeed = -Mathf.Clamp(
            deltaAngle * yawGain,
            -maxYawSpeed,
            maxYawSpeed
        );

        float yawError = desiredYawSpeed - currentYawSpeed;

        float steerValue = Mathf.Clamp(yawError / rateErrorForFullSteer, -1, 1);
        Steer(steerValue);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="state"></param>
    public void SetSailState(float state)
    {
        sail.sailState = state;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="direction"></param>
    public void Steer(float direction)
    {
        movement.Steer(direction);
    }
}
