using UnityEngine;

/// <summary>
/// A pooled projectile. Its numbers come from a
/// <see cref="ProjectileDefinition"/>; whoever fires it decides where it
/// goes (<see cref="Launch"/>). On hitting something in the definition's
/// hit mask, it tells every <see cref="IProjectileTarget"/> on that object
/// and deactivates.
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private ProjectileDefinition _definition;

    private bool hit;
    private float lifetime;
    private Rigidbody2D rb;
    private Collider2D hitCollider;
    private Vector2 velocity;

    public ProjectileDefinition Definition => _definition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hitCollider = GetComponent<Collider2D>();
        if (_definition == null)
            Debug.LogError($"{name} has no ProjectileDefinition assigned.", this);
    }

    private void Update()
    {
        if (hit) return;
        bool paused = GameSystems.State?.IsPaused ?? false;
        if (paused)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = velocity;
            lifetime += Time.deltaTime;
            if (lifetime > _definition.lifetime) Deactivate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_definition.hitMask.value & (1 << other.gameObject.layer)) == 0)
            return;

        hit = true;
        hitCollider.enabled = false;

        // Same objects Unity would send the trigger message to: the
        // collider's own GameObject and its Rigidbody2D's, if different.
        NotifyTargets(other.gameObject);
        Rigidbody2D body = other.attachedRigidbody;
        if (body != null && body.gameObject != other.gameObject)
            NotifyTargets(body.gameObject);

        if (_definition.hitEffect != null)
            Instantiate(_definition.hitEffect, transform.position, Quaternion.identity);

        Deactivate();
    }

    private static void NotifyTargets(GameObject target)
    {
        foreach (IProjectileTarget hitTarget in target.GetComponents<IProjectileTarget>())
            hitTarget.OnProjectileHit();
    }

    /// <summary>Activates the projectile at <paramref name="position"/>,
    /// flying along <paramref name="direction"/>.</summary>
    public void Launch(Vector3 position, Vector2 direction)
    {
        transform.position = position;
        lifetime = 0;
        hit = false;
        gameObject.SetActive(true);
        hitCollider.enabled = true;

        direction.Normalize();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        velocity = direction * _definition.speed;
        rb.linearVelocity = velocity;
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
