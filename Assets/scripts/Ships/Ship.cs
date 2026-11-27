using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(HitPoints))]
public class Ship : MonoBehaviour, IGamePlayEventListener<EventDisabled>
{
    [SerializeField]
    public ShipStatBlock stats;

    [SerializeField, Range(0, 1)]
    float rammingDamageFactor = 0.1f;

    public CannonStats CannonStats;

    [SerializeField]
    bool isPlayer = false;

    [SerializeField]
    public ShipData Data;

    private HitPoints hp;

    public HitPoints HP => hp;

    private bool isBaked = false;

    public bool IsBaked
    {
        get => isBaked;
    }

    public Action OnDestroyed;

    private Rigidbody body;

    bool ready = false;

    void Start()
    {
        Vector3 eulerCache = transform.eulerAngles;
        transform.eulerAngles = Vector3.zero;
        Bake();
        if (isPlayer)
        {
            SetPlayer();
        }
        else
        {
            SetupNPC();
        }

        transform.position = new(
            transform.position.x,
            WaveField.Instance.GetHeight(transform.position),
            transform.position.z
        );
        transform.eulerAngles = eulerCache;
        body = GetComponent<Rigidbody>();
        ready = true;

#pragma warning disable CS0252 // Possible unintended reference comparison; left hand side needs cast
        GameplayEventBus.Register<EventDisabled>(this, evt => evt.victim == hp);
#pragma warning restore CS0252 // Possible unintended reference comparison; left hand side needs cast
    }

    void Update()
    {
        if (transform.position.y < -50)
            Destroy(gameObject);
    }

    // public void SubscribeDestroyedEvent(Action action)
    // {
    //     if(OnDestroyed)
    // }

    ///
    public void SetPlayer()
    {
        Player.Instance.SetPlayerShip(this);
    }

    public void SetupNPC()
    {
        if (Player.Instance.Ship == this)
        {
            Debug.LogWarning(
                "Can't assign the player ship as NPC. Un- or reassign player first"
            );
            return;
        }
        var core = gameObject.GetComponent<NPCCore>();
        if (core == null)
        {
            core = gameObject.AddComponent<NPCCore>();
        }
        core.Setup();
    }

    public void Bake()
    {
        if (isBaked)
        {
            Debug.LogWarning("Ship has already been baked");
            return;
        }

        Shipbaker.Instance.BakeShip(this);
        gameObject.AddComponent<ShipMovement>();

        if (CannonStats == null)
        {
            CannonStats = GlobalValues.Instance.DefaultCannonStats;
        }
        hp = GetComponent<HitPoints>();

        hp.Max = stats.MaxHP;
        CalculateCannonRange();

        isBaked = true;
    }

    void CalculateCannonRange()
    {
        var cannons = GetComponentInChildren<ShipCannons>();
        int iterations = 50;
        float currentAngle = -CannonStats.ElevationLimitDeg;
        float angleLimit = CannonStats.ElevationLimitDeg;

        float angleStep = Mathf.Abs(angleLimit - currentAngle) / iterations;
        float longestDistance = 0;
        for (; currentAngle <= angleLimit; currentAngle += angleStep)
        {
            cannons.SetCannonRotationRelativeToShip(0, currentAngle, 0);
            longestDistance = Mathf.Max(
                cannons.GetDistancePrediction(0, 0),
                longestDistance
            );
        }

        Data.MaxFireRange = longestDistance;
        cannons.ResetCannonRotations();
    }

    //
    //  ######   #### ######## ##     ##  #######   ######
    // ##    ##   ##       ##  ###   ### ##     ## ##    ##
    // ##         ##      ##   #### #### ##     ## ##
    // ##   ####  ##     ##    ## ### ## ##     ##  ######
    // ##    ##   ##    ##     ##     ## ##     ##       ##
    // ##    ##   ##   ##      ##     ## ##     ## ##    ##
    //  ######   #### ######## ##     ##  #######   ######
    //

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(
            transform.position + transform.right * Data.MaxFireRange,
            1
        );
        Gizmos.DrawSphere(
            transform.position - transform.right * Data.MaxFireRange,
            1
        );
    }

    //
    // ######## ##     ## ######## ##    ## ########  ######
    // ##       ##     ## ##       ###   ##    ##    ##    ##
    // ##       ##     ## ##       ####  ##    ##    ##
    // ######   ##     ## ######   ## ## ##    ##     ######
    // ##        ##   ##  ##       ##  ####    ##          ##
    // ##         ## ##   ##       ##   ###    ##    ##    ##
    // ########    ###    ######## ##    ##    ##     ######
    //

    void OnDisabled()
    {
        if (TryGetComponent<ShipMovement>(out var movement))
        {
            movement.isDisabled = true;
        }
        if (TryGetComponent<Buoyancy>(out var buy))
        {
            buy.StartSinking();
        }

        GameplayEventBus.Unregister<EventDisabled>(this);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.body is Rigidbody)
        {
            float mass1 = body.mass;
            float mass2 = ((Rigidbody)collision.body).mass;
            float combinedMass = mass1 + mass2;
            float reducedMass = mass1 * mass2 / combinedMass;
            float relativeSpeedSqr = collision.relativeVelocity.sqrMagnitude;
            float kineticEnergy = 0.5f * reducedMass + relativeSpeedSqr;

            float damageWeight = 1 - body.mass / combinedMass;
            float totalDamage = kineticEnergy * rammingDamageFactor;

            hp.TakeDamage(
                new(
                    totalDamage * damageWeight,
                    false,
                    hp,
                    collision.gameObject.GetComponent<MonoHittable>()
                )
            );
        }
    }

    public void OnGameplayEvent(EventDisabled gameplayEvent)
    {
        OnDisabled();
    }
}
