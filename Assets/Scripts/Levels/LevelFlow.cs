using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The one place that loads scenes. Order comes from
/// <see cref="LevelSequence"/>, never from Build Settings indices.
///
/// Stateless: the current level is worked out from the active scene each
/// time, so it stays correct however a scene was reached (menu, restart,
/// pressing Play in the editor on a level scene).
/// </summary>
public static class LevelFlow
{
    /// <summary>Starts the first level.</summary>
    public static void StartGame() => LoadLevel(0);

    /// <summary>Loads the level at <paramref name="index"/> in the
    /// sequence, e.g. from a level-select screen.</summary>
    public static void LoadLevel(int index)
    {
        LevelSequence sequence = LevelSequence.Current;
        if (sequence == null) return;

        if (index < 0 || index >= sequence.Levels.Count)
        {
            Debug.LogError($"LevelFlow: no level at index {index} " +
                           $"(the sequence has {sequence.Levels.Count}).");
            return;
        }

        Load(sequence.Levels[index].Scene, $"level {index}");
    }

    /// <summary>Loads the level after the current one. After the last
    /// level, loads the sequence's end scene, or the main menu if there
    /// is none.</summary>
    public static void LoadNextLevel()
    {
        LevelSequence sequence = LevelSequence.Current;
        if (sequence == null) return;

        string current = SceneManager.GetActiveScene().path;
        int index = sequence.IndexOf(current);
        if (index < 0)
        {
            Debug.LogWarning($"LevelFlow: {current} isn't in the LevelSequence, " +
                             "so there's no next level. Returning to the main menu.");
            LoadMainMenu();
            return;
        }

        int next = index + 1;
        if (next < sequence.Levels.Count)
            LoadLevel(next);
        else if (sequence.EndScene.IsSet)
            Load(sequence.EndScene, "end scene");
        else
            LoadMainMenu();
    }

    /// <summary>Reloads the current scene from scratch.</summary>
    public static void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().path);
    }

    public static void LoadMainMenu()
    {
        LevelSequence sequence = LevelSequence.Current;
        if (sequence == null) return;
        Load(sequence.MainMenu, "main menu");
    }

    private static void Load(SceneRef scene, string what)
    {
        if (!scene.IsSet)
        {
            Debug.LogError($"LevelFlow: the LevelSequence has no scene set for the {what}.");
            return;
        }
        SceneManager.LoadScene(scene.Path);
    }
}
