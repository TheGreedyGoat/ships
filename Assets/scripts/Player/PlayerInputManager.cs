using System;
using System.Collections.Generic;
using UnityCommunity.UnitySingleton;
using UnityEngine;
using UnityEngine.InputSystem;

class PlayerInputManager : MonoSingleton<PlayerInputManager>
{
    [SerializeField]
    private Ship ship;
    private ShipMovement _movement => Ship.GetComponent<ShipMovement>();
    private Sail _sail => Ship.GetComponentInChildren<Sail>();
    private ShipCannons _cannons => Ship.GetComponentInChildren<ShipCannons>();

    private CameraMovement _cam => CameraMovement.Instance;

    private bool isFirstPerson;

    // [SerializeField]
    // private bool lockControls = false;

    //
    //  ######   ######## ######## ######## ######## ########   ######
    // ##    ##  ##          ##       ##    ##       ##     ## ##    ##
    // ##        ##          ##       ##    ##       ##     ## ##
    // ##   #### ######      ##       ##    ######   ########   ######
    // ##    ##  ##          ##       ##    ##       ##   ##         ##
    // ##    ##  ##          ##       ##    ##       ##    ##  ##    ##
    //  ######   ########    ##       ##    ######## ##     ##  ######
    //

    public Ship Ship
    {
        get => ship;
        private set { ship = value; }
    }

    public ShipMovement Movement => _movement;
    public Sail Sail => _sail;

    public CameraMovement Cam => _cam;
    public ShipCannons Cannons => _cannons;

    public bool IsAiming => isFirstPerson;

    void Start()
    {
        SubscribeActions();
        // SetPlayerShip(ship);
    }

    public static void Clear()
    {
        if (InstanceOrNull != null)
        {
            if (Application.isPlaying)
                Destroy(Instance);
            else
                DestroyImmediate(Instance);
        }
    }

    public void SetPlayerShip(Ship ship)
    {
        this.ship = ship;
        Cam.transform.parent = ship.transform;
        Cam.transform.localPosition = ship.Data.LocalCameraPos;
    }

    //
    //  ######   #######  ##    ## ######## ########   #######  ##        ######
    // ##    ## ##     ## ###   ##    ##    ##     ## ##     ## ##       ##    ##
    // ##       ##     ## ####  ##    ##    ##     ## ##     ## ##       ##
    // ##       ##     ## ## ## ##    ##    ########  ##     ## ##        ######
    // ##       ##     ## ##  ####    ##    ##   ##   ##     ## ##             ##
    // ##    ## ##     ## ##   ###    ##    ##    ##  ##     ## ##       ##    ##
    //  ######   #######  ##    ##    ##    ##     ##  #######  ########  ######
    //

    enum InputMode
    {
        OnPerformed,
        WhilePressed,
        OnPerfomedAndReleased,
    }

    enum UpdateMethod
    {
        Default,
        Fixed,
    }

    sealed class InputBinding
    {
        public InputAction Action;
        public InputMode Mode;
        public UpdateMethod method;
        public Action<InputAction> Callback;
        public Action<InputAction.CallbackContext> PerformedHandler;
    }

    readonly List<InputBinding> bindings = new();

    void Bind(
        InputAction action,
        InputMode mode,
        UpdateMethod method,
        Action<InputAction> callback
    )
    {
        action.Enable();

        var binding = new InputBinding
        {
            Action = action,
            Mode = mode,
            method = method,
            Callback = callback,
        };

        if (mode == InputMode.OnPerformed)
        {
            binding.PerformedHandler = _ => callback(action);
            action.performed += binding.PerformedHandler;
        }
        if (mode == InputMode.OnPerfomedAndReleased)
        {
            binding.PerformedHandler = _ => callback(action);
            action.performed += binding.PerformedHandler;
            action.canceled += binding.PerformedHandler;
        }

        bindings.Add(binding);
    }

