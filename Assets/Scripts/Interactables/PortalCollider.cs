using UnityEngine;

/// <summary>
/// The trigger area of a <see cref="Portal"/>. Projectile hits charge the
/// portal; once it's charged, the player touching it teleports.
/// </summary>
public class PortalCollider : MonoBehaviour, IProjectileTarget
{
    private Portal portal;

    private void Start()
    {
        portal = transform.parent.GetChild(0).GetComponent<Portal>();
    }

    public void OnProjectileHit()
    {
        if (!portal.finished)
            portal.ChangePicture();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (portal.finished && other.GetComponent<PlayerController>() != null)
            portal.Teleport();
    }
}
