using Fleets;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(NPCSpawnManager))]
public class NPCSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var spawner = target as NPCSpawnManager;
        if (GUILayout.Button("Spawn Random Fleet NPC"))
        {
            spawner.SpawnAroundPlayer(null);
        }
        if (GUILayout.Button("Spawn Player Fleet NPC"))
        {
            new SingleInstanceRequest<FleetManager>(fm =>
            {
                spawner.SpawnAroundPlayer(fm.PlayerfLeet);
            }).Raise();
        }
        // if (GUILayout.Button("Spawn Hostile Fleet NPC"))
        // {
        //     // spawner.SpawnAroundPlayer();
        // }
    }
}
