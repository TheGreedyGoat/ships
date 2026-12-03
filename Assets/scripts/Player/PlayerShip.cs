using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class PlayerShip
    : MonoBehaviour,
        IGamePlayEventListener<InputSteer>,
        IGamePlayEventListener<InputFire>,
        IGamePlayEventListener<InputMouseDelta>,
        IGamePlayEventListener<InputSailsUpdown>,
        IGamePlayEventListener<InputFirstPerson>,
        IGamePlayEventListener<RequestPlayerShip>,
        IGamePlayEventListener<Input3PAim>
{
    private ShipMovement movement;
    private ShipCannons cannons;
    private Sail[] sails;
    GameObject[] aimParents;
    private Ship ship;

    public Ship Ship => ship;

    MaterialPropertyBlock matProperties;

    void Start()
    {
        gameObject.name = "Player Ship";
        matProperties = new();
        GetComponents();
        RegisterEventListeners();
        SetupAimDisplays();
    }

    void Update()
    {
        ShowAim();
    }

    void OnDestroy()
    {
        GameplayEventBus.UnregisterAllOf(this);
    }

    void GetComponents()
    {
        movement = GetComponent<ShipMovement>();
        cannons = GetComponentInChildren<ShipCannons>();
        sails = GetComponentsInChildren<Sail>();
        ship = GetComponent<Ship>();
    }

    void RegisterEventListeners()
    {
        GameplayEventBus.Register<InputSteer>(this);
        GameplayEventBus.Register<InputFire>(this);
        GameplayEventBus.Register<InputMouseDelta>(this);
        GameplayEventBus.Register<InputSailsUpdown>(this);
        GameplayEventBus.Register<InputFirstPerson>(this, evt => !evt.active);
        GameplayEventBus.Register<Input3PAim>(this);
        GameplayEventBus.Register<RequestPlayerShip>(this);
    }

    public void SetupAimDisplays()
    {
        if (aimParents != null)
        {
            foreach (var p in aimParents)
            {
                ObjectDestroyer.Destroy(p);
            }
        }
        aimParents = new GameObject[2]
        {
            new GameObject() { name = "AimMeshParent" },
            new GameObject() { name = "AimMeshParent" },
        };
        Vector3 shipDim = ship.Data.MeshDimensions;
        Vector3 slotDim = ship.Data.CannonSlotDimensions;
        var cannonDecks = ship.Data.CannonDecks;
        float xPos = shipDim.x;
        for (int i = 0; i < aimParents.Length; i++)
        {
            // set the parent itself
            var aimP = aimParents[i].transform;
            aimP.parent = cannons.transform;
            aimP.localPosition = new(xPos * (i - 0.5f), 0, 0);

            SetupFilter(aimP, slotDim.y * 0.5f);

            if (cannonDecks > 1)
            {
                SetupFilter(aimP, slotDim.y * (cannonDecks - 0.5f));
                if (cannonDecks > 2)
                {
                    SetupFilter(aimP, slotDim.y * cannonDecks * 0.5f);
                }
            }
            aimP.gameObject.SetActive(false);
        }
    }

    private void SetupFilter(Transform parent, float yOffset)
    {
        var filter = new GameObject();
        filter.transform.parent = parent;

        filter.AddComponent<MeshFilter>();
        filter.AddComponent<MeshRenderer>().material = GlobalValues
            .Instance
            .AimMeshMaterial;

        filter.transform.localPosition = new(0, yOffset, 0);
    }

    public void SetAimVisibility(int side, bool visible)
    {
        aimParents[side].SetActive(visible);
    }

    void ShowAim()
    {
        for (int side = 0; side < 2; side++)
        {
            var aimParent = aimParents[side];
            if (!aimParent.activeSelf)
                continue;

            var mesh = BuildAimingMesh(side);
            foreach (
                var filter in aimParent.GetComponentsInChildren<MeshFilter>()
            )
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                renderer.GetPropertyBlock(matProperties);
                matProperties.SetFloat(
                    "_Progress",
                    Mathf.InverseLerp(
                        cannons.Stats.ReloadTimeSeconds,
                        0,
                        cannons.ReloadTimes[side]
                    )
                );
                renderer.SetPropertyBlock(matProperties);
                filter.mesh = mesh;
            }
        }
    }

    Mesh BuildAimingMesh(int side)
    {
        return new Mesh2D()
        {
            vertices = cannons.GetShotPrediction(side),
        }.Build(
            1,
            Vector3.forward
                * ship.Data.CannonColumns
                * ship.Data.CannonSlotDimensions.z
        );
    }

    //
    //  ######      ###    ##     ## ######## ########  ##          ###    ##    ## ######## ##     ## ######## ##    ## ########  ######
    // ##    ##    ## ##   ###   ### ##       ##     ## ##         ## ##    ##  ##  ##       ##     ## ##       ###   ##    ##    ##    ##
    // ##         ##   ##  #### #### ##       ##     ## ##        ##   ##    ####   ##       ##     ## ##       ####  ##    ##    ##
    // ##   #### ##     ## ## ### ## ######   ########  ##       ##     ##    ##    ######   ##     ## ######   ## ## ##    ##     ######
    // ##    ##  ######### ##     ## ##       ##        ##       #########    ##    ##        ##   ##  ##       ##  ####    ##          ##
    // ##    ##  ##     ## ##     ## ##       ##        ##       ##     ##    ##    ##         ## ##   ##       ##   ###    ##    ##    ##
    //  ######   ##     ## ##     ## ######## ##        ######## ##     ##    ##    ########    ###    ######## ##    ##    ##     ######
    //

    //Steer
    public void OnGameplayEvent(InputSteer gameplayEvent)
    {
        print(gameplayEvent.value);
        movement.Steer(gameplayEvent.value);
    }

    // Fireeee
    public void OnGameplayEvent(InputFire gameplayEvent)
    {
        new RequestPlayerCamera(
            (cam) =>
            {
                bool firstPerson = cam.IsFirstPerson;
                switch (gameplayEvent.side)
                {
                    case 0:
                    case 1:
                        if (!firstPerson)
                            cannons.Fire(gameplayEvent.side);
                        break;
                    default:
                        if (firstPerson)
                            cannons.Fire(cam.FacedBroadSide);
                        break;
                }
            }
        ).Raise();
    }

    /// <summary>
    /// MouseDelta, handles cannon angles while in first Person
    /// </summary>
    /// <param name="gameplayEvent"></param>
    /// <exception cref="System.NotImplementedException"></exception>
    public void OnGameplayEvent(InputMouseDelta gameplayEvent)
    {
        new RequestPlayerCamera(
            (cam) =>
            {
                if (!cam.IsFirstPerson)
                    return;
                float sensitivity = GameSettings.Instance.AimingSensitivity;
                cannons.PlayerAim(
                    cam.FacedBroadSide,
                    gameplayEvent.GetFinalValue(sensitivity, true).y,
                    cam.CurrentYaw
                );
            }
        ).Raise();
    }

    // Sails
    public void OnGameplayEvent(InputSailsUpdown gameplayEvent)
    {
        foreach (var sail in sails)
        {
            sail.SailsUpDown(gameplayEvent.value);
        }
    }

    public void OnGameplayEvent(InputFirstPerson gameplayEvent)
    {
        cannons.ResetCannonRotations();
    }

    public void OnGameplayEvent(RequestPlayerShip gameplayEvent) =>
        gameplayEvent.Respond(this);

    public void OnGameplayEvent(Input3PAim gameplayEvent)
    {
        SetAimVisibility(0, gameplayEvent.active);
        SetAimVisibility(1, gameplayEvent.active);
    }
}
