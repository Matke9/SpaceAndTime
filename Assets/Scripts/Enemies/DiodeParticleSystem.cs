using UnityEngine;

/// <summary>
/// Plays the diode enemy's particles while its <see cref="MeleeAttack"/>
/// is attacking.
/// </summary>
public class DiodeParticleSystem : MonoBehaviour
{
    [SerializeField] ParticleSystem particles;
    private MeleeAttack attack;

    private void Awake()
    {
        attack = GetComponent<MeleeAttack>();
        if (attack == null)
            Debug.LogWarning($"{name}: DiodeParticleSystem needs a MeleeAttack on the same GameObject.", this);
    }

    private void OnEnable()
    {
        if (attack == null) return;
        attack.AttackStarted += particles.Play;
        attack.AttackStopped += particles.Stop;
    }

    private void OnDisable()
    {
        if (attack == null) return;
        attack.AttackStarted -= particles.Play;
        attack.AttackStopped -= particles.Stop;
    }

    private void Start()
    {
        particles.Stop();
    }
}
