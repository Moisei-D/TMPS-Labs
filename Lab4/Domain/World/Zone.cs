using TMPSLabs.Lab4.Domain.World.Visitors;

namespace TMPSLabs.Lab4.Domain.World;

public sealed class Zone : IDungeonComponent
{
    private readonly List<IDungeonComponent> _children = new();

    public Zone(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public IReadOnlyList<IDungeonComponent> Children => _children;

    public IEnumerable<Room> Rooms => _children.SelectMany(child => child.Rooms);

    public int RoomCount => _children.Sum(child => child.RoomCount);

    public int RoomsExplored => _children.Sum(child => child.RoomsExplored);

    public int EnemiesRemaining => _children.Sum(child => child.EnemiesRemaining);

    public void Add(IDungeonComponent component)
    {
        _children.Add(component);
    }

    public void Accept(IDungeonVisitor visitor)
    {
        visitor.VisitZone(this);
    }
}
