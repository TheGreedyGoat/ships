using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The main script for every NPC
/// </summary>
public class NPCCore : MonoBehaviour
{
    Ship ship => GetComponent<Ship>();

    [SerializeField]
    private PanelRenderer ui;

    [SerializeField]
    NPCGUI GUI;

    NPCCannons CannonController;
    ShipMovement movement;

    public void Setup()
    {
        movement = GetComponent<ShipMovement>();
        if (CannonController == null)
        {
            GetComponentInChildren<ShipCannons>()
                .gameObject.AddComponent<NPCCannons>();
        }
        GUI?.Setup(ui, ship.HP);
        var policy = GetComponent<NPCPolicy>();
        policy.InitializeStates();
    }

    void Update()
    {
        // if (!ship.HP.IsDestroyed)
        GUI.UpdateUI();
    }
}
