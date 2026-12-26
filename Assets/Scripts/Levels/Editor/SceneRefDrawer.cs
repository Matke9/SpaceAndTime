using UnityEditor;
using UnityEngine;

/// <summary>
/// Draws a <see cref="SceneRef"/> as a single field that only accepts
/// scene assets.
/// </summary>
[CustomPropertyDrawer(typeof(SceneRef))]
public class SceneRefDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty asset = property.FindPropertyRelative("sceneAsset");

        EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginChangeCheck();
        Object picked = EditorGUI.ObjectField(position, label, asset.objectReferenceValue, typeof(SceneAsset), false);
        if (EditorGUI.EndChangeCheck())
            asset.objectReferenceValue = picked;
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }
}
