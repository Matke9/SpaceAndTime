using System.Linq;
using UnityEngine;

/// <summary>
/// Generic enemy driver. It owns what every enemy shares: its
/// <see cref="EnemyDefinition"/>, sight of the player, pausing and dying.
/// What the enemy actually does lives in <see cref="IEnemyBehaviour"/>
/// components on the same GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour, IProjectileTarget
{
    [SerializeField] private EnemyDefinition _definition;
    [Tooltip("Optional. Found by the \"Player\" tag when empty.")]
    [SerializeField] private Transform player;

    private IEnemyBehaviour[] behaviours;

    public EnemyDefinition Definition => _definition;
    public Rigidbody2D Body { get; private set; }
    public Transform Player => player;

    /// <summary>True when the player is in detection range with no
    /// obstacle in between.</summary>
    public bool CanSeePlayer { get; private set; }

    /// <summary>Where the player was the last time this enemy saw them.</summary>
    public Vector2 LastSeenPlayerPosition { get; private set; }

    private void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        behaviours = GetComponents<IEnemyBehaviour>()
            .OrderByDescending(b => b.Priority)
            .ToArray();

        if (_definition == null)
        {
            Debug.LogError($"{name} has no EnemyDefinition assigned; disabling it.", this);
            enabled = false;
        }
        else if (behaviours.Length == 0)
        {
            Debug.LogWarning($"{name} has no IEnemyBehaviour components, so it will never move or attack.", this);
        }
    }

    private void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        LastSeenPlayerPosition = transform.position;
    }

    private void Update()
    {
        UpdateSight();
    }

    private void FixedUpdate()
    {
        if (GameSystems.State?.IsPaused ?? false)
        {
            Body.linearVelocity = Vector2.zero;
            return;
        }

        foreach (IEnemyBehaviour behaviour in behaviours)
        {
            if (behaviour.Tick(this, Time.fixedDeltaTime))
                return;
        }

        StandStill();
    }

    private void UpdateSight()
    {
        if (player == null)
        {
            CanSeePlayer = false;
            return;
        }

        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;
        if (distance > _definition.detectionRange)
        {
            CanSeePlayer = false;
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position, toPlayer.normalized, distance, _definition.obstacleMask);
        CanSeePlayer = hit.collider == null;
        if (CanSeePlayer)
        {
            LastSeenPlayerPosition = player.position;
            Debug.DrawLine(transform.position, player.position, Color.green);
        }
        else
        {
            Debug.DrawLine(transform.position, hit.point, Color.red);
        }
    }

    private void StandStill()
    {
        transform.rotation = Quaternion.identity;
        Body.linearVelocity = Vector2.zero;
    }

    public void OnProjectileHit() => Die();

    public void Die()
    {
        GameSystems.Time?.AddTime(_definition.timeRefundOnKill);
        Destroy(gameObject);
    }
}
