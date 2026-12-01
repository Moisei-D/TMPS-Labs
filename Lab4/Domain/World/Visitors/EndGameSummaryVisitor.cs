namespace TMPSLabs.Lab4.Domain.World.Visitors;

// Concrete Visitor 2: traverses the entire dungeon at the end of a run
// (ignoring fog of war) to compile expedition statistics and a completion rank.
public sealed class EndGameSummaryVisitor : IDungeonVisitor
{
    private readonly List<string> _clearedZones = new();
    private readonly List<string> _unclaimed = new();

    public int TotalRooms { get; private set; }

    public int RoomsExplored { get; private set; }

    public int TotalEnemies { get; private set; }

    public int EnemiesDefeated { get; private set; }

    public void VisitZone(Zone zone)
    {
        // Exclude the synthetic root "Dungeon" node when listing named regions.
        if (zone.Name != "Dungeon" &&
            zone.EnemiesRemaining == 0 &&
            zone.RoomsExplored == zone.RoomCount)
        {
            _clearedZones.Add(zone.Name);
        }

        foreach (IDungeonComponent child in zone.Children)
        {
            child.Accept(this);
        }
    }

    public void VisitRoom(Room room)
    {
        TotalRooms++;

        if (room.Visited)
        {
            RoomsExplored++;
        }

        if (room.Enemy is not null)
        {
            TotalEnemies++;
            if (!room.Enemy.IsAlive)
            {
                EnemiesDefeated++;
            }
        }

        if (room.Loot is not null)
        {
            _unclaimed.Add($"{room.Loot.Name} ({room.Name})");
        }

        if (room.Enchantment is not null)
        {
            _unclaimed.Add($"{room.Enchantment.Name} ({room.Name})");
        }
    }

    public IEnumerable<string> BuildReport()
    {
        yield return "\n--- Dungeon Expedition Summary ---";
        yield return $"Rooms explored: {RoomsExplored}/{TotalRooms}";
        yield return $"Enemies defeated: {EnemiesDefeated}/{TotalEnemies}";
        yield return _clearedZones.Count > 0
            ? $"Regions fully cleared: {string.Join(", ", _clearedZones)}"
            : "Regions fully cleared: none";

        if (_unclaimed.Count > 0)
        {
            yield return $"Left behind: {string.Join(", ", _unclaimed)}";
        }

        yield return $"Completion rank: {CalculateRank()}";
    }

    private string CalculateRank()
    {
        if (RoomsExplored == TotalRooms && EnemiesDefeated == TotalEnemies && _unclaimed.Count == 0)
        {
            return "S (Perfect Clear)";
        }

        int score = (RoomsExplored * 100 / Math.Max(1, TotalRooms) +
                     EnemiesDefeated * 100 / Math.Max(1, TotalEnemies)) / 2;

        return score switch
        {
            >= 80 => "A (Veteran Delver)",
            >= 50 => "B (Seasoned Explorer)",
            _ => "C (Novice Adventurer)"
        };
    }
}
