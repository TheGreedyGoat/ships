using StatePattern;
using UnityEngine;

public abstract class Behaviour2 : MonoContext<NPCState>
{
    protected enum BehaviourState
    {
        Idle,
        ApproachDistance,
        MatchHeading,
        Disengage,
        PrepareToFire,
    }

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

    public Vector3 GetAimPoint(IDamagable target)
    {
        return PreAim.PredictPreaimPosition(
            transform,
            target.GetTransform(),
            target.GetVelocity(),
            Ship.CannonStats.CannonBallSpeed,
            3
        );
    }

    void Start()
    {
        // if (target == null)
        //     target = Player.Instance.Ship.transform;

        ship = GetComponent<Ship>();
        body = GetComponent<Rigidbody>();
        movement = GetComponent<ShipMovement>();

        cannonController = GetComponentInChildren<NPCCannons>();
        sail = GetComponentInChildren<Sail>();

        InitializeStates();
    }

    public override void Update()
    {
        base.Update();
    }

    void FixedUpdate()
    {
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
}
