using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(Ship))]
public class ShipEditor : Editor
{
    String FleetName = "None";

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var ship = target as Ship;
        GUILayout.Box($"Current Fleet: {FleetName}");
        Debug.Log("Requesting fleet");
        new RequestFleetInfo(
            fleet =>
            {
                Debug.Log("Got one");
                FleetName = fleet.name;
            },
            ship.HP
        );
    }
}
