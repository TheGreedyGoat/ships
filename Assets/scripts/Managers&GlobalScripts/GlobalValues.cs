using UnityCommunity.UnitySingleton;
using UnityEngine;
using UnityEngine.UIElements;

public class GlobalValues : MonoSingleton<GlobalValues>
{
    [SerializeField]
    public float SailStateChangeRate = 0.1f;

    [SerializeField]
    public Rigidbody CannonBallPrefab;

    [SerializeField]
    public CannonStats DefaultCannonStats;

    public Ship BlankShipPrefab;

    [Header("Materials")]
    [Tooltip("the material used for the aiming indicators")]
    [SerializeField]
    private Material aimMeshMaterial;
    public Material AimMeshMaterial => aimMeshMaterial;

    [SerializeField]
    private Material shipHullOpaque;

    [SerializeField]
    private Material shipHullTransp;
    public Material ShipHullOpaque => shipHullOpaque;
    public Material ShipHullTransp => shipHullTransp;

    [Header("Assets")]
    [Header("Player Assets")]
    public PlayerCamera playerCam;
    public PlayerGUI GUI;

    [Header("GUI Assets")]
    public VisualTreeAsset HealthBarUxml;
}
