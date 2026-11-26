namespace TMPSLabs.Lab3.Domain.World;

public sealed class Dungeon
{
    public Dungeon(Room startRoom, Zone root)
    {
        StartRoom = startRoom;
        Root = root;
        Rooms = root.Rooms.ToList();
    }

    public Room StartRoom { get; }

    // Root of the Composite tree: zones that contain rooms or other zones.
    public Zone Root { get; }

    public IReadOnlyList<Room> Rooms { get; }
}
