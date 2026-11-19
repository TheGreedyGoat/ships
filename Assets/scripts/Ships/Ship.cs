using System;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(HitPoints))]
public class Ship : MonoBehaviour
{
    [SerializeField]
    public ShipStatBlock stats;

    public CannonStats CannonStats;

    public ShipCondition Condition;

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

    private Rigidbody body;

    void Start()
    {
        Bake();
        Condition = ScriptableObject.CreateInstance<ShipCondition>();
        Condition.Init(stats.MaxHP);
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
        body = GetComponent<Rigidbody>();
    }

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

    /// <summary>
    /// adswd
    /// </summary>
    public void RemoveNPC()
    {
        var npc = GetComponent<NPCCore>();
        if (npc != null)
        {
            npc.UnassignNPC();
        }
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

        hp.max = stats.MaxHP;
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
}
