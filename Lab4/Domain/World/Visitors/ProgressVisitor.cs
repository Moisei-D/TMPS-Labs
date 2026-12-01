namespace TMPSLabs.Lab4.Domain.World.Visitors;

// Concrete Visitor 1: builds the live fog-of-war progress tree for the
// 'progress' / 'zones' command without putting text formatting inside Room or Zone.
public sealed class ProgressVisitor : IDungeonVisitor
{
    private readonly List<string> _lines = new();
    private int _depth;

    public IReadOnlyList<string> Lines => _lines;

    public void VisitZone(Zone zone)
    {
        string status = zone.EnemiesRemaining == 0
            ? "cleared"
            : $"{zone.EnemiesRemaining} {(zone.EnemiesRemaining == 1 ? "enemy" : "enemies")} left";

        _lines.Add(
            $"{new string(' ', _depth * 2)}{zone.Name}: " +
            $"{zone.RoomsExplored}/{zone.RoomCount} rooms explored, {status}");

        _depth++;
        foreach (IDungeonComponent child in zone.Children)
        {
            child.Accept(this);
        }

        _depth--;
    }

    public void VisitRoom(Room room)
    {
        string indent = new(' ', _depth * 2);

        if (!room.Visited)
        {
            _lines.Add($"{indent}- ???");
            return;
        }

        var details = new List<string>();
        if (room.EnemiesRemaining > 0)
        {
            details.Add(room.Enemy!.Name);
        }

        if (room.Enchantment is not null)
        {
            details.Add(room.Enchantment.Name.ToLowerInvariant());
        }

        if (room.Loot is not null)
        {
            details.Add($"loot: {room.Loot.Name}");
        }

        string suffix = details.Count > 0 ? $" ({string.Join(", ", details)})" : "";
        _lines.Add($"{indent}- {room.Name}{suffix}");
    }
}
