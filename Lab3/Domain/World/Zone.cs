namespace TMPSLabs.Lab3.Domain.World;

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

    public IEnumerable<string> DescribeProgress(int depth = 0)
    {
        string status = EnemiesRemaining == 0
            ? "cleared"
            : $"{EnemiesRemaining} {(EnemiesRemaining == 1 ? "enemy" : "enemies")} left";

        yield return $"{new string(' ', depth * 2)}{Name}: " +
                     $"{RoomsExplored}/{RoomCount} rooms explored, {status}";

        foreach (string line in _children.SelectMany(child => child.DescribeProgress(depth + 1)))
        {
            yield return line;
        }
    }
}
