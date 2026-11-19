using NUnit.Framework.Constraints;
using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(Buoyancy))]
public class BuyoncyEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var buy = target as Buoyancy;
        if (GUILayout.Button("Sink!"))
        {
            buy.StartSinking();
        }
    }
}
