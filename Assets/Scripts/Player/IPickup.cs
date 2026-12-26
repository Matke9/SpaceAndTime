/// <summary>
/// Something the player collects by touching it. <see cref="PlayerInventory"/>
/// calls <see cref="PickUp"/> when the player's collider enters the
/// pickup's trigger. Item pickups add to the inventory; other pickups can
/// do anything (e.g. give time back).
/// </summary>
public interface IPickup
{
    void PickUp(PlayerInventory inventory);
}
