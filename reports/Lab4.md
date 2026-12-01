# Laboratory Work No. 4: Behavioral Design Patterns

## Objective

The objective of this laboratory work is to extend the terminal dungeon game
from Lab 3 and apply three behavioral design patterns. The patterns chosen for
this project are **Visitor**, **State** and **Memento**. Each pattern solves a
concrete behavioral responsibility—separating dungeon-tree reports from domain
models, adapting combat rules dynamically as player health changes, and rolling
back game progress through checkpoints—while preserving the SOLID principles
from Lab 1, the creational patterns (**Singleton**, **Builder**, **Prototype**)
from Lab 2, and the structural patterns (**Decorator**, **Composite**,
**Facade**) from Lab 3.

## Application overview

Lab 4 keeps the eleven-room nested dungeon, stackable weapon enchantments,
difficulty configuration and facade entry point from Lab 3, and introduces the
following behavioral features:

- **two dungeon visitors** operating on the `Zone` and `Room` Composite tree:
  `ProgressVisitor` powers `progress` / `zones` with fog-of-war formatting
  (removing text formatting from `Room` and `Zone`), while
  `EndGameSummaryVisitor` walks the entire dungeon at the end of a run to
  report explored rooms, defeated enemies, cleared regions, unclaimed upgrades
  and a final completion rank (`S`–`C`);
- **health-driven player combat states** (`Steady`, `Bloodied`, `Last Stand`):
  crossing 50% and 25% health thresholds automatically transitions the player's
  active state, granting `+2` bonus attack damage when `Bloodied` and `+3`
  attack damage plus `-1` incoming damage reduction in `Last Stand`;
- **healing potions** (`heal` / `potion`): the player starts with two potions
  restoring 12 HP each, allowing recovery that can transition the active combat
  state back upward toward `Steady`;
- **dungeon checkpoints** (`save` / `checkpoint` and `restore` / `load`):
  captures an immutable snapshot of player health, potions, decorated weapon
  inventory, explored rooms, floor loot, unused enchantments and enemy health,
  and offers to restore the latest checkpoint automatically if the player falls
  in battle.

The available commands are:

```text
look
move <north|east|south|west>
north / east / south / west
attack
heal / potion
take
equip <weapon>
enchant
save / checkpoint
restore / load
progress / zones
stats
help
quit
```

## Project structure

```text
Lab4/
├── Abstractions/     Interfaces for input, output and randomness
├── Application/      GameFacade (Facade), Game loop (Originator), commands and parser
├── Configuration/    Difficulty enum, IGameConfig, GameConfig (Singleton)
├── Domain/
│   ├── Characters/   Player (State Context), Enemy (Prototype) and States/ (State)
│   │   └── States/
│   │       ├── IPlayerState.cs
│   │       ├── SteadyState.cs
│   │       ├── BloodiedState.cs
│   │       └── LastStandState.cs
│   ├── Items/        IWeapon, Weapon and Enchantments/ (Decorator)
│   ├── Mementos/     IGameMemento, GameMemento, CheckpointHistory (Memento)
│   ├── Prototypes/   IPrototype<T> and PrototypeRegistry<T>
│   └── World/        IDungeonComponent, Zone (Composite), Room (Leaf),
│       │             Dungeon, Direction, GridPosition
│       └── Visitors/ IDungeonVisitor, ProgressVisitor, EndGameSummaryVisitor (Visitor)
├── Infrastructure/   Console and random-number implementations
├── Services/         DungeonBuilder (Builder), InitialDungeon (Director),
│                     EnemyPrototypes, WeaponPrototypes, CombatService, MapRenderer
├── Program.cs        Minimal entry point delegating to GameFacade
└── Lab4.csproj
```

UML notation used in the diagrams:

- `-->` represents an association;
- `..>` represents a dependency;
- `<|..` represents interface realization;
- `<|--` represents inheritance;
- `o--` represents aggregation;
- `*--` represents composition.

---

## Applied behavioral patterns

### 1. Visitor

#### General definition

