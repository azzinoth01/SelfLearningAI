using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CreateAiPlayer))]
public class CreateAiPlayerEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        CreateAiPlayer createAiPlayer = (CreateAiPlayer)target;

        EditorGUILayout.Space();

        if (GUILayout.Button("Start AI spawning")) {
            createAiPlayer.StartAI();
        }

        if (GUILayout.Button("Stop AI spawning")) {
            createAiPlayer.StopAI();
        }
    }
}
