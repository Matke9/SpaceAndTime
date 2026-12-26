using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A fixed-size pool of pre-placed objects: the direct children of a
/// holder transform that carry a <typeparamref name="T"/> component. An
/// object counts as free while its GameObject is inactive.
///
/// The pool never instantiates. When every object is in use,
/// <see cref="Get"/> hands back the first one again (it gets recycled),
/// which is what the player's projectile pool has always done.
/// </summary>
public class ComponentPool<T> where T : Component
{
    private readonly List<T> _items = new List<T>();

    public ComponentPool(Transform holder)
    {
        for (int i = 0; i < holder.childCount; i++)
        {
            if (holder.GetChild(i).TryGetComponent(out T item))
                _items.Add(item);
        }

        if (_items.Count == 0)
            Debug.LogError($"ComponentPool<{typeof(T).Name}>: {holder.name} has no children with a {typeof(T).Name}.", holder);
    }

    public int Count => _items.Count;

    /// <summary>The first inactive object, or the first object if all
    /// are active. Null only if the pool is empty. Does not activate it.</summary>
    public T Get()
    {
        foreach (T item in _items)
        {
            if (!item.gameObject.activeInHierarchy)
                return item;
        }
        return _items.Count > 0 ? _items[0] : null;
    }
}