Visitor separates **algorithms and reporting operations from the object
structure on which they operate**. Refactoring Guru identifies four primary
participants: the *Visitor* interface declaring a visit method for each concrete
element class, *Concrete Visitors* implementing distinct behaviors over those
elements, the *Element* interface declaring an `Accept(visitor)` method, and
*Concrete Elements* implementing `Accept` by redirecting the call to the visitor
method matching their concrete type (*double dispatch*).

#### Problem in the application

In Lab 3, `IDungeonComponent`, `Zone` and `Room` implemented `DescribeProgress`
directly inside the `Domain/World` layer. As noted in the Lab 3 report, this
mixed human-readable string indentation and fog-of-war formatting into domain
entities (`Room` and `Zone`), stretching the Single Responsibility Principle.
Adding a second dungeon-wide report in Lab 4—an **end-of-game expedition
summary** that ignores fog of war, lists missed items and calculates a
completion rank—would otherwise force yet another presentation method onto
`IDungeonComponent`, `Room` and `Zone`.

#### Implementation in the application

`IDungeonVisitor` declares visit methods for the two concrete node types in the
Composite hierarchy, while `IDungeonComponent` replaces `DescribeProgress` with
a single `Accept(IDungeonVisitor visitor)` method:

```csharp
public interface IDungeonVisitor
{
    void VisitZone(Zone zone);
    void VisitRoom(Room room);
}

public interface IDungeonComponent
{
    string Name { get; }
    IEnumerable<Room> Rooms { get; }
    int RoomCount { get; }
    int RoomsExplored { get; }
    int EnemiesRemaining { get; }
    void Accept(IDungeonVisitor visitor);
}
```

`Room` and `Zone` implement `Accept` via double dispatch:

```csharp
// In Room:
public void Accept(IDungeonVisitor visitor) => visitor.VisitRoom(this);

// In Zone:
public void Accept(IDungeonVisitor visitor) => visitor.VisitZone(this);
```

Two *Concrete Visitors* now traverse the exact same dungeon tree with completely
different rules:

1. `ProgressVisitor` powers the mid-game `progress` / `zones` command. It tracks
   indentation depth, prints explored counts per zone, hides unvisited rooms as
   `- ???`, and shows living enemies, unused enchantments and dropped loot for
   visited rooms.
2. `EndGameSummaryVisitor` runs automatically at the end of `Game.Run()`. It
   walks every zone and room—including unvisited ones—to count total rooms
   explored, enemies defeated, fully cleared named zones, any loot or
   enchantments left behind, and computes a completion rank from `S` down to `C`:

```csharp
private void ShowEndGameSummary()
{
    var visitor = new EndGameSummaryVisitor();
    _dungeon.Root.Accept(visitor);

    foreach (string line in visitor.BuildReport())
    {
        _output.WriteLine(line, OutputColor.Cyan);
    }
}
```

#### Visitor diagram

```mermaid
classDiagram
    class IDungeonVisitor {
        <<interface>>
        +VisitZone(Zone zone) void
        +VisitRoom(Room room) void
    }

    class ProgressVisitor {
        <<ConcreteVisitor>>
        -List~string~ lines
        -int depth
        +IReadOnlyList~string~ Lines
        +VisitZone(Zone zone) void
        +VisitRoom(Room room) void
    }

    class EndGameSummaryVisitor {
        <<ConcreteVisitor>>
        -List~string~ clearedZones
        -List~string~ unclaimed
        +int TotalRooms
        +int RoomsExplored
        +int TotalEnemies
        +int EnemiesDefeated
        +VisitZone(Zone zone) void
        +VisitRoom(Room room) void
        +BuildReport() IEnumerable~string~
    }

    class IDungeonComponent {
        <<interface>>
        +string Name
        +Accept(IDungeonVisitor visitor) void
    }

    class Zone {
        <<Composite>>
        +IReadOnlyList~IDungeonComponent~ Children
        +Accept(IDungeonVisitor visitor) void
    }

    class Room {
        <<Leaf>>
        +bool Visited
        +Enemy Enemy
        +IWeapon Loot
        +Enchantment Enchantment
        +Accept(IDungeonVisitor visitor) void
    }

    class Game {
        -ShowProgress() void
        -ShowEndGameSummary() void
    }

    IDungeonVisitor <|.. ProgressVisitor : implements
    IDungeonVisitor <|.. EndGameSummaryVisitor : implements
    IDungeonComponent <|.. Zone : implements
    IDungeonComponent <|.. Room : implements
    Zone o-- IDungeonComponent : children
    IDungeonComponent ..> IDungeonVisitor : Accept()
    Game ..> ProgressVisitor : runs mid-game
    Game ..> EndGameSummaryVisitor : runs at game over
```

