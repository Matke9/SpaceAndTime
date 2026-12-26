using System;
using UnityEngine;

/// <summary>
/// Stands still and drains the player's time while the player is in sight
/// and within <see cref="EnemyDefinition.attackRange"/>. Hits once every
/// <see cref="EnemyDefinition.attackCooldown"/> seconds, for
/// <see cref="GameSettings.enemyAttackTimeDrain"/> each.
/// </summary>
public class MeleeAttack : MonoBehaviour, IEnemyBehaviour
{
    [SerializeField] private int priority = 10;

    private float attackTimer;

    public int Priority => priority;
    public bool IsAttacking { get; private set; }

    /// <summary>Raised when the enemy starts or stops attacking, e.g. for effects.</summary>
    public event Action AttackStarted;
    public event Action AttackStopped;

    public bool Tick(Enemy enemy, float deltaTime)
    {
        bool inRange = enemy.CanSeePlayer &&
                       Vector2.Distance(enemy.Body.position, enemy.Player.position) <= enemy.Definition.attackRange;
        if (!inRange)
        {
            SetAttacking(false);
            attackTimer = 0f;
            return false;
        }

        SetAttacking(true);
        enemy.Body.linearVelocity = Vector2.zero;

        attackTimer += deltaTime;
        if (attackTimer >= enemy.Definition.attackCooldown)
        {
            GameSystems.Time?.ReduceTime(GameSettings.Current.enemyAttackTimeDrain);
            attackTimer = 0f;
        }
        return true;
    }

    private void SetAttacking(bool attacking)
    {
        if (IsAttacking == attacking) return;
        IsAttacking = attacking;
        if (attacking) AttackStarted?.Invoke();
        else AttackStopped?.Invoke();
    }
}
