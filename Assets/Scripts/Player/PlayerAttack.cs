using UnityEngine;

/// <summary>
/// Fires projectiles from a pool toward the pointer. Each shot costs the
/// projectile's <see cref="ProjectileDefinition.timeCost"/> in game time.
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [Tooltip("Parent of the pre-placed projectiles to shoot.")]
    [SerializeField] private Transform fireballHolder;
    [SerializeField] private AudioSource audioSource;

    private ComponentPool<Projectile> projectiles;
    private float cooldownTimer = Mathf.Infinity;

    private void Awake()
    {
        projectiles = new ComponentPool<Projectile>(fireballHolder);
    }

    private void Update()
    {
        bool paused = GameSystems.State?.IsPaused ?? false;
        if (GameInput.AttackPressed && cooldownTimer > attackCooldown && !paused)
            Attack();

        cooldownTimer += Time.deltaTime;
    }

    private void Attack()
    {
        audioSource.Play();

        Projectile projectile = projectiles.Get();
        if (projectile == null || projectile.Definition == null) return;

        var time = GameSystems.Time;
        bool paused = GameSystems.State?.IsPaused ?? false;
        if (time != null && time.ReduceTime(projectile.Definition.timeCost) && !paused)
        {
            cooldownTimer = 0;
            projectile.Launch(firePoint.position, AimDirection());
        }
    }

    private Vector2 AimDirection()
    {
        Vector3 pointer = Camera.main.ScreenToWorldPoint(GameInput.PointerPosition);
        Vector2 direction = pointer - firePoint.position;
        return direction.sqrMagnitude > 0f ? direction : Vector2.right;
    }
}
