# Laboratory Work No. 3: Structural Design Patterns

## Objective

The objective of this laboratory work is to extend the terminal dungeon game
from Lab 2 and apply at least three structural design patterns. The patterns
chosen for this project are **Decorator**, **Composite** and **Facade**. Each
pattern addresses an architectural or gameplay need that emerged as the dungeon
grew larger, while preserving the SOLID principles from Lab 1 and cooperating
with the creational patterns (**Singleton**, **Builder**, **Prototype**) from
Lab 2.

## Application overview

Lab 3 keeps the core architecture from the previous laboratories (input, output
and random abstractions, difficulty configuration, prototype registries, fluent
dungeon builder, turn-based combat and ASCII map rendering) and introduces the
following improvements:

- an expanded **eleven-room dungeon** organized into nested **zones**
  (`Catacombs` containing `Burial Chambers`, and `Drake Wing` containing `Bone
  Throne`) with four enemy types (`skeleton guard`, `bone sentinel`, `troll`
  and the `bone drake` boss);
- **stackable weapon enchantments** (`enchant`): single-use enchantment sources
  placed in dungeon rooms (`Flame Rune` in the Silent Shrine, `Whetstone` in
  the Ossuary, and `Ember Brazier` in the Ember Forge) dynamically wrap the
  player's equipped weapon to boost its damage and update its name, while the
  `bone sentinel` in the Sunken Vault drops a pre-decorated
  `Sharpened Bone Spear`;
- **clear weapon and loot statistics** across `stats`, `equip` and room
  descriptions, showing both stacked enchantment prefixes and the resulting
  `(min-max)` damage range;
- a **hierarchical progress overview** (`progress` or `zones`) that traverses
  the entire zone tree to display explored room counts, remaining threats,
  unused enchantments and uncollected loot at every nesting level;
- a **simplified startup entry point** (`GameFacade`) that hides subsystem
  initialization behind a single `Play()` method.

The available commands are:

```text
look
move <north|east|south|west>
north / east / south / west
attack
take
equip <weapon>
enchant
progress / zones
stats
help
quit
```

## Project structure

```text
Lab3/
├── Abstractions/     Interfaces for input, output and randomness
├── Application/      GameFacade (Facade), Game loop, commands and parser
├── Configuration/    Difficulty enum, IGameConfig, GameConfig (Singleton)
├── Domain/
│   ├── Characters/   Player and Enemy (Enemy is a prototype)
│   ├── Items/        IWeapon, Weapon and Enchantments/ (Decorator)
│   │   └── Enchantments/
│   │       ├── Enchantment.cs
│   │       ├── WeaponDecorator.cs
│   │       ├── FlamingWeapon.cs
│   │       └── SharpenedWeapon.cs
│   ├── Prototypes/   IPrototype<T> and PrototypeRegistry<T>
│   └── World/        IDungeonComponent, Zone (Composite), Room (Leaf),
│                     Dungeon, Direction, GridPosition
├── Infrastructure/   Console and random-number implementations
├── Services/         DungeonBuilder (Builder), InitialDungeon (Director),
│                     EnemyPrototypes, WeaponPrototypes, CombatService, MapRenderer
├── Program.cs        Minimal entry point delegating to GameFacade
└── Lab3.csproj
```

UML notation used in the diagrams:

- `-->` represents an association;
- `..>` represents a dependency;
- `<|..` represents interface realization;
- `<|--` represents inheritance;
- `o--` represents aggregation (a wrapper or composite holds component references);
- `*--` represents composition (the whole creates and owns the part).

---

## Applied structural patterns

### 1. Decorator

#### General definition

Decorator attaches **new behaviors or responsibilities to an object
dynamically** by placing that object inside special wrapper objects that
implement the same interface. Refactoring Guru identifies four participants: the
*Component* interface, the *Concrete Component* providing base behavior, the
*Base Decorator* holding a reference to a wrapped component and delegating all
operations to it, and *Concrete Decorators* overriding specific members before
or after delegating to the wrapped object.

#### Problem in the application

In Lab 2, weapons were plain data objects (`Rusty Sword`, `Iron Sword`, `Battle
Axe`) with fixed minimum and maximum damage. Introducing shrines, whetstones
and braziers that upgrade any weapon—and allowing multiple upgrades to stack in
any order—cannot be cleanly modeled with inheritance alone. Creating separate
classes or prototypes for every combination (`FlamingRustySword`,
`SharpenedRustySword`, `SharpenedFlamingIronSword`, `FlamingBattleAxe`, etc.)
would cause a combinatorial explosion of classes or registry entries whenever a
new base weapon or enchantment type is added.

