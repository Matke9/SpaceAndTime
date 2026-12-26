/// <summary>
/// Anything that reacts to being hit by a projectile: enemies, the
/// growable green tiles, portals. Put a component implementing this on
/// the GameObject that owns the collider the projectile touches.
///
/// Lives in Core so projectiles and their targets don't have to know
/// about each other's modules.
/// </summary>
public interface IProjectileTarget
{
    void OnProjectileHit();
}
