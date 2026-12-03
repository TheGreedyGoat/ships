using NUnit.Framework.Constraints;
using StatePattern;
using UnityEngine;

/// <summary>
/// Defines what the NPC wants to achieve at the current moment. This could be attacking/ destroying a target, getting away from something or just heading for a destination
/// </summary>
[RequireComponent(typeof(NPCCore))]
public abstract class NPCGoal
    : MonoContext<NPCAction>,
        IState,
        IGamePlayEventListener<EventDisabled>
{
    NPCPolicy context;

    /// <summary>
    /// The ship this NPC is controlling
    /// </summary>
    protected Ship ship;

    /// <summary>
    /// The ship this NPC is controlling
    /// </summary>
    public Ship Ship => ship;

    /// <summary>
    /// </summary>
    protected NPCCannonController cannonController;

    ///
    public NPCCannonController CannonController => cannonController;

    ///
    protected ShipCannons cannons => cannonController.Cannons;

    float maxYawSpeed = 20;

    float yawGain = 0.5f;

    float rateErrorForFullSteer = 40;

    ShipMovement movement;

    Sail sail;

    Rigidbody body;

    /// <summary>
    /// true if the instance is ready to go
    /// </summary>
    protected bool isSetup = false;

    /// <summary>
    /// true if all states are initialized
    /// </summary>
    protected bool statesInitialized = false;

    /// <summary>
    /// The NPC will always try steer towards this heading
    /// </summary>
    public Vector3 DesiredHeading = Vector3.forward;

    /// <summary>
    /// disables Update and FixedUpdate (The states aswell as this lose control over the ship)
    /// </summary>
    public bool IsDisabled = false;

    /// <summary>
    /// The current action the NPC is performing
    /// </summary>
    public override NPCAction ActiveState
    {
        get => base.ActiveState;
        set { base.ActiveState = value; }
    }

    /// <summary>
    /// Call to setu up all actions
    /// </summary>
    public override void InitializeStates()
    {
        statesInitialized = true;
    }

    /// <summary>
    ///
    /// </summary>
    public void Setup()
    {
        if (isSetup)
            return;
        ship = GetComponent<Ship>();
        body = GetComponent<Rigidbody>();
        movement = GetComponent<ShipMovement>();

        cannonController = GetComponentInChildren<NPCCannonController>();
        sail = GetComponentInChildren<Sail>();
        InitializeStates();
    }

    //
    // ##     ## ########  ########     ###    ######## ########  ######
    // ##     ## ##     ## ##     ##   ## ##      ##    ##       ##    ##
    // ##     ## ##     ## ##     ##  ##   ##     ##    ##       ##
    // ##     ## ########  ##     ## ##     ##    ##    ######    ######
    // ##     ## ##        ##     ## #########    ##    ##             ##
    // ##     ## ##        ##     ## ##     ##    ##    ##       ##    ##
    //  #######  ##        ########  ##     ##    ##    ########  ######
    //

    public override void Update()
    {
        if (IsDisabled)
            return;
        if (!isSetup)
            Setup();
        base.Update();
    }

    void FixedUpdate()
    {
        if (IsDisabled)
            return;
        SteerTowardsHeading(DesiredHeading);
    }

    //
    // ##     ## ########    ###    ########  #### ##    ##  ######    ######
    // ##     ## ##         ## ##   ##     ##  ##  ###   ## ##    ##  ##    ##
    // ##     ## ##        ##   ##  ##     ##  ##  ####  ## ##        ##
    // ######### ######   ##     ## ##     ##  ##  ## ## ## ##   ####  ######
    // ##     ## ##       ######### ##     ##  ##  ##  #### ##    ##        ##
    // ##     ## ##       ##     ## ##     ##  ##  ##   ### ##    ##  ##    ##
    // ##     ## ######## ##     ## ########  #### ##    ##  ######    ######
    //

    /// <summary>
    /// Returns the point the NPC would have to fire at to hit it's target
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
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

    /// <summary>
    /// With his heading the NPC will face one of it's broadsides on the target.
    /// It chooses the broadside that is already "closer" to face it
    /// </summary>
    /// <param name="aimTarget"></param>
    /// <returns></returns>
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

    void OnDestroy()
    {
        ActiveState?.ExitState();
    }

    //
    // ####  ######  ########    ###    ######## ########
    //  ##  ##    ##    ##      ## ##      ##    ##
    //  ##  ##          ##     ##   ##     ##    ##
    //  ##   ######     ##    ##     ##    ##    ######
    //  ##        ##    ##    #########    ##    ##
    //  ##  ##    ##    ##    ##     ##    ##    ##
    // ####  ######     ##    ##     ##    ##    ########
    //

    public virtual void EnterState(IStateContext context)
    {
        GameplayEventBus.Register<EventDisabled>(this);
        this.context = context as NPCPolicy;
    }

    public virtual void ExitState()
    {
        GameplayEventBus.UnregisterAllOf(this);
    }

    public abstract void UpdateState();

    public void OnGameplayEvent(EventDisabled gameplayEvent)
    {
        if (gameplayEvent.victim is HitPoints vHP && vHP == ship.HP)
            IsDisabled = true;
    }
}
