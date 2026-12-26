using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>
/// Before every build: refreshes the stored scene paths in each
/// <see cref="LevelSequence"/> (in case a scene was renamed or moved), makes
/// sure its scenes are in Build Settings, and fails the build if the
/// sequence is unusable.
/// </summary>
public class LevelSequenceBuildCheck : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        string[] guids = AssetDatabase.FindAssets($"t:{nameof(LevelSequence)}");
        if (guids.Length == 0)
            throw new BuildFailedException("No LevelSequence asset found. Create one at Assets/Resources/Data/LevelSequence.asset.");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var sequence = AssetDatabase.LoadAssetAtPath<LevelSequence>(path);
            Check(sequence, path);
        }
        AssetDatabase.SaveAssets();
    }

    private static void Check(LevelSequence sequence, string assetPath)
    {
        var problems = new List<string>();
        if (!sequence.MainMenu.IsSet)
            problems.Add("no main menu scene");
        if (sequence.Levels.Count == 0)
            problems.Add("no levels");
        for (int i = 0; i < sequence.Levels.Count; i++)
        {
            if (!sequence.Levels[i].Scene.IsSet)
                problems.Add($"level {i} has no scene");
        }
        if (problems.Count > 0)
            throw new BuildFailedException($"{assetPath}: {string.Join(", ", problems)}.");

        bool changed = false;
        foreach (SceneRef scene in sequence.AllScenes())
            changed |= scene.RefreshStoredPath();
        if (changed)
            EditorUtility.SetDirty(sequence);

        sequence.AddScenesToBuildSettings();
    }
}
