using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Moves on to the next level when the player presses Continue after
/// clearing one.
///
/// Created automatically once at startup and kept across scene loads, so
/// level scenes don't need to contain anything for level flow to work.
/// It only runs <c>Update</c> between <c>LevelCleared</c> and the next
/// scene load.
/// </summary>
public sealed class LevelFlowRunner : MonoBehaviour
{
    private IGameState _state;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        var runner = new GameObject(nameof(LevelFlowRunner));
        DontDestroyOnLoad(runner);
        runner.AddComponent<LevelFlowRunner>();
    }

    private void Awake()
    {
        enabled = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Unsubscribe();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;

        Unsubscribe();
        enabled = false;

        // Null in scenes without a GameManager, e.g. the main menu.
        _state = GameSystems.State;
        if (_state != null)
            _state.LevelCleared += OnLevelCleared;
    }

    private void OnLevelCleared()
    {
        enabled = true;
    }

    private void Update()
    {
        if (!GameInput.ContinuePressed) return;

        enabled = false;
        LevelFlow.LoadNextLevel();
    }

    private void Unsubscribe()
    {
        if (_state != null)
            _state.LevelCleared -= OnLevelCleared;
        _state = null;
    }
}
