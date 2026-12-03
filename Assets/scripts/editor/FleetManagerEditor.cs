using Fleets;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FleetManager))]
public class FleetManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var manager = target as FleetManager;
        GUILayout.BeginVertical();
        foreach (var key in manager.knownMembers)
        {
            manager.TryGetFleetOf(key, out Fleet f);
            var fleetName =
                f != null && !string.IsNullOrEmpty(f.name) ? f.name : "None";
            GUILayout.Box($"{key.Name}: {fleetName}");
        }
        GUILayout.EndVertical();
    }
}