    //
    //  ######  ##     ## ########   ######   ######  ########  #### ########  ######## ####  #######  ##    ##  ######
    // ##    ## ##     ## ##     ## ##    ## ##    ## ##     ##  ##  ##     ##    ##     ##  ##     ## ###   ## ##    ##
    // ##       ##     ## ##     ## ##       ##       ##     ##  ##  ##     ##    ##     ##  ##     ## ####  ## ##
    //  ######  ##     ## ########   ######  ##       ########   ##  ########     ##     ##  ##     ## ## ## ##  ######
    //       ## ##     ## ##     ##       ## ##       ##   ##    ##  ##           ##     ##  ##     ## ##  ####       ##
    // ##    ## ##     ## ##     ## ##    ## ##    ## ##    ##   ##  ##           ##     ##  ##     ## ##   ### ##    ##
    //  ######   #######  ########   ######   ######  ##     ## #### ##           ##    ####  #######  ##    ##  ######
    //

    void SubscribeActions()
    {
        var actions = InputSystem.actions;
        var steer = actions.FindAction("Steer");
        Bind(steer, InputMode.WhilePressed, UpdateMethod.Fixed, OnSteer);

        var sails = actions.FindAction("Sails Up/Down");
        Bind(
            sails,
            InputMode.WhilePressed,
            UpdateMethod.Default,
            OnSailsUpDown
        );

        var dFireL = actions.FindAction("DirectFireLeft");
        Bind(
            dFireL,
            InputMode.OnPerformed,
            UpdateMethod.Default,
            OnDirectFireLeft
        );
        var dFireR = actions.FindAction("DirectFireRight");
        Bind(
            dFireR,
            InputMode.OnPerformed,
            UpdateMethod.Default,
            OnDirectFireRight
        );

        var mouseMoved = actions.FindAction("Rotate");
        Bind(
            mouseMoved,
            InputMode.OnPerformed,
            UpdateMethod.Default,
            OnMouseDelta
        );

        var zoom = actions.FindAction("Zoom");

        Bind(zoom, InputMode.OnPerformed, UpdateMethod.Default, OnScroll);

        var firstPerson = actions.FindAction("FirstPerson");
        Bind(
            firstPerson,
            InputMode.OnPerfomedAndReleased,
            UpdateMethod.Default,
            OnFirstPersonAim
        );

        var fpFire = actions.FindAction("FirstPersonFire");

        Bind(fpFire, InputMode.OnPerformed, UpdateMethod.Default, OnFPFire);

        var tpAim = actions.FindAction("Aim3rdPerson");
        Bind(
            tpAim,
            InputMode.OnPerfomedAndReleased,
            UpdateMethod.Default,
            OnThirdPersonAim
        );
    }

    void UnbindAll()
    {
        foreach (var binding in bindings)
        {
            if (binding.PerformedHandler != null)
            {
                binding.Action.performed -= binding.PerformedHandler;
                if (binding.Mode == InputMode.OnPerfomedAndReleased)
                {
                    binding.Action.canceled -= binding.PerformedHandler;
                }
            }

            binding.Action.Disable();
        }

        bindings.Clear();
    }

    void OnDisable()
    {
        UnbindAll();
    }

    //
    // ##     ## ########  ########     ###    ######## ########       ## ######## #### ##     ## ######## ########  ##     ## ########  ########     ###    ######## ########
    // ##     ## ##     ## ##     ##   ## ##      ##    ##            ##  ##        ##   ##   ##  ##       ##     ## ##     ## ##     ## ##     ##   ## ##      ##    ##
    // ##     ## ##     ## ##     ##  ##   ##     ##    ##           ##   ##        ##    ## ##   ##       ##     ## ##     ## ##     ## ##     ##  ##   ##     ##    ##
    // ##     ## ########  ##     ## ##     ##    ##    ######      ##    ######    ##     ###    ######   ##     ## ##     ## ########  ##     ## ##     ##    ##    ######
    // ##     ## ##        ##     ## #########    ##    ##         ##     ##        ##    ## ##   ##       ##     ## ##     ## ##        ##     ## #########    ##    ##
    // ##     ## ##        ##     ## ##     ##    ##    ##        ##      ##        ##   ##   ##  ##       ##     ## ##     ## ##        ##     ## ##     ##    ##    ##
    //  #######  ##        ########  ##     ##    ##    ######## ##       ##       #### ##     ## ######## ########   #######  ##        ########  ##     ##    ##    ########
    //

    void Update()
    {
        foreach (var binding in bindings)
        {
            if (
                binding.method == UpdateMethod.Default
                && binding.Mode == InputMode.WhilePressed
                && binding.Action.IsPressed()
            )
                binding.Callback(binding.Action);
        }
    }

