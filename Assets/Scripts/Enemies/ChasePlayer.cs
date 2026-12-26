using UnityEngine;

/// <summary>
/// Moves toward the player while they're in sight. After losing sight,
/// goes to where the player was last seen, then gives up. Waddles and
/// flips the sprite to face the way it's moving.
/// Speed comes from <see cref="EnemyDefinition.moveSpeed"/>.
/// </summary>
public class ChasePlayer : MonoBehaviour, IEnemyBehaviour
{
    [SerializeField] private int priority = 0;
    [Tooltip("Uniform scale of the enemy; flipping negates X.")]
    [SerializeField] private float spriteScale = 0.67f;

    private const float MaxWaddleAngle = 10f;

    private bool searching;
    private float waddleStep = 2f;
    private float waddleAngle;

    public int Priority => priority;

    public bool Tick(Enemy enemy, float deltaTime)
    {
        Vector2 target;
        if (enemy.CanSeePlayer)
        {
            target = enemy.Player.position;
            searching = true;
        }
        else if (searching)
        {
            target = enemy.LastSeenPlayerPosition;
        }
        else
        {
            return false;
        }

        Rigidbody2D body = enemy.Body;

        // Reached the last-seen spot without finding the player: stop searching.
        if (!enemy.CanSeePlayer && Vector2.Distance(body.position, target) < enemy.Definition.attackRange)
        {
            searching = false;
            body.linearVelocity = Vector2.zero;
            return true;
        }

        Vector2 direction = (target - body.position).normalized;
        body.linearVelocity = direction * enemy.Definition.moveSpeed;

        if (direction.x != 0)
            transform.localScale = new Vector3(-Mathf.Sign(direction.x) * spriteScale, spriteScale, 1);

        waddleAngle += waddleStep;
        if (Mathf.Abs(waddleAngle) > MaxWaddleAngle)
        {
            waddleStep *= -1;
            waddleAngle = Mathf.Sign(waddleAngle) * MaxWaddleAngle;
        }
        transform.rotation = Quaternion.Euler(0, 0, waddleAngle);

        return true;
    }
}
