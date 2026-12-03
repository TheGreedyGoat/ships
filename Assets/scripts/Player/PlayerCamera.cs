using System;
using UnityCommunity.UnitySingleton;
using UnityEngine;

public class PlayerCamera
    : MonoBehaviour,
        IGamePlayEventListener<RequestPlayerCamera>,
        IGamePlayEventListener<InputFirstPerson>,
        IGamePlayEventListener<InputScroll>,
        IGamePlayEventListener<InputMouseDelta>
{
    public bool StayEven = false;
    Transform yaw
    {
        get => transform;
    }
    Transform pitch;
    Transform zoom;

    public ShipCannons cannons;

    [SerializeField]
    float minZoom = 6;

    [SerializeField]
    float maxZoom = 25;

    [SerializeField]
    float zoomSpeed = 2;

    [SerializeField, Min(0)]
    float firstPersonZoom = 0;

    [SerializeField]
    float yawRotationSpeed = 20;

    [SerializeField]
    [Range(-90, 0)]
    float minPitchAngleDeg3rd = 0;

    [SerializeField]
    [Range(0, 90)]
    float maxPitchAngleDeg3rd = 85;

    [SerializeField]
    [Range(0, 45)]
    float minPitchAngleDegFP = -15;

    [SerializeField]
    [Range(45, 90)]
    float maxPitchAngleDegFP = 5;

    [SerializeField]
    float pitchRotationSpeed = 1;

    public bool IsFirstPerson = false;
    bool wasAimingLastFrame = false;

    [SerializeField]
    private bool isInTransition = false;

    public float CurrentYaw => yaw.localEulerAngles.y;

    public float CurrentPitch => Mathf.DeltaAngle(0f, pitch.localEulerAngles.x);
    public float CurrentZoom => zoom.localPosition.z;

    private float zoomCache;

    private float transitionPitchTarget = 0;
    private float transitionZoomTarget = 0;

    [SerializeField, Range(0.1f, 360)]
    private float transitionPitchSpeed = 1;

    [SerializeField, Range(10, 1000)]
    private float transitionZoomSpeed = 1;

    private const float Inv180 = 1 / 180f;
    public int FacedBroadSide => 1 - Mathf.FloorToInt(CurrentYaw * Inv180);

    [SerializeField]
    private bool lockControls = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        pitch = transform.GetChild(0).transform;
        zoom = pitch.GetComponentInChildren<Camera>().transform;
    }

    void Start()
    {
        GameplayEventBus.Register<RequestPlayerCamera>(this);
        GameplayEventBus.Register<InputFirstPerson>(this);
        GameplayEventBus.Register<InputMouseDelta>(this);
        GameplayEventBus.Register<InputScroll>(this);
        new RequestPlayerShip(ParentToPlayer).Raise();
    }

    private void ParentToPlayer(PlayerShip player)
    {
        transform.parent = player.transform;
        transform.localPosition = player.Ship.Data.LocalCameraPos;
    }

    void OnDestroy()
    {
        GameplayEventBus.UnregisterAllOf(this);
    }

    void Update()
    {
        if (lockControls)
            return;

        if (isInTransition)
            Transition();
        if (IsFirstPerson)
            OnFirstPerson();
        else
            OnThirdPerson();

        wasAimingLastFrame = IsFirstPerson;
    }

    void Transition()
    {
        float zoomDeltaMax = transitionZoomSpeed * Time.deltaTime;
        float remainingZoomDelta = transitionZoomTarget - CurrentZoom;
        Vector3 targetPosition = new(
            0,
            0,
            CurrentZoom
                + Mathf.Clamp(remainingZoomDelta, -zoomDeltaMax, zoomDeltaMax)
        );
        zoom.localPosition = targetPosition;

        float pitchDeltaMax = transitionPitchSpeed * Time.deltaTime;
        float remainingPitchDelta = transitionPitchTarget - CurrentPitch;

        Vector3 targetEulers = new(
            CurrentPitch
                + Mathf.Clamp(
                    remainingPitchDelta,
                    -pitchDeltaMax,
                    pitchDeltaMax
                ),
            0,
            0
        );

        pitch.localEulerAngles = targetEulers;

        if (
            Mathf.Abs(CurrentZoom - transitionZoomTarget) < 0.01f
            && Mathf.Abs(CurrentPitch - transitionPitchTarget) < 0.01f
        )
        {
            isInTransition = false;
        }
    }

    void OnFirstPerson()
    {
        if (!wasAimingLastFrame)
        {
            zoomCache = CurrentZoom;

            transitionZoomTarget = -firstPersonZoom;
            transitionPitchTarget = 0;

            isInTransition = true;
        }
        new RequestPlayerShip(s =>
        {
            s.SetAimVisibility(FacedBroadSide, true);
            s.SetAimVisibility(1 - FacedBroadSide, false);
        }).Raise();
    }

    void OnThirdPerson()
    {
        if (wasAimingLastFrame)
        {
            new RequestPlayerShip(s =>
            {
                s.SetAimVisibility(0, false);
                s.SetAimVisibility(1, false);
            }).Raise();
            transitionZoomTarget = zoomCache;
            transitionPitchTarget = CurrentPitch;

            isInTransition = true;
        }
    }

    public void RecieveRotationInput(Vector2 value)
    {
        if (isInTransition || lockControls)
            return;
        Yaw(value.x);
        Pitch(value.y);
    }

    public void RecieveZoomInput(float value)
    {
        print("Cam recieves Zoom Input");
        if (IsFirstPerson || isInTransition || lockControls)
            return;
        print("passed the bool tests");
        Zoom(value);
    }

    void Yaw(float value)
    {
        yaw.Rotate(new(0, value * yawRotationSpeed * Time.deltaTime, 0));
    }

    void Pitch(float delta)
    {
        if (cannons == null)
        {
            cannons = transform.parent.GetComponentInChildren<ShipCannons>();
        }
        float minPitchAngle = IsFirstPerson
            ? minPitchAngleDegFP
            : minPitchAngleDeg3rd;
        float maxPitchAngle = IsFirstPerson
            ? maxPitchAngleDegFP
            : maxPitchAngleDeg3rd;
        float desiredPitch = IsFirstPerson
            ? -cannons.GetCannonPitchLocal(FacedBroadSide)
            : CurrentPitch + delta * pitchRotationSpeed * Time.deltaTime;

        float newPitch = Mathf.Clamp(
            desiredPitch,
            minPitchAngle,
            maxPitchAngle
        );
        pitch.transform.localEulerAngles = new(newPitch, 0, 0);
    }

    void Zoom(float value)
    {
        float newZoom = Mathf.Clamp(
            CurrentZoom + value * zoomSpeed * Time.deltaTime,
            -maxZoom,
            -minZoom
        );
        zoom.localPosition = new(0, 0, newZoom);
    }

    public void OnGameplayEvent(RequestPlayerCamera gameplayEvent) =>
        gameplayEvent.Respond(this);

    public void OnGameplayEvent(InputFirstPerson gameplayEvent)
    {
        IsFirstPerson = gameplayEvent.active;
    }

    public void OnGameplayEvent(InputScroll gameplayEvent)
    {
        print("Cam recieves scroll event");
        RecieveZoomInput(gameplayEvent.value);
    }

    public void OnGameplayEvent(InputMouseDelta gameplayEvent)
    {
        RecieveRotationInput(
            gameplayEvent.GetFinalValue(
                GameSettings.Instance.CameraSensitivity,
                false
            )
        );
    }
}
