using TMPSLabs.Lab3.Domain.Characters;
using TMPSLabs.Lab3.Domain.Items.Enchantments;
using TMPSLabs.Lab3.Domain.Prototypes;
using TMPSLabs.Lab3.Domain.World;

namespace TMPSLabs.Lab3.Services;

public sealed class DungeonBuilder : IDungeonBuilder
{
    private readonly PrototypeRegistry<Enemy> _enemies;
    private readonly Dictionary<string, Room> _rooms = new();
    private readonly Zone _root = new("Dungeon");
    private readonly Stack<Zone> _openZones = new();
    private Room? _start;

    public DungeonBuilder(PrototypeRegistry<Enemy> enemies)
    {
        _enemies = enemies;
        _openZones.Push(_root);
    }

    // New rooms and zones are added to the innermost open zone,
    // which lets the Builder produce a nested Composite tree.
    public IDungeonBuilder BeginZone(string name)
    {
        var zone = new Zone(name);
        _openZones.Peek().Add(zone);
        _openZones.Push(zone);
        return this;
    }

    public IDungeonBuilder EndZone()
    {
        if (_openZones.Peek() == _root)
        {
            throw new InvalidOperationException("There is no open zone to end.");
        }

        _openZones.Pop();
        return this;
    }

    public IDungeonBuilder AddRoom(
        string id,
        string name,
        string description,
        int x,
        int y,
        string? enemyKey = null)
    {
        Enemy? enemy = enemyKey is null ? null : _enemies.Create(enemyKey);
        var room = new Room(name, description, new GridPosition(x, y), enemy);
        _rooms[id] = room;
        _openZones.Peek().Add(room);
        return this;
    }

    public IDungeonBuilder Connect(string fromId, Direction direction, string toId)
    {
        _rooms[fromId].AddExit(direction, _rooms[toId]);
        _rooms[toId].AddExit(direction.Opposite(), _rooms[fromId]);
        return this;
    }

    public IDungeonBuilder PlaceEnchantment(string roomId, Enchantment enchantment)
    {
        _rooms[roomId].PlaceEnchantment(enchantment);
        return this;
    }

    public IDungeonBuilder StartAt(string id)
    {
        _start = _rooms[id];
        return this;
    }

    public Dungeon Build()
    {
        if (_start is null)
        {
            throw new InvalidOperationException("The dungeon needs a start room.");
        }

        if (_openZones.Count > 1)
        {
            throw new InvalidOperationException($"Zone '{_openZones.Peek().Name}' was never ended.");
        }

        return new Dungeon(_start, _root);
    }
}