#### Advantages

- **Restores Single Responsibility in `Room` and `Zone`.** All indentation,
  fog-of-war masking and rank-scoring strings live in dedicated visitor classes
  rather than inside domain world models.
- **Open/Closed Principle for dungeon analytics.** Adding a new traversal (such
  as a `LootScannerVisitor` or an exported JSON map serializer) requires only a
  new `IDungeonVisitor` class; `IDungeonComponent`, `Zone` and `Room` stay
  unchanged.
- **Stateful accumulation per traversal.** Each visitor cleanly stores its own
  temporary traversal state (`_depth`, `_clearedZones`, `_unclaimed`) without
  polluting `Zone` or `Room` fields.

#### Disadvantages

- **Harder to add new `IDungeonComponent` types.** Introducing a third concrete
  node class (for example, `TrapCorridor`) would require adding a new
  `VisitTrapCorridor` method to `IDungeonVisitor` and updating every existing
  visitor implementation.
- **Visitors rely on public members of elements.** `ProgressVisitor` and
  `EndGameSummaryVisitor` need read access to `Zone.Children`, `Room.Visited`,
  `Room.Loot` and `Room.Enchantment`, coupling visitors to the public surface of
  concrete element classes.

---

### 2. State

#### General definition

State lets an object **alter its behavior when its internal state changes**, so
the object appears to change its class. Refactoring Guru distinguishes three
participants: the *Context* storing a reference to a concrete state object and
delegating state-specific work to it, the *State* interface declaring
state-dependent methods, and *Concrete States* providing their own behavior
implementations while also deciding when to transition the context to another
state.

#### Problem in the application

In Lab 3, `Player` behaved identically at `45/45 HP` and at `2/45 HP`: outgoing
damage depended only on the equipped weapon, and incoming damage was subtracted
directly from `Health`. Modeling wounded adrenaline or a desperate last stand
without the State pattern would scatter `if (Health <= ...)` and `switch`
branches across `Player.TakeDamage`, `Player.UsePotion` and `CombatService`,
making it brittle to add new conditions or keep transitions consistent when
health goes both down (taking hits) and up (drinking potions or restoring a
checkpoint).

#### Implementation in the application

`IPlayerState` defines the *State* contract for modifying outgoing attacks,
modifying incoming hits, and evaluating health-threshold transitions:

```csharp
public interface IPlayerState
{
    string Name { get; }
    int ModifyOutgoingDamage(int baseDamage);
    int ModifyIncomingDamage(int incomingDamage);
    void EvaluateTransition(Player player);
}
```

Three *Concrete States* model the player's combat condition and handle
bidirectional transitions across the 50% and 25% health thresholds:

- `SteadyState` (`> 50%` HP): no modifiers; transitions down to `BloodiedState`
  (`<= 50%` HP) or directly to `LastStandState` (`<= 25%` HP) after a heavy blow.
- `BloodiedState` (`25% < HP <= 50%`): adds `+2` adrenaline damage to player
  strikes; transitions up to `SteadyState` if healed above 50% HP, or down to
  `LastStandState` at or below 25% HP.
- `LastStandState` (`<= 25%` HP): adds `+3` outgoing damage and reduces incoming
  enemy hits by `1` (down to a minimum of `1`); transitions up to
  `BloodiedState` or `SteadyState` when healed:

