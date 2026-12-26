using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the player is carrying, counted per <see cref="ItemDefinition"/>.
/// Also collects any <see cref="IPickup"/> the player touches.
/// Lives on the Player, next to its Rigidbody2D.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    private readonly Dictionary<ItemDefinition, int> counts = new Dictionary<ItemDefinition, int>();

    /// <summary>Raised with the item whose count changed.</summary>
    public event Action<ItemDefinition> Changed;

    public int Count(ItemDefinition item)
    {
        return item != null && counts.TryGetValue(item, out int count) ? count : 0;
    }

    public bool Has(ItemDefinition item) => Count(item) > 0;

    public void Add(ItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0) return;
        counts[item] = Count(item) + amount;
        Changed?.Invoke(item);
    }

    /// <summary>Removes one <paramref name="item"/> if the player has one.</summary>
    /// <returns>True if one was removed.</returns>
    public bool TryConsume(ItemDefinition item)
    {
        int count = Count(item);
        if (count <= 0) return false;
        counts[item] = count - 1;
        Changed?.Invoke(item);
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        foreach (IPickup pickup in other.GetComponents<IPickup>())
            pickup.PickUp(this);
    }
}
