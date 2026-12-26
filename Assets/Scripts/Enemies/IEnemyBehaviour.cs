/// <summary>
/// One thing an enemy can do (chase, melee attack, shoot, flee, …).
/// Add behaviour components to an enemy prefab next to <see cref="Enemy"/>;
/// a new kind of enemy is a new combination of behaviours plus an
/// <see cref="EnemyDefinition"/>, with no edit to <see cref="Enemy"/>.
///
/// Every physics step, <see cref="Enemy"/> offers control to its
/// behaviours from highest <see cref="Priority"/> to lowest. The first
/// one whose <see cref="Tick"/> returns true acts this step; the rest are
/// skipped. If none acts, the enemy stands still.
/// </summary>
public interface IEnemyBehaviour
{
    /// <summary>Higher runs first. Attacks usually outrank movement.</summary>
    int Priority { get; }

    /// <summary>Act if this behaviour applies right now.</summary>
    /// <returns>True if it took control this step.</returns>
    bool Tick(Enemy enemy, float deltaTime);
}
