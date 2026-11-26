# Lab 3

Lab 2 dungeon game extended with three structural patterns. The creational
patterns from Lab 2 (Singleton, Builder, Prototype) are kept.

| Pattern   | Where                                                                   | Purpose                                                              |
|-----------|-------------------------------------------------------------------------|----------------------------------------------------------------------|
| Decorator | `Domain/Items/Enchantments/`                                             | Enchantments wrap an `IWeapon` and change its name and damage; they stack |
| Composite | `Domain/World/IDungeonComponent.cs`, `Zone.cs`, `Room.cs`, `Dungeon.cs` | Rooms (leaves) are grouped into nested zones (composites)             |
| Facade    | `Application/GameFacade.cs`, `Program.cs`                                 | One `Play()` call hides the setup of registries, dungeon and services |

New gameplay:

- an expanded **eleven-room** dungeon grouped into nested zones (`Catacombs` with
  `Burial Chambers`, and `Drake Wing` with `Bone Throne`);
- `enchant` uses the Flame Rune (Silent Shrine), Whetstone (Ossuary) or Ember
  Brazier (Ember Forge) on the equipped weapon, and the Sunken Vault holds a
  pre-decorated `Sharpened Bone Spear`. Enchantments stack dynamically, e.g.
  `Sharpened Flaming Iron Sword (8-10)`;
- `progress` (or `zones`) prints the zone tree with explored rooms, remaining
  enemies, unused enchantments and floor loot.

## Run

```bash
dotnet run --project Lab3
```
