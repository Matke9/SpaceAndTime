using UnityEngine;

/// <summary>
/// The hit area of a <see cref="Green"/> tile. Each projectile hit grows it
/// one stage; when it can't grow further the hit area turns off.
/// </summary>
public class GreenCollider : MonoBehaviour, IProjectileTarget
{
    // Ignore hits closer together than this, so one shot counts once.
    private const float HitCooldown = 0.1f;

    private Green green;
    private float cooldown = HitCooldown;

    private void Start()
    {
        green = transform.parent.GetComponent<Green>();
    }

    private void Update()
    {
        if (cooldown > 0)
            cooldown -= Time.deltaTime;
    }

    public void OnProjectileHit()
    {
        if (cooldown > 0) return;
        cooldown = HitCooldown;
        if (!green.ChangePicture())
            gameObject.SetActive(false);
    }
}
