using UnityEngine;

/// <summary>
/// Everything that makes one kind of projectile different from another.
/// A new projectile type = a new asset of this, assigned on a projectile
/// prefab.
/// </summary>
[CreateAssetMenu(fileName = "ProjectileDefinition", menuName = "Space and Time/Projectile Definition")]
public class ProjectileDefinition : ScriptableObject
{
    [Header("Flight")]
    public float speed = 2.5f;
    [Tooltip("Seconds before an unhit projectile disappears.")]
    public float lifetime = 5f;

    [Header("Cost")]
    [Tooltip("Seconds of game time (the player's health) spent per shot.")]
    public float timeCost = 5f;

    [Header("Hits")]
    [Tooltip("Layers this projectile collides with. Anything else is passed through.")]
    public LayerMask hitMask = ~(1 << 3); // everything except Player
    [Tooltip("Optional effect spawned where the projectile hits.")]
    public GameObject hitEffect;
}
