using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A Fleet acts as the "Team" a ship belongs to.
/// Ships within one fleet will not attack each other and have different stances between each other
/// </summary>
[Serializable]
public class Fleet
{
    [SerializeField]
    private String name;
    public String Name => name;

    [SerializeField]
    public List<Ship> ships;

    public Fleet(String name)
    {
        this.name = name;
        ships = new();
    }

    /// <summary>
    /// Make a ship join the Fleet. Does nothing, if the ship already has a fleet.
    /// To switch the fleet it has to leave the old one first
    /// </summary>
    /// <param name="ship"></param>
    public void Add(Ship ship)
    {
        if (ship.fleet != null)
        {
            if (ship.fleet != this)
            {
                Debug.LogWarning(
                    $"Ship {ship.name} already belongs to fleet {ship.fleet.name} and can therefore not join a new fleet {name}"
                );
            }
            return;
        }
        ships.Add(ship);
    }

    public void Remove(Ship ship)
    {
        if (ship.fleet != this)
        {
            Debug.Log(
                $"Ship {ship} is not a part of fleet {name} and therefore cannot leave it. Obviously."
            );
            return;
        }
        ship.fleet = null;
        ships.Remove(ship);
    }
}
