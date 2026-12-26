using System;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// A scene picked in the inspector. Stores the scene asset (editor only)
/// and its path (used in builds, where scene assets don't exist).
///
/// The path is refreshed whenever the owning <see cref="LevelSequence"/>
/// is edited and again before every build, so renaming or moving a scene
/// file is safe.
/// </summary>
[Serializable]
public class SceneRef
{
    // Typed as Object, not SceneAsset, because SceneAsset is editor-only
    // and the field must exist in builds too. SceneRefDrawer limits the
    // inspector field to scene assets.
    [SerializeField] private Object sceneAsset;
    [SerializeField] private string scenePath;

    public string Path
    {
        get
        {
#if UNITY_EDITOR
            if (sceneAsset != null)
                return UnityEditor.AssetDatabase.GetAssetPath(sceneAsset);
#endif
            return scenePath;
        }
    }

    public bool IsSet => !string.IsNullOrEmpty(Path);

#if UNITY_EDITOR
    /// <summary>Copies the asset's current path into the stored path.
    /// Returns true if it changed.</summary>
    public bool RefreshStoredPath()
    {
        string path = sceneAsset != null ? UnityEditor.AssetDatabase.GetAssetPath(sceneAsset) : string.Empty;
        if (path == scenePath) return false;
        scenePath = path;
        return true;
    }
#endif
}
