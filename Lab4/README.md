# Lab 4

Lab 3 dungeon game extended with three behavioral patterns. The creational
patterns from Lab 2 (Singleton, Builder, Prototype) and the structural patterns
from Lab 3 (Decorator, Composite, Facade) are kept.

| Pattern | Where                                                                                     | Purpose                                                                                      |
|---------|-------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------|
| Visitor | `Domain/World/Visitors/`, `IDungeonComponent.cs`, `Zone.cs`, `Room.cs`                    | `ProgressVisitor` and `EndGameSummaryVisitor` traverse the Composite tree without Room/Zone formatting text |
| State   | `Domain/Characters/States/`, `Player.cs`, `CombatService.cs`                              | Player shifts automatically between `Steady`, `Bloodied` and `Last Stand` as health changes   |
| Memento | `Domain/Mementos/`, `Application/Game.cs`, `Player.cs`, `Room.cs`                         | `save` and `restore` capture and roll back full player, inventory and dungeon snapshots      |

New gameplay:

- **health-driven combat states** (`Steady` above 50% HP, `Bloodied` at 25%–50%
  HP for `+2` attack damage, and `Last Stand` at or below 25% HP for `+3`
  attack damage and `-1` incoming damage), plus `heal` (two healing potions)
  that can shift the player back toward `Steady`;
- **dungeon checkpoints** (`save` / `restore`): save snapshots of HP, potions,
  decorated weapons, explored rooms, floor loot and enemy health at any point,
  with an automatic prompt to restore the latest checkpoint upon falling in
  battle;
- **two dungeon visitors**: `progress` (`ProgressVisitor`) displays the live
  fog-of-war zone hierarchy, and an automatic **End-of-Run Expedition Summary**
  (`EndGameSummaryVisitor`) reveals total exploration, enemies defeated,
  unclaimed items and a completion rank (`S`–`C`) when the game ends.

## Run

```bash
dotnet run --project Lab4
```
