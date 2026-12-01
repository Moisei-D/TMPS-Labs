using TMPSLabs.Lab4.Abstractions;
using TMPSLabs.Lab4.Configuration;
using TMPSLabs.Lab4.Domain.Characters;
using TMPSLabs.Lab4.Domain.Mementos;
using TMPSLabs.Lab4.Domain.World;
using TMPSLabs.Lab4.Services;

namespace TMPSLabs.Lab4.Application;

// Facade: one simple entry point that hides how the prototype registries,
// dungeon builder, checkpoints, configuration, services and game loop are wired together.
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

    public void Play()
    {
        CreateGame().Run();
    }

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
            new CheckpointHistory(),
            new CommandParser(),
            new CombatService(_random, _output, config),
            new MapRenderer(dungeon),
            config,
            _input,
            _output);
    }
}
