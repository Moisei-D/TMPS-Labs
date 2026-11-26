using TMPSLabs.Lab3.Domain.Characters;
using TMPSLabs.Lab3.Domain.Items;
using TMPSLabs.Lab3.Domain.Items.Enchantments;

namespace TMPSLabs.Lab3.Domain.World;

public sealed class Room : IDungeonComponent
{
    private readonly Dictionary<Direction, Room> _exits = new();

    public Room(
        string name,
        string description,
        GridPosition position,
        Enemy? enemy = null)
    {
        Name = name;
        Description = description;
        Position = position;
        Enemy = enemy;
    }

    public string Name { get; }

    public string Description { get; }

    public GridPosition Position { get; }

    public Enemy? Enemy { get; }

    public bool Visited { get; private set; }

    public IWeapon? Loot { get; private set; }

    public Enchantment? Enchantment { get; private set; }

    public IEnumerable<Direction> AvailableDirections => _exits.Keys;

    public void AddExit(Direction direction, Room destination)
    {
        _exits[direction] = destination;
    }

    public bool TryGetExit(Direction direction, out Room? destination)
    {
        return _exits.TryGetValue(direction, out destination);
    }

    public void MarkVisited()
    {
        Visited = true;
    }

    public void PlaceLoot(IWeapon weapon)
    {
        Loot = weapon;
    }

    public IWeapon? TakeLoot()
    {
        IWeapon? weapon = Loot;
        Loot = null;
        return weapon;
    }

    public void PlaceEnchantment(Enchantment enchantment)
    {
        Enchantment = enchantment;
    }

    public Enchantment? TakeEnchantment()
    {
        Enchantment? enchantment = Enchantment;
        Enchantment = null;
        return enchantment;
    }

    // Leaf side of the Composite: a room counts only itself.
    public IEnumerable<Room> Rooms
    {
        get { yield return this; }
    }

    public int RoomCount => 1;

    public int RoomsExplored => Visited ? 1 : 0;

    public int EnemiesRemaining => Enemy?.IsAlive == true ? 1 : 0;

    public IEnumerable<string> DescribeProgress(int depth = 0)
    {
        string indent = new(' ', depth * 2);

        if (!Visited)
        {
            yield return $"{indent}- ???";
            yield break;
        }

        var details = new List<string>();
        if (EnemiesRemaining > 0)
        {
            details.Add(Enemy!.Name);
        }

        if (Enchantment is not null)
        {
            details.Add(Enchantment.Name.ToLowerInvariant());
        }

        if (Loot is not null)
        {
            details.Add($"loot: {Loot.Name}");
        }

        string suffix = details.Count > 0 ? $" ({string.Join(", ", details)})" : "";
        yield return $"{indent}- {Name}{suffix}";
    }
}