#### Implementation in the application

`IWeapon` serves as the *Component* contract, and `Weapon` is the *Concrete
Component*. `WeaponDecorator` is the abstract *Base Decorator* that implements
`IWeapon`, stores a reference to the wrapped `Inner` weapon, and forwards
property reads to `Inner` by default:

```csharp
public abstract class WeaponDecorator : IWeapon
{
    protected WeaponDecorator(IWeapon inner)
    {
        Inner = inner;
    }

    protected IWeapon Inner { get; }

    public virtual string Name => Inner.Name;
    public virtual int MinimumDamage => Inner.MinimumDamage;
    public virtual int MaximumDamage => Inner.MaximumDamage;

    public abstract IWeapon Clone();
}
```

Concrete decorators override only the properties they modify and recursively
clone their inner weapon so decorated items remain compatible with Lab 2's
Prototype registry:

```csharp
public sealed class FlamingWeapon : WeaponDecorator
{
    private const int FireDamage = 2;

    public FlamingWeapon(IWeapon inner) : base(inner) { }

    public override string Name => $"Flaming {Inner.Name}";
    public override int MinimumDamage => Inner.MinimumDamage + FireDamage;
    public override int MaximumDamage => Inner.MaximumDamage + FireDamage;

    public override IWeapon Clone() => new FlamingWeapon(Inner.Clone());
}

public sealed class SharpenedWeapon : WeaponDecorator
{
    private const int Sharpness = 2;

    public SharpenedWeapon(IWeapon inner) : base(inner) { }

    public override string Name => $"Sharpened {Inner.Name}";
    public override int MinimumDamage =>
        Math.Min(Inner.MinimumDamage + Sharpness, Inner.MaximumDamage);

    public override IWeapon Clone() => new SharpenedWeapon(Inner.Clone());
}
```

Rooms hold an optional `Enchantment` object (`FlameRune`, `Whetstone`,
`EmberBrazier`) carrying a `Func<IWeapon, IWeapon>` wrapper factory. When the
player runs `enchant`, `Game` wraps the currently equipped weapon and replaces
it in the player's inventory without `Player` or `CombatService` knowing
whether the `IWeapon` is plain or wrapped several times:

```csharp
IWeapon original = _player.EquippedWeapon;
IWeapon enchanted = enchantment.ApplyTo(original);
_player.ReplaceWeapon(original, enchanted);
```

In addition, `WeaponPrototypes` registers `"bone-spear"` as
`new SharpenedWeapon(new Weapon("Bone Spear", 4, 9))`, demonstrating that
pre-decorated weapons can also be stored as prototypes and dropped by enemies.

#### Decorator diagram

```mermaid
classDiagram
    class IWeapon {
        <<interface>>
        +string Name
        +int MinimumDamage
        +int MaximumDamage
        +Clone() IWeapon
    }

    class Weapon {
        <<ConcreteComponent>>
        +string Name
        +int MinimumDamage
        +int MaximumDamage
        +Clone() IWeapon
    }

    class WeaponDecorator {
        <<abstract Decorator>>
        #IWeapon Inner
        +string Name
        +int MinimumDamage
        +int MaximumDamage
        +Clone()* IWeapon
    }

    class FlamingWeapon {
        <<ConcreteDecorator>>
        -int FireDamage
        +string Name
        +int MinimumDamage
        +int MaximumDamage
        +Clone() IWeapon
    }

    class SharpenedWeapon {
        <<ConcreteDecorator>>
        -int Sharpness
        +string Name
        +int MinimumDamage
        +Clone() IWeapon
    }

    class Enchantment {
        -Func~IWeapon, IWeapon~ apply
        +ApplyTo(IWeapon weapon) IWeapon
        +static FlameRune()$ Enchantment
        +static Whetstone()$ Enchantment
        +static EmberBrazier()$ Enchantment
    }

    IWeapon <|.. Weapon : implements
    IWeapon <|.. WeaponDecorator : implements
    WeaponDecorator o-- IWeapon : wraps Inner
    WeaponDecorator <|-- FlamingWeapon : extends
    WeaponDecorator <|-- SharpenedWeapon : extends
    Enchantment ..> FlamingWeapon : wraps with
    Enchantment ..> SharpenedWeapon : wraps with
```

#### Advantages

