using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Gameplay-facing view of the project-wide input actions
/// (<c>Assets/InputSystem_Actions.inputactions</c>, assigned under
/// Project Settings → Input System Package).
///
/// Gameplay code asks "was Attack pressed?" here instead of naming keys,
/// so rebinding a control in the actions asset changes the running game
/// without a script edit. It also keeps the Input System package out of
/// every other assembly: only this one references <c>Unity.InputSystem</c>.
///
/// To add a control: add the action to the asset, then add one property
/// below.
/// </summary>
public static class GameInput
{
    // Legacy "Mouse ScrollWheel" moved about 0.1 per wheel notch. The new
    // scroll value is raw and platform-dependent, so zoom reads only its
    // direction and scales it back to the old step.
    private const float ZoomStepPerNotch = 0.1f;

    private static InputAction _move;
    private static InputAction _attack;
    private static InputAction _pointerPosition;
    private static InputAction _grab;
    private static InputAction _rotate;
    private static InputAction _zoom;
    private static InputAction _pause;
    private static InputAction _continue;

    /// <summary>Movement on each axis, -1, 0 or 1 for keyboard input.</summary>
    public static Vector2 Move => Get(ref _move, "Player/Move").ReadValue<Vector2>();

    public static bool AttackPressed => Get(ref _attack, "Player/Attack").WasPressedThisFrame();

    /// <summary>Pointer position in screen pixels.</summary>
    public static Vector2 PointerPosition =>
        Get(ref _pointerPosition, "Pointer/Position").ReadValue<Vector2>();

    public static bool GrabPressed => Get(ref _grab, "Tiles/Grab").WasPressedThisFrame();
    public static bool GrabReleased => Get(ref _grab, "Tiles/Grab").WasReleasedThisFrame();
    public static bool RotatePressed => Get(ref _rotate, "Tiles/Rotate").WasPressedThisFrame();

    /// <summary>Zoom input this frame; positive is "zoom in" (wheel forward).</summary>
    public static float Zoom
    {
        get
        {
            float scroll = Get(ref _zoom, "Camera/Zoom").ReadValue<float>();
            return Mathf.Approximately(scroll, 0f) ? 0f : Mathf.Sign(scroll) * ZoomStepPerNotch;
        }
    }

    public static bool PausePressed => Get(ref _pause, "Game/Pause").WasPressedThisFrame();
    public static bool ContinuePressed => Get(ref _continue, "Game/Continue").WasPressedThisFrame();

    private static InputAction Get(ref InputAction cache, string path)
    {
        if (cache != null) return cache;

        InputActionAsset actions = InputSystem.actions;
        if (actions == null)
        {
            throw new MissingReferenceException(
                "No project-wide input actions are assigned. Set " +
                "InputSystem_Actions under Project Settings → Input System Package.");
        }

        cache = actions.FindAction(path, throwIfNotFound: true);
        return cache;
    }

    // Statics survive between Play sessions when domain reload is off;
    // drop the cached actions so they're looked up from the new session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()
    {
        _move = null;
        _attack = null;
        _pointerPosition = null;
        _grab = null;
        _rotate = null;
        _zoom = null;
        _pause = null;
        _continue = null;
    }
}
