using System;
using System.Collections.Generic;
using System.Linq;
using Fleets;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// The main script for every NPC
/// </summary>
public class NPCCore : MonoBehaviour
{
    Ship ship => GetComponent<Ship>();

    [SerializeField]
    private PanelRenderer panelRenderer;

    [SerializeField]
    NPCGUI GUI;

    NPCCannonController CannonController;
    ShipMovement movement;

    List<IHittableObject> surrounding = new();
    AggroMap aggros;

    public void Setup()
    {
        movement = GetComponent<ShipMovement>();
        if (CannonController == null)
        {
            GetComponentInChildren<ShipCannons>()
                .gameObject.AddComponent<NPCCannonController>();
        }

        new RequestPlayerGUI(gui =>
        {
            GUI.Setup(gui.PanelRenderer, GetComponent<HitPoints>());
        }).Raise();

        var policy = GetComponent<NPCPolicy>();
        if (policy != null)
            policy.InitializeStates();

        aggros = new(ship.HP);
    }

    void Update()
    {
        GUI?.UpdateUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent<MonoHittable>(out var hittable))
            return;
        surrounding.Add(hittable);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.TryGetComponent<MonoHittable>(out var hittable))
            return;
        surrounding.Remove(hittable);
    }

    void CheckSurroundingShips()
    {
        foreach (var hittable in surrounding)
        {
            new RequestFleetStance(
                ship.HP,
                hittable,
                info =>
                {
                    if (info.Stance != Stance.Friendly)
                    {
                        aggros.AddAggro(hittable);
                    }
                }
            );
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.aquamarine;
        foreach (var hittable in surrounding)
        {
            Gizmos.DrawWireCube(hittable.GetPosition(), Vector3.one * 0.3f);
        }
    }
}
