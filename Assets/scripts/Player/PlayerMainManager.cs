using System;
using Fleets;
using UnityCommunity.UnitySingleton;
using UnityEngine;

public class PlayerMainManager : MonoSingleton<PlayerMainManager>
{
    [Header("Assets")]
    [SerializeField]
    private PlayerCamera playerCamAsset;

    [SerializeField]
    private PlayerGUI playerUIAsset;

    [SerializeField]
    Ship shipSeedAsset;

    [SerializeField]
    ShipData data;

    [SerializeField]
    ShipStatBlock stats;

    [SerializeField]
    CannonStats cannonStats;

    void Awake()
    {
        var name = "Player";
        Ship ship = Instantiate(shipSeedAsset);
        var ps = ship.gameObject.AddComponent<PlayerShip>();
        ship.Stats = stats;
        ship.Data = data;
        ship.CannonStats = cannonStats;

        ship.Bake();
        var transp = ship.gameObject.AddComponent<ShipTransparencyController>();
        Instantiate(playerUIAsset, transform);
        var cam = Instantiate(playerCamAsset);

        var input = gameObject.AddComponent<PlayerInputManager>();

        ship.name = name;
        ship.HP.Name = name;
        // At the very end
        new EventPlayerSpawned(ps).Raise();
    }
}
