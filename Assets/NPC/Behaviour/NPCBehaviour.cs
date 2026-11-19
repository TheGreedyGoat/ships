using StatePattern;
using UnityEngine;

[RequireComponent(typeof(NPCCore))]
public abstract class NPCBehaviour : MonoContext<NPCState>
{
    protected Ship ship;
    public Ship Ship => ship;

    protected NPCCannons cannonController;
    protected ShipCannons cannons => cannonController.Cannons;
    public NPCCannons CannonController => cannonController;

    float maxYawSpeed = 20;

    float yawGain = 0.5f;

    float rateErrorForFullSteer = 40;

    ShipMovement movement;

    Sail sail;

    Rigidbody body;

    public Vector3 DesiredHeading = Vector3.forward;

    public bool IsDisabled = false;

    public Vector3 GetAimPoint(IHittableObject target)
    {
        return PreAim.PredictPreaimPosition(
            transform,
            target.GetTransform(),
            target.GetVelocity(),
            Ship.CannonStats.CannonBallSpeed,
            3
        );
    }

    public void Setup()
    {
        ship = GetComponent<Ship>();
        body = GetComponent<Rigidbody>();
        movement = GetComponent<ShipMovement>();

        cannonController = GetComponentInChildren<NPCCannons>();
        sail = GetComponentInChildren<Sail>();
        ship.SubscribeDestroyed(() =>
        {
            IsDisabled = true;
        });
        InitializeStates();
    }

    public override void Update()
    {
        if (IsDisabled)
            return;
        base.Update();
    }

    void FixedUpdate()
    {
        if (IsDisabled)
            return;
        SteerTowardsHeading(DesiredHeading);
    }

    public Vector3 GetHeadingForClosestBroadSide(Vector3 aimTarget)
    {
        var dirToTarget = (aimTarget - transform.position).normalized;
        var tDotSelf = Vector3.Dot(dirToTarget, transform.right);

        return Quaternion.Euler(0f, 90f * Mathf.Sign(tDotSelf), 0f)
            * (transform.position - aimTarget).normalized;
    }

    void SteerTowardsHeading(Vector3 desiredHeading)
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

    public void SetSailState(int state)
    {
        sail.sailState = state;
    }

    public void Steer(float direction)
    {
        movement.Steer(direction);
    }

    void OnDestroy()
    {
        CurrentState.ExitState();
    }
}
