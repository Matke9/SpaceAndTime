using UnityEngine;

/// <summary>
/// The level exit. Clears the level when the player touches it while
/// carrying <see cref="requiredItem"/>, which it uses up.
/// </summary>
public class Door : MonoBehaviour
{
    [SerializeField] private ItemDefinition requiredItem;

    private void Awake()
    {
        if (requiredItem == null)
            Debug.LogError($"{name} has no required ItemDefinition assigned.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerInventory inventory) && inventory.TryConsume(requiredItem))
            GameSystems.State?.TriggerLevelCleared();
    }
}
