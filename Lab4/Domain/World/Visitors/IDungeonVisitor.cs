namespace TMPSLabs.Lab4.Domain.World.Visitors;

// Visitor: declares a visit operation for each concrete element type in the
// dungeon Composite tree so new reports can be added without modifying Room or Zone.
public interface IDungeonVisitor
{
    void VisitZone(Zone zone);

    void VisitRoom(Room room);
}