```csharp
public sealed class LastStandState : IPlayerState
{
    private const int BonusDamage = 3;
    private const int DamageReduction = 1;

    public string Name => "Last Stand";

    public int ModifyOutgoingDamage(int baseDamage) => baseDamage + BonusDamage;

    public int ModifyIncomingDamage(int incomingDamage) =>
        Math.Max(1, incomingDamage - DamageReduction);

    public void EvaluateTransition(Player player)
    {
        if (player.Health * 2 > player.MaximumHealth)
        {
            player.TransitionTo(new SteadyState());
        }
        else if (player.Health * 4 > player.MaximumHealth)
        {
            player.TransitionTo(new BloodiedState());
        }
    }
}
```

`Player` acts as the *Context*: it holds `public IPlayerState State`, delegates
`ModifyOutgoingDamage` and `ModifyIncomingDamage` to `State` without any
conditionals, and calls `State.EvaluateTransition(this)` whenever health changes
in `TakeDamage` or `UsePotion`:

```csharp
public int TakeDamage(int amount)
{
    int actualDamage = State.ModifyIncomingDamage(amount);
    Health = Math.Max(0, Health - actualDamage);

    if (IsAlive)
    {
        State.EvaluateTransition(this);
    }

    return actualDamage;
}
```

`CombatService` simply calls `player.ModifyOutgoingDamage(baseDamage)` and
prints a notification whenever `player.State.Name` changes after a round.

#### State diagrams

Class structure:

```mermaid
classDiagram
    class Player {
        <<Context>>
        +int Health
        +int MaximumHealth
        +int Potions
        +IPlayerState State
        +TransitionTo(IPlayerState state) void
        +ModifyOutgoingDamage(int baseDamage) int
        +TakeDamage(int amount) int
        +UsePotion() int
    }

    class IPlayerState {
        <<interface>>
        +string Name
        +ModifyOutgoingDamage(int baseDamage) int
        +ModifyIncomingDamage(int incomingDamage) int
        +EvaluateTransition(Player player) void
    }

    class SteadyState {
        <<ConcreteState>>
        +string Name
        +ModifyOutgoingDamage(int baseDamage) int
        +ModifyIncomingDamage(int incomingDamage) int
        +EvaluateTransition(Player player) void
    }

    class BloodiedState {
        <<ConcreteState>>
        -int BonusDamage
        +string Name
        +ModifyOutgoingDamage(int baseDamage) int
        +ModifyIncomingDamage(int incomingDamage) int
        +EvaluateTransition(Player player) void
    }

    class LastStandState {
        <<ConcreteState>>
        -int BonusDamage
        -int DamageReduction
        +string Name
        +ModifyOutgoingDamage(int baseDamage) int
        +ModifyIncomingDamage(int incomingDamage) int
        +EvaluateTransition(Player player) void
    }

    Player o-- IPlayerState : current State
    IPlayerState <|.. SteadyState : implements
    IPlayerState <|.. BloodiedState : implements
    IPlayerState <|.. LastStandState : implements
    SteadyState ..> BloodiedState : transitions to
    SteadyState ..> LastStandState : transitions to
    BloodiedState ..> SteadyState : transitions to
    BloodiedState ..> LastStandState : transitions to
    LastStandState ..> BloodiedState : transitions to
    LastStandState ..> SteadyState : transitions to
```

State transitions across player health (`45` max HP):

```mermaid
stateDiagram-v2
    [*] --> Steady : Start (45 HP)
    Steady --> Bloodied : HP <= 50% (TakeDamage)
    Steady --> LastStand : HP <= 25% (heavy hit)
    Bloodied --> LastStand : HP <= 25% (TakeDamage)
    Bloodied --> Steady : HP > 50% (UsePotion / Restore)
    LastStand --> Bloodied : 25% < HP <= 50% (UsePotion)
    LastStand --> Steady : HP > 50% (UsePotion / Restore)
```

#### Advantages

- **Eliminates state conditionals in `Player` and `CombatService`.** Neither
  `Player` nor `CombatService` contains `if`/`switch` checks on health
  percentages; combat modifiers and transition rules are localized inside small
  state classes.
