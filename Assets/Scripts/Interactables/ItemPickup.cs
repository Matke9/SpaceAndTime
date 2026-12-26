using UnityEngine;

/// <summary>
/// A pickup that gives the player <see cref="amount"/> of an
/// <see cref="ItemDefinition"/> (e.g. a key) and disappears.
/// A new collectable item = a new ItemDefinition asset on one of these.
/// </summary>
public class ItemPickup : MonoBehaviour, IPickup
{
    [SerializeField] private ItemDefinition item;
    [SerializeField] private int amount = 1;

    private void Awake()
    {
        if (item == null)
            Debug.LogError($"{name} has no ItemDefinition assigned.", this);
    }

    public void PickUp(PlayerInventory inventory)
    {
        if (item == null) return;
        inventory.Add(item, amount);
        Destroy(gameObject);
    }
}
