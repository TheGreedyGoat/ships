using System;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class NPCCore : MonoBehaviour
{
    Ship ship => GetComponent<Ship>();

    NPCBehaviour Behaviour;

    public NPCHealthBar HealthBar;

    NPCCannons CannonController;
    ShipMovement movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Setup()
    {
        Behaviour = GetComponent<NPCBehaviour>();
        movement = GetComponent<ShipMovement>();
        if (CannonController == null)
        {
            GetComponentInChildren<ShipCannons>()
                .gameObject.AddComponent<NPCCannons>();
        }

        HealthBar = Instantiate(
            GlobalValues.Instance.healthbarAsset,
            transform.position + (ship.Data.DeckHeight + 10) * Vector3.up,
            Quaternion.identity,
            transform
        );
        HealthBar.HP = ship.HP;
        Behaviour.Setup();
    }

    public void UnassignNPC()
    {
        if (Behaviour != null)
        {
            ObjectDestroyer.Destroy(Behaviour);
        }
        ObjectDestroyer.Destroy(this);
    }

    public T SetBehaviour<T>(Action<T> config = null)
        where T : NPCBehaviour
    {
        var next = GetComponent<T>() ?? gameObject.AddComponent<T>();
        if (Behaviour != null && Behaviour != next)
        {
            Behaviour.enabled = false;
            Destroy(Behaviour);
        }

        config?.Invoke(next);
        next.Setup();
        return next;
    }
}