- **Automatic bidirectional transitions.** Taking damage, drinking a potion with
  `heal`, or restoring a `Memento` checkpoint all pass through
  `State.EvaluateTransition(this)`, guaranteeing that `Player.State` never falls
  out of sync with `Player.Health`.
- **Easy to extend.** Adding a new condition (such as `BerserkState` or
  `PoisonedState`) only requires implementing `IPlayerState` and defining its
  transition triggers.

#### Disadvantages

- **Coupling between concrete states.** Because transitions are decentralized,
  `SteadyState`, `BloodiedState` and `LastStandState` instantiate one another
  directly.
- **Extra classes and allocations.** Three simple threshold tiers require four
  files (`IPlayerState` plus three implementations) and allocate a small state
  object on each threshold crossing, which would be overkill if combat modifiers
  never grew beyond a single constant.

---

### 3. Memento

#### General definition

Memento lets you **save and restore the previous state of an object without
revealing the details of its implementation**. Refactoring Guru describes three
participants: the *Originator* capable of producing snapshots of its own state
and restoring from them, the *Memento* acting as an immutable value object
(often exposed to outsiders through a narrow metadata interface), and the
*Caretaker* storing a stack or history of mementos and deciding *when* to save
or roll back without inspecting or tampering with the captured state.

#### Problem in the application

Because the eleven-room dungeon contains dangerous enemies (`troll`, `bone
drake`) and permanent one-time choices (`enchant` consumes a room's rune and
wraps a chosen weapon), a single bad combat roll or mistimed enchantment could
previously ruin an entire run. Naively copying `Player` or keeping public
setters on every domain class (`Player.Health`, `Room.Visited`, `Enemy.Health`,
`Player.Inventory`) so an external save manager could overwrite them would break
encapsulation and risk sharing mutable weapon or loot references between the
live game and saved checkpoints.

#### Implementation in the application

Lab 4 uses C#'s narrow-interface Memento structure:

1. `IGameMemento` is the narrow public interface visible to the *Caretaker*,
   exposing only display metadata (`RoomName` and `PlayerHealth`).
2. `GameMemento` is the *Concrete Memento*: it implements `IGameMemento` while
   keeping its `PlayerSnapshot` and `IReadOnlyList<RoomSnapshot>` properties
   `internal` and immutable:

```csharp
public interface IGameMemento
{
    string RoomName { get; }
    int PlayerHealth { get; }
}

public sealed class GameMemento : IGameMemento
{
    internal GameMemento(PlayerSnapshot player, IReadOnlyList<RoomSnapshot> rooms)
    {
        Player = player;
        Rooms = rooms;
    }

    public string RoomName => Player.CurrentRoom.Name;
    public int PlayerHealth => Player.Health;

    internal PlayerSnapshot Player { get; }
    internal IReadOnlyList<RoomSnapshot> Rooms { get; }
}
```

3. `CheckpointHistory` is the *Caretaker*: it manages a LIFO
   `Stack<IGameMemento>` (`Save`, `TryRestore`, `Count`, `HasCheckpoints`)
   without depending on `Player`, `Room`, `Enemy` or `IWeapon`:

```csharp
public sealed class CheckpointHistory
{
    private readonly Stack<IGameMemento> _checkpoints = new();

    public int Count => _checkpoints.Count;
    public bool HasCheckpoints => _checkpoints.Count > 0;

    public void Save(IGameMemento memento) => _checkpoints.Push(memento);

    public bool TryRestore(out IGameMemento? memento) =>
        _checkpoints.TryPop(out memento);
}
```

4. `Game` (coordinating `Player` and `Room` snapshot helpers) acts as the
   *Originator*. When saving, `Player.CreateSnapshot()` and
   `Room.CreateSnapshot()` deep-clone weapons via `IWeapon.Clone()` so future
   `enchant` operations never mutate an earlier checkpoint. When restoring,
   `RestoreMemento` restores every room's `Visited` flag, floor loot, unused
   enchantment and enemy HP, then restores the player's inventory, health,
   potions and `IPlayerState`:

```csharp
private IGameMemento CreateMemento()
{
    PlayerSnapshot playerSnapshot = _player.CreateSnapshot();
    List<RoomSnapshot> roomSnapshots = _dungeon.Rooms
        .Select(room => room.CreateSnapshot())
        .ToList();

    return new GameMemento(playerSnapshot, roomSnapshots);
}
```

In addition to manual `save` and `restore` commands, `Game.Run()` checks
`_checkpoints.HasCheckpoints` whenever the player dies and offers to restore the
latest checkpoint immediately.

#### Memento diagram

```mermaid
classDiagram
    class CheckpointHistory {
        <<Caretaker>>
        -Stack~IGameMemento~ checkpoints
        +int Count
        +bool HasCheckpoints
        +Save(IGameMemento memento) void
        +TryRestore(out IGameMemento memento) bool
    }

    class IGameMemento {
        <<interface>>
        +string RoomName
        +int PlayerHealth
    }

    class GameMemento {
        <<ConcreteMemento>>
        +string RoomName
        +int PlayerHealth
        ~PlayerSnapshot Player
        ~IReadOnlyList~RoomSnapshot~ Rooms
    }

    class PlayerSnapshot {
        <<record>>
        +int Health
        +int Potions
        +IReadOnlyList~IWeapon~ Inventory
        +int EquippedIndex
        +Room CurrentRoom
    }

    class RoomSnapshot {
        <<record>>
        +Room Room
        +bool Visited
        +IWeapon Loot
        +Enchantment Enchantment
        +int EnemyHealth
    }

    class Game {
        <<Originator>>
        -CheckpointHistory checkpoints
        -SaveCheckpoint() void
        -RestoreCheckpoint() void
        -CreateMemento() IGameMemento
        -RestoreMemento(IGameMemento memento) void
    }

    IGameMemento <|.. GameMemento : implements
    CheckpointHistory o-- IGameMemento : stores stack
    GameMemento *-- PlayerSnapshot : owns
    GameMemento *-- RoomSnapshot : owns
    Game --> CheckpointHistory : pushes / pops
    Game ..> GameMemento : creates and restores
```

#### Advantages

- **Preserves encapsulation.** Domain properties (`Player.Health`,
  `Room.Visited`, `Room.Loot`, `Enemy.Health`) keep private setters;
  `CheckpointHistory` sees only `IGameMemento` metadata and cannot corrupt
  saved state.
- **Complete, isolated rollback.** Because snapshots clone `IWeapon` instances,
  restoring a checkpoint cleanly undoes room exploration, enemy deaths, loot
  pickups, potion usage and even stacked weapon enchantments.
- **Supports multiple stacked checkpoints.** Using a `Stack<IGameMemento>` lets
  the player save before each major wing (`Catacombs`, `Broken Armory`, `Drake
  Lair`) and roll back step by step.

#### Disadvantages

- **Memory cost proportional to checkpoint count.** Every `save` allocates a
  snapshot of all eleven rooms and clones every weapon in the player's
  inventory; while tiny here, large open-world games would need delta snapshots
  or a bounded history cap.
- **Assembly-level visibility in C#.** Because C# lacks C++ `friend` classes,
  `PlayerSnapshot`, `RoomSnapshot` and the restoration helpers use `internal`
  visibility rather than strictly `private` nested types so `Game`, `Player` and
  `Room` can stay in separate namespaces instead of one giant file.

---

## How the patterns work together

The behavioral patterns in Lab 4 integrate directly with the creational patterns
from Lab 2 and the structural patterns from Lab 3:

```mermaid
classDiagram
    class GameFacade {
        <<Facade>>
    }
    class Game {
        <<Originator>>
    }
    class CheckpointHistory {
        <<Caretaker>>
    }
    class GameMemento {
        <<Memento>>
    }
    class Player {
        <<StateContext>>
    }
    class IPlayerState {
        <<State>>
    }
    class WeaponDecorator {
        <<Decorator>>
    }
    class IPrototype~T~ {
        <<Prototype>>
    }
    class IDungeonComponent {
        <<Composite>>
    }
    class IDungeonVisitor {
        <<Visitor>>
    }

    GameFacade ..> CheckpointHistory : instantiates
    GameFacade ..> Game : wires and runs
    Game --> CheckpointHistory : Save and TryRestore
    Game ..> GameMemento : captures state
    GameMemento ..> IPrototype~T~ : clones weapons
    IPrototype~T~ <|.. WeaponDecorator : Clone()
    Game --> Player : restores snapshot
    Player o-- IPlayerState : evaluates transitions
    Game ..> IDungeonVisitor : runs Progress and Summary
    IDungeonComponent ..> IDungeonVisitor : Accept()
```

