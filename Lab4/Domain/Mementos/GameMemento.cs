using TMPSLabs.Lab4.Domain.Items;
using TMPSLabs.Lab4.Domain.Items.Enchantments;
using TMPSLabs.Lab4.Domain.World;

namespace TMPSLabs.Lab4.Domain.Mementos;

internal sealed record PlayerSnapshot(
    int Health,
    int Potions,
    IReadOnlyList<IWeapon> Inventory,
    int EquippedIndex,
    Room CurrentRoom);

internal sealed record RoomSnapshot(
    Room Room,
    bool Visited,
    IWeapon? Loot,
    Enchantment? Enchantment,
    int EnemyHealth);

// Concrete Memento: immutable snapshot of the player and every room in the dungeon.
public sealed class GameMemento : IGameMemento
{
    internal GameMemento(PlayerSnapshot player, IReadOnlyList<RoomSnapshot> rooms)
    {
        Player = player;
        Rooms = rooms;
    }

    public string RoomName => Player.CurrentRoom.Name;

    public int PlayerHealth => Player.Health;

    internal PlayerSnapshot Player { get; }

    internal IReadOnlyList<RoomSnapshot> Rooms { get; }
}
