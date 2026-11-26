namespace TMPSLabs.Lab3.Domain.World;

// Composite: common interface for a single room (leaf) and a zone of rooms
// (composite), so clients can treat both the same way.
public interface IDungeonComponent
{
    string Name { get; }

    IEnumerable<Room> Rooms { get; }

    int RoomCount { get; }

    int RoomsExplored { get; }

    int EnemiesRemaining { get; }

    IEnumerable<string> DescribeProgress(int depth = 0);
}