- **Runtime composition without class explosion.** Any weapon can be combined
  with any sequence of enchantments at runtime (for example, `Iron Sword (4-8)`
  becomes `Flaming Iron Sword (6-10)` and then `Sharpened Flaming Iron Sword
  (8-10)`).
- **Transparent to existing clients.** `Player`, `CombatService` and
  `PrototypeRegistry<IWeapon>` depend only on `IWeapon` and did not need a
  single conditional branch to support enchanted weapons.
- **Open/Closed Principle is restored for items.** Adding a new enchantment
  (such as `FrostWeapon` or `VenomousWeapon`) only requires a new
  `WeaponDecorator` subclass and a factory method in `Enchantment`, leaving
  `Weapon` and `CombatService` untouched.

#### Disadvantages

- **Order sensitivity.** Because `SharpenedWeapon` caps `MinimumDamage` at
  `Inner.MaximumDamage`, applying `SharpenedWeapon` before vs. after an
  enchantment that raises `MaximumDamage` can yield different results on narrow
  damage ranges, and the stacked name (`Sharpened Flaming ...` vs. `Flaming
  Sharpened ...`) changes how the player must type `equip <weapon>`.
- **Decorators are blind to sibling wrappers.** Stacking two fire enchantments
  (for example, Silent Shrine's `Flame Rune` followed by Ember Forge's `Ember
  Brazier`) produces `"Flaming Sharpened Flaming Iron Sword"`. Preventing or
  collapsing duplicate prefixes would require inspecting the wrapper chain,
  which goes against pure Decorator transparency.
- **Harder unwrapping and identity comparison.** Replacing a weapon in
  `Player.Inventory` requires explicit reference replacement (`ReplaceWeapon`),
  and removing one specific enchantment from the middle of a wrapper stack
  would be awkward.

---

### 2. Composite

#### General definition

Composite composes objects into **tree structures** to represent part-whole
hierarchies and lets clients **treat individual objects and compositions of
objects uniformly**. Refactoring Guru defines three main participants: the
*Component* interface declaring operations common to both simple and complex
elements, the *Leaf* representing end objects with no children, and the
*Composite* (container) storing child components and implementing component
operations by delegating to its children and aggregating their results.

#### Problem in the application

As the dungeon grew from seven flat rooms in Lab 2 to eleven rooms across
thematic regions (`Catacombs`, `Burial Chambers`, `Drake Wing`, `Bone Throne`),
a flat `List<Room>` could no longer express the regional hierarchy of the map.
Computing how many rooms have been explored or how many enemies remain in a
whole region—and in sub-regions nested inside it—would otherwise require
external grouping structures and recursive `if`/`else` logic inside `Game`.

#### Implementation in the application

`IDungeonComponent` defines the common *Component* interface shared by single
rooms and multi-room zones:

```csharp
public interface IDungeonComponent
{
    string Name { get; }
    IEnumerable<Room> Rooms { get; }
    int RoomCount { get; }
    int RoomsExplored { get; }
    int EnemiesRemaining { get; }
    IEnumerable<string> DescribeProgress(int depth = 0);
}
```

`Room` acts as the *Leaf*: its `RoomCount` is `1`, `RoomsExplored` returns `1`
when `Visited` is true, `EnemiesRemaining` checks whether its `Enemy` is alive,
and `DescribeProgress` yields either `- ???` (when unvisited) or the room's
name along with any living enemy, unused enchantment or floor loot.

`Zone` acts as the *Composite*: it holds a `List<IDungeonComponent>` that can
contain both `Room` leaves and nested `Zone` composites, and aggregates every
metric across its children:

```csharp
public sealed class Zone : IDungeonComponent
{
    private readonly List<IDungeonComponent> _children = new();

    public Zone(string name) => Name = name;

    public string Name { get; }
    public IReadOnlyList<IDungeonComponent> Children => _children;

    public IEnumerable<Room> Rooms => _children.SelectMany(child => child.Rooms);
    public int RoomCount => _children.Sum(child => child.RoomCount);
    public int RoomsExplored => _children.Sum(child => child.RoomsExplored);
    public int EnemiesRemaining => _children.Sum(child => child.EnemiesRemaining);

    public void Add(IDungeonComponent component) => _children.Add(component);
    // DescribeProgress formats this zone's summary and recurses into _children...
}
```

When the player runs `progress` (or `zones`), `Game` queries only the root
component of the `Dungeon`, without knowing how deeply zones are nested:

```csharp
foreach (string line in _dungeon.Root.DescribeProgress())
{
    _output.WriteLine(line, OutputColor.Cyan);
}
```