1. **Visitor completes Lab 3's Composite.** `Zone` and `Room` keep their
   part-whole hierarchy built by Lab 2/3's `DungeonBuilder`, while
   `ProgressVisitor` and `EndGameSummaryVisitor` traverse `Dungeon.Root` through
   `Accept(visitor)`, removing text-formatting duties from the Composite nodes.
2. **Memento relies on Prototype and Decorator.** When `Player.CreateSnapshot()`
   and `Room.CreateSnapshot()` save weapons, they call `IWeapon.Clone()` from
   Lab 2's Prototype contract, which recursively clones Lab 3's
   `FlamingWeapon` and `SharpenedWeapon` decorator chains. Enchanting a sword
   after saving never mutates the weapon stored inside an earlier `GameMemento`.
3. **Memento synchronizes with State.** When `Player.RestoreSnapshot` restores
   saved `Health`, it resets to `SteadyState` and invokes
   `State.EvaluateTransition(this)` so the player's `IPlayerState` immediately
   matches the restored health tier.
4. **Facade hides the expanded setup.** `GameFacade` instantiates
   `CheckpointHistory` alongside the registries, builder, singleton
   configuration and services, keeping `Program.cs` unchanged at nine lines.

## Impact on the SOLID principles from Lab 1

| Principle | Status in Lab 4 |
|-----------|-----------------|
| Single Responsibility | Improved compared to Lab 3: `Room` and `Zone` no longer format progress output (moved into `ProgressVisitor` and `EndGameSummaryVisitor`), combat threshold rules live in `IPlayerState` implementations, and checkpoint stack management is isolated in `CheckpointHistory`. |
| Open/Closed | Strengthened across world reporting and combat conditions: new dungeon reports can be added as `IDungeonVisitor` implementations without editing `Room` or `Zone`, and new health/status behaviors can be added as `IPlayerState` implementations without adding conditionals to `Player` or `CombatService`. |
| Dependency Inversion | Preserved across I/O, randomness, configuration and domain contracts (`IGameInput`, `IGameOutput`, `IRandomGenerator`, `IGameConfig`, `IWeapon`, `IDungeonComponent`, `IDungeonVisitor`, `IPlayerState`, `IGameMemento`). `CheckpointHistory` depends solely on the `IGameMemento` abstraction. |

## Conclusion

In this laboratory work, the dungeon game from Lab 3 was extended into `Lab4`
with three behavioral design patterns that complete the architecture across all
four assignments. **Visitor** (`IDungeonVisitor`, `ProgressVisitor`,
`EndGameSummaryVisitor`) cleanly separates mid-game fog-of-war reporting and
end-of-run scoring from the `Zone`/`Room` Composite structure. **State**
(`IPlayerState`, `SteadyState`, `BloodiedState`, `LastStandState`) gives the
player dynamic, health-driven combat modifiers that transition automatically
when taking hits, drinking potions or restoring checkpoints. **Memento**
(`IGameMemento`, `GameMemento`, `CheckpointHistory`) provides full, encapsulated
`save` and `restore` checkpoints backed by deep-cloned weapon prototypes and
decorators.

Each pattern also highlighted practical engineering trade-offs: Visitor makes
new operations effortless while making the element hierarchy more rigid; State
eliminates scattered conditionals at the cost of coupling sibling state classes
through transitions; and Memento guarantees safe state rollback at the cost of
per-checkpoint snapshot allocations. Combined with SOLID (Lab 1), creational
patterns (Lab 2) and structural patterns (Lab 3), the behavioral patterns yield
a cohesive, extensible and testable terminal dungeon game.
