using TMPSLabs.Lab4.Domain.World.Visitors;

namespace TMPSLabs.Lab4.Domain.World;

// Composite + Visitor: common interface for a single room (leaf) and a zone
// of rooms (composite), with Accept() enabling external Visitor operations.
public interface IDungeonComponent
{
    string Name { get; }

    IEnumerable<Room> Rooms { get; }

    int RoomCount { get; }

    int RoomsExplored { get; }

    int EnemiesRemaining { get; }

    void Accept(IDungeonVisitor visitor);
}