`DungeonBuilder` was extended with `BeginZone(name)` and `EndZone()` using an
internal `Stack<Zone>`, allowing `InitialDungeon` to declare a three-level tree
(`Dungeon` -> `Catacombs` -> `Burial Chambers`, and `Dungeon` -> `Drake Wing`
-> `Bone Throne`). Meanwhile, `Dungeon` materializes `Rooms = root.Rooms.ToList()`
through the same Composite interface so `MapRenderer` continues working without
changes.

#### Composite diagram

```mermaid
classDiagram
    class IDungeonComponent {
        <<interface>>
        +string Name
        +IEnumerable~Room~ Rooms
        +int RoomCount
        +int RoomsExplored
        +int EnemiesRemaining
        +DescribeProgress(int depth) IEnumerable~string~
    }

    class Room {
        <<Leaf>>
        +string Name
        +GridPosition Position
        +Enemy Enemy
        +bool Visited
        +Enchantment Enchantment
        +IWeapon Loot
        +int RoomCount
        +int RoomsExplored
        +int EnemiesRemaining
        +DescribeProgress(int depth) IEnumerable~string~
    }

    class Zone {
        <<Composite>>
        -List~IDungeonComponent~ children
        +string Name
        +Add(IDungeonComponent component) void
        +int RoomCount
        +int RoomsExplored
        +int EnemiesRemaining
        +DescribeProgress(int depth) IEnumerable~string~
    }

    class Dungeon {
        +Room StartRoom
        +Zone Root
        +IReadOnlyList~Room~ Rooms
    }

    class Game {
        -ShowProgress() void
    }

    IDungeonComponent <|.. Room : implements
    IDungeonComponent <|.. Zone : implements
    Zone o-- IDungeonComponent : children
    Dungeon *-- Zone : Root
    Game --> IDungeonComponent : DescribeProgress()
```

#### Advantages

- **Uniform treatment of rooms and zones.** `Game.ShowProgress()` and `Zone`
  itself call `RoomCount`, `RoomsExplored`, `EnemiesRemaining` and
  `DescribeProgress` without type checks or casts.
- **Arbitrary nesting depth.** Adding `Burial Chambers` inside `Catacombs` and
  `Bone Throne` inside `Drake Wing` required zero changes to `Zone`, `Room` or
  `Game`.
- **Open/Closed Principle.** New `IDungeonComponent` types (for example, a
  secret room or a locked wing) can be plugged into any `Zone` and will
  automatically participate in progress aggregation.

#### Disadvantages

- **Interface design compromise (safety vs. transparency).** `Add` is declared
  only on `Zone` rather than on `IDungeonComponent` so that callers cannot
  accidentally add children to a leaf `Room`. This preserves type safety, but
  means code that constructs the tree (`DungeonBuilder`) must hold references
  typed as `Zone` instead of `IDungeonComponent`.
- **Repeated tree traversals.** Computed properties such as `EnemiesRemaining`
  and `RoomsExplored` traverse the subtree with LINQ (`Sum`) on each read. In
  `Zone.DescribeProgress`, formatting a parent zone and then its children
  evaluates subtree counts at each level; this is negligible for eleven rooms
  but would require caching in very large trees.
- **Broader responsibility in `Room`.** In addition to exits, enemies and loot,
  `Room` now formats its own progress line (`DescribeProgress`), slightly
  stretching the Single Responsibility Principle by mixing domain state with
  text presentation.

---

### 3. Facade

#### General definition

Facade provides a **simplified, high-level interface** to a complex subsystem
of classes, libraries or services. Instead of forcing client code to instantiate
and wire every subsystem class in the right order, the Facade exposes only the
entry points that the client actually cares about and delegates the underlying
coordination internally.

#### Problem in the application

By the end of Lab 2, `Program.cs` had to know nearly every subsystem in the
project: `GameConfig.Instance`, `WeaponPrototypes`, `EnemyPrototypes`,
`DungeonBuilder`, `InitialDungeon`, `Player` (including default name, health
and starting weapon key), `CommandParser`, `CombatService`, `MapRenderer` and
`Game`. Any caller wanting to launch a session—such as `Program.cs` or an
automated integration test feeding scripted commands—would have to duplicate
this entire ten-step wiring sequence.

#### Implementation in the application

`GameFacade` encapsulates subsystem assembly behind a constructor that accepts
only the three external infrastructure contracts (`IGameInput`, `IGameOutput`,
`IRandomGenerator`) and a single `Play()` method:

```csharp
public sealed class GameFacade
{
    private const string PlayerName = "Adventurer";
    private const int PlayerHealth = 45;
    private const string StartingWeapon = "rusty-sword";

    private readonly IGameInput _input;
    private readonly IGameOutput _output;
    private readonly IRandomGenerator _random;

    public GameFacade(IGameInput input, IGameOutput output, IRandomGenerator random)
    {
        _input = input;
        _output = output;
        _random = random;
    }

    public void Play() => CreateGame().Run();

    private Game CreateGame()
    {
        IGameConfig config = GameConfig.Instance;

        var weapons = WeaponPrototypes.CreateRegistry();
        var enemies = EnemyPrototypes.CreateRegistry(weapons);
        Dungeon dungeon = InitialDungeon.Create(new DungeonBuilder(enemies));

        var player = new Player(
            PlayerName,
            PlayerHealth,
            weapons.Create(StartingWeapon),
            dungeon.StartRoom);

        return new Game(
            player,
            dungeon,
            new CommandParser(),
            new CombatService(_random, _output, config),
            new MapRenderer(dungeon),
            config,
            _input,
            _output);
    }
}
```

As a result, `Program.cs` shrinks from 34 lines touching six namespaces down to
9 lines touching only `Application` and `Infrastructure`:

```csharp
var game = new GameFacade(
    new ConsoleGameInput(),
    new ConsoleGameOutput(),
    new SystemRandomGenerator());

game.Play();
```

#### Facade diagram

```mermaid
classDiagram
    class Program {
        <<Client>>
    }

    class GameFacade {
        <<Facade>>
        -IGameInput input
        -IGameOutput output
        -IRandomGenerator random
        +Play() void
        -CreateGame() Game
    }

    class GameConfig {
        <<Singleton>>
    }

    class WeaponPrototypes {
        +static CreateRegistry()$ PrototypeRegistry~IWeapon~
    }

    class EnemyPrototypes {
        +static CreateRegistry(weapons)$ PrototypeRegistry~Enemy~
    }

    class InitialDungeon {
        +static Create(IDungeonBuilder builder)$ Dungeon
    }

    class DungeonBuilder

    class CombatService
    class MapRenderer
    class CommandParser
    class Game

    Program ..> GameFacade : calls Play()
    GameFacade ..> GameConfig : Instance
    GameFacade ..> WeaponPrototypes : creates weapons
    GameFacade ..> EnemyPrototypes : creates enemies
    GameFacade ..> InitialDungeon : builds dungeon
    GameFacade ..> DungeonBuilder : instantiates
    GameFacade ..> CombatService : instantiates
    GameFacade ..> MapRenderer : instantiates
    GameFacade ..> CommandParser : instantiates
    GameFacade ..> Game : creates and runs
```

#### Advantages

- **Minimal coupling for callers.** `Program.cs` no longer depends on
  `Configuration`, `Domain` or `Services`. Internal changes to how registries,
  builders or services are wired stay isolated inside `GameFacade`.
- **Clean testing seam.** Because `GameFacade` still receives `IGameInput`,
  `IGameOutput` and `IRandomGenerator` via constructor injection, an end-to-end
  test can run a full scripted playthrough with fake I/O and deterministic
  randomness in three lines of code, while unit tests can still bypass the
  Facade and instantiate `CombatService` or `DungeonBuilder` directly.
- **Readable entry point.** Starting the application expresses intent
  (`game.Play()`) rather than low-level plumbing.

#### Disadvantages

- **Risk of becoming a God Object.** `GameFacade` references almost every
  concrete class in the project (`GameConfig`, `WeaponPrototypes`,
  `EnemyPrototypes`, `DungeonBuilder`, `InitialDungeon`, `Player`,
  `CommandParser`, `CombatService`, `MapRenderer`, `Game`). If game logic were
  accidentally placed here instead of keeping it strictly as a wiring layer, it
  would quickly turn into a maintenance bottleneck.
- **Less customization from the outside.** Player defaults (`"Adventurer"`,
  `45` HP, `"rusty-sword"`) and concrete subsystem implementations
  (`DungeonBuilder`, `CombatService`) are hardcoded inside `CreateGame()`.
  Supporting custom character profiles or alternate dungeon generators would
  require adding overloads, options objects or factories to `GameFacade`.

---

## How the patterns work together

The three structural patterns introduced in Lab 3 do not replace the creational
patterns from Lab 2; instead, they build directly on top of them:

