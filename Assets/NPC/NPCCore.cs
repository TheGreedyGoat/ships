using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The main script for every NPC
/// </summary>
public class NPCCore : MonoBehaviour
{
    Ship ship => GetComponent<Ship>();

    // NPCGoal Behaviour;

    /// <summary>
    /// The health bar shown above the NPC
    /// </summary>
    public NPCHealthBar HealthBar;

    [SerializeField]
    private PanelRenderer ui;

    private VisualElement healthBar;

    [SerializeField]
    NPCGUI hbv;

    NPCCannons CannonController;
    ShipMovement movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Setup()
    {
        movement = GetComponent<ShipMovement>();
        if (CannonController == null)
        {
            GetComponentInChildren<ShipCannons>()
                .gameObject.AddComponent<NPCCannons>();
        }
        hbv?.Setup(ui, ship.HP);
        HealthBar = Instantiate(
            GlobalValues.Instance.healthbarAsset,
            transform.position + (ship.Data.DeckHeight + 10) * Vector3.up,
            Quaternion.identity,
            transform
        );
        HealthBar.HP = ship.HP;
        var policy = GetComponent<NPCPolicy>();
        policy.InitializeStates();
    }

    void Update()
    {
        hbv.UpdateUI();
    }
}
