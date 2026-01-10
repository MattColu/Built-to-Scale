using UnityEditor;
using UnityEditor.UI;

[CustomEditor(typeof(ExtraButton))]
public class ExtraButtonEditor: ButtonEditor {
    SerializedProperty fxSource;
    SerializedProperty pointerDownClip;
    SerializedProperty pointerDownTrigger;
    SerializedProperty pointerUpClip;
    SerializedProperty pointerUpTrigger;

    protected override void OnEnable() {
        base.OnEnable();
        fxSource = serializedObject.FindProperty("fxSource");
        pointerDownClip = serializedObject.FindProperty("pointerDownClip");
        pointerDownTrigger = serializedObject.FindProperty("pointerDownTrigger");
        pointerUpClip = serializedObject.FindProperty("pointerUpClip");
        pointerUpTrigger = serializedObject.FindProperty("pointerUpTrigger");
    }
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        
        serializedObject.Update();
        EditorGUILayout.PropertyField(fxSource);
        EditorGUILayout.PropertyField(pointerDownClip);
        EditorGUILayout.PropertyField(pointerDownTrigger);
        EditorGUILayout.PropertyField(pointerUpClip);
        EditorGUILayout.PropertyField(pointerUpTrigger);
        serializedObject.ApplyModifiedProperties();
    }
}