    void FixedUpdate()
    {
        if (Ship == null)
            return;
        foreach (var binding in bindings)
        {
            if (
                binding.method == UpdateMethod.Fixed
                && binding.Mode == InputMode.WhilePressed
                && binding.Action.IsPressed()
            )
                binding.Callback(binding.Action);
        }
    }

    //
    //    ###    #### ##     ##       ###    ##    ## ########     ######## #### ########  ########
    //   ## ##    ##  ###   ###      ## ##   ###   ## ##     ##    ##        ##  ##     ## ##
    //  ##   ##   ##  #### ####     ##   ##  ####  ## ##     ##    ##        ##  ##     ## ##
    // ##     ##  ##  ## ### ##    ##     ## ## ## ## ##     ##    ######    ##  ########  ######
    // #########  ##  ##     ##    ######### ##  #### ##     ##    ##        ##  ##   ##   ##
    // ##     ##  ##  ##     ##    ##     ## ##   ### ##     ##    ##        ##  ##    ##  ##
    // ##     ## #### ##     ##    ##     ## ##    ## ########     ##       #### ##     ## ########
    //

    void OnDirectFireLeft(InputAction action)
    {
        print("FireLeft");
        GameplayEventBus.Raise(new InputFire(0));
        // Cannons.Fire(0);
    }

    void OnDirectFireRight(InputAction action)
    {
        print("FireRight");
        GameplayEventBus.Raise(new InputFire(1));
        // Cannons.Fire(1);
    }

    void OnFPFire(InputAction _)
    {
        if (isFirstPerson)
            GameplayEventBus.Raise(new InputFire(-1));
        // Cannons.Fire(Cam.FacedBroadSide);
    }

    void OnFirstPersonAim(InputAction action)
    {
        isFirstPerson = action.IsPressed();
        GameplayEventBus.Raise(new InputFirstPerson(isFirstPerson));
        // if (!isFirstPerson)
        // {
        //     Cannons.ResetCannonRotations();
        // }
    }

    void OnThirdPersonAim(InputAction action)
    {
        if (isFirstPerson)
            return;
        new Input3PAim(action.IsPressed()).Raise();
        // PlayerCannons.SetAimVisibility(0, action.IsPressed());
        // PlayerCannons.SetAimVisibility(1, action.IsPressed());
    }

    //
    // ##     ##  #######  ##     ## ########
    // ###   ### ##     ## ##     ## ##
    // #### #### ##     ## ##     ## ##
    // ## ### ## ##     ## ##     ## ######
    // ##     ## ##     ##  ##   ##  ##
    // ##     ## ##     ##   ## ##   ##
    // ##     ##  #######     ###    ########
    //

    void OnSteer(InputAction action)
    {
        new InputSteer(action.ReadValue<float>()).Raise();
        // Movement.Steer(action.ReadValue<float>());
    }

    void OnSailsUpDown(InputAction action)
    {
        new InputSailsUpdown(action.ReadValue<float>()).Raise();
    }

    //
    // ##     ##  #######  ##     ##  ######  ########
    // ###   ### ##     ## ##     ## ##    ## ##
    // #### #### ##     ## ##     ## ##       ##
    // ## ### ## ##     ## ##     ##  ######  ######
    // ##     ## ##     ## ##     ##       ## ##
    // ##     ## ##     ## ##     ## ##    ## ##
    // ##     ##  #######   #######   ######  ########
    //

    void OnMouseDelta(InputAction action)
    {
        var value = action.ReadValue<Vector2>();
        new InputMouseDelta(
            value,
            GlobalValues.Instance.InvertCameraPitch
        ).Raise();
        ;
        // Vector2 value;
        // value = valueRaw * GlobalValues.Instance.CameraSensitivity;
        // value.y *= invertMod;
        // Cam.RecieveRotationInput(value);
        // if (isFirstPerson)
        //     Cannons.PlayerAim(
        //         Cam.FacedBroadSide,
        //         valueRaw.y
        //             * GlobalValues.Instance.AimingSensitivity
        //             * -invertMod
        //     );
    }

    void OnScroll(InputAction action)
    {
        new InputScroll(action.ReadValue<float>()).Raise();
        // Cam.RecieveZoomInput(action.ReadValue<float>());
    }
}
