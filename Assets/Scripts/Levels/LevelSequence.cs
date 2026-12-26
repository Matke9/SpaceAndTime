using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The order the game is played in: the main menu, the levels, and what
/// comes after the last level. Loaded from
/// <c>Assets/Resources/Data/LevelSequence.asset</c>.
///
/// To add a level: create the scene and add it to <see cref="levels"/>.
/// Editing this asset also adds its scenes to Build Settings.
/// </summary>
[CreateAssetMenu(fileName = "LevelSequence", menuName = "Space and Time/Level Sequence")]
public class LevelSequence : ScriptableObject
{
    private const string ResourcePath = "Data/LevelSequence";

    private static LevelSequence _current;

    public static LevelSequence Current
    {
        get
        {
            if (_current == null)
            {
                _current = Resources.Load<LevelSequence>(ResourcePath);
                if (_current == null)
                    Debug.LogError($"No LevelSequence found at Resources/{ResourcePath}.");
            }
            return _current;
        }
    }

    [SerializeField] private SceneRef mainMenu = new SceneRef();

    [Tooltip("Playable levels, in play order.")]
    [SerializeField] private List<LevelEntry> levels = new List<LevelEntry>();

    [Tooltip("Loaded after the last level is cleared, e.g. credits. " +
             "Leave empty to return to the main menu.")]
    [SerializeField] private SceneRef endScene = new SceneRef();

    public SceneRef MainMenu => mainMenu;
    public IReadOnlyList<LevelEntry> Levels => levels;
    public SceneRef EndScene => endScene;

    /// <summary>Index of the level whose scene is at <paramref name="scenePath"/>,
    /// or -1 if that scene isn't a level in this sequence.</summary>
    public int IndexOf(string scenePath)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i].Scene.Path == scenePath)
                return i;
        }
        return -1;
    }

#if UNITY_EDITOR
    /// <summary>Every scene this sequence can load.</summary>
    public IEnumerable<SceneRef> AllScenes()
    {
        yield return mainMenu;
        foreach (LevelEntry level in levels)
            yield return level.Scene;
        yield return endScene;
    }

    private void OnValidate()
    {
        bool changed = false;
        foreach (SceneRef scene in AllScenes())
            changed |= scene.RefreshStoredPath();
        if (changed)
            UnityEditor.EditorUtility.SetDirty(this);

        // AssetDatabase and Build Settings can't be changed during
        // OnValidate itself, so wait until the editor is idle.
        UnityEditor.EditorApplication.delayCall += AddScenesToBuildSettings;
    }

    /// <summary>Appends any of this sequence's scenes that are missing
    /// from Build Settings. Never reorders or removes existing entries.</summary>
    public void AddScenesToBuildSettings()
    {
        if (this == null) return;

        var buildScenes = new List<UnityEditor.EditorBuildSettingsScene>(UnityEditor.EditorBuildSettings.scenes);
        bool added = false;
        foreach (SceneRef scene in AllScenes())
        {
            if (!scene.IsSet) continue;
            int existing = buildScenes.FindIndex(s => s.path == scene.Path);
            if (existing >= 0)
            {
                if (!buildScenes[existing].enabled)
                {
                    buildScenes[existing].enabled = true;
                    added = true;
                }
                continue;
            }
            buildScenes.Add(new UnityEditor.EditorBuildSettingsScene(scene.Path, true));
            added = true;
            Debug.Log($"LevelSequence: added {scene.Path} to Build Settings.", this);
        }

        if (added)
            UnityEditor.EditorBuildSettings.scenes = buildScenes.ToArray();
    }
#endif
}