```mermaid
classDiagram
    class Program
    class GameFacade {
        <<Facade>>
    }
    class GameConfig {
        <<Singleton>>
    }
    class PrototypeRegistry~T~ {
        <<Prototype>>
    }
    class DungeonBuilder {
        <<Builder>>
    }
    class Zone {
        <<Composite>>
    }
    class Room {
        <<Leaf>>
    }
    class WeaponDecorator {
        <<Decorator>>
    }

    Program ..> GameFacade : Play()
    GameFacade ..> GameConfig : reads Instance
    GameFacade ..> PrototypeRegistry~T~ : populates templates
    GameFacade ..> DungeonBuilder : drives via InitialDungeon
    PrototypeRegistry~T~ o-- WeaponDecorator : clones decorated prototypes
    DungeonBuilder ..> Zone : builds nested zones
    DungeonBuilder ..> Room : populates with enemies and enchantments
    Zone o-- Room : aggregates progress
```

1. **Facade orchestrates Singleton, Prototype and Builder.** `GameFacade`
   retrieves `GameConfig.Instance`, builds the weapon and enemy
   `PrototypeRegistry<T>` instances, and invokes `InitialDungeon.Create(new
   DungeonBuilder(enemies))` to assemble the world before starting `Game`.
2. **Decorator cooperates with Prototype.** Because `WeaponDecorator`
   implements `IWeapon : IPrototype<IWeapon>` and delegates `Clone()` to its
   wrapped `Inner` weapon, `WeaponPrototypes` can register `"bone-spear"` as
   `new SharpenedWeapon(new Weapon("Bone Spear", 4, 9))`. When `DungeonBuilder`
   clones `"bone-sentinel"` from `EnemyPrototypes`, `Enemy.Clone()` deep-clones
   the decorated weapon chain transparently.
3. **Builder constructs the Composite tree.** `DungeonBuilder` maintains a
   `Stack<Zone>` via `BeginZone` and `EndZone`, turning a linear fluent call
   chain in `InitialDungeon` into a nested `Zone` and `Room` hierarchy while
   simultaneously connecting room exits and placing `Enchantment` wrappers.

## Impact on the SOLID principles from Lab 1

| Principle | Status in Lab 3 |
|-----------|-----------------|
| Single Responsibility | Improved in `Program.cs` by moving subsystem wiring into `GameFacade`, and kept clean in `WeaponDecorator` subclasses (each adds one enchantment rule). Slightly stretched in `Room` and `Zone`, which format human-readable lines in `DescribeProgress` alongside holding domain state. |
| Open/Closed | Significantly strengthened compared to Lab 2. `WeaponDecorator` restores behavior extensibility for weapons—new enchantments can be added without modifying `Weapon`, `Player` or `CombatService`—and `IDungeonComponent` lets new room or zone variants join progress calculation without changing `Game`. |
| Dependency Inversion | Preserved across gameplay and infrastructure (`IGameInput`, `IGameOutput`, `IRandomGenerator`, `IGameConfig`, `IWeapon`, `IDungeonComponent`, `IDungeonBuilder`). `GameFacade` intentionally couples to concrete subsystem classes in one place so high-level callers (`Program.cs`) remain decoupled from them. |

## Conclusion

In this laboratory work, the dungeon game from Lab 2 was extended with three
structural design patterns and an expanded eleven-room world. **Decorator**
(`WeaponDecorator`, `FlamingWeapon`, `SharpenedWeapon`) enables runtime weapon
enchantments that stack freely and integrate with Lab 2's `PrototypeRegistry`.
**Composite** (`IDungeonComponent`, `Zone`, `Room`) models the dungeon as a
multi-level hierarchy of regions and sub-regions that `Game` queries uniformly
through `progress`. **Facade** (`GameFacade`) hides the growing setup
complexity of registries, builders, configuration and services behind a single
`Play()` call.

Each structural pattern also demonstrated practical trade-offs. Decorator made
weapon upgrades flexible and restored the Open/Closed Principle for items, at
the cost of order-dependent damage capping and stacked prefixes that are
unaware of duplicate wrappers. Composite simplified recursive progress tracking
across nested zones, while introducing repeated subtree traversals and mixing
presentation formatting into `Room` and `Zone`. Facade reduced `Program.cs` to
a few readable lines, while concentrating concrete subsystem dependencies into
one coordinator class that must be kept free of business logic. Together, these
patterns show how structural compositions allow a codebase to grow in features
and world complexity while keeping client code concise and extensible.
