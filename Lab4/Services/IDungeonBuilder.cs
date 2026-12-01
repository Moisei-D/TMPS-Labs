using TMPSLabs.Lab4.Domain.Items.Enchantments;
using TMPSLabs.Lab4.Domain.World;

namespace TMPSLabs.Lab4.Services;

public interface IDungeonBuilder
{
    IDungeonBuilder BeginZone(string name);

    IDungeonBuilder EndZone();

    IDungeonBuilder AddRoom(
        string id,
        string name,
        string description,
        int x,
        int y,
        string? enemyKey = null);

    IDungeonBuilder Connect(string fromId, Direction direction, string toId);

    IDungeonBuilder PlaceEnchantment(string roomId, Enchantment enchantment);

    IDungeonBuilder StartAt(string id);

    Dungeon Build();
}
