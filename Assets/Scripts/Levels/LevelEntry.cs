using System;
using UnityEngine;

/// <summary>
/// One playable level in a <see cref="LevelSequence"/>. Holds the scene
/// plus metadata a level-select screen can show later.
/// </summary>
[Serializable]
public class LevelEntry
{
    [SerializeField] private SceneRef scene = new SceneRef();
    [SerializeField] private string displayName;

    public SceneRef Scene => scene;

    /// <summary>The name to show players, e.g. on a level-select screen.</summary>
    public string DisplayName => displayName;
}
