using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShipCannons : MonoBehaviour
{
    [SerializeField]
    Cannon[] cannons;

    private Vector2[] currentLocalCannonAngles;

    Quaternion[] defaultCannonRotations;

    /// <summary>
    /// stores the time left to reload for each broadside and deck
    /// </summary>
    float[] reloadTimes;

    //
    //  ######   ######## ########       ##  ######  ######## ########
    // ##    ##  ##          ##         ##  ##    ## ##          ##
    // ##        ##          ##        ##   ##       ##          ##
    // ##   #### ######      ##       ##     ######  ######      ##
    // ##    ##  ##          ##      ##           ## ##          ##
    // ##    ##  ##          ##     ##      ##    ## ##          ##
    //  ######   ########    ##    ##        ######  ########    ##
    //
    Ship Ship
    {
        get
        {
            var s = GetComponentInParent<Ship>();
            return s;
        }
    }
    public CannonStats Stats
    {
        get
        {
            var s = Ship.CannonStats;
            return s;
        }
    }

    public int CannonDecks => Ship.Data.CannonDecks;
    public int CannonColumns => Ship.Data.CannonColumns;
    CameraMovement cam => CameraMovement.Instance;
    public Cannon[] Cannons => cannons;
    CannonBall cannonBallPrefab => Stats.CannonBall;
    public int CannonsPerBroadSide => CannonColumns * CannonDecks;
    public float[] ReloadTimes => reloadTimes;

    public float GetCannonPitchLocal(int side)
    {
        if (currentLocalCannonAngles == null)
            return 0;
        return currentLocalCannonAngles[side].x;
    }

    public float GetCannonYawLocal(int side)
    {
        if (currentLocalCannonAngles == null)
            return 0;
        return currentLocalCannonAngles[side].y;
    }

    public Vector3 GetCannonWorldEulers(int side)
    {
        if (cannons.Length == 0)
        {
            return Vector3.zero;
        }
        return cannons[Index(side, 0, 0)].transform.eulerAngles;
    }

    public bool IsReloading(int broadSide)
    {
        if (broadSide < 0 || broadSide > 1)
        {
            Debug.LogWarning(
                $"invalid cannon deck parameters {broadSide}",
                this
            );
            return true;
        }
        return reloadTimes[broadSide] > 0;
    }

    public Cannon GetCannon(int side, int deck, int column)
    {
        return cannons[Index(side, deck, column)];
    }

    int Index(int side, int deck, int column)
    {
        int index = (side * CannonDecks + deck) * CannonColumns + column;
        if (index < 0 || index >= cannons.Length)
        {
            throw new Exception(
                $"Cannon Parameters\nside = {side}, deck = {deck} column = {column}\nAre not in bounds of this ship\nCannonDecks: {CannonDecks}, CannonColumns: {CannonColumns}"
            );
        }

        return index;
    }

    List<Cannon> GetBroadSide(int side)
    {
        List<Cannon> bs = new();

        for (int i = 0; i < CannonsPerBroadSide; i++)
        {
            bs.Add(cannons[side * CannonsPerBroadSide + i]);
        }

        return bs;
    }

    //
    //  ######  ######## ######## ##     ## ########
    // ##    ## ##          ##    ##     ## ##     ##
    // ##       ##          ##    ##     ## ##     ##
    //  ######  ######      ##    ##     ## ########
    //       ## ##          ##    ##     ## ##
    // ##    ## ##          ##    ##     ## ##
    //  ######  ########    ##     #######  ##
    //

    public void Setup(
        Vector3[,,] cannonPos,
        GameObject prefab,
        Transform parent
    // MeshFilter leftAimFilter,
    // MeshFilter rightAimFilter
    )
    {
        transform.parent = parent;
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        cannons = new Cannon[2 * CannonDecks * CannonColumns];
        reloadTimes = new float[2];
        reloadTimes[0] = 0;
        reloadTimes[1] = 0;
        defaultCannonRotations = new Quaternion[2]
        {
            Quaternion.Euler(0, 180, 0),
            Quaternion.identity,
        };
        for (int d = 0; d < CannonDecks; d++)
        {
            for (int c = 0; c < CannonColumns; c++)
            {
                int left = Index(0, d, c);
                int right = Index(1, d, c);
                cannons[left] = Instantiate(
                        prefab,
                        transform.TransformPoint(cannonPos[0, d, c]),
                        defaultCannonRotations[0] * transform.rotation,
                        transform
                    )
                    .GetComponent<Cannon>();

                cannons[right] = Instantiate(
                        prefab,
                        transform.TransformPoint(cannonPos[1, d, c]),
                        transform.rotation,
                        transform
                    )
                    .GetComponent<Cannon>();
                cannons[left].Owner = Ship.HP;
                cannons[right].Owner = Ship.HP;
            }
        }

        currentLocalCannonAngles = new Vector2[2]
        {
            Vector2.zero,
            Vector2.zero,
        };
        // ResetCannonRotations();
    }

    //
    // ##     ## ########  ########     ###    ######## ########
    // ##     ## ##     ## ##     ##   ## ##      ##    ##
    // ##     ## ##     ## ##     ##  ##   ##     ##    ##
    // ##     ## ########  ##     ## ##     ##    ##    ######
    // ##     ## ##        ##     ## #########    ##    ##
    // ##     ## ##        ##     ## ##     ##    ##    ##
    //  #######  ##        ########  ##     ##    ##    ########
    //

    void Update()
    {
        UpdateReload();
    }

    void UpdateReload()
    {
        for (int s = 0; s < 2; s++)
        {
            if (reloadTimes[s] > 0)
                reloadTimes[s] = Mathf.Max(reloadTimes[s] - Time.deltaTime, 0);
        }
    }

    //
    //    ###    #### ##     ##
    //   ## ##    ##  ###   ###
    //  ##   ##   ##  #### ####
    // ##     ##  ##  ## ### ##
    // #########  ##  ##     ##
    // ##     ##  ##  ##     ##
    // ##     ## #### ##     ##
    //

    //TODO: Move this to PlayerCannons
    public void PlayerAim(int side, float deltaP)
    {
        SetCannonRotationRelativeToShip(
            side,
            GetCannonPitchLocal(side) + deltaP,
            cam.CurrentYaw
        );
    }

    /// <summary>
    /// Rotatates the cannons to the passed angles relative to the ship, limited by the corresponding limits
    ///
    /// Returns the differenced between requested and clamped pitch and yaw as a V2 (pitch, yaw)
    /// </summary>
    /// <param name="broadSide"></param>
    /// <param name="desiredPitchDeg"></param>
    /// <param name="desiredYawDeg"></param>
    public Vector2 SetCannonRotationRelativeToShip(
        int broadSide,
        float desiredPitchDeg,
        float desiredYawDeg
    )
    {
        float pitchDeg = Mathf.Clamp(
            desiredPitchDeg,
            -Stats.ElevationLimitDeg,
            Stats.ElevationLimitDeg
        );

        float shipYawDeg = Ship.transform.eulerAngles.y;
        float sideStraightYawDeg = shipYawDeg + (broadSide == 0 ? 180f : 0f);

        // Convert the ship-relative aim angle to the cannon's world yaw.
        float desiredWorldYawDeg = shipYawDeg + desiredYawDeg - 90f;

        float requestedTraversalDeg = Mathf.DeltaAngle(
            sideStraightYawDeg,
            desiredWorldYawDeg
        );
        float appliedTraversalDeg = Mathf.Clamp(
            requestedTraversalDeg,
            -Stats.TraversalLimitDeg,
            Stats.TraversalLimitDeg
        );

        float yawDeg = sideStraightYawDeg + appliedTraversalDeg;
        Quaternion rotation = Quaternion.Euler(
            0f,
            yawDeg,
            Ship.transform.eulerAngles.z + pitchDeg
        );

        currentLocalCannonAngles[broadSide] = new(pitchDeg, yawDeg);

        for (int deck = 0; deck < CannonDecks; deck++)
        {
            for (int column = 0; column < CannonColumns; column++)
            {
                cannons[Index(broadSide, deck, column)].transform.rotation =
                    rotation;
            }
        }

        return new(
            desiredPitchDeg - pitchDeg,
            requestedTraversalDeg - appliedTraversalDeg
        );
    }

    public Vector2 AimInWorldDirection(int side, Vector3 worldDirection)
    {
        Vector3 shipSpaceDirection = transform.InverseTransformDirection(
            worldDirection
        );

        float x = shipSpaceDirection.x;
        float z = shipSpaceDirection.z;
        float yaw = Mathf.Atan2(x, z) * Mathf.Rad2Deg;
        float hLength = new Vector2(x, z).magnitude;
        float pitch =
            Mathf.Atan2(shipSpaceDirection.y, hLength) * Mathf.Rad2Deg;
        return SetCannonRotationRelativeToShip(side, pitch, yaw);
    }

    public void ResetCannonRotations()
    {
        for (int d = 0; d < CannonDecks; d++)
        {
            for (int c = 0; c < CannonColumns; c++)
            {
                cannons[Index(0, d, c)].transform.localRotation =
                    defaultCannonRotations[0];
                cannons[Index(1, d, c)].transform.localRotation =
                    defaultCannonRotations[1];
            }
        }

        currentLocalCannonAngles[0] = Vector2.zero;
        currentLocalCannonAngles[1] = Vector2.zero;
    }

    public Vector3[] GetShotPrediction(int side, float heightLimit = -5)
    {
        // if (CannonDecks * CannonColumns == 0)
        //     return new Vector3[0];

        List<Vector3> points = new() { Vector3.zero };
        float TimeStepsSec = 0.05f;
        Vector3 velocity =
            Stats.CannonBallSpeed
            * transform.InverseTransformDirection(
                GetCannon(side, 0, 0).transform.right
            );

        for (int i = 0; i < 100; i++)
        {
            points.Add(points.Last() + velocity * TimeStepsSec);
            velocity += Physics.gravity * TimeStepsSec;
            if (points.Last().y < heightLimit)
                break;
        }
        return points.ToArray();
    }

    public float GetDistancePrediction(int side, float heightLimit = 0)
    {
        var shotarch = GetShotPrediction(side, heightLimit);

        return shotarch.Length == 0
            ? 0
            : Mathf.Abs(shotarch.Last().x - shotarch.First().x);
    }

    //
    // ######## #### ########  ########
    // ##        ##  ##     ## ##
    // ##        ##  ##     ## ##
    // ######    ##  ########  ######
    // ##        ##  ##   ##   ##
    // ##        ##  ##    ##  ##
    // ##       #### ##     ## ########
    //

    public void Fire(int side)
    {
        if (side != 0 && side != 1)
        {
            Debug.LogWarning(
                "Side parameter to fire has to be 0 (left) or 1 (right)"
            );
            return;
        }

        if (IsReloading(side))
            return;

        var broadSide = GetBroadSide(side);
        foreach (var c in broadSide)
        {
            c.Fire(
                cannonBallPrefab,
                Stats.CannonBallSpeed,
                Stats.SpreadDeg,
                Stats
            );
        }
        reloadTimes[side] = Stats.ReloadTimeSeconds;
    }
}
