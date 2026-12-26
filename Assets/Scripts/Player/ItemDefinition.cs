using UnityEngine;

/// <summary>
/// A kind of item the player can carry (a key, and whatever comes next).
/// A new item type = a new asset of this; no code.
/// </summary>
[CreateAssetMenu(fileName = "ItemDefinition", menuName = "Space and Time/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string displayName;
    [Tooltip("Optional, for a future inventory display.")]
    public Sprite icon;
}